using System;
using System.Drawing;
using System.Windows.Forms;

namespace SLXEditor
{
    public partial class FormAboutSLXEditor : Form
    {
        private Settings curSettings;
        internal FormAboutSLXEditor(Settings settings)
        {
            curSettings = settings;

            int GetCenter(Control component)
            {
                return (this.ClientSize.Width - component.Width) / 2;
            }

            KeyPreview = true;

            Int32 rtbWidth = 720;
            Int32 topMargin = 12;
            Int32 padding = 12;

            InitializeComponent();

            richTextBox_WhatsNew.Width = rtbWidth;
            richTextBox_PreviousUpdates.Width = rtbWidth;
            picturePadding.Left = richTextBox_WhatsNew.Right;
            pictureClimber.Left = richTextBox_WhatsNew.Right;

            pictureWhatsNew.Top = topMargin;
            pictureWhatsNew.Left = GetCenter(pictureWhatsNew);
            WriteWhatsNewText();

            lblPreviousUpdates.Left = GetCenter(lblPreviousUpdates);
            WritePreviousUpdatesText();

            lblSuperLemmixEditor.Text = $"SuperLemmix Editor (Version {C.Version})";
            lblSuperLemmixEditor.Top = richTextBox_PreviousUpdates.Bottom + padding;
            lblSuperLemmixEditor.Left = GetCenter(lblSuperLemmixEditor);

            lblAuthor.Top = lblSuperLemmixEditor.Bottom + padding;
            lblAuthor.Left = GetCenter(lblAuthor);
            lblBasedOn.Top = lblAuthor.Bottom;
            lblBasedOn.Left = GetCenter(lblBasedOn);

            lblThanksTo.Top = lblBasedOn.Bottom + padding;
            lblThanksTo.Left = GetCenter(lblThanksTo);
            lblDMA.Top = lblThanksTo.Bottom;
            lblDMA.Left = GetCenter(lblDMA);
            lblLFCommunity.Top = lblDMA.Bottom;
            lblLFCommunity.Left = GetCenter(lblLFCommunity);
            linkLF.Top = lblLFCommunity.Bottom;
            linkLF.Left = GetCenter(linkLF);

            check_ShowThisWindow.Top = linkLF.Bottom + padding;
            check_ShowThisWindow.Left = GetCenter(check_ShowThisWindow);
            check_ShowThisWindow.Checked = curSettings.ShowAboutAtStartup;
        }

        private void Check_ShowThisWindow_CheckedChanged(object sender, EventArgs e)
        {
            curSettings.ShowAboutAtStartup = check_ShowThisWindow.Checked;
            curSettings.SaveSettings();
        }

        private void FormAboutSLXEditor_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
        }

        private void linkLF_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string url = "https://www.lemmingsforums.net";
            System.Diagnostics.Process.Start(url);
        }

        /// <summary>
        /// Helper function to write bold text
        /// </summary>
        private void WriteBoldText(RichTextBox richTextBox, string text)
        {
            var regularFont = richTextBox.Font;

            richTextBox.SelectionFont = new Font(richTextBox.Font, FontStyle.Bold);
            richTextBox.AppendText(text);
            richTextBox.SelectionFont = new Font(regularFont, FontStyle.Regular);
        }

        /// <summary>
        /// Populates "What's New" field with text
        /// </summary>
        private void WriteWhatsNewText()
        {
            var richTextBox = richTextBox_WhatsNew;
            richTextBox.Clear();

            //// Test version text
            //WriteBoldText(richTextBox, "This version of the Editor is for test purposes only!\n");
            //richTextBox.AppendText("Please do not distribute it publicly as stability cannot be guaranteed. Thanks\n\n");

            // =======================
            // Latest Version Features
            // (Delete and merge these into 'all features' below with each update)  
            // =======================

            WriteBoldText(richTextBox, $"Version {C.Version} Updates\n");

            //WriteBoldText(richTextBox, "\n• Template Bold Text\n");
            //richTextBox.AppendText(" • Template Text.\n");

            WriteBoldText(richTextBox, "\n• Bugfixes\n");
            richTextBox.AppendText(" • Templates and levels are now added to 'Recent' list when saving.\n");

            // =======================
            // All Features
            // =======================

            WriteBoldText(richTextBox, $"\n\nPrevious Updates\n");

            WriteBoldText(richTextBox, "\n• Templates\n");
            richTextBox.AppendText(" • It's now possible to create, save and load level templates.\n");
            richTextBox.AppendText(" • From the Template Loader, choose a template to use as default. This template will then be loaded when opening the Editor or creating a new level.\n");
            richTextBox.AppendText(" • The Template Loader is shown on startup by default. This can be toggled on/off at any time.\n");

            WriteBoldText(richTextBox, "\n• Previous/Next Level Buttons\n");
            richTextBox.AppendText(" • Added '<<' and '>>' buttons for navigating between levels in the current directory.\n");

            WriteBoldText(richTextBox, "\n• Open Recent\n");
            richTextBox.AppendText(" • Recent levels can now be opened via File > Open Recent.\n");

            WriteBoldText(richTextBox, "\n• Online Updates\n");
            richTextBox.AppendText(" • The Editor can now check online for updates! This happens automatically once per week when starting the Editor, or can be done manually using 'Help > Check For Updates...'\n");

            WriteBoldText(richTextBox, "\n• Hotkey Config\n");
            richTextBox.AppendText(" • Added ability to customize all Editor hotkeys.\n");
            richTextBox.AppendText(" • Added 'Clear Current Key' button.\n");
            richTextBox.AppendText(" • Bugfix - 'Edited' label persists until changes have been saved successfully.\n");

            WriteBoldText(richTextBox, "\n• Crop Level Width/Height\n");
            richTextBox.AppendText(" • Added a new Crop rectangle which makes it much quicker and easier to adjust level width and height to fit the layout.\n");
            richTextBox.AppendText(" • This has full hotkey support (X to toggle the Crop rectangle, Enter to apply, Esc to cancel.\n");
            richTextBox.AppendText(" • Note that some Editor features (such as dragging pieces) become unavailable when the Crop rectangle is active.\n");

            WriteBoldText(richTextBox, "\n• Cycle Select Pieces\n");
            richTextBox.AppendText(" • Shift + LMB (by default) cycles through pieces within 16px of the cursor, so that each subsequent click grabs the piece at the next-highest index.\n");

            WriteBoldText(richTextBox, "\n• Show/Hide Steel\n");
            richTextBox.AppendText(" • Added menu item and hotkey support for Show/Hide Steel (Ctrl + F2 by default).\n");

            WriteBoldText(richTextBox, "\n• Control Hints\n");
            richTextBox.AppendText(" • When the mouse is hovered over a control, information about that control is now displayed in the status bar. This can be toggled on/off in Settings.\n");

            WriteBoldText(richTextBox, "\n• Pieces List\n");
            richTextBox.AppendText(" • Added a 'Pieces List' window which displays all pieces currently active in the level.\n");
            richTextBox.AppendText(" • From here, pieces can be selected, moved behind/in front of other pieces, and deleted.\n");

            WriteBoldText(richTextBox, "\n• Piece Search\n");
            richTextBox.AppendText(" • 'Background' objects are recognised as 'Decoration'.\n");
            richTextBox.AppendText(" • Added support for 'Paint' objects.\n");
            richTextBox.AppendText(" • Added a 'Load Piece' button. When clicked, the relevant style is loaded and the selected piece is highlighted in the Piece Browser.\n");

            WriteBoldText(richTextBox, "\n• Piece Highlight\n");
            richTextBox.AppendText(" • When loading a style from a selected piece (from the button on the Pieces tab), the piece is now highlighted in the Piece Browser.\n");

            WriteBoldText(richTextBox, "\n• Style Manager\n");
            richTextBox.AppendText(" • Added a Style Manager to edit styles.ini from within the Editor.\n");
            richTextBox.AppendText(" • Added 'Remove' button so that styles can be removed from the list.\n");
            richTextBox.AppendText(" • Bugfix - 'Sort Alphabetically' becomes available only when multiple items are selected.\n");

            WriteBoldText(richTextBox, "\n• Piece Browser\n");
            richTextBox.AppendText(" • Added a 'Random' button to the Piece Browser which, when clicked, randomized the piece style selection. It's possible to specify which styles are Randomized in the Style Manager; if no styles are specified, the entire list is randomized\n");
            richTextBox.AppendText(" • Pressing [Ctrl] or [Shift] whilst clicking-to-add a piece from the Piece Browser will directly replace any currently-selected piece in the Level Arranger. Note that this only works if a single piece is selected.\n");
            richTextBox.AppendText(" • Pressing [Alt] whilst clicking-to-add a piece from the Piece Browser will add that piece to the same X/Y co-ordinates as any currently-selected piece in the Level Arranger. Again, this only works if a single piece is selected.\n");

            WriteBoldText(richTextBox, "\n• Default Author Name\n");
            richTextBox.AppendText(" • Added a setting which automatically applies a default author name when a new level is created\n");

            WriteBoldText(richTextBox, "\n• New SuperLemmix-Specific Format (.sxlv)\n");
            richTextBox.AppendText(" • It's now possible to file-associate SuperLemmix levels with the SuperLemmix Editor, and NeoLemmix Levels with the NeoLemmix Editor. The SuperLemmix Format (.sxlv) will always be preferred as the default format unless NeoLemmix Mode is active. You can still choose to save to .nxlv as long as the level does not contain any SuperLemmix-specific features\n");
            richTextBox.AppendText(" • File browser defaults to 'All Levels' (as opposed to .sxlv) when opening a level\n");

            WriteBoldText(richTextBox, "\n• Added support for new 'Steel Type' level property\n");
            richTextBox.AppendText(" • It's now possible to set steel as 'only where visible (NeoLemmix-style)' or 'always steel' on a per-level basis (supported in SuperLemmix 3.0)\n");

            WriteBoldText(richTextBox, "\n• 'Sketches' are now 'Rulers'\n");
            richTextBox.AppendText(" • Rulers are drawn to their own layer and with their own selection rectangle colour for easier identification. The layer can be toggled on/off via hotkey/menu item. Full backwards compatibility with existing Sketches is preserved (NOTE: the 'sketches' folder is auto-renamed to 'rulers' if the Rulers folder is not found).\n");

            WriteBoldText(richTextBox, "\n• Refresh Rulers\n");
            richTextBox.AppendText(" • Refresh Styles now also refreshes rulers\n");

            WriteBoldText(richTextBox, "\n• Keep Playtest Replays\n");
            richTextBox.AppendText(" • Option added to keep playtest replays. If checked, replays generated when playtesting a level will be saved to the 'Auto_Playtest' folder. If unchecked, this folder will be deleted when the Editor is closed.\n");

            WriteBoldText(richTextBox, "\n• Global/Special Backgrounds\n");
            richTextBox.AppendText(" • The background tiles from 'special' (amiga_blue and dos_black) are now available globally.\n");
            richTextBox.AppendText(" • The background tiles from 'proxima_tile' are matched to their associated 'orig_*' and 'ohno_*' styles.\n");
            richTextBox.AppendText(" • PLEASE NOTE - The tiles previously in CE versions of 'orig_*' and 'ohno_*' have now been removed to avoid duplication. They can still be accessed from these styles as before, but now point to the relevant background tile in 'proxima_tile'. This is to ensure cross-compatibility with the NeoLemmix styles.\n");

            WriteBoldText(richTextBox, "\n• INI Exporter/Batch Exporter\n");
            richTextBox.AppendText(" • Export individual levels to RetroLemmini (.rlv) and Lemmini (.ini)\n");
            richTextBox.AppendText(" • Create translation tables to link SuperLemmix style pieces to their (Retro)Lemmini counterparts\n");
            richTextBox.AppendText(" • Use the batch exporter to convert levels to the following formats: SuperLemmix (.sxlv), NeoLemmix (.nxlv), RetroLemmini (.rlv) and Lemmini (.ini)\n");
            richTextBox.AppendText(" • Exporting now supports mixed tilesets (as long as each level piece is linked to a corresponding RetroLemmini style piece in SLXEditorTranslationTables.ini)\n");
            richTextBox.AppendText(" • Batch Export reports unlinked pieces (on a per-level basis)\n");
            richTextBox.AppendText(" • Batch Export Bugfix - Grouped pieces are ungrouped before exporting (original level is not affected)\n");
            richTextBox.AppendText(" • When adding a piece link in the INI Exporter, if the translation table for the selected piece doesn't exist, it is created automatically\n");
            richTextBox.AppendText(" • Release Rate is converted to RetroLemmini-compatible value when exporting\n");

            WriteBoldText(richTextBox, "\n• Talismans\n");
            richTextBox.AppendText(" • Added support for Minimum Skill Limit talisman. This specifies a minimum amount that the player should use (up to 10) of a particular skill.\n");

            WriteBoldText(richTextBox, "\n• NeoLemmix 12.14 Objects\n");
            richTextBox.AppendText(" • Added support for NeoLemmix 12.14 objects (Portals, De-Neutralizer, Skill De-Assigner)\n");

            WriteBoldText(richTextBox, "\n• Automatic Lem Count Button\n");
            richTextBox.AppendText(" • Added a button to the Globals tab which automatically sets the lem/save counts to the most appropriate for the number and type of pre-placed lemmings\n");

            WriteBoldText(richTextBox, "\n• Skills Tab\n");
            richTextBox.AppendText(" • Re-added \"Clear Skillset\" button\n");
            richTextBox.AppendText(" • Random can now go from 0 to 100\n");
            richTextBox.AppendText(" • Removed \"Apply Custom Skillset\" button (the combo now applies the skillset when changed)\n");

            WriteBoldText(richTextBox, "\n• Cleanse Levels\n");
            richTextBox.AppendText(" • It's now possible to save to either .sxlv or .nxlv when cleansing\n");
            richTextBox.AppendText(" • It's now possible to delete deprecated pieces\n");
            richTextBox.AppendText(" • A more complete list of errors is now shown (Missing Pieces, Deprecated Pieces, No Lemmings/Exits) and a .txt report is generated in the target level folder\n");
            richTextBox.AppendText(" • Bugfix - Cleansing to existing ext (.nxlv/.sxlv) no longer throws an exception\n");
            richTextBox.AppendText(" • Bugfix - Progress form is linked to main form and kept on top. This is to prevent unhandled exceptions when focusing a different app during a cleanse\n");
            richTextBox.AppendText(" • Highlight erasers/groups is disabled when cleansing (it must be manually re-enabled afterwards if necessary)\n");

            WriteBoldText(richTextBox, "\n• Validate Levels\n");
            richTextBox.AppendText(" • Bugfix - \"Edit Level\" button is not shown if validator opens when cleansing\n");

            WriteBoldText(richTextBox, "\n• Misc UI\n");
            richTextBox.AppendText(" • Improved Entrance Hatch arrow rendering\n");
            richTextBox.AppendText(" • Steel now has its own selection rectangle colour\n");
            richTextBox.AppendText(" • Added zoom factor indicator to corner text\n");
            richTextBox.AppendText(" • It's now possible to switch between Release Rate & Spawn Interval\n");
            richTextBox.AppendText(" • Improved layout of piece data & 'Load Style' button in Pieces tab\n");
            richTextBox.AppendText(" • Improved/fixed layout of corner text (in both docked and windowed Level Arranger).\n");
            richTextBox.AppendText(" • Piece selection is now preserved on Undo/Redo.\n");
            richTextBox.AppendText(" • Increased maximum number of dropdown items in Main & Piece Style combos.\n");
            richTextBox.AppendText(" • Updated some default hotkeys (Level Arranger is now Ctrl + L, Piece Browser is Ctrl + B, Expand All Tabs is Ctrl + Space).\n");
            richTextBox.AppendText(" • Removed support for 'classic hotkeys'.\n");
            richTextBox.AppendText(" • 'Missing Pieces' menu item is now only shown when relevant.\n");
            richTextBox.AppendText(" • 'Random' button is enabled by default.\n");
            richTextBox.AppendText(" • Corrected width of piece style combo when 'Random' button is enabled.\n");
            richTextBox.AppendText(" • Added default title 'Untitled' when creating a new level.\n");
            richTextBox.AppendText(" • Added setting for 'Always Use Auto Screen Start'.\n");
            richTextBox.AppendText(" • Added control hints for various buttons/controls.\n");
            richTextBox.AppendText(" • Moved 'Snap to Grid' to 'View' menu.\n");
            richTextBox.AppendText(" • Moved 'About' to 'Help' menu.\n");

            WriteBoldText(richTextBox, "\n• Bugfixes\n");
            richTextBox.AppendText(" • No Overwrite checkbox is once again available for all pieces (except Rulers)\n");
            richTextBox.AppendText(" • Fixed incremental indenting of terrain pieces in level file\n");
            richTextBox.AppendText(" • All settings are now externalized to SLXEditorSettings.ini\n");
            richTextBox.AppendText(" • Combos are now correctly refreshed when changing levels\n");
            richTextBox.AppendText(" • Music list now searches recursively in subfolders of 'music'\n");
            richTextBox.AppendText(" • NeoLemmix levels are marked as such when saving\n");
            richTextBox.AppendText(" • Restored 'changing main style also changes piece style when no pieces are added' behaviour\n");
            richTextBox.AppendText(" • Piece Search now finds all object types correctly\n");
            richTextBox.AppendText(" • Piece-editing buttons now become unavailable after deleting a piece\n");
            richTextBox.AppendText(" • Piece size label is emptied when no piece is selected\n");
            richTextBox.AppendText(" • Scrollbars on Level Arranger window no longer eat hotkey presses\n");
            richTextBox.AppendText(" • Cursor is correctly reset when clicking status bar buttons\n");
            richTextBox.AppendText(" • The Editor now closes if the 'styles' folder cannot be found\n");
            richTextBox.AppendText(" • Many other general improvements, typo fixes, tweaks, spit and polish\n");
            richTextBox.AppendText(" • 'Steel Type' radio button is updated correctly when opening a level with Steel Type set to 'Always'\n");
            richTextBox.AppendText(" • 'Save As Image' sanitizes invalid characters when saving\n");
            richTextBox.AppendText(" • 'Select Pieces Below' (Alt + LMB by default) re-triggers selection correctly, even if used whilst a piece is already selected.\n");
            richTextBox.AppendText(" • Grid is now drawn to its own layer rather than the background layer (so, it's visible even if backgrounds are toggled off).\n");
            richTextBox.AppendText(" • Enhanced support for non-English locales.\n");
            richTextBox.AppendText(" • Fixed repeat renderings when auto-resizing the form.\n");
            richTextBox.AppendText(" • 'Use Auto Screen Start' is now written to/from a setting object rather that directly to/from the checkbox.\n");
            richTextBox.AppendText(" • Applying a Custom Skillset immediately commits the skillset to the active level.\n");
            richTextBox.AppendText(" • 'Animation' objects are recognised as 'No Effect'.\n");
            richTextBox.AppendText(" • Rulers can now be fully opaque without causing an exception due to lack of alpha channel.\n");
            richTextBox.AppendText(" • Piece data is correctly updated after adding a ruler.\n");
            richTextBox.AppendText(" • Piece Search - Piece data is correctly updated after adding a piece.\n");
            richTextBox.AppendText(" • Piece Search - Trigger Effect combo now fits all items, no need for scrolling.\n");
            richTextBox.AppendText(" • Pieces tab controls are properly positioned with no overlap.\n");
            richTextBox.AppendText(" • Talisman dialog accounts for Skill Min/Max when saving. This prevents the erroneous 'has no requirements' popup.\n");
            richTextBox.AppendText(" • Unknown hotkey strings are tolerated (and ignored/replaced with default).\n");
            richTextBox.AppendText(" • Entrance Hatches are only ever moved by 1 index when using Draw Sooner/Later.\n");
            richTextBox.AppendText(" • When settings can't be saved for any reason, the Editor fails silently and logs the error rather than crashing.\n");
            richTextBox.AppendText(" • Combos no longer pull focus from text inputs when the text is actually being edited.\n");

            WriteBoldText(richTextBox, $"\n\nNLEditor -> SLXEditor Updates\n");

            // =======================
            // Piece Browser
            // =======================
            WriteBoldText(richTextBox, "\n• Piece Browser\n");
            richTextBox.AppendText(" • Added 'Steel' tab\n");
            richTextBox.AppendText(" • 3-way option 'Data/Descriptions/Pieces Only' switches between showing additional piece data, descriptions (previously 'Show piece names'), or just the pieces\n");
            richTextBox.AppendText(" • Added option to show type rather than name for objects\n");
            richTextBox.AppendText(" • Added option to either scroll piece browser infinitely, or stop at the lowest/highest pieces in each tab\n");
            richTextBox.AppendText(" • Added resizing info to the tooltips\n");
            richTextBox.AppendText(" • Info labels are now drawn with a filled background to ensure visability\n");

            WriteBoldText(richTextBox, "\n• Piece Search\n");
            richTextBox.AppendText(" • Search for specific pieces by name, style, object type, and various other properties\n");

            // =======================
            // Pieces Tab
            // =======================
            WriteBoldText(richTextBox, "\n• Pieces Tab\n");
            richTextBox.AppendText(" • Clicking (and selecting) a piece now opens the \"Pieces\" tab)\n");
            richTextBox.AppendText(" • Piece Metadata is now displayed, showing name, style, type and size\n");
            richTextBox.AppendText(" • Added a \"Load Style\" button to load the style of the selected piece into the browser\n");

            // =======================
            // Skills Tab
            // =======================
            WriteBoldText(richTextBox, "\n• Skills Tab\n");
            WriteBoldText(richTextBox, "• Custom Skillsets");
            richTextBox.AppendText(" - Added a button for \"Save As Custom Skillset\" which allows the user to save the currently-applied skillset as a custom preset. When saving, entering the name of an existing custom skillset will overwrite the existing one\n");

            WriteBoldText(richTextBox, "• Custom Skillsets");
            richTextBox.AppendText(" - Added a dropdown menu for custom preset skillsets (using NLCustomSkillsets.ini)\n");

            WriteBoldText(richTextBox, "• Random Skillset");
            richTextBox.AppendText(" - Added button for Random Skillset, which creates a skillset of up to 10 skills at random, using specified amounts per-skill\n");

            WriteBoldText(richTextBox, "• Set All Non-Zero Skills to [N]");
            richTextBox.AppendText(" - Added a new button to change all non-zero skills to N, where N can be specified using a numeric control\n");

            WriteBoldText(richTextBox, "• Clear Skillset");
            richTextBox.AppendText(" - Added button to clear the skillset, resetting all numerics to 0\n");

            // =======================
            // Hotkeys
            // =======================
            WriteBoldText(richTextBox, "\n• Hotkeys\n");
            WriteBoldText(richTextBox, "• Fully-customisable hotkeys");
            richTextBox.AppendText(" - Choose your own hotkey layout for the Editor's features!\n");

            WriteBoldText(richTextBox, "• Duplicate Up/Down/Left/Right");
            richTextBox.AppendText(" - Duplicate piece(s) to the immediate N/E/S/W of the selected piece(s)\n");

            WriteBoldText(richTextBox, "• Custom Move");
            richTextBox.AppendText(" - Move selected pieces by a custom amount (specified in the F10 settings menu - the default is 64px)\n");

            WriteBoldText(richTextBox, "• Move by Grid Amount");
            richTextBox.AppendText(" - Previous hotkeys to move pieces by 8px now move pieces by the specified grid size\n");

            WriteBoldText(richTextBox, "• Group/Ungroup Pieces");
            richTextBox.AppendText(" - Added Group/Ungroup Pieces hotkeys\n");

            WriteBoldText(richTextBox, "• Horizontal-Only Move");
            richTextBox.AppendText(" - Move selected pieces along the X-axis only\n");

            WriteBoldText(richTextBox, "• Vertical-Only Move");
            richTextBox.AppendText(" - Move selected pieces along the Y-axis only\n");

            WriteBoldText(richTextBox, "• Set Screen Start to Mouse Cursor");
            richTextBox.AppendText(" - Set the screen start to the mouse cursor position\n");

            WriteBoldText(richTextBox, "• Expand/Collapse All Tabs");
            richTextBox.AppendText(" - Expanded or collapse the Globals/Pieces/Skills/Misc tabs\n");

            WriteBoldText(richTextBox, "• Select All");
            richTextBox.AppendText(" - Select all pieces in the level area (Ctrl+A by default)\n");

            // =======================
            // Level Validation
            // =======================
            WriteBoldText(richTextBox, "\n• Level Validation\n");
            richTextBox.AppendText(" • Added a setting to toggle automatic level validation on/off when manually saving a level\n");
            richTextBox.AppendText(" • Expanded validation checks and fixing options\n");
            richTextBox.AppendText(" • Validation now has a minimum time limit of 1 second\n");
            richTextBox.AppendText(" • Dialog now alerts the user that the lem count is higher than the pre-placed lem count (where relevant) rather than just showing \"missing hatch\"\n");

            // =======================
            // Talismans
            // =======================
            WriteBoldText(richTextBox, "\n• Talisman Creation\n");
            richTextBox.AppendText(" • Added support for \"Max Skill Types\" talisman\n");
            richTextBox.AppendText(" • Dialog now shows only the skills that have already been added to the skillset\n");
            richTextBox.AppendText(" • Renamed 'Add Requirement' button to 'Add This Requirement to List' for further clarity\n");
            richTextBox.AppendText(" • A default title is added if the Title field is empty\n");

            // =======================
            // SuperLemmix-Specific
            // =======================
            WriteBoldText(richTextBox, "\n• SuperLemmix-Specific Features\n");
            WriteBoldText(richTextBox, "• SLX Skills");
            richTextBox.AppendText(" - Added support for Ballooner, Timebomber, Freezer, Ladderer, Spearer and Grenader\n");
            WriteBoldText(richTextBox, "• Rivals");
            richTextBox.AppendText(" - Support for Rival lemmings added\n");
            WriteBoldText(richTextBox, "• Superlemming Mode");
            richTextBox.AppendText(" - \"Activate Superlemming Mode\" checkbox added\n");
            WriteBoldText(richTextBox, "• Invincibility");
            richTextBox.AppendText(" - Allowing this for Collectibles is designer-side optional; if checked, the lemming to grab the final Collectible will become Invincible for the remainder of the level!\n");
            WriteBoldText(richTextBox, "• SLX Objects");
            richTextBox.AppendText(" - Support added for Collectibles, Blasticine, Vinewater, Poison, Lava, Radiation, Slowfreeze, and Decoration objects\n");
            WriteBoldText(richTextBox, "• SLX Talismans");
            richTextBox.AppendText(" - Support for \"Kill All Zombies\", \"Play in Classic Mode\" and \"Play Without Pressing Pause\" talismans added\n");


            // =======================
            // UI
            // =======================
            WriteBoldText(richTextBox, "\n• Editor Mode\n");
            richTextBox.AppendText(" • It's now [pssible to switch between SuperLemmix (shows all controls), NeoLemmix (shows only NeoLemmix-relevant controls), and Auto (detects Super/NeoLemmix.exe, prefers Super) modes.\n");

            WriteBoldText(richTextBox, "\n• UI\n");
            richTextBox.AppendText(" • Scroll wheel can be used to change items when mousing over a dropdown list (without clicking)\n");
            richTextBox.AppendText(" • It's no longer possible to type into dropdown lists (to prevent accidental typing). However, it's now possible to use A-Z keys to quickly jump to a style/author when the list is active\n");
            richTextBox.AppendText(" • All secondary windows can now be closed using the [Esc] key\n");
            richTextBox.AppendText(" • Zoom factor is now 1 instead of 0 when opening the Editor\n");
            richTextBox.AppendText(" • Increased maximum zoom level\n");
            richTextBox.AppendText(" • Editor now opens Maximized by default\n");
            richTextBox.AppendText(" • Auto-start checkbox is no longer checked by default, but its state is remembered per-level when closing and re-loading the Editor\n");

            WriteBoldText(richTextBox, "• Level Arranger Window");
            richTextBox.AppendText(" - The Level Arranger can now be opened in its own pop-out window to accompany the Level Arranger. It's external-display compatible, and size & location are remembered between sessions\n");

            WriteBoldText(richTextBox, "• Piece Browser Window");
            richTextBox.AppendText(" - The Piece Browser can now be opened in its own pop-out window to accompany the Level Arranger. It's external-display compatible, and size & location are remembered between sessions\n");

            WriteBoldText(richTextBox, "• Highlight Grouped Pieces");
            richTextBox.AppendText(" - It's now possible to highlight all grouped pieces\n");

            WriteBoldText(richTextBox, "• Highlight Eraser Pieces");
            richTextBox.AppendText(" - It's now possible to highlight all pieces designated as 'Erase'\n");

            WriteBoldText(richTextBox, "• Trigger area colours");
            richTextBox.AppendText(" - It's now possible to choose between 5 different trigger area colours\n");

            WriteBoldText(richTextBox, "• Snap-to-Grid");
            richTextBox.AppendText(" - When snap-to-grid is active, the grid lines are now displayed in a colour of your choice (they can also be invisible, as before)\n");

            WriteBoldText(richTextBox, "• Pre-placed Lemming");
            richTextBox.AppendText(" - Added pink (X, Y) location pin to pre-placed lemming)\n");

            WriteBoldText(richTextBox, "• Helper Icons");
            richTextBox.AppendText(" - Added helper icons to show pre-placed-lem/hatch/exit skills & properties\n");

            WriteBoldText(richTextBox, "• Preview/Postview Text Input");
            richTextBox.AppendText(" - Widened and heightened the text input dialog, also added a \"Preview\" button to show how the text will appear on the screen in-game\n");

            WriteBoldText(richTextBox, "\n• Layout\n");
            richTextBox.AppendText(" • Larger scrollbars for easier access when fine-editing a level\n");
            richTextBox.AppendText(" • Theme/style dropdowns widened for easier reading\n");
            richTextBox.AppendText(" • Tabs widened for easier reading\n");
            richTextBox.AppendText(" • Set minimum window size to 900 x 600)\n");
            richTextBox.AppendText(" • \"Clear Backgrounds\" button moved to above the Piece Browser for better access\n");
            richTextBox.AppendText(" • Improved Settings dialog layout\n");
            richTextBox.AppendText(" • Revised toolbar menu layout\n");
            richTextBox.AppendText(" • Updated all menu dropdrowns to display the hotkey to the right\n");
            richTextBox.AppendText(" • All dialogs (Hotkeys, Options, About, Validate Level, etc) now appear center-screen\n");

            // =======================
            // Misc Features
            // =======================
            WriteBoldText(richTextBox, "\n• Miscellaneous\n");

            WriteBoldText(richTextBox, "• Refresh Styles");
            richTextBox.AppendText(" - It's now possible to refresh the styles without closing and re-opening the Editor. So, if a style is modified during a level editing session, it can be refreshed without interrupting workflow! This feature is accessed via a menu item and customizable hotkey (Ctrl+Shift+F8 by default)\n");

            WriteBoldText(richTextBox, "• Save As Image");
            richTextBox.AppendText(" - Added Save As Image option (plus hotkey) to the File menu; this saves a .png image of the currently loaded level\n");

            WriteBoldText(richTextBox, "• Cleanse Levels");
            richTextBox.AppendText(" - Added \"Cleanse Levels\" menu item - this automatically re-saves all levels in a specified pack to ensure compatibility with NL\n");

            WriteBoldText(richTextBox, "• Level Size");
            richTextBox.AppendText(" - Maximum level width increased to 6400px, maximum height decreased to 1600px\n");

            WriteBoldText(richTextBox, "• Maximum Lemmings Count");
            richTextBox.AppendText(" - 999 is now the maximum number of lemmings supported by the Editor; this is to match NL Player skill panel display\n");

            // =======================
            // Bugfixes
            // =======================
            WriteBoldText(richTextBox, "\n• Bugfixes\n");
            WriteBoldText(richTextBox, "• Bugfix - Missing Piece Handling");
            richTextBox.AppendText(" - Levels with missing pieces no longer create multiple popups; instead, a status bar is used to inform the player that the level has missing pieces\n");

            WriteBoldText(richTextBox, "• UI\n");
            richTextBox.AppendText(" • All secondary windows can now be closed using the [Esc] key\n");
            richTextBox.AppendText(" • Increased minimum selectable grid size to 2px\n");
            richTextBox.AppendText(" • Settings form now stays on top when active\n");
            richTextBox.AppendText(" • Improved mouseover handling for dropdown lists\n");
            richTextBox.AppendText(" • Fixed bug affecting the position of the screen area in relation to the scrollbars when zoomed in\n");
            richTextBox.AppendText(" • Character limits increased to SLX Player UI limits: Title (62), Author (60), Talisman Title (54)\n");
            richTextBox.AppendText(" • Cursor anchor is now correctly preserved when zooming in and out\n");

            WriteBoldText(richTextBox, "• Cursor Zoom");
            richTextBox.AppendText(" - Cursor anchor is now correctly preserved when zooming in and out\n");

            WriteBoldText(richTextBox, "• Preview/Postview Text");
            richTextBox.AppendText(" - Text is now displayed centred for better previewing\n");

            WriteBoldText(richTextBox, "• Flipped/Inverted/Rotated Pieces\n");
            richTextBox.AppendText(" • Fixed trigger area repositionings for flipped/inverted/rotated objects\n");
            richTextBox.AppendText(" • When flipping a hatch horizontally, the Flip Offset value is calculated and written to the level file so the Player can match its position as seen in the Editor)\n");
        }

        /// <summary>
        /// Populates "Previous Updates" field with text
        /// </summary>
        private void WritePreviousUpdatesText()
        {
            var richTextBox = richTextBox_PreviousUpdates;
            richTextBox.Clear();
        }
    }
}
