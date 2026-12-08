using Microsoft.VisualBasic;

namespace tetris
{
    public partial class Form1 : Form
    {
        // Form1에서 입력받은 사용자 이름을 저장한다.
        string player = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 이름을 입력하기 전에는 게임을 시작할 수 없다.
            bt_Start.Enabled = false;
        }

        private void bt_Name_Click(object sender, EventArgs e)
        {
            string inputName = Interaction.InputBox("이름을 입력하세요.");

            // 공백만 입력한 경우도 이름이 없는 것으로 처리한다.
            if (inputName.Trim() != "")
            {
                player = inputName.Trim();
                bt_Start.Enabled = true;
                bt_Name.Text = player;
            }
        }

        private void bt_Start_Click(object sender, EventArgs e)
        {
            // 입력한 이름을 Form2의 생성자로 전달한다.
            Form2 form2 = new Form2(player);

            // 게임 중에는 시작 화면을 숨긴다.
            this.Hide();

            // ShowDialog를 사용하면 게임 화면이 닫힐 때까지 여기에서 기다린다.
            form2.ShowDialog();

            // 게임 화면이 닫히면 시작 화면을 다시 보여준다.
            this.Show();
        }

        private void bt_Rank_Click(object sender, EventArgs e)
        {
            // 현재까지 저장된 순위를 보여준다.
            Form3 form3 = new Form3();
            form3.ShowDialog();
        }
    }
}
