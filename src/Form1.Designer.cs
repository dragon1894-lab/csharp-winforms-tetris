namespace tetris
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            bt_Name = new Button();
            bt_Start = new Button();
            bt_Rank = new Button();
            SuspendLayout();
            // 
            // bt_Name
            // 
            bt_Name.BackColor = Color.Transparent;
            bt_Name.FlatAppearance.BorderSize = 0;
            bt_Name.FlatStyle = FlatStyle.Flat;
            bt_Name.Font = new Font("굴림", 18F, FontStyle.Bold, GraphicsUnit.Point);
            bt_Name.ForeColor = Color.FromArgb(255, 192, 255);
            bt_Name.Location = new Point(186, 421);
            bt_Name.Name = "bt_Name";
            bt_Name.Size = new Size(177, 55);
            bt_Name.TabIndex = 0;
            bt_Name.Text = "NAME";
            bt_Name.UseVisualStyleBackColor = false;
            bt_Name.Click += bt_Name_Click;
            // 
            // bt_Start
            // 
            bt_Start.BackColor = Color.Transparent;
            bt_Start.FlatAppearance.BorderSize = 0;
            bt_Start.FlatStyle = FlatStyle.Flat;
            bt_Start.Font = new Font("굴림", 18F, FontStyle.Bold, GraphicsUnit.Point);
            bt_Start.ForeColor = Color.FromArgb(255, 192, 255);
            bt_Start.Location = new Point(186, 482);
            bt_Start.Name = "bt_Start";
            bt_Start.Size = new Size(177, 55);
            bt_Start.TabIndex = 0;
            bt_Start.Text = "START";
            bt_Start.UseVisualStyleBackColor = false;
            bt_Start.Click += bt_Start_Click;
            // 
            // bt_Rank
            // 
            bt_Rank.BackColor = Color.Transparent;
            bt_Rank.FlatAppearance.BorderSize = 0;
            bt_Rank.FlatStyle = FlatStyle.Flat;
            bt_Rank.Font = new Font("굴림", 18F, FontStyle.Bold, GraphicsUnit.Point);
            bt_Rank.ForeColor = Color.FromArgb(255, 192, 255);
            bt_Rank.Location = new Point(186, 543);
            bt_Rank.Name = "bt_Rank";
            bt_Rank.Size = new Size(177, 55);
            bt_Rank.TabIndex = 0;
            bt_Rank.Text = "RANK";
            bt_Rank.UseVisualStyleBackColor = false;
            bt_Rank.Click += bt_Rank_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(536, 671);
            Controls.Add(bt_Rank);
            Controls.Add(bt_Start);
            Controls.Add(bt_Name);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button bt_Name;
        private Button bt_Start;
        private Button bt_Rank;
    }
}
