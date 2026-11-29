using DarkUI.Icons;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DarkUI.Forms
{
    internal partial class DarkDialogMessageBox : DarkDialog
    {
        private const int MaximumWidth = 560;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        internal string Message { get; set; }

        internal DarkDialogMessageBox()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            ResizableMessageLayout.Apply(this, pnlFooter, picIcon, lblText, Message, MaximumWidth);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        internal new MessageBoxIcon Icon
        {
            set
            {
                // Plays the matching sound when the dialog opens (DarkForm.OnLoad).
                NotificationIcon = value;
                switch (value)
                {
                    case MessageBoxIcon.None:
                        picIcon.Visible = false;
                        lblText.Left = 10;
                        break;
                    case MessageBoxIcon.Question:
                        picIcon.Image = MessageBoxIcons.question;
                        break;
                    case MessageBoxIcon.Information:
                        picIcon.Image = MessageBoxIcons.info;
                        break;
                    case MessageBoxIcon.Warning:
                        picIcon.Image = MessageBoxIcons.warning;
                        break;
                    case MessageBoxIcon.Error:
                        picIcon.Image = MessageBoxIcons.error;
                        break;
                    default:
                        throw new NotImplementedException("MessageBoxIcon " + value + " unavailable.");
                }
            }
        }

    }
}
