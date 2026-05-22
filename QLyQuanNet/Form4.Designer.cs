namespace QLyQuanNet
{
    partial class Form4
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.cboMay = new System.Windows.Forms.ComboBox();
            this.cboKhach = new System.Windows.Forms.ComboBox();
            this.txtSoGio = new System.Windows.Forms.TextBox();
            this.dgvSD = new System.Windows.Forms.DataGridView();
            this.dtpBatDau = new System.Windows.Forms.DateTimePicker();
            this.btnBatDau = new System.Windows.Forms.Button();
            this.btnKetThuc = new System.Windows.Forms.Button();
            this.btnThanhToan = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSD)).BeginInit();
            this.SuspendLayout();
            // 
            // cboMay
            // 
            this.cboMay.Location = new System.Drawing.Point(12, 12);
            this.cboMay.Name = "cboMay";
            this.cboMay.Size = new System.Drawing.Size(200, 23);
            // 
            // cboKhach
            // 
            this.cboKhach.Location = new System.Drawing.Point(220, 12);
            this.cboKhach.Name = "cboKhach";
            this.cboKhach.Size = new System.Drawing.Size(200, 23);
            // 
            // txtSoGio
            // 
            this.txtSoGio.Location = new System.Drawing.Point(430, 12);
            this.txtSoGio.Name = "txtSoGio";
            this.txtSoGio.Size = new System.Drawing.Size(100, 23);
            // 
            // dtpBatDau
            // 
            this.dtpBatDau.Location = new System.Drawing.Point(12, 45);
            this.dtpBatDau.Name = "dtpBatDau";
            this.dtpBatDau.Size = new System.Drawing.Size(200, 23);
            // 
            // btnBatDau
            // 
            this.btnBatDau.Location = new System.Drawing.Point(220, 45);
            this.btnBatDau.Name = "btnBatDau";
            this.btnBatDau.Size = new System.Drawing.Size(90, 30);
            this.btnBatDau.Text = "Bắt đầu";
            // 
            // btnKetThuc
            // 
            this.btnKetThuc.Location = new System.Drawing.Point(316, 45);
            this.btnKetThuc.Name = "btnKetThuc";
            this.btnKetThuc.Size = new System.Drawing.Size(90, 30);
            this.btnKetThuc.Text = "Kết thúc";
            // 
            // btnThanhToan
            // 
            this.btnThanhToan.Location = new System.Drawing.Point(412, 45);
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.Size = new System.Drawing.Size(90, 30);
            this.btnThanhToan.Text = "Thanh toán";
            // 
            // dgvSD
            // 
            this.dgvSD.Location = new System.Drawing.Point(12, 90);
            this.dgvSD.Name = "dgvSD";
            this.dgvSD.Size = new System.Drawing.Size(760, 340);
            this.dgvSD.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            // 
            // Form4
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvSD);
            this.Controls.Add(this.btnThanhToan);
            this.Controls.Add(this.btnKetThuc);
            this.Controls.Add(this.btnBatDau);
            this.Controls.Add(this.dtpBatDau);
            this.Controls.Add(this.txtSoGio);
            this.Controls.Add(this.cboKhach);
            this.Controls.Add(this.cboMay);
            this.Name = "Form4";
            this.Text = "Phiên sử dụng";
            ((System.ComponentModel.ISupportInitialize)(this.dgvSD)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ComboBox cboMay;
        private System.Windows.Forms.ComboBox cboKhach;
        private System.Windows.Forms.TextBox txtSoGio;
        private System.Windows.Forms.DataGridView dgvSD;
        private System.Windows.Forms.DateTimePicker dtpBatDau;
        private System.Windows.Forms.Button btnBatDau;
        private System.Windows.Forms.Button btnKetThuc;
        private System.Windows.Forms.Button btnThanhToan;

        #endregion
    }
}