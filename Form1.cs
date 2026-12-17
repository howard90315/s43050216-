namespace s43050216零錢計算
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int[] t = new int[7] { 0, 0, 0, 0, 0, 0, 0 };
                string[] m = new string[] { "一千元鈔票", "五百元鈔票", "一百元鈔票", "五十元銅板", "十元銅板", "五元銅板", "一元銅板" };
                string msg = $"總金額:{textBox1.Text}元\n";
                int sum;
                sum = Convert.ToInt32(textBox2.Text) - Convert.ToInt32(textBox1.Text);//計算找應的零錢
                if (sum > 0)
                    msg += $"應找零:{sum.ToString()}元\n";
                else if (sum == 0)
                    msg += $"錢剛剛好不用找零\n";
                for (int i = sum; i > 999; i -= 1000)//判斷需要多少張1000鈔票
                    t[0]++;
                for (int i = sum % 1000; i > 499; i -= 500)//判斷需要多少張500鈔票
                    t[1]++;
                for (int i = sum % 500; i > 99; i -= 100)//判斷需要多少張100鈔票
                    t[2]++;
                for (int i = sum % 100; i > 49; i -= 50)//判斷需要多少個50硬幣
                    t[3]++;
                for (int i = sum % 50; i > 9; i -= 10)//判斷需要多少個10硬幣
                    t[4]++;
                for (int i = sum % 10; i > 4; i -= 5)//判斷需要多少個5硬幣
                    t[5]++;
                for (int i = sum % 5; i > 0; i--)//判斷需要多少個1硬幣
                    t[6]++;
                if (sum >= 0)//判斷錢是否收夠了
                {
                    for (int i = 6; i >= 0; i--)
                    {
                        if (t[i] > 0)//判斷需要哪些面額的錢
                        {
                            msg += $"{m[i]}:{t[i]}個\n";
                        }
                    }
                }
                else
                {
                    sum = sum * -1;
                    msg += $"還沒夠收錢,還缺{sum.ToString()}元";
                }
                MessageBox.Show(msg, "找零統計");//以MessageBox顯示結果
            }
            catch
            {
                textBox1.Text=textBox2.Text="請輸入數字";
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            {
                textBox1.Text = textBox2.Text = "0";
                label1.Text = "應收金額";
                label2.Text = "實收金額";
                button1.Text = "計算找零";
            }
        }
    }
}
