using DarkUI.Icons;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DarkUI.Forms
{
    public partial class DarkMessageBox : DarkDialog
    {
        #region Field Region

        private string _message;
        private int _maximumWidth = 560;

        #endregion

        #region Property Region

        [Description("Determines the preferred initial width of the resizable message box.")]
        [DefaultValue(560)]
        public int MaximumWidth
        {
            get { return _maximumWidth; }
            set
            {
                _maximumWidth = value;
            }
        }

        #endregion

        #region Constructor Region

        public DarkMessageBox()
        {
            InitializeComponent();
            this.TopMost = true;
        }

        public DarkMessageBox(string message, string title, DarkMessageBoxIcon icon, DarkDialogButton buttons)
            : this()
        {
            Text = title;
            _message = message;

            DialogButtons = (MessageBoxButtons)buttons;
            SetIcon(icon);
        }

        public DarkMessageBox(string message)
            : this(message, null, DarkMessageBoxIcon.None, DarkDialogButton.OK)
        { }

        public DarkMessageBox(string message, string title)
            : this(message, title, DarkMessageBoxIcon.None, DarkDialogButton.OK)
        { }

        public DarkMessageBox(string message, string title, DarkDialogButton buttons)
            : this(message, title, DarkMessageBoxIcon.None, buttons)
        { }

        public DarkMessageBox(string message, string title, DarkMessageBoxIcon icon)
            : this(message, title, icon, DarkDialogButton.OK)
        { }

        #endregion

        #region Static Method Region

        public static DialogResult ShowInformation(string message, string caption, DarkDialogButton buttons = DarkDialogButton.OK)
        {
            return ShowDialog(message, caption, DarkMessageBoxIcon.Information, buttons);
        }

        public static DialogResult ShowWarning(string message, string caption, DarkDialogButton buttons = DarkDialogButton.OK)
        {
            return ShowDialog(message, caption, DarkMessageBoxIcon.Warning, buttons);
        }

        public static DialogResult ShowError(string message, string caption, DarkDialogButton buttons = DarkDialogButton.OK)
        {
            return ShowDialog(message, caption, DarkMessageBoxIcon.Error, buttons);
        }
        public static DialogResult DialogYesNo(string message, string caption, DarkDialogButton buttons = DarkDialogButton.YesNoCancel)
        {
            return ShowDialog(message, caption, DarkMessageBoxIcon.None, buttons);
        }

        public static DialogResult DialogYesNoCancel(string message, string caption, DarkDialogButton buttons = DarkDialogButton.YesNo)
        {
            return ShowDialog(message, caption, DarkMessageBoxIcon.None, buttons);
        }

        private static DialogResult ShowDialog(string message, string caption, DarkMessageBoxIcon icon, DarkDialogButton buttons)
        {
            using (var dlg = new DarkMessageBox(message, caption, icon, buttons))
            {
                var result = dlg.ShowDialog();
                return result;
            }
        }

        #endregion

        #region Method Region

        private void SetIcon(DarkMessageBoxIcon icon)
        {
            // Plays the matching sound when the dialog opens (DarkForm.OnLoad).
            NotificationIcon = icon switch
            {
                DarkMessageBoxIcon.Information => MessageBoxIcon.Information,
                DarkMessageBoxIcon.Warning => MessageBoxIcon.Warning,
                DarkMessageBoxIcon.Error => MessageBoxIcon.Error,
                _ => MessageBoxIcon.None
            };

            switch (icon)
            {
                case DarkMessageBoxIcon.None:
                    picIcon.Visible = false;
                    lblText.Left = 10;
                    btnCopy.Visible = false;
                    break;
                case DarkMessageBoxIcon.Information:
                    picIcon.Image = MessageBoxIcons.info;
                    btnCopy.Visible = false;
                    break;
                case DarkMessageBoxIcon.Warning:
                    picIcon.Image = MessageBoxIcons.warning;
                    btnCopy.Visible = true;
                    break;
                case DarkMessageBoxIcon.Error:
                    picIcon.Image = MessageBoxIcons.error;
                    btnCopy.Visible = true;
                    break;
            }
        }

        #endregion

        #region Event Handler Region

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            ResizableMessageLayout.Apply(this, pnlFooter, picIcon, lblText, _message, _maximumWidth);
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_message))
                return;

            try
            {
                Clipboard.SetText(_message);
                btnCopy.Text = "Copied";
            }
            catch (System.Runtime.InteropServices.ExternalException)
            {
                btnCopy.Text = "Failed";
            }
        }

        #endregion
    }
}
