namespace 計算一年內的周六與周日_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int year = int.Parse(textBox1.Text);
            int Sat = 52;
            int Sun = 52;
            DateTime jan1 = new DateTime(year, 1, 1);
            DayOfWeek FirstDay = jan1.DayOfWeek;
            bool isLeap = DateTime.IsLeapYear(year);
            if (FirstDay == DayOfWeek.Saturday)
            {
                Sat++;
            }
            else if (FirstDay == DayOfWeek.Sunday)
            {
                Sun++;
            }
            if (isLeap)
            {
                DayOfWeek SecondDay = jan1.AddDays(1).DayOfWeek;
                if (SecondDay == DayOfWeek.Saturday)
                {
                    Sat++;
                }
                else if (SecondDay == DayOfWeek.Sunday)
                {
                    Sun++;
                }
            }
            label1.Text = $"星期六 {Sat} 天";
            label2.Text = $"星期日 {Sun} 天";
        }
    }
}  
