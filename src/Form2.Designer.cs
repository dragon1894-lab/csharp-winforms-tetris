namespace tetris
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
            components = new System.ComponentModel.Container();
            panBoard = new Panel();
            lbNext = new Label();
            panNext1 = new Panel();
            panNext2 = new Panel();
            lbHold = new Label();
            panHold = new Panel();
            label1 = new Label();
            lbScore = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            timerLock = new System.Windows.Forms.Timer(components);
            label2 = new Label();
            lbLevel = new Label();
            SuspendLayout();
            // 
            // panBoard
            // 
            panBoard.BackColor = Color.Gray;
            panBoard.BorderStyle = BorderStyle.None;
            panBoard.Location = new Point(12, 12);
            panBoard.Name = "panBoard";
            panBoard.Size = new Size(320, 640);
            panBoard.TabIndex = 0;
            panBoard.Paint += panBoard_Paint;
            // 
            // lbNext
            // 
            lbNext.AutoSize = true;
            lbNext.BackColor = Color.Transparent;
            lbNext.Font = new Font("굴림", 18F, FontStyle.Bold, GraphicsUnit.Point);
            lbNext.ForeColor = SystemColors.ButtonHighlight;
            lbNext.Location = new Point(381, 12);
            lbNext.Name = "lbNext";
            lbNext.Size = new Size(71, 24);
            lbNext.TabIndex = 1;
            lbNext.Text = "NEXT";
            // 
            // panNext1
            // 
            panNext1.BorderStyle = BorderStyle.FixedSingle;
            panNext1.Location = new Point(358, 39);
            panNext1.Name = "panNext1";
            panNext1.Size = new Size(120, 100);
            panNext1.TabIndex = 2;
            panNext1.Paint += panNext1_Paint;
            // 
            // panNext2
            // 
            panNext2.BorderStyle = BorderStyle.FixedSingle;
            panNext2.Location = new Point(358, 154);
            panNext2.Name = "panNext2";
            panNext2.Size = new Size(120, 100);
            panNext2.TabIndex = 2;
            panNext2.Paint += panNext2_Paint;
            // 
            // lbHold
            // 
            lbHold.AutoSize = true;
            lbHold.BackColor = Color.Transparent;
            lbHold.Font = new Font("굴림", 18F, FontStyle.Bold, GraphicsUnit.Point);
            lbHold.ForeColor = SystemColors.ButtonHighlight;
            lbHold.Location = new Point(381, 271);
            lbHold.Name = "lbHold";
            lbHold.Size = new Size(74, 24);
            lbHold.TabIndex = 1;
            lbHold.Text = "HOLD";
            // 
            // panHold
            // 
            panHold.BorderStyle = BorderStyle.FixedSingle;
            panHold.Location = new Point(358, 299);
            panHold.Name = "panHold";
            panHold.Size = new Size(120, 100);
            panHold.TabIndex = 2;
            panHold.Paint += panHold_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("굴림", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(381, 526);
            label1.Name = "label1";
            label1.Size = new Size(91, 24);
            label1.TabIndex = 1;
            label1.Text = "SCORE";
            // 
            // lbScore
            // 
            lbScore.AutoSize = true;
            lbScore.BackColor = Color.Transparent;
            lbScore.Font = new Font("굴림", 18F, FontStyle.Bold, GraphicsUnit.Point);
            lbScore.ForeColor = SystemColors.ButtonHighlight;
            lbScore.Location = new Point(411, 566);
            lbScore.Name = "lbScore";
            lbScore.Size = new Size(24, 24);
            lbScore.TabIndex = 1;
            lbScore.Text = "0";
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // timerLock
            // 
            timerLock.Interval = 50;
            timerLock.Tick += timerLock_Tick;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("굴림", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(381, 418);
            label2.Name = "label2";
            label2.Size = new Size(83, 24);
            label2.TabIndex = 1;
            label2.Text = "LEVEL";
            // 
            // lbLevel
            // 
            lbLevel.AutoSize = true;
            lbLevel.BackColor = Color.Transparent;
            lbLevel.Font = new Font("굴림", 18F, FontStyle.Bold, GraphicsUnit.Point);
            lbLevel.ForeColor = SystemColors.ButtonHighlight;
            lbLevel.Location = new Point(411, 458);
            lbLevel.Name = "lbLevel";
            lbLevel.Size = new Size(24, 24);
            lbLevel.TabIndex = 1;
            lbLevel.Text = "1";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(490, 661);
            Controls.Add(panHold);
            Controls.Add(lbHold);
            Controls.Add(panNext2);
            Controls.Add(panNext1);
            Controls.Add(lbLevel);
            Controls.Add(lbScore);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lbNext);
            Controls.Add(panBoard);
            KeyPreview = true;
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TETRIS";
            KeyDown += Form2_KeyDown;
            KeyUp += Form2_KeyUp;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panBoard;
        private Label lbNext;
        private Panel panNext1;
        private Panel panNext2;
        private Label lbHold;
        private Panel panHold;
        private Label label1;
        private Label lbScore;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timerLock;
        private Label label2;
        private Label lbLevel;
    }
}
