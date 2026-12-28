using System;
using System.Windows.Forms;
using Lab5.Builders;
using Lab5.Models;

namespace Lab5
{
    public partial class fMain : Form
    {
        private readonly FlashlightDirector director = new FlashlightDirector();
        private bool started;
        private int copyNumber;

        public fMain()
        {
            InitializeComponent();
            ResetForm();
        }

        private bool StartBuild()
        {
            FlashlightBuilder builder;
            switch (cmbType.SelectedIndex)
            {
                case 0:
                    builder = new PocketFlashlightBuilder();
                    break;
                case 1:
                    builder = new HeadFlashlightBuilder();
                    break;
                case 2:
                    builder = new CampingFlashlightBuilder();
                    break;
                default:
                    MessageBox.Show("Спочатку оберіть тип ліхтаря!", "Увага");
                    return false;
            }

            director.SetBuilder(builder);
            started = true;
            tboxResult.Clear();
            tboxLog.Clear();
            tboxLog.AppendText("Обрано: " + cmbType.Text + Environment.NewLine);
            progressBar.Value = 0;
            lbStep.Text = "Складання розпочато. Виконано 0 із 5 кроків.";
            return true;
        }

        private void ShowStep()
        {
            Flashlight item = director.GetFlashlight();
            int step = director.CurrentStep;
            string[] names = { "Корпус", "Світлодіод", "Живлення", "Оптика", "Перемикач" };
            string[] values = { item.Body, item.Led, item.Battery, item.Optics, item.Switch };

            tboxLog.AppendText("Крок " + step + ". " + names[step - 1] + ": " + values[step - 1] + Environment.NewLine);
            tboxResult.Text = item.ShowInfo();
            progressBar.Value = step;
            lbStep.Text = "Виконано " + step + " із 5 кроків: " + names[step - 1];

            if (step == FlashlightBuilder.TotalSteps)
            {
                tboxLog.AppendText("Ліхтар повністю зібраний!" + Environment.NewLine);
                item.Title = "№" + (lstItems.Items.Count + 1) + " " + cmbType.Text + " (оригінал)";
                lstItems.Items.Add(item);
                lstItems.SelectedIndex = lstItems.Items.Count - 1;
            }
        }

        private void ResetForm()
        {
            started = false;
            tboxLog.Clear();
            tboxResult.Clear();
            progressBar.Value = 0;
            lbStep.Text = "Оберіть тип ліхтаря та натисніть «Почати складання»";
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            StartBuild();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (!started)
            {
                MessageBox.Show("Спочатку натисніть «Почати складання»!", "Увага");
                return;
            }

            if (director.BuildNextStep())
                ShowStep();
            else
                MessageBox.Show("Ліхтар уже повністю зібраний!", "Інформація");
        }

        private void btnBuildAll_Click(object sender, EventArgs e)
        {
            if (!StartBuild()) return;

            while (director.BuildNextStep())
            {
                ShowStep();
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void btnClone_Click(object sender, EventArgs e)
        {
            var source = lstItems.SelectedItem as Flashlight;
            if (source == null)
            {
                MessageBox.Show("Зберіть ліхтар і виберіть його у списку!", "Увага");
                return;
            }

            string kind = source.Title.Substring(source.Title.IndexOf(' ') + 1).Split('(')[0].Trim();
            string number = source.Title.Split(' ')[0];

            lstItems.BeginUpdate();
            for (int i = 0; i < (int)nudCount.Value; i++)
            {
                Flashlight copy = source.Clone();
                copyNumber++;
                copy.Title = "№" + (lstItems.Items.Count + 1) + " " + kind + " (копія " + copyNumber + " від " + number + ")";
                lstItems.Items.Add(copy);
            }
            lstItems.EndUpdate();
            lbCount.Text = "Об'єктів у списку: " + lstItems.Items.Count;
        }

        private void btnClearList_Click(object sender, EventArgs e)
        {
            lstItems.Items.Clear();
            copyNumber = 0;
            tboxResult.Clear();
            lbCount.Text = "Об'єктів у списку: 0";
        }

        private void lstItems_SelectedIndexChanged(object sender, EventArgs e)
        {
            var item = lstItems.SelectedItem as Flashlight;
            if (item == null) return;

            tboxResult.Text = item.Title + Environment.NewLine + Environment.NewLine + item.ShowInfo();
            lbCount.Text = "Об'єктів у списку: " + lstItems.Items.Count;
        }

        private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetForm();
        }
    }
}
