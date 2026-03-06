using System.Windows.Forms;

namespace pr14_3_Khokhlov
{
    public partial class Form1 : Form
    {
        private Queue<int> queue;
        public Form1()
        {
            InitializeComponent();
            queue = new Queue<int>();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            queue.Clear();
            int n = (int)numericUpDown1.Value;
            if (n <= 0)
            {
                MessageBox.Show("Число должно быть положительным");
                return;
            }
            listBox1.Items.Add("=== ЗАПИСЬ В ОЧЕРЕДЬ ===");
            for (int i = 1; i <= n; i++)
            {
                queue.Enqueue(i);
                listBox1.Items.Add($"Добавлено: {i}");
            }
            listBox1.Items.Add("");
            listBox1.Items.Add($"Всего в очереди: {queue.Count}");
            listBox1.Items.Add("Первый элемент: " + queue.Peek());
            listBox1.Items.Add("");
            listBox1.Items.Add("=== ИЗВЛЕЧЕНИЕ ИЗ ОЧЕРЕДИ ===");
            int count = 0;
            while (queue.Count > 0)
            {
                int num = queue.Dequeue();
                count++;
                listBox1.Items.Add($"Извлечено: {num}");
            }
            listBox1.Items.Add("");
            listBox1.Items.Add($"Всего извлечено: {count}");
            listBox1.Items.Add("Очередь пуста!");
            label1.Text = "Элементов: " + queue.Count;
        }
    }
}
