namespace EsDanceDanceRevolution
{
    partial class Form2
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
            btnSx = new Button();
            btnGiu = new Button();
            btnDx = new Button();
            btnRiposo = new Button();
            btnSu = new Button();
            lblPunteggio = new Label();
            lblAnteprima = new Label();
            SuspendLayout();
            // 
            // btnSx
            // 
            btnSx.BackColor = Color.Azure;
            btnSx.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnSx.Location = new Point(262, 200);
            btnSx.Margin = new Padding(0);
            btnSx.Name = "btnSx";
            btnSx.Size = new Size(56, 49);
            btnSx.TabIndex = 1;
            btnSx.Text = "⇦";
            btnSx.TextAlign = ContentAlignment.TopLeft;
            btnSx.UseVisualStyleBackColor = false;
            btnSx.Click += btnSx_Click;
            // 
            // btnGiu
            // 
            btnGiu.BackColor = Color.LightSalmon;
            btnGiu.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnGiu.Location = new Point(372, 289);
            btnGiu.Name = "btnGiu";
            btnGiu.Size = new Size(56, 49);
            btnGiu.TabIndex = 2;
            btnGiu.Text = "⇩";
            btnGiu.TextAlign = ContentAlignment.TopCenter;
            btnGiu.UseVisualStyleBackColor = false;
            btnGiu.Click += btnGiu_Click;
            // 
            // btnDx
            // 
            btnDx.BackColor = Color.LemonChiffon;
            btnDx.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnDx.Location = new Point(483, 200);
            btnDx.Name = "btnDx";
            btnDx.Size = new Size(56, 49);
            btnDx.TabIndex = 3;
            btnDx.Text = "⇨";
            btnDx.TextAlign = ContentAlignment.TopCenter;
            btnDx.UseVisualStyleBackColor = false;
            btnDx.Click += btnDx_Click;
            // 
            // btnRiposo
            // 
            btnRiposo.BackColor = Color.Silver;
            btnRiposo.Font = new Font("Segoe UI", 14F);
            btnRiposo.Location = new Point(372, 200);
            btnRiposo.Name = "btnRiposo";
            btnRiposo.Size = new Size(56, 49);
            btnRiposo.TabIndex = 4;
            btnRiposo.Text = "◎";
            btnRiposo.UseVisualStyleBackColor = false;
            btnRiposo.Click += btnRiposo_Click;
            // 
            // btnSu
            // 
            btnSu.BackColor = Color.LightGreen;
            btnSu.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnSu.Location = new Point(372, 106);
            btnSu.Name = "btnSu";
            btnSu.Size = new Size(56, 49);
            btnSu.TabIndex = 0;
            btnSu.Text = "⇧";
            btnSu.TextAlign = ContentAlignment.TopCenter;
            btnSu.UseVisualStyleBackColor = false;
            btnSu.Click += btnSu_Click;
            // 
            // lblPunteggio
            // 
            lblPunteggio.AutoSize = true;
            lblPunteggio.BackColor = Color.Black;
            lblPunteggio.ForeColor = SystemColors.ButtonHighlight;
            lblPunteggio.Location = new Point(29, 32);
            lblPunteggio.Name = "lblPunteggio";
            lblPunteggio.Size = new Size(84, 20);
            lblPunteggio.TabIndex = 5;
            lblPunteggio.Text = "Punteggio: ";
            // 
            // lblAnteprima
            // 
            lblAnteprima.BackColor = Color.White;
            lblAnteprima.Location = new Point(29, 73);
            lblAnteprima.Name = "lblAnteprima";
            lblAnteprima.Size = new Size(65, 92);
            lblAnteprima.TabIndex = 8;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(800, 450);
            Controls.Add(lblAnteprima);
            Controls.Add(lblPunteggio);
            Controls.Add(btnRiposo);
            Controls.Add(btnDx);
            Controls.Add(btnGiu);
            Controls.Add(btnSx);
            Controls.Add(btnSu);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnSx;
        private Button btnGiu;
        private Button btnDx;
        private Button btnRiposo;
        private Button btnSu;
        private Label lblPunteggio;
        private Label lblAnteprima;
    }
}