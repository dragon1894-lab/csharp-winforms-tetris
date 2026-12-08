using System.Collections.Generic;

namespace tetris
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // 파일에서 점수를 읽으면 RankManager가 높은 점수순으로 정렬해 준다.
            List<RankRecord> rankList = RankManager.LoadRanks();
            panRank.Controls.Clear();

            // 투명 Panel 안에 순위, 이름, 점수 Label을 한 줄씩 추가한다.
            for (int i = 0; i < rankList.Count; i++)
            {
                int rowY = i * 42;

                Label rankNumber = MakeRankLabel(
                    (i + 1) + "위", 10, rowY, 65, ContentAlignment.MiddleCenter);

                Label playerName = MakeRankLabel(
                    rankList[i].PlayerName, 80, rowY, 220, ContentAlignment.MiddleLeft);

                Label playerScore = MakeRankLabel(
                    rankList[i].Score + "점", 305, rowY, 125, ContentAlignment.MiddleRight);

                panRank.Controls.Add(rankNumber);
                panRank.Controls.Add(playerName);
                panRank.Controls.Add(playerScore);
            }

            if (rankList.Count == 0)
            {
                Label emptyMessage = MakeRankLabel(
                    "저장된 순위가 없습니다.",
                    10, 20, 420, ContentAlignment.MiddleCenter);

                panRank.Controls.Add(emptyMessage);
            }
        }

        // 배경이 그대로 보이도록 투명한 순위 Label을 만들어 반환한다.
        private Label MakeRankLabel(string text, int x, int y, int width,
            ContentAlignment textAlign)
        {
            Label rankLabel = new Label();
            rankLabel.BackColor = Color.Transparent;
            rankLabel.ForeColor = Color.White;
            rankLabel.Font = new Font("굴림", 16F, FontStyle.Bold);
            rankLabel.Location = new Point(x, y);
            rankLabel.Size = new Size(width, 36);
            rankLabel.Text = text;
            rankLabel.TextAlign = textAlign;

            return rankLabel;
        }

        private void btBack_Click(object sender, EventArgs e)
        {
            // 현재 순위 화면만 닫고 이전 화면으로 돌아간다.
            this.Close();
        }
    }
}
