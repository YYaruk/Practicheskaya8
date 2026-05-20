using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practicheskaya8
{
    public partial class Form1 : Form
    {
        // Объявляем массив и его размер на уровне класса
        int[,] a = new int[10, 10];
        int n = 10;

        public Form1()
        {
            InitializeComponent();
        }

        //Создание и заполнение матрицы
        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.RowCount = n;
            dataGridView1.ColumnCount = n;

            Random rand = new Random();

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    // Заполняем случайными числами от -100 до 100 (для примера)
                    a[i, j] = rand.Next(-100, 100);
                    dataGridView1.Rows[i].Cells[j].Value = a[i, j].ToString();
                }
            }
        }

        //Транспонирование по главной диагонали
        private void button2_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < n; i++)
            {
                // Начинаем с j = i + 1, чтобы менять местами только элементы над диагональю
                // с элементами под диагональю (избегаем двойного обмена)
                for (int j = i + 1; j < n; j++)
                {
                    int temp = a[i, j];
                    a[i, j] = a[j, i];
                    a[j, i] = temp;
                }
            }

            UpdateGrid(); // Обновление отображения
        }

        //Транспонирование по побочной диагонали
        private void button3_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < n - 1; i++)
            {
                // Идем до побочной диагонали (n - 1 - i)
                for (int j = 0; j < n - 1 - i; j++)
                {
                    int temp = a[i, j];
                    // Формула симметрии относительно побочной диагонали
                    a[i, j] = a[n - 1 - j, n - 1 - i];
                    a[n - 1 - j, n - 1 - i] = temp;
                }
            }

            UpdateGrid(); // Обновляем отображение
        }

        // Вспомогательный метод для вывода изменений в таблицу
        private void UpdateGrid()
        {
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    dataGridView1.Rows[i].Cells[j].Value = a[i, j].ToString();
                }
            }
        }
    }
}
