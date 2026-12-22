using System.Windows;
using Microsoft.VisualBasic;

namespace Практика_7
{
    public partial class MainWindow : Window
    {
        Student student;

        public MainWindow()
        {
            InitializeComponent();
        }

        public class Student
        {
            public string name;
            public string group;
            public double mark;
            public int skips;
            public bool active;
            public int examCount = 0;

            public Student(string name, string group, double mark, int skips, bool active)
            {
                this.name = name;
                this.group = group;
                this.mark = mark;
                this.skips = skips;
                this.active = active;
            }

            public string GetStatus()
            {
                if (mark >= 4.5)
                    return "отличник";
                if (mark >= 3.5)
                    return "хорошист";
                if (mark >= 2.5)
                    return "троечник";
                return "двоечник";
            }

            public override string ToString()
            {
                return $"Студент: {name} {group}\n" +
                    $"Средний балл: {mark:F1} ({GetStatus()})\n" +
                    $"Пропущено: {skips}\n" +
                    $"Активность: {(active ? "активный" : "пассивный")}\n" +
                    $"Экзаменов: {examCount}";
            }

            public void Attend(int count)
            {
                mark += count * 0.2;
                if (skips >= count)
                    skips -= count;
                else
                    skips = 0;
                if (mark > 5.0) mark = 5.0;
            }

            public void Study() => mark += 0.5;

            public void Rest()
            {
                skips++;
                mark -= 0.2;
                if (mark < 2.0) mark = 2.0;
            }

            public void Reset()
            {
                name = "Иванов Иван Иванович";
                group = "БИТ-1";
                mark = 3.0;
                skips = 0;
                active = false;
                examCount = 0;
            }

            public string Exam()
            {
                mark += 1.0;
                if (mark > 5.0) mark = 5.0;
                examCount++;
                return "Экзамен сдан!";
            }
        }

        private void Buy_Click(object sender, RoutedEventArgs e)
        {
            double markInput;
            int skipInput;

            if (!double.TryParse(MarkBox.Text, out markInput)) markInput = 3.0;
            if (!int.TryParse(SkipBox.Text, out skipInput)) skipInput = 0;

            if (markInput > 5) markInput = 5;
            if (markInput < 2) markInput = 2;
            if (skipInput < 0) skipInput = 0;

            student = new Student(NameBox.Text, GroupBox.Text, markInput, skipInput, (bool)ActiveBox.IsChecked);

            InputGrid.Visibility = Visibility.Hidden;
            ActionGrid.Visibility = Visibility.Visible;
        }

        private void Info_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(student.ToString(), "Студент");
        }

        private void Attend_Click(object sender, RoutedEventArgs e)
        {
            string count = Interaction.InputBox("Введите количество занятий:", "Посещение", "1");
            student.Attend(int.Parse(count));
        }

        private void Study_Click(object sender, RoutedEventArgs e)
        {
            student.Study();
            MessageBox.Show("Самоподготовка выполнена.");
        }

        private void Rest_Click(object sender, RoutedEventArgs e)
        {
            student.Rest();
            MessageBox.Show("Студент отдохнул.");
        }

        private void Exam_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(student.Exam(), "Студент");
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            student.Reset();
            MessageBox.Show("Данные сброшены.");
        }

        private void Task_Click(object sender, RoutedEventArgs e)
        {
            Task task = new Task();
            task.Show();
        }
    }
}