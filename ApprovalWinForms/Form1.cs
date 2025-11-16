namespace ApprovalWinForms
{
    public partial class Form1 : Form
    {
        private string modalMode = "approve";
        private Panel panelOverlay;
        private Panel panelModal;
        public Form1()
        {
            InitializeComponent();
            SetupGrid();
            LoadMockupData();
            DisableApprovedRows();

            dgvList.CellPainting += dgvList_CellPainting;

            CreateModalPanels();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private CheckBox headerCheckBox;

        private void SetupGrid()
        {
            dgvList.Columns.Clear();
            dgvList.RowHeadersVisible = false;
            dgvList.AllowUserToAddRows = false;

            // ตั้งค่ารูปแบบสลับสี (เหมือนภาพ)
            dgvList.EnableHeadersVisualStyles = false;
            dgvList.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSkyBlue;
            dgvList.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;

            dgvList.RowsDefaultCellStyle.BackColor = Color.White;
            dgvList.AlternatingRowsDefaultCellStyle.BackColor = Color.Gainsboro;

            // ===== Checkbox Column =====
            DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
            chk.HeaderText = "";
            chk.Name = "chkSelect";
            chk.Width = 40;
            dgvList.Columns.Add(chk);

            // ===== Other columns =====
            dgvList.Columns.Add("ItemName", "รายการ");
            dgvList.Columns.Add("Detail", "เหตุผล");
            dgvList.Columns.Add("Status", "สถานะเอกสาร");
            // ===== กำหนดความกว้างแต่ละ column =====
            int totalWidth = dgvList.ClientSize.Width;

            dgvList.Columns["chkSelect"].Width = (int)(totalWidth * 0.05);
            dgvList.Columns["ItemName"].Width = (int)(totalWidth * 0.30);
            dgvList.Columns["Detail"].Width = (int)(totalWidth * 0.45);
            dgvList.Columns["Status"].Width = (int)(totalWidth * 0.20);
            // ===== ใส่ Checkbox บน Header =====
            headerCheckBox = new CheckBox();
            headerCheckBox.Size = new Size(15, 15);
            dgvList.Controls.Add(headerCheckBox);
            headerCheckBox.CheckedChanged += HeaderCheckBox_CheckedChanged;

            dgvList.Paint += DgvList_Paint;
        }

        private void DgvList_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = dgvList.GetCellDisplayRectangle(0, -1, true);
            rect.Y = 6;
            rect.X = rect.X + (rect.Width - 15) / 2;

            headerCheckBox.Location = rect.Location;
        }
        private void HeaderCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvList.Rows)
            {
                string status = row.Cells["Status"].Value?.ToString();

                if (status == "รออนุมัติ")
                    row.Cells["chkSelect"].Value = headerCheckBox.Checked;
            }
        }

        private void LoadMockupData()
        {
            dgvList.Rows.Add(false, "รายการที่ 1", "xxxxx", "รออนุมัติ");
            dgvList.Rows.Add(false, "รายการที่ 2", "xxxxx", "อนุมัติ");
            dgvList.Rows.Add(false, "รายการที่ 3", "xxxxx", "ไม่อนุมัติ");
            dgvList.Rows.Add(false, "รายการที่ 4", "xxxxx", "รออนุมัติ");
            dgvList.Rows.Add(false, "รายการที่ 5", "xxxxx", "รออนุมัติ");
            dgvList.Rows.Add(false, "รายการที่ 6", "xxxxx", "ไม่อนุมัติ");
            dgvList.Rows.Add(false, "รายการที่ 7", "xxxxx", "ไม่อนุมัติ");
            dgvList.Rows.Add(false, "รายการที่ 8", "xxxxx", "รออนุมัติ");
            dgvList.Rows.Add(false, "รายการที่ 9", "xxxxx", "รออนุมัติ");
            dgvList.Rows.Add(false, "รายการที่ 10", "xxxxx", "รออนุมัติ");
        }
        private void DisableApprovedRows()
        {
            foreach (DataGridViewRow row in dgvList.Rows)
            {
                string status = row.Cells["Status"].Value?.ToString();

                DataGridViewCell cell = row.Cells["chkSelect"];

                if (status == "อนุมัติ")
                {
                    cell.ReadOnly = true;
                    //cell.Style.BackColor = Color.LightGray;
                }
                else if (status == "ไม่อนุมัติ")
                {
                    cell.ReadOnly = true;
                    // cell.Style.BackColor = Color.Silver;
                }
                else // รออนุมัติ
                {
                    cell.ReadOnly = false;
                    cell.Style.BackColor = Color.White;
                }
            }
        }
        private void dgvList_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 &&
                e.ColumnIndex == dgvList.Columns["chkSelect"].Index)
            {
                string status = dgvList.Rows[e.RowIndex].Cells["Status"].Value?.ToString();

                // ถ้าสถานะ อนุมัติ / ไม่อนุมัติ → วาดสี่เหลี่ยมสีเทาแทน Checkbox
                if (status == "อนุมัติ" || status == "ไม่อนุมัติ")
                {
                    e.Handled = true;
                    e.PaintBackground(e.ClipBounds, true);

                    // ขนาด checkbox มาตรฐานของระบบ
                    Size glyphSize = CheckBoxRenderer.GetGlyphSize(e.Graphics, System.Windows.Forms.VisualStyles.CheckBoxState.UncheckedNormal);

                    int x = e.CellBounds.X + (e.CellBounds.Width - glyphSize.Width) / 2;
                    int y = e.CellBounds.Y + (e.CellBounds.Height - glyphSize.Height) / 2;


                    Color darkGrayFill = Color.FromArgb(120, 120, 120);  // ปรับเข้มได้
                    Color darkGrayBorder = Color.FromArgb(80, 80, 80);   // ขอบเข้มกว่า

                    using (Brush b = new SolidBrush(darkGrayFill))
                    {
                        e.Graphics.FillRectangle(b, x, y, glyphSize.Width, glyphSize.Height);
                    }

                    using (Pen p = new Pen(darkGrayBorder, 1))
                    {
                        e.Graphics.DrawRectangle(p, x, y, glyphSize.Width, glyphSize.Height);
                    }

                    return;
                }
            }
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            var selected = dgvList.Rows
                .Cast<DataGridViewRow>()
                .Where(r => Convert.ToBoolean(r.Cells["chkSelect"].Value) == true)
                .ToList();

            if (selected.Count == 0)
            {
                MessageBox.Show("กรุณาเลือกรายการที่ต้องการอนุมัติ");
                return;
            }

            foreach (var row in selected)
            {
                string status = row.Cells["Status"].Value?.ToString();
                if (status != "รออนุมัติ")
                {
                    MessageBox.Show("กรุณาเลือกเฉพาะรายการที่สถานะ 'รออนุมัติ'");
                    return;
                }
            }

            // ⭐⭐ ดึง Panel ขึ้นมาหน้าสุด ⭐⭐
            panelOverlay.Visible = true;
            panelModal.Visible = true;

            panelOverlay.BringToFront();
            panelModal.BringToFront();
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            var selected = dgvList.Rows
                .Cast<DataGridViewRow>()
                .Where(r => Convert.ToBoolean(r.Cells["chkSelect"].Value) == true)
                .ToList();

            if (selected.Count == 0)
            {
                MessageBox.Show("กรุณาเลือกรายการที่ต้องการไม่อนุมัติ");
                return;
            }

            foreach (var row in selected)
            {
                string status = row.Cells["Status"].Value?.ToString();
                if (status != "รออนุมัติ")
                {
                    MessageBox.Show("กรุณาเลือกเฉพาะรายการที่สถานะ 'รออนุมัติ'");
                    return;
                }
            }

            // ⭐⭐ ดึง Panel ขึ้นมาหน้าสุด ⭐⭐
            panelOverlay.Visible = true;
            panelModal.Visible = true;

            panelOverlay.BringToFront();
            panelModal.BringToFront();

            // เปลี่ยนชื่อหัวข้อให้เหมาะสม
            SetModalTitle("ยืนยันการไม่อนุมัติ");

            // บอกว่า Modal นี้คือโหมด Reject
            modalMode = "reject";
        }

        private void CreateModalPanels()
        {
            // ====== PANEL OVERLAY ======
            panelOverlay = new Panel();
            panelOverlay.Dock = DockStyle.Fill;
            panelOverlay.BackColor = Color.FromArgb(120, 0, 0, 0);
            panelOverlay.Visible = false;
            this.Controls.Add(panelOverlay);
            panelOverlay.BringToFront();

            // ====== PANEL MODAL ======
            panelModal = new Panel();
            panelModal.Size = new Size(450, 280);
            panelModal.BackColor = Color.White;
            panelModal.BorderStyle = BorderStyle.FixedSingle;
            panelModal.Visible = false;

            // จัดกลาง
            panelModal.Left = (this.ClientSize.Width - panelModal.Width) / 2;
            panelModal.Top = (this.ClientSize.Height - panelModal.Height) / 2;

            // เพิ่มเฉพาะตรงนี้เท่านั้น!!
            panelOverlay.Controls.Add(panelModal);

            // ===== Title =====
            Label lblTitle = new Label();
            lblTitle.Text = "ยืนยันการอนุมัติ";
            lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitle.BackColor = Color.RoyalBlue;
            lblTitle.ForeColor = Color.White;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Height = 45;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            panelModal.Controls.Add(lblTitle);

            // ===== Label เหตุผล =====
            Label lblReason = new Label();
            lblReason.Text = "เหตุผล :";
            lblReason.Location = new Point(20, 65);
            lblReason.Font = new Font("Segoe UI", 12);
            panelModal.Controls.Add(lblReason);

            // ===== Textbox เหตุผล =====
            TextBox txtReasonModal = new TextBox();
            txtReasonModal.Multiline = true;
            txtReasonModal.Name = "txtReasonModal";
            txtReasonModal.Size = new Size(380, 120);
            txtReasonModal.Location = new Point(20, 95);
            panelModal.Controls.Add(txtReasonModal);

            // ===== ปุ่มอนุมัติ / ไม่อนุมัติ =====
            Button btnConfirmApprove = new Button();
            btnConfirmApprove.Text = "อนุมัติ";
            btnConfirmApprove.BackColor = Color.RoyalBlue;
            btnConfirmApprove.ForeColor = Color.White;
            btnConfirmApprove.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnConfirmApprove.Size = new Size(100, 40);
            btnConfirmApprove.Location = new Point(180, 225);
            btnConfirmApprove.Click += btnConfirmApprove_Click;
            panelModal.Controls.Add(btnConfirmApprove);

            // ===== ปุ่มยกเลิก =====
            Button btnCancel = new Button();
            btnCancel.Text = "ยกเลิก";
            btnCancel.BackColor = Color.Firebrick;
            btnCancel.ForeColor = Color.White;
            btnCancel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnCancel.Size = new Size(100, 40);
            btnCancel.Location = new Point(295, 225);
            btnCancel.Click += btnCancelModal_Click;
            panelModal.Controls.Add(btnCancel);
        }


        private void btnConfirmApprove_Click(object sender, EventArgs e)
        {
            TextBox txtReason = panelModal.Controls
                .OfType<TextBox>()
                .FirstOrDefault(t => t.Name == "txtReasonModal");

            if (txtReason == null) return;

            string reason = txtReason.Text.Trim();

            if (reason == "")
            {
                string msg = (modalMode == "approve")
                    ? "กรุณากรอกเหตุผลการอนุมัติ"
                    : "กรุณากรอกเหตุผลการไม่อนุมัติ";

                MessageBox.Show(msg);
                return;
            }

            // อัพเดตสถานะทุกรายการที่ถูกเลือก
            foreach (DataGridViewRow row in dgvList.Rows)
            {
                bool selected = Convert.ToBoolean(row.Cells["chkSelect"].Value);

                if (selected)
                {
                    if (modalMode == "approve")
                    {
                        row.Cells["Status"].Value = "อนุมัติ";
                    }
                    else
                    {
                        row.Cells["Status"].Value = "ไม่อนุมัติ";
                    }

                    row.Cells["Detail"].Value = reason;
                    row.Cells["chkSelect"].Value = false;
                }
            }

            // ปิด Modal
            panelModal.Visible = false;
            panelOverlay.Visible = false;
            txtReason.Text = "";
        }


        private void btnCancelModal_Click(object sender, EventArgs e)
        {
            panelModal.Visible = false;
            panelOverlay.Visible = false;

            TextBox txtReason = panelModal.Controls
                .OfType<TextBox>()
                .FirstOrDefault(t => t.Name == "txtReasonModal");

            if (txtReason != null)
                txtReason.Text = "";
        }


        private void SetModalTitle(string text)
        {
            Label lbl = panelModal.Controls
                .OfType<Label>()
                .FirstOrDefault();

            if (lbl != null)
                lbl.Text = text;
        }


    }
}
