using Microsoft.VisualBasic;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace 計算一年內的周六與周日_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int Sat = 0;
            int Sun = 0;
            int year = int.Parse(textBox1.Text);

            // 1. 設定起點：該年的 1 月 1 日
            DateTime date = new DateTime(year, 1, 1);

            // 2. 迴圈：只要年份還是一樣就繼續跑
            while (date.Year == year)
            {
                // 3. 判斷星期幾
                if (date.DayOfWeek == DayOfWeek.Saturday)
                {
                    Sat++;
                }
                else if (date.DayOfWeek == DayOfWeek.Sunday)
                {
                    Sun++;
                }
                // 4. 往後推一天
                date = date.AddDays(1);
            }
            label1.Text = $"星期六 {Sat} 天";
            label2.Text = $"星期日 {Sun} 天";
        }
    }
}
