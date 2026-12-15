/*
 * File:        SplashScreenForm.Designer.cs
 * Project:     Planetoid-DB
 * Namespace:   Planetoid_DB.Forms
 * Description: A form that displays a splash screen during application startup.
 * Remarks:     This file contains the Windows Forms designer-generated code for the SplashScreenForm. Do not modify this file manually.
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

using System.ComponentModel;
using System.Windows.Forms;

namespace Planetoid_DB.Forms;

/// <summary>A form that displays a splash screen during application startup.</summary>
/// <remarks>This form is used to show a splash screen while the application is loading data.</remarks>
partial class SplashScreenForm
  {
	/// <summary>Required designer variable.</summary>
	/// <remarks>This field stores the components used by the form.</remarks>
	private IContainer components = null;

	/// <summary>Clean up any resources being used.</summary>
	/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
	/// <remarks>This method disposes of the resources used by the form.</remarks>
	protected override void Dispose(bool disposing)
	{
	  if (disposing && (components != null))
	  {
		components.Dispose();
	  }
	  base.Dispose(disposing: disposing);
	}

	#region Windows Form Designer generated code

	/// <summary>Required method for Designer support - do not modify
	/// the contents of this method with the code editor.</summary>
	/// <remarks>This method initializes the components of the form.</remarks>
	private void InitializeComponent()
	{
		components = new Container();
		ComponentResourceManager resources = new ComponentResourceManager(typeof(SplashScreenForm));
		progressBarSplash = new KryptonProgressBar();
		contextMenuStripCopyToClipboard = new ContextMenuStrip(components);
		menuItemCopyToClipboard = new ToolStripMenuItem();
		labelVersion = new Label();
		toolTip = new ToolTip(components);
		kryptonManager = new KryptonManager(components);
		contextMenuStripCopyToClipboard.SuspendLayout();
		SuspendLayout();
		// 
		// progressBarSplash
		// 
		progressBarSplash.AccessibleDescription = "Loads the data";
		progressBarSplash.AccessibleName = "Progress Bar";
		progressBarSplash.AccessibleRole = AccessibleRole.ProgressBar;
		progressBarSplash.Dock = DockStyle.Bottom;
		progressBarSplash.Location = new Point(0, 331);
		progressBarSplash.Name = "progressBarSplash";
		progressBarSplash.ShowTextBackdrop = true;
		progressBarSplash.Size = new Size(493, 23);
		progressBarSplash.Step = 1;
		progressBarSplash.TabIndex = 3;
		progressBarSplash.Text = "0%";
		toolTip.SetToolTip(progressBarSplash, "Loads the data");
		progressBarSplash.UseTaskbarProgress = true;
		progressBarSplash.UseValueAsText = true;
		progressBarSplash.ValueBackColorStyle = PaletteColorStyle.GlassSimpleFull;
		progressBarSplash.Values.Text = "0%";
		// 
		// contextMenuStripCopyToClipboard
		// 
		contextMenuStripCopyToClipboard.AccessibleDescription = "Shows the context menu for copying database information to the clipboard";
		contextMenuStripCopyToClipboard.AccessibleName = "Context menu for copying database information to the clipboard";
		contextMenuStripCopyToClipboard.AccessibleRole = AccessibleRole.MenuPopup;
		contextMenuStripCopyToClipboard.AllowClickThrough = true;
		contextMenuStripCopyToClipboard.Font = new Font("Segoe UI", 9F);
		contextMenuStripCopyToClipboard.Items.AddRange(new ToolStripItem[] { menuItemCopyToClipboard });
		contextMenuStripCopyToClipboard.Name = "contextMenuStrip";
		contextMenuStripCopyToClipboard.Size = new Size(214, 26);
		contextMenuStripCopyToClipboard.TabStop = true;
		contextMenuStripCopyToClipboard.Text = "Copy to clipboard";
		toolTip.SetToolTip(contextMenuStripCopyToClipboard, "Context Menu for copying to clipboard");
		// 
		// menuItemCopyToClipboard
		// 
		menuItemCopyToClipboard.AccessibleDescription = "Copies the text/value to the clipboard";
		menuItemCopyToClipboard.AccessibleName = "Copy to clipboard";
		menuItemCopyToClipboard.AccessibleRole = AccessibleRole.MenuItem;
		menuItemCopyToClipboard.AutoToolTip = true;
		menuItemCopyToClipboard.Image = Resources.FatcowIcons16px.fatcow_page_copy_16px;
		menuItemCopyToClipboard.Name = "menuItemCopyToClipboard";
		menuItemCopyToClipboard.ShortcutKeyDisplayString = "Strg+C";
		menuItemCopyToClipboard.ShortcutKeys = Keys.Control | Keys.C;
		menuItemCopyToClipboard.Size = new Size(213, 22);
		menuItemCopyToClipboard.Text = "&Copy to clipboard";
		menuItemCopyToClipboard.Click += CopyToClipboard_DoubleClick;
		// 
		// labelVersion
		// 
		labelVersion.AccessibleDescription = "Shows the version number";
		labelVersion.AccessibleName = "Version";
		labelVersion.AccessibleRole = AccessibleRole.Text;
		labelVersion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		labelVersion.BackColor = Color.Transparent;
		labelVersion.ContextMenuStrip = contextMenuStripCopyToClipboard;
		labelVersion.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
		labelVersion.ForeColor = Color.White;
		labelVersion.Location = new Point(136, 204);
		labelVersion.Margin = new Padding(0);
		labelVersion.Name = "labelVersion";
		labelVersion.Size = new Size(221, 25);
		labelVersion.TabIndex = 1;
		labelVersion.Text = "Version: X.X.X.X";
		labelVersion.TextAlign = ContentAlignment.MiddleCenter;
		toolTip.SetToolTip(labelVersion, "Shows the version number");
		labelVersion.DoubleClick += CopyToClipboard_DoubleClick;
		labelVersion.MouseDown += Control_MouseDown;
		// 
		// kryptonManager
		// 
		kryptonManager.GlobalPaletteMode = PaletteMode.Global;
		// 
		// SplashScreenForm
		// 
		AccessibleDescription = "Shows the splash screen and the loading progress of the data";
		AccessibleName = "Splash screen";
		AccessibleRole = AccessibleRole.Window;
		AutoScaleDimensions = new SizeF(7F, 15F);
		AutoScaleMode = AutoScaleMode.Font;
		AutoScroll = true;
		BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
		ClientSize = new Size(493, 354);
		Controls.Add(labelVersion);
		Controls.Add(progressBarSplash);
		Cursor = Cursors.AppStarting;
		Icon = (Icon)resources.GetObject("$this.Icon");
		Margin = new Padding(4, 3, 4, 3);
		Name = "SplashScreenForm";
		SizeGripStyle = SizeGripStyle.Hide;
		StartPosition = FormStartPosition.CenterScreen;
		Text = "Splash Screen";
		toolTip.SetToolTip(this, "Splash screen");
		TopMost = true;
		Load += SplashScreenForm_Load;
		contextMenuStripCopyToClipboard.ResumeLayout(false);
		ResumeLayout(false);
	}

	#endregion

	/// <summary>The context menu used to copy items to the clipboard.</summary>
	private ContextMenuStrip contextMenuStripCopyToClipboard;
	
	/// <summary>Manages the Krypton theme and palette settings for the splash screen.</summary>
	private KryptonManager kryptonManager;
	
	/// <summary>Gets or sets the progress bar displayed on the splash screen.</summary>
	private KryptonProgressBar progressBarSplash;
	
	/// <summary>Gets or sets the label that displays the application version.</summary>
	private Label labelVersion;
	
	/// <summary>The menu item that copies the selected content to the clipboard.</summary>
	private ToolStripMenuItem menuItemCopyToClipboard;
	
	/// <summary>Provides tooltip information and behavior for controls on the form.</summary>
	private ToolTip toolTip;
}
