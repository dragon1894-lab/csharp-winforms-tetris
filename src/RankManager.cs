using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace tetris
{
    // 사용자 이름과 점수 한 개를 묶어서 저장하는 클래스이다.
    public class RankRecord
    {
        public string PlayerName { get; set; }
        public int Score { get; set; }

        public RankRecord(string playerName, int score)
        {
            PlayerName = playerName;
            Score = score;
        }
    }

    // 여러 폼에서 같은 순위 저장 기능을 사용하기 위한 클래스이다.
    public static class RankManager
    {
        // 실행 파일이 있는 폴더에 rank.txt 파일을 만든다.
        private static string rankFilePath =
            Path.Combine(Application.StartupPath, "rank.txt");

        public static void AddRank(string playerName, int score)
        {
            // 구분자로 사용하는 탭 문자가 이름에 들어오지 않게 공백으로 바꾼다.
            string safeName = playerName.Replace('\t', ' ');

            // 이름과 점수를 탭으로 구분하여 파일 마지막에 한 줄 추가한다.
            File.AppendAllText(
                rankFilePath,
                safeName + "\t" + score + Environment.NewLine);
        }

        public static List<RankRecord> LoadRanks()
        {
            List<RankRecord> rankList = new List<RankRecord>();

            // 아직 한 번도 게임이 끝나지 않았다면 파일이 없으므로 빈 목록을 반환한다.
            if (!File.Exists(rankFilePath))
                return rankList;

            string[] lines = File.ReadAllLines(rankFilePath);

            for (int i = 0; i < lines.Length; i++)
            {
                string[] data = lines[i].Split('\t');

                // 이름과 점수 두 부분이 모두 있는 정상적인 줄만 사용한다.
                if (data.Length == 2)
                {
                    int savedScore;

                    // 숫자로 바꿀 수 있는 점수만 순위 목록에 넣는다.
                    if (int.TryParse(data[1], out savedScore))
                    {
                        rankList.Add(new RankRecord(data[0], savedScore));
                    }
                }
            }

            // 두 점수를 비교하여 높은 점수가 앞에 오도록 정렬한다.
            rankList.Sort(delegate (RankRecord first, RankRecord second)
            {
                return second.Score.CompareTo(first.Score);
            });

            return rankList;
        }
    }
}
