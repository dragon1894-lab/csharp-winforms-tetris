namespace tetris
{
    partial class Form3
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            panRank = new Panel();
            btBack = new Button();
            SuspendLayout();
            // 
            // panRank
            // 
            panRank.AutoScroll = true;
            panRank.BackColor = Color.Transparent;
            panRank.Location = new Point(35, 245);
            panRank.Name = "panRank";
            panRank.Size = new Size(466, 375);
            panRank.TabIndex = 1;
            // 
            // btBack
            // 
            btBack.BackColor = Color.FromArgb(35, 18, 80);
            btBack.FlatAppearance.BorderColor = Color.DeepPink;
            btBack.FlatAppearance.BorderSize = 2;
            btBack.FlatAppearance.MouseDownBackColor = Color.FromArgb(45, 10, 70);
            btBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(90, 25, 115);
            btBack.FlatStyle = FlatStyle.Flat;
            btBack.Font = new Font("굴림", 15F, FontStyle.Bold, GraphicsUnit.Point);
            btBack.ForeColor = Color.White;
            btBack.Location = new Point(190, 628);
            btBack.Name = "btBack";
            btBack.Size = new Size(156, 46);
            btBack.TabIndex = 2;
            btBack.Text = "BACK";
            btBack.UseVisualStyleBackColor = false;
            btBack.Click += btBack_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(536, 698);
            Controls.Add(btBack);
            Controls.Add(panRank);
            Name = "Form3";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RANKING";
            Load += Form3_Load;
            ResumeLayout(false);
        }

        #endregion
        private Panel panRank;
        private Button btBack;
    }
}
