/*
 * File:        BulkObservationsDataDownloaderForm.cs
 * Project:     Planetoid-DB
 * Namespace:   Planetoid_DB.Forms
 * Description: Form for bulk-downloading MPC observations data files for a range of minor planets.
 *
 * Author:      Michael Johne
 * Company:     Mijo Software
 * 
 * Copyright (c) 2026 Michael Johne
 *
 * Licensed under the GNU General Public License v3.0.
 * See LICENSE file in the project root for license information.
 */

using Krypton.Toolkit;

using NLog;

using Planetoid_DB.Helpers;
using Planetoid_DB.Resources;

using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Planetoid_DB.Forms;

/// <summary>Form for bulk-downloading MPC observations data files for a range of minor planets.</summary>
/// <remarks>The form iterates over all planetoid database records from the configured minimum to the maximum index, fetches the observations HTML page for each, extracts the download link, and saves the data file to <c>%USERPROFILE%\Planetoid-DB\Observations\Data</c>. The download can be started, paused, resumed and cancelled at any time using the toolbar buttons.</remarks>
// You can customize the debugger display for this class by providing a property that returns a string representation of the instance, which will be shown in the debugger when you inspect an object of this class. In this case, the DebuggerDisplay property is used to return a string representation of the instance, and the DebuggerDisplay attribute is applied to the class to specify that this property should be used for the debugger display.
[DebuggerDisplay(value: $"{{{nameof(DebuggerDisplay)},nq}}")]
internal partial class BulkObservationsDataDownloaderForm : BaseKryptonForm
{
	#region Constants

	/// <summary>Base URL used to query the Minor Planet Center database for a specific object.</summary>
	/// <remarks>This URL is used to construct the full query URL by appending the minor planet identifier.</remarks>
	private const string MpcBaseUrl = "https://www.minorplanetcenter.net/db_search/show_object?object_id=";

	/// <summary>Base URL of the Minor Planet Center website, used to resolve relative download links.</summary>
	/// <remarks>This URL is used to construct absolute URLs for resources that are specified with relative paths on the MPC website.</remarks>
	private const string MpcRootUrl = "https://www.minorplanetcenter.net";

	/// <summary>Sub-directory under the user profile folder where downloaded observation files are saved.</summary>
	/// <remarks>Files are saved as <c>%USERPROFILE%\Planetoid-DB\Observations\Data\&lt;filename&gt;</c>.</remarks>
	private const string ObservationsDataSubPath = "Planetoid-DB/Observations/Data";

	#endregion

	#region Fields

	/// <summary>NLog logger instance for the class.</summary>
	/// <remarks>This logger is used to log messages for the form.</remarks>
	private static readonly Logger logger = LogManager.GetCurrentClassLogger();

	/// <summary><see cref="HttpClient"/> instance for HTTP requests.</summary>
	/// <remarks>This <see cref="HttpClient"/> instance is initialized in the constructor and disposed when the form closes.</remarks>
	private readonly HttpClient httpClient;

	/// <summary>The read-only list of raw MPCORB database records to process.</summary>
	/// <remarks>Each element is one line from the MPCORB file. Passed in by the caller via the constructor.</remarks>
	private readonly IReadOnlyList<string> planetoids;

	/// <summary>Cancellation token source for the running download task.</summary>
	/// <remarks>Set to <c>null</c> when no download is running.</remarks>
	private CancellationTokenSource? cancellationTokenSource;

	/// <summary>The currently running download task.</summary>
	/// <remarks>Used to ensure proper cleanup by waiting for the task to complete before disposing resources.</remarks>
	private Task? downloadTask;

	/// <summary>Indicates whether the form is being disposed.</summary>
	/// <remarks>Checked before HttpClient operations to prevent ObjectDisposedException.</remarks>
	private volatile bool isDisposing;

	/// <summary>Indicates whether the download is currently paused.</summary>
	/// <remarks>Checked before processing each planetoid. Set to <c>true</c> by the Start/Pause button when the download is active, and back to <c>false</c> on resume.</remarks>
	private volatile bool isPaused;

	/// <summary>Used to signal that a paused download should resume.</summary>
	/// <remarks>Created when the download is paused and completed (set) when the user presses the Start/Resume button.</remarks>
	private TaskCompletionSource<bool>? resumeTcs;

	/// <summary>Stopwatch used to measure total elapsed time since the download started.</summary>
	/// <remarks>Started when the download begins and stopped when it finishes or is cancelled.</remarks>
	private readonly Stopwatch elapsedStopwatch = new();

	/// <summary>Timer that fires every second to refresh the elapsed/estimated time display.</summary>
	/// <remarks>Started and stopped together with the download operation.</remarks>
	private readonly System.Windows.Forms.Timer uiTimer;

	/// <summary>Total number of bytes downloaded across all files in the current run.</summary>
	/// <remarks>Reset to zero at the start of each new download session.</remarks>
	private long totalBytesDownloaded;

	/// <summary>Byte size of the file that is currently being downloaded.</summary>
	/// <remarks>Updated whenever the HTTP response <c>Content-Length</c> header is known.</remarks>
	private long currentFileSize;

	/// <summary>Number of download errors that occurred during the current session.</summary>
	/// <remarks>Incremented whenever fetching or saving a file fails. The failed file is skipped and downloading continues with the next planetoid.</remarks>
	private int errorCount;

	/// <summary>In-memory list of detailed download errors for the current session.</summary>
	/// <remarks>Cleared automatically whenever a new bulk download is started.</remarks>
	private readonly List<BulkObservationsDownloadErrorEntry> downloadErrors = [];

	/// <summary>Gets the compiled regular expression for matching the download link in the MPC observations section.</summary>
	/// <returns>A <see cref="Regex"/> instance for matching download links.</returns>
	[GeneratedRegex(pattern: @"<a\s+href=""([^""]+)""\s+target=""_blank"">download</a>", options: RegexOptions.IgnoreCase)]
	private static partial Regex DownloadLinkRegex();

	#endregion

	#region Export override properties

	/// <summary>Gets the table layout panel used for export operations.</summary>
	/// <remarks>Overrides the base export source to use this form's table layout panel.</remarks>
	protected override TableLayoutPanel? ExportTableLayoutPanel => tableLayoutPanel;

	/// <summary>Gets the title used for exported data.</summary>
	/// <remarks>Overrides the base export title for this form's content.</remarks>
	protected override string ExportTitle => "Bulk Observations";

	/// <summary>Gets the file name prefix used for exported files.</summary>
	/// <remarks>Overrides the default export file prefix for this form.</remarks>
	protected override string ExportFilePrefix => "Bulk-Observations";

	#endregion

	#region Protected override properties

	/// <summary>Gets the status label used for displaying information in the status bar.</summary>
	/// <remarks>Overrides the base class property to return the form-specific status label.</remarks>
	protected override ToolStripStatusLabel? StatusLabel => labelInformation;

	#endregion

	#region Constructor

	/// <summary>Initializes a new instance of the <see cref="BulkObservationsDataDownloaderForm"/> class.</summary>
	/// <param name="planetoids">The list of all planetoid database records to process.</param>
	/// <remarks>Each element in <paramref name="planetoids"/> must be a raw MPCORB-format string. The form displays minimum/maximum spinners pre-populated with 1 and the count of records.</remarks>
	public BulkObservationsDataDownloaderForm(IReadOnlyList<string> planetoids)
	{
		logger.Info(message: "Initializing BulkObservationsDataDownloaderForm...");
		InitializeComponent();
		this.planetoids = planetoids;
		// Initialize HttpClient with reasonable timeout
		httpClient = new HttpClient
		{
			Timeout = TimeSpan.FromSeconds(value: 60)
		};
		// Configure UI timer (fires every second to update elapsed/estimated time labels)
		uiTimer = new System.Windows.Forms.Timer { Interval = 1000 };
		uiTimer.Tick += UiTimer_Tick;
		// Enable double buffering for the TableLayoutPanel to prevent flickering
		DoubleBufferingHelper.EnableDoubleBuffering(control: tableLayoutPanel);
		logger.Info(message: $"BulkObservationsDataDownloaderForm initialized with {planetoids.Count} planetoid records.");
	}

	#endregion

	#region Helper methods

	/// <summary>Returns a short debugger display string for this instance.</summary>
	/// <returns>A string representation of the current instance for use in the debugger.</returns>
	/// <remarks>This property is used to provide a visual representation of the object in the debugger.</remarks>
	private string DebuggerDisplay => ToString() ?? string.Empty;

	/// <summary>Sets the minimum index value for the range spinner.</summary>
	/// <param name="minimum">The minimum 1-based planetoid index (usually 1).</param>
	/// <remarks>Call this before showing the form so the spinner is pre-populated correctly.</remarks>
	public void SetMinimum(int minimum)
	{
		if (int.IsNegative(value: minimum))
		{
			logger.Error($"The minimum index value for the range spinner must not negative: {minimum}");
			ShowErrorMessage($"The minimum index value for the range spinner must not negative: {minimum}");
			return;
		}
		// Clamp to valid spinner bounds
		decimal value = Math.Max(val1: 1, val2: minimum);
		numericUpDownMinimum.KryptonNumericUpDownControl.Minimum = value;
		numericUpDownMinimum.Value = value;
	}

	/// <summary>Sets the maximum index value for the range spinner.</summary>
	/// <param name="maximum">The maximum 1-based planetoid index (equal to the total number of records).</param>
	/// <remarks>Call this before showing the form so the spinner is pre-populated correctly.</remarks>
	public void SetMaximum(int maximum)
	{
		if (int.IsNegative(value: maximum))
		{
			logger.Error($"The maximum index value for the range spinner must not negative: {maximum}");
			ShowErrorMessage($"The maximum index value for the range spinner must not negative: {maximum}");
			return;
		}
		// Clamp to a positive value
		decimal value = Math.Max(val1: 1, val2: maximum);
		numericUpDownMaximum.KryptonNumericUpDownControl.Maximum = value;
		numericUpDownMaximum.Value = value;
	}

	/// <summary>Resolves a relative URL against the MPC root URL into an absolute URL.</summary>
	/// <param name="baseUrl">The base URL (e.g. https://www.minorplanetcenter.net).</param>
	/// <param name="relativeUrl">The relative URL to resolve (e.g. ../tmp2/~0uY1.txt).</param>
	/// <returns>The resolved absolute URL string.</returns>
	/// <remarks>This method uses the <see cref="Uri"/> class to correctly handle relative paths and ensure a valid absolute URL is returned.</remarks>
	private static string ResolveUrl(string baseUrl, string relativeUrl)
	{
		ArgumentException.ThrowIfNullOrEmpty(argument: baseUrl);
		ArgumentException.ThrowIfNullOrEmpty(argument: relativeUrl);
		// Use Uri to resolve relative paths correctly
		Uri baseUri = new(uriString: baseUrl);
		Uri resolved = new(baseUri: baseUri, relativeUri: relativeUrl);
		// Return the absolute URI as a string
		return resolved.AbsoluteUri;
	}

	/// <summary>Derives a safe local filename from the given absolute URL.</summary>
	/// <param name="absoluteUrl">The fully-qualified URL whose filename part is extracted.</param>
	/// <returns>The last path segment of the URL, or a timestamped fallback name when the segment is empty or contains only whitespace.</returns>
	/// <remarks>This method extracts the last segment of the URL path, unescapes it, and returns it as the filename. If the last segment is empty or whitespace, a fallback name based on the current timestamp is returned to ensure a valid filename.</remarks>
	private static string GetFileNameFromUrl(string absoluteUrl)
	{
		ArgumentException.ThrowIfNullOrEmpty(argument: absoluteUrl);
		// Use Uri to parse the path and extract only the last segment
		if (Uri.TryCreate(uriString: absoluteUrl, uriKind: UriKind.Absolute, result: out Uri? uri))
		{
			string lastSegment = uri.Segments[^1];
			if (!string.IsNullOrWhiteSpace(value: lastSegment))
			{
				return Uri.UnescapeDataString(stringToUnescape: lastSegment);
			}
		}
		// Fallback: use a timestamp
		return $"observation_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
	}

	/// <summary>Adds a detailed error log entry and updates the error counter.</summary>
	/// <param name="url">The URL that was being processed when the error occurred.</param>
	/// <param name="errorType">The high-level type/category of the error.</param>
	/// <param name="errorDescription">A descriptive explanation of the error.</param>
	/// <remarks>This method increments the error counter and appends a new <see cref="BulkObservationsDownloadErrorEntry"/> to the in-memory list of download errors. The timestamp is set to the current time.</remarks>
	private void AddDownloadError(string url, string errorType, string errorDescription)
	{
		ArgumentException.ThrowIfNullOrEmpty(argument: url);
		ArgumentException.ThrowIfNullOrEmpty(argument: errorType);
		ArgumentException.ThrowIfNullOrEmpty(argument: errorDescription);
		errorCount++;
		downloadErrors.Add(item: new BulkObservationsDownloadErrorEntry(Timestamp: DateTime.Now, Url: string.IsNullOrWhiteSpace(value: url) ? "-" : url, ErrorType: errorType, ErrorDescription: errorDescription));
	}

	/// <summary>Updates the progress bar percentage and taskbar progress for the given file counts.</summary>
	/// <param name="downloaded">Number of successfully processed files so far.</param>
	/// <param name="total">Total number of files to process.</param>
	/// <remarks>This method calculates the percentage of completion and updates the progress bar and taskbar accordingly. It also avoids unnecessary UI updates if the percentage has not changed.</remarks>
	private void UpdateProgress(int downloaded, int total)
	{
		// Avoid division by zero
		if (total <= 0)
		{
			logger.Warn(message: "Total file count is zero or negative; cannot update progress.");
			return;
		}
		// Calculate the percentage of completion
		int percentage = Math.Clamp(value: downloaded * 100 / total, min: 0, max: 100);
		// Avoid unnecessary UI updates
		if (progressBar.Value != percentage)
		{
			progressBar.Value = percentage;
			progressBar.Text = $"{percentage}%";
			TaskbarProgress.SetValue(windowHandle: Handle, progressValue: (ulong)percentage, progressMax: 100);
		}
	}

	/// <summary>Refreshes all status labels with the latest counters and timing information.</summary>
	/// <param name="status">Short description of the current operation (e.g., "Downloading …").</param>
	/// <param name="downloaded">Number of files successfully downloaded so far.</param>
	/// <param name="total">Total number of files to download in this session.</param>
	/// <remarks>This method updates the status labels with the latest counters and timing information.</remarks>
	private void UpdateStatusLabels(string status, int downloaded, int total)
	{
		ArgumentException.ThrowIfNullOrEmpty(argument: status);
		ArgumentOutOfRangeException.ThrowIfNegative(value: downloaded);
		ArgumentOutOfRangeException.ThrowIfNegative(value: total);
		labelStatusValue.Text = status;
		labelFileCountValue.Text = $"{downloaded}/{total}";
		labelFileSizeValue.Text = $"{currentFileSize:N0} / {totalBytesDownloaded:N0} {I18nStrings.BytesText}";
		labelErrorCountValue.Text = errorCount.ToString(provider: CultureInfo.CurrentCulture);
	}

	/// <summary>Resets all status labels and the progress bar to their initial idle state.</summary>
	/// <remarks>This method clears all counters and resets the progress bar to 0%.</remarks>
	private void ResetStatusLabels()
	{
		// Reset counters and status text
		labelStatusValue.Text = "-";
		labelFileCountValue.Text = "-";
		labelFileSizeValue.Text = "-";
		labelTimeValue.Text = "-";
		labelErrorCountValue.Text = "0";
		progressBar.Value = 0;
		progressBar.Text = "0%";
		TaskbarProgress.SetValue(windowHandle: Handle, progressValue: 0, progressMax: 100);
	}

	/// <summary>Bulk-downloads observation data files for each planetoid in the configured index range.</summary>
	/// <param name="token">Cancellation token to stop the download early.</param>
	/// <returns>A <see cref="Task"/> that completes when all files have been processed or the operation is cancelled.</returns>
	/// <remarks>For each planetoid the method:
	/// <list type="number">
	///   <item><description>Fetches the MPC observations HTML page.</description></item>
	///   <item><description>Extracts the observations download link from the page.</description></item>
	///   <item><description>Resolves the relative URL to an absolute URL.</description></item>
	///   <item><description>Downloads the observations file and saves it to <c>%USERPROFILE%\Planetoid-DB\Observations\Data</c>.</description></item>
	/// </list>
	/// If a single file fails the error is counted and the loop continues with the next planetoid.</remarks>
	private async Task DownloadAllAsync(CancellationToken token)
	{
		// Determine the 1-based index range from the spinner values
		int minimum = (int)numericUpDownMinimum.Value;
		int maximum = (int)numericUpDownMaximum.Value;
		int total = maximum - minimum + 1;
		int downloaded = 0;
		errorCount = 0;
		totalBytesDownloaded = 0;
		currentFileSize = 0;
		// Build and ensure the target directory exists
		string targetDirectory = Path.Combine(
			Environment.GetFolderPath(folder: Environment.SpecialFolder.UserProfile),
			ObservationsDataSubPath.Replace(oldChar: '/', newChar: Path.DirectorySeparatorChar));
		_ = Directory.CreateDirectory(path: targetDirectory);
		// Start the elapsed-time stopwatch
		elapsedStopwatch.Restart();
		uiTimer.Start();
		try
		{
			for (int i = minimum; i <= maximum; i++)
			{
				// Check for cancellation before each iteration
				token.ThrowIfCancellationRequested();
				// Suspend here if the user has paused
				if (isPaused)
				{
					labelStatusValue.Text = "Paused";
					await (resumeTcs?.Task ?? Task.CompletedTask).ConfigureAwait(continueOnCapturedContext: true);
				}
				// Re-check after resume
				token.ThrowIfCancellationRequested();
				// Convert 1-based position to 0-based list index, guard against out-of-range
				int listIndex = i - 1;
				if (listIndex < 0 || listIndex >= planetoids.Count)
				{
					continue;
				}
				// Extract the packed minor planet number (first 7 characters) from the database record
				string record = planetoids[index: listIndex];
				string packedNumber = record.Length >= 7 ? record[..7].Trim() : record.Trim();
				if (string.IsNullOrWhiteSpace(value: packedNumber))
				{
					continue;
				}
				// Attempt to download and save the observations file for this planetoid
				string currentUrl = string.Empty;
				try
				{
					// Check if we're disposing before starting HTTP operations
					if (isDisposing)
					{
						token.ThrowIfCancellationRequested();
					}
					// Build the MPC query URL for this object
					string pageUrl = MpcBaseUrl + Uri.EscapeDataString(stringToEscape: packedNumber);
					currentUrl = pageUrl;
					string statusMsg = $"Loading page: {pageUrl}";
					UpdateStatusLabels(status: statusMsg, downloaded: downloaded, total: total);
					logger.Debug(message: statusMsg);
					// Fetch the HTML page for the planetoid
					Uri pageUri = new(pageUrl, UriKind.Absolute);
					// Use GetStringAsync to retrieve the HTML content as a string
					string html = await httpClient.GetStringAsync(requestUri: pageUri, cancellationToken: token).ConfigureAwait(continueOnCapturedContext: true);
					// Locate the Observations section heading
					int observationsHeadingIndex = html.IndexOf(value: "<h2>Observations</h2>", comparisonType: StringComparison.Ordinal);
					if (observationsHeadingIndex < 0)
					{
						logger.Warn(message: $"No Observations section found for '{packedNumber}'.");
						AddDownloadError(url: currentUrl, errorType: "Missing observations section", errorDescription: $"No observations section found for '{packedNumber}'.");
						UpdateStatusLabels(status: $"No observations section for {packedNumber}", downloaded: downloaded, total: total);
						continue;
					}
					// Search for the download link in the HTML after the heading
					string htmlAfterHeading = html[observationsHeadingIndex..];
					Match downloadMatch = DownloadLinkRegex().Match(input: htmlAfterHeading);
					if (!downloadMatch.Success)
					{
						logger.Warn(message: $"Download link not found for '{packedNumber}'.");
						AddDownloadError(url: currentUrl, errorType: "Missing download link", errorDescription: $"Download link not found for '{packedNumber}'.");
						UpdateStatusLabels(status: $"Download link not found for {packedNumber}", downloaded: downloaded, total: total);
						continue;
					}
					// Resolve the relative URL to an absolute URL
					string relativeUrl = downloadMatch.Groups[groupnum: 1].Value;
					string absoluteUrl = ResolveUrl(baseUrl: MpcRootUrl, relativeUrl: relativeUrl);
					currentUrl = absoluteUrl;
					// Derive the local filename from the absolute URL
					string fileName = GetFileNameFromUrl(absoluteUrl: absoluteUrl);
					string localFilePath = Path.Combine(targetDirectory, fileName);
					string downloadStatus = $"Downloading: {absoluteUrl}";
					UpdateStatusLabels(status: downloadStatus, downloaded: downloaded, total: total);
					logger.Debug(message: downloadStatus);
					// Check if we're disposing before starting download
					if (isDisposing)
					{
						token.ThrowIfCancellationRequested();
					}
					// Download the file and save it to disk
					Uri downloadUri = new(absoluteUrl, UriKind.Absolute);
					// Use GetAsync with ResponseHeadersRead to start streaming the content without buffering the entire response
					using HttpResponseMessage response = await httpClient.GetAsync(requestUri: downloadUri, completionOption: HttpCompletionOption.ResponseHeadersRead, cancellationToken: token).ConfigureAwait(continueOnCapturedContext: true);
					_ = response.EnsureSuccessStatusCode();
					// Track file size for the status display
					currentFileSize = response.Content.Headers.ContentLength ?? 0;
					Stream contentStream = await response.Content.ReadAsStreamAsync(cancellationToken: token).ConfigureAwait(continueOnCapturedContext: true);
					FileStream fileStream = new(path: localFilePath, mode: FileMode.Create, access: FileAccess.Write, share: FileShare.None, bufferSize: 8192, useAsync: true);
					// Use await using to ensure streams are disposed properly
					await using (contentStream.ConfigureAwait(continueOnCapturedContext: true)) await using (fileStream.ConfigureAwait(continueOnCapturedContext: true))
					{
						string savingStatus = $"Saving file: {localFilePath}";
						UpdateStatusLabels(status: savingStatus, downloaded: downloaded, total: total);
						logger.Debug(message: savingStatus);
						await contentStream.CopyToAsync(destination: fileStream, cancellationToken: token).ConfigureAwait(continueOnCapturedContext: true);

						// Accumulate the total bytes after saving
						totalBytesDownloaded += currentFileSize > 0 ? currentFileSize : fileStream.Length;
						downloaded++;
						UpdateProgress(downloaded: downloaded, total: total);
						UpdateStatusLabels(status: $"Saved: {fileName}", downloaded: downloaded, total: total);
					}
				}
				// A single file failure must not abort the entire session; log, count, and continue
				catch (OperationCanceledException ex)
				{
					logger.Warn(exception: ex, message: $"Download canceled for '{packedNumber}': {ex.Message}");
					// Propagate cancellation so the outer try/catch can handle it
					throw;
				}
				catch (ObjectDisposedException ex) when (isDisposing)
				{
					// HttpClient was disposed during shutdown - treat as cancellation
					logger.Error(exception: ex, message: $"HttpClient disposed during shutdown for '{packedNumber}': {ex.Message}");
					throw new OperationCanceledException();
				}
				catch (Exception ex)
				{
					AddDownloadError(url: currentUrl, errorType: ex.GetType().Name, errorDescription: ex.Message);
					logger.Error(exception: ex, message: $"Error downloading observations for '{packedNumber}': {ex.Message}");
					UpdateStatusLabels(status: $"Error for {packedNumber}: {ex.Message}", downloaded: downloaded, total: total);
				}
			}
			// All iterations completed
			string doneMsg = $"Done. {downloaded}/{total} files downloaded, {errorCount} error(s).";
			labelStatusValue.Text = doneMsg;
			SetStatusBar(label: labelInformation, text: doneMsg);
			logger.Info(message: doneMsg);
		}
		finally
		{
			elapsedStopwatch.Stop();
			uiTimer.Stop();
		}
	}

	#endregion

	#region Timer event handler

	/// <summary>Updates the elapsed / estimated remaining time label every second while a download is active.</summary>
	/// <param name="sender">Event source (the timer).</param>
	/// <param name="e">Event arguments.</param>
	/// <remarks>This handler fires on the UI thread.</remarks>
	private void UiTimer_Tick(object? sender, EventArgs e)
	{
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Only update when the form is still open
		if (!IsHandleCreated || IsDisposed || Disposing)
		{
			logger.Warn(message: "UI timer tick fired after form was disposed; skipping update.");
			return;
		}
		TimeSpan elapsed = elapsedStopwatch.Elapsed;
		labelTimeValue.Text = $"{elapsed:hh\\:mm\\:ss}";
	}

	#endregion

	#region Form event handlers

	/// <summary>Handles the form Load event. Initializes the spinners and clears the status bar.</summary>
	/// <param name="sender">Event source (the form).</param>
	/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
	/// <remarks>The spinner bounds are clamped to the number of loaded planetoid records.</remarks>
	private void BulkObservationsDataDownloaderForm_Load(object sender, EventArgs e)
	{
		// Log the form load event
		logger.Info(message: "BulkObservationsDataDownloaderForm loaded; initializing spinners and clearing status bar.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Play the open sound in the background to indicate that the form has been opened
		AudioPlayback.PlayOpenSound();
		// Clear the status bar on load
		ClearStatusBar(label: labelInformation);
		// Initialize spinner maximum to the number of loaded records (if not already set by the caller)
		if (planetoids.Count > 0)
		{
			decimal count = planetoids.Count;
			// Only override if the caller has not already called SetMaximum with a meaningful value
			if (numericUpDownMaximum.Value <= 1 && count > 1)
			{
				numericUpDownMaximum.KryptonNumericUpDownControl.Maximum = count;
				numericUpDownMaximum.Value = count;
				logger.Info(message: $"Spinner maximum initialized to {count}.");
			}
			logger.Info(message: $"BulkObservationsDataDownloaderForm loaded with {planetoids.Count} planetoid records.");
		}
		else
		{
			logger.Warn(message: "BulkObservationsDataDownloaderForm loaded with no planetoid records; spinners remain at default values.");
		}
	}

	/// <summary>Handles the FormClosing event. Cancels any active download and disposes resources.</summary>
	/// <param name="sender">Event source (the form).</param>
	/// <param name="e">The <see cref="FormClosingEventArgs"/> instance containing the event data.</param>
	/// <remarks>Ensures the background download is stopped when the form is closed. Resources are disposed in the Dispose method.</remarks>
	private void BulkObservationsDataDownloaderForm_FormClosing(object sender, FormClosingEventArgs e)
	{
		// Log the closing event and cancel any active download
		logger.Info(message: "BulkObservationsDataDownloaderForm closing; cancelling any active download.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// Play the close sound in the background to indicate that the form is closing
		AudioPlayback.PlayCloseSound();
		// Signal cancellation to the running download
		cancellationTokenSource?.Cancel();
		// Resume any awaiting pause so the download task can observe the cancellation
		isPaused = false;
		_ = resumeTcs?.TrySetResult(result: true);
		// Stop the UI timer
		uiTimer.Stop();
	}

	#endregion

	#region Click event handlers

	/// <summary>Handles the Click event of the Start/Pause button.</summary>
	/// <param name="sender">Event source (the button).</param>
	/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
	/// <remarks><list type="bullet">
	///   <item><description>Idle → starts a new download session.</description></item>
	///   <item><description>Running → pauses the download; the button text changes to "Resume".</description></item>
	///   <item><description>Paused → resumes the download; the button text reverts to "Pause".</description></item>
	/// </list></remarks>
	private async void Start_Click(object sender, EventArgs e)
	{
		logger.Info(message: "Start/Pause button clicked.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// If a download is active and not paused, pause it
		if (cancellationTokenSource != null && !isPaused)
		{
			isPaused = true;
			resumeTcs = new TaskCompletionSource<bool>();
			buttonStart.Text = "&Resume";
			buttonStart.Image = FatcowIcons16px.fatcow_control_play_blue_16px;
			SetStatusBar(label: labelInformation, text: "Download paused.");
			logger.Info(message: "Download paused.");
			return;
		}
		// If paused, resume the download
		if (cancellationTokenSource != null && isPaused)
		{
			isPaused = false;
			TaskCompletionSource<bool>? tcs = resumeTcs;
			resumeTcs = null;
			logger.Info(message: "Resuming download.");
			_ = tcs?.TrySetResult(result: true);
			buttonStart.Text = "&Pause";
			buttonStart.Image = FatcowIcons16px.fatcow_control_pause_16px;
			SetStatusBar(label: labelInformation, text: "Download resumed.");
			return;
		}
		// Validate that there is data to process
		if (planetoids.Count == 0)
		{
			logger.Error(message: "No planetoid data available; download cannot start.");
			_ = KryptonMessageBox.Show(owner: this, text: "No planetoid data available.", caption: I18nStrings.InformationCaption, buttons: KryptonMessageBoxButtons.OK, icon: KryptonMessageBoxIcon.Information);
			return;
		}
		// Validate the range
		if (numericUpDownMinimum.Value > numericUpDownMaximum.Value)
		{
			logger.Error(message: "Minimum index is greater than the maximum index; download cannot start.");
			ShowErrorMessage(message: "Minimum index must not be greater than the maximum index.");
			return;
		}
		// Start a new download session
		downloadErrors.Clear();
		ResetStatusLabels();
		cancellationTokenSource = new CancellationTokenSource();
		CancellationToken token = cancellationTokenSource.Token;
		buttonStart.Text = "&Pause";
		buttonStart.Image = FatcowIcons16px.fatcow_control_pause_16px;
		buttonCancel.Enabled = true;
		numericUpDownMinimum.Enabled = false;
		numericUpDownMaximum.Enabled = false;
		ClearStatusBar(label: labelInformation);
		// Run the download in a background task to keep the UI responsive
		try
		{
			downloadTask = DownloadAllAsync(token: token);
			await downloadTask.ConfigureAwait(continueOnCapturedContext: true);
		}
		// Handle cancellation gracefully
		catch (OperationCanceledException)
		{
			labelStatusValue.Text = "Cancelled";
			SetStatusBar(label: labelInformation, text: "Download cancelled.");
			logger.Warn(message: "Bulk download cancelled by user.");
		}
		// Handle unexpected errors without crashing the form
		catch (Exception ex)
		{
			labelStatusValue.Text = $"Error: {ex.Message}";
			logger.Error(exception: ex, message: $"Bulk download failed: {ex.Message}");
			ShowErrorMessage(message: $"An error occurred during the bulk download: {ex.Message}");
		}
		// Reset UI regardless of outcome
		finally
		{
			buttonStart.Text = "&Start";
			buttonStart.Image = FatcowIcons16px.fatcow_control_play_16px;
			buttonCancel.Enabled = false;
			numericUpDownMinimum.Enabled = true;
			numericUpDownMaximum.Enabled = true;
			cancellationTokenSource?.Dispose();
			cancellationTokenSource = null;
			isPaused = false;
			resumeTcs = null;
			downloadTask = null;
		}
	}

	/// <summary>Handles the Click event of the Cancel button. Cancels the active download.</summary>
	/// <param name="sender">Event source (the button).</param>
	/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
	/// <remarks>If the download is currently paused, the pause is released first so the task can observe the cancellation token.</remarks>
	private void Cancel_Click(object sender, EventArgs e)
	{
		logger.Info(message: "Cancel button clicked; cancelling download.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		// If currently paused, unblock the awaiting task before cancelling
		if (isPaused)
		{
			isPaused = false;
			TaskCompletionSource<bool>? tcs = resumeTcs;
			resumeTcs = null;
			_ = tcs?.TrySetResult(result: true);
		}
		cancellationTokenSource?.Cancel();
		buttonCancel.Enabled = false;
		SetStatusBar(label: labelInformation, text: "Cancelling…");
	}

	/// <summary>Handles the Click event of the error log button and displays all captured download errors.</summary>
	/// <param name="sender">Event source (the button).</param>
	/// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
	private void ShowErrorLog_Click(object sender, EventArgs e)
	{
		logger.Info(message: "Error log button clicked; displaying download errors.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		using BulkObservationsDownloadErrorsForm form = new(entries: downloadErrors);
		_ = form.ShowDialog(owner: this);
	}

	/// <summary>Shows or hides the information label according to the menu item's checked state.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	private void ShowInformationLabel_Click(object sender, EventArgs e)
	{
		// Log the action of clicking of ToolStripMenuItemShowInformationLabel
		logger.Info(message: $"ToolStripMenuItemShowInformationLabel clicked.");
		// Ensure that an event source was supplied
		ArgumentNullException.ThrowIfNull(argument: sender);
		// Ensure that the event data was supplied
		ArgumentNullException.ThrowIfNull(argument: e);
		labelInformation.Visible = menuItemShowInformationLabel.Checked;
		// Log the new state of the visibility of the information label
		logger.Info(message: $"Set the visibility of the information label to {labelInformation.Visible}.");
	}

	#endregion
}
