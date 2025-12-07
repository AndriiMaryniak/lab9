using System;
using System.Windows.Forms;

namespace lab9_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Cs2Team team = new Cs2Team("NAVI (demo)", 5);

            Cs2Player p1 = new Cs2Player("s1mple", "AWPer", 1.35, 45.3);
            Cs2Player p2 = new Cs2Player("b1t", "Rifler", 1.12, 62.7);
            Cs2Player p3 = new Cs2Player("jL", "Entry", 1.09, 54.1);
            Cs2Player p4 = new Cs2Player("iM", "Rifler", 1.05, 51.9);
            Cs2Player p5 = new Cs2Player("Aleksib", "IGL", 0.98, 35.2);

            string log = "";

            void AddAndLog(int index, Cs2Player player)
            {
                team[index] = player;

                if (team.ErrorCode == 0)
                    log += $"√равц€ {player.Nickname} додано на позиц≥ю {index}\n";
                else if (team.ErrorCode == 1)
                    log += $"ѕомилка: ≥ндекс {index} виходить за меж≥ команди. √равц€ {player.Nickname} не додано.\n";
                else if (team.ErrorCode == 2)
                    log += $"ѕомилка: гравець з н≥кнеймом {player.Nickname} вже Ї в команд≥. ƒубл≥кат не дозволено.\n";
            }

            AddAndLog(0, p1);
            AddAndLog(1, p2);
            AddAndLog(2, p3);
            AddAndLog(3, p4);
            AddAndLog(4, p5);

            Cs2Player extra = new Cs2Player("substitute", "Sub", 0.90, 40.0);
            AddAndLog(5, extra);

            Cs2Player duplicate = new Cs2Player("s1mple", "AWPer", 1.30, 47.0);
            AddAndLog(0, duplicate);

            label1.Text = log;
            label2.Text = team.GetTeamInfo();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }
    }

    public class Cs2Player
    {
        public string Nickname { get; set; }
        public string Role { get; set; }
        public double Rating { get; set; }
        public double HeadshotPercent { get; set; }

        public Cs2Player(string nickname, string role, double rating, double hsPercent)
        {
            Nickname = nickname;
            Role = role;
            Rating = rating;
            HeadshotPercent = hsPercent;
        }

        public override string ToString()
        {
            return $"Ќ≥к: {Nickname}, –оль: {Role}, –ейтинг: {Rating:F2}, HS: {HeadshotPercent:F1}%";
        }
    }

    public class Cs2Team
    {
        public string TeamName { get; set; }

        private Cs2Player[] players;

        public int Count => players.Length;

        // 0 Ц усп≥х, 1 Ц неправильний ≥ндекс, 2 Ц дубл≥кат н≥ка
        public int ErrorCode { get; private set; }

        public Cs2Team(string teamName, int size)
        {
            TeamName = teamName;
            players = new Cs2Player[size];
            ErrorCode = 0;
        }

        private bool IsValidIndex(int index)
        {
            return index >= 0 && index < players.Length;
        }

        private bool IsUniqueNickname(string nickname)
        {
            foreach (var p in players)
            {
                if (p == null)
                    continue;

                if (string.Equals(p.Nickname, nickname, StringComparison.OrdinalIgnoreCase))
                    return false;
            }

            return true;
        }

        public Cs2Player? this[int index]
        {
            get
            {
                if (IsValidIndex(index))
                {
                    ErrorCode = 0;
                    return players[index];
                }
                else
                {
                    ErrorCode = 1;
                    return null;
                }
            }
            set
            {
                if (!IsValidIndex(index))
                {
                    ErrorCode = 1;
                    return;
                }

                if (value is null)
                {
                    ErrorCode = 1;
                    return;
                }

                if (!IsUniqueNickname(value.Nickname))
                {
                    ErrorCode = 2;
                    return;
                }

                players[index] = value;
                ErrorCode = 0;
            }
        }

        public string GetTeamInfo()
        {
            string result = $" оманда: {TeamName}\n";

            for (int i = 0; i < players.Length; i++)
            {
                if (players[i] != null)
                    result += $"[{i}] {players[i]}\n";
                else
                    result += $"[{i}] (м≥сце в≥льне)\n";
            }

            return result;
        }
    }
}
