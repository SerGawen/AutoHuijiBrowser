/*
Autowikibrowser
Copyright (C) 2007 Martin Richards

This program is free software; you can redistribute it and/or modify
it under the terms of the GNU General Public License as published by
the Free Software Foundation; either version 2 of the License, or
(at your option) any later version.

This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU General Public License for more details.

You should have received a copy of the GNU General Public License
along with this program; if not, write to the Free Software
Foundation, Inc., 51 Franklin Street, Fifth Floor, Boston, MA  02110-1301  USA
*/

using System;
using System.Drawing;
using System.Windows.Forms;

namespace AutoWikiBrowser
{
    internal sealed partial class ExitQuestion : Form
    {
        public ExitQuestion(TimeSpan time, int edits, string msg)
        {
            InitializeComponent();

            // AHB: localized, cleanly laid out exit confirmation (upstream labels overlapped).
            Font = new Font("Microsoft YaHei", 9F);
            ClientSize = new Size(600, 248);
            Text = "退出确认";

            lblPrompt.Text = string.IsNullOrEmpty(msg) ? "确定要退出吗？" : msg + "\r\n确定要退出吗？";
            lblPrompt.Font = new Font("Microsoft YaHei", 11F, FontStyle.Bold);
            lblPrompt.Location = new Point(24, 24);
            lblPrompt.Size = new Size(552, 46);
            lblPrompt.TextAlign = ContentAlignment.MiddleCenter;

            lblTimeAndEdits.Text = string.Format("已运行 {1}，编辑 {0} 次", edits, time.ToString(@"hh\:mm\:ss"));
            lblTimeAndEdits.Location = new Point(24, 78);
            lblTimeAndEdits.Size = new Size(552, 26);
            lblTimeAndEdits.TextAlign = ContentAlignment.MiddleCenter;

            lblDidYouSave.Text = "退出前请确认已保存设置";
            lblDidYouSave.Location = new Point(24, 110);
            lblDidYouSave.Size = new Size(552, 26);
            lblDidYouSave.TextAlign = ContentAlignment.MiddleCenter;

            chkDontAskAgain.Text = "不再询问";
            chkDontAskAgain.AutoSize = true;
            chkDontAskAgain.Location = new Point((ClientSize.Width - chkDontAskAgain.PreferredSize.Width) / 2, 150);

            ButtonOK.Text = "退出";
            ButtonOK.Size = new Size(150, 38);
            ButtonOK.Location = new Point(140, 192);

            buttonCancel.Text = "返回";
            buttonCancel.Size = new Size(150, 38);
            buttonCancel.Location = new Point(310, 192);
        }

        public bool CheckBoxDontAskAgain
        {
            get { return chkDontAskAgain.Checked; }
        }
    }
}
