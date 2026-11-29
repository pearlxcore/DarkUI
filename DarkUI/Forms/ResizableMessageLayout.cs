using DarkUI.Controls;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DarkUI.Forms
{
    // Keep scrolling message content separate from the bottom-docked buttons.
    internal static class ResizableMessageLayout
    {
        internal static void Apply(DarkDialog form, Panel footer, PictureBox icon,
            DarkLabel label, string message, int preferredWidth)
        {
            int Scale(int value) => (int)Math.Round(value * form.DeviceDpi / 96.0);
            form.SuspendLayout();
            form.FormBorderStyle = FormBorderStyle.Sizable;
            form.MaximizeBox = true;
            form.SizeGripStyle = SizeGripStyle.Show;

            var content = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
            form.Controls.Add(content);
            content.Controls.Add(icon);
            content.Controls.Add(label);
            content.SendToBack();
            label.AutoUpdateHeight = false;
            label.AutoSize = true;
            label.Text = message ?? string.Empty;
            label.Top = Scale(16);
            icon.Top = Scale(16);

            Rectangle area = Screen.FromControl(form).WorkingArea;
            int frameWidth = form.Width - form.ClientSize.Width;
            int frameHeight = form.Height - form.ClientSize.Height;
            int availableWidth = Math.Max(Scale(320), area.Width - frameWidth);
            int availableHeight = Math.Max(Scale(180), area.Height - frameHeight);
            int buttonWidth = form.TotalButtonSize + Scale(120);
            int minWidth = Math.Min(availableWidth, Math.Max(Scale(440), buttonWidth));
            int minHeight = Math.Min(availableHeight, Math.Max(Scale(180), footer.Height + Scale(90)));
            form.MinimumSize = new Size(minWidth + frameWidth, minHeight + frameHeight);
            form.ClientSize = new Size(Math.Clamp(Scale(preferredWidth), minWidth, availableWidth), minHeight);

            void FitText()
            {
                // Reserve space for a vertical scrollbar so wrapping remains stable.
                int width = Math.Max(Scale(100),
                    content.ClientSize.Width - label.Left - Scale(20) - SystemInformation.VerticalScrollBarWidth);
                label.MaximumSize = new Size(width, 0);
                content.AutoScrollMinSize = new Size(0, label.Bottom + Scale(18));
            }

            form.ResumeLayout(true);
            FitText();
            int idealHeight = Math.Max(minHeight, label.Bottom + Scale(18) + footer.Height);
            form.ClientSize = new Size(form.ClientSize.Width, Math.Min(availableHeight, idealHeight));
            content.Resize += (_, _) => FitText();
            FitText();
        }
    }
}
