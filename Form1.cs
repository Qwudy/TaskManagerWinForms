using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace TaskManagerWinForms
{
    public partial class Form1 : Form
    {
        private List<Task> tasks = new List<Task>();
        private int nextId = 1;

        private GroupBox groupBoxTaskData;
        private Label labelTitle;
        private TextBox textBoxTitle;
        private Label labelDescription;
        private TextBox textBoxDescription;
        private Label labelDueDate;
        private DateTimePicker dateTimePickerDueDate;
        private Label labelPriority;
        private ComboBox comboBoxPriority;
        private CheckBox checkBoxCompleted;
        private GroupBox groupBoxActions;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDeleteSelected;
        private Button btnClear;
        private GroupBox groupBoxFilterSort;
        private ComboBox comboBoxSort;
        private ComboBox comboBoxFilter;
        private TextBox textBoxSearch;
        private Label labelSearch;
        private ListBox listBoxTasks;

        public Form1()
        {
            SetupUI();
            UpdateTaskList();
        }

        private void SetupUI()
        {
            this.Text = "TaskManager - Управление задачами";
            this.Size = new Size(900, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            // GroupBox: Данные задачи
            groupBoxTaskData = new GroupBox() { Text = "Данные задачи", Location = new Point(12, 12), Size = new Size(400, 220) };

            labelTitle = new Label() { Text = "Название:", Location = new Point(10, 30), Size = new Size(70, 25) };
            textBoxTitle = new TextBox() { Location = new Point(90, 30), Size = new Size(290, 25) };

            labelDescription = new Label() { Text = "Описание:", Location = new Point(10, 65), Size = new Size(70, 25) };
            textBoxDescription = new TextBox() { Location = new Point(90, 65), Size = new Size(290, 60), Multiline = true, ScrollBars = ScrollBars.Vertical };

            labelDueDate = new Label() { Text = "Дата:", Location = new Point(10, 140), Size = new Size(70, 25) };
            dateTimePickerDueDate = new DateTimePicker() { Location = new Point(90, 140), Size = new Size(130, 25), Format = DateTimePickerFormat.Short };

            labelPriority = new Label() { Text = "Приоритет:", Location = new Point(230, 140), Size = new Size(70, 25) };
            comboBoxPriority = new ComboBox() { Location = new Point(300, 140), Size = new Size(80, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            comboBoxPriority.Items.AddRange(new string[] { "Низкий", "Средний", "Высокий" });
            comboBoxPriority.SelectedIndex = 1;

            checkBoxCompleted = new CheckBox() { Text = "Выполнено", Location = new Point(90, 180), Size = new Size(100, 25) };

            groupBoxTaskData.Controls.AddRange(new Control[] { labelTitle, textBoxTitle, labelDescription, textBoxDescription, labelDueDate, dateTimePickerDueDate, labelPriority, comboBoxPriority, checkBoxCompleted });

            // GroupBox: Действия
            groupBoxActions = new GroupBox() { Text = "Действия", Location = new Point(12, 245), Size = new Size(400, 100) };

            btnAdd = new Button() { Text = "Добавить", Location = new Point(20, 30), Size = new Size(110, 40), BackColor = Color.LightGreen };
            btnAdd.Click += BtnAdd_Click;

            btnEdit = new Button() { Text = "Редактировать", Location = new Point(145, 30), Size = new Size(110, 40), BackColor = Color.LightYellow };
            btnEdit.Click += BtnEdit_Click;

            btnDeleteSelected = new Button() { Text = "Удалить выбранные", Location = new Point(270, 30), Size = new Size(110, 40), BackColor = Color.LightCoral };
            btnDeleteSelected.Click += BtnDeleteSelected_Click;

            btnClear = new Button() { Text = "Очистить поля", Location = new Point(145, 75), Size = new Size(110, 30) };
            btnClear.Click += BtnClear_Click;

            groupBoxActions.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDeleteSelected, btnClear });

            // GroupBox: Сортировка и фильтры
            groupBoxFilterSort = new GroupBox() { Text = "Сортировка и фильтры", Location = new Point(12, 360), Size = new Size(400, 100) };

            comboBoxSort = new ComboBox() { Location = new Point(15, 30), Size = new Size(110, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            comboBoxSort.Items.AddRange(new string[] { "По дате", "По приоритету" });
            comboBoxSort.SelectedIndex = 0;
            comboBoxSort.SelectedIndexChanged += FilterSortChanged;

            comboBoxFilter = new ComboBox() { Location = new Point(140, 30), Size = new Size(110, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            comboBoxFilter.Items.AddRange(new string[] { "Все", "Только активные", "Только выполненные" });
            comboBoxFilter.SelectedIndex = 0;
            comboBoxFilter.SelectedIndexChanged += FilterSortChanged;

            labelSearch = new Label() { Text = "Поиск:", Location = new Point(15, 65), Size = new Size(45, 25) };
            textBoxSearch = new TextBox() { Location = new Point(65, 65), Size = new Size(185, 25) };
            textBoxSearch.TextChanged += TextBoxSearch_TextChanged;

            groupBoxFilterSort.Controls.AddRange(new Control[] { comboBoxSort, comboBoxFilter, labelSearch, textBoxSearch });

            // ListBox
            listBoxTasks = new ListBox() { Location = new Point(430, 12), Size = new Size(450, 640), DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = 20 };
            listBoxTasks.DrawItem += ListBoxTasks_DrawItem;
            listBoxTasks.SelectedIndexChanged += ListBoxTasks_SelectedIndexChanged;

            // Добавляем всё на форму
            this.Controls.AddRange(new Control[] { groupBoxTaskData, groupBoxActions, groupBoxFilterSort, listBoxTasks });
        }

        private void UpdateTaskList()
        {
            var filteredTasks = tasks.AsEnumerable();

            if (comboBoxFilter.SelectedItem != null)
            {
                string filter = comboBoxFilter.SelectedItem.ToString();
                if (filter == "Только активные") filteredTasks = filteredTasks.Where(t => !t.IsCompleted);
                else if (filter == "Только выполненные") filteredTasks = filteredTasks.Where(t => t.IsCompleted);
            }

            if (!string.IsNullOrWhiteSpace(textBoxSearch.Text))
            {
                string search = textBoxSearch.Text.ToLower();
                filteredTasks = filteredTasks.Where(t => t.Title.ToLower().Contains(search) || t.Description.ToLower().Contains(search));
            }

            if (comboBoxSort.SelectedItem != null)
            {
                string sort = comboBoxSort.SelectedItem.ToString();
                if (sort == "По дате") filteredTasks = filteredTasks.OrderBy(t => t.DueDate);
                else if (sort == "По приоритету") filteredTasks = filteredTasks.OrderByDescending(t => t.Priority == "Высокий").ThenBy(t => t.Priority == "Средний");
            }

            listBoxTasks.DataSource = null;
            listBoxTasks.DataSource = filteredTasks.ToList();
            listBoxTasks.Invalidate();
        }

        private void ClearFields()
        {
            textBoxTitle.Clear();
            textBoxDescription.Clear();
            dateTimePickerDueDate.Value = DateTime.Now;
            comboBoxPriority.SelectedIndex = 1;
            checkBoxCompleted.Checked = false;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxTitle.Text))
            {
                MessageBox.Show("Введите название!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            tasks.Add(new Task(nextId++, textBoxTitle.Text, textBoxDescription.Text, dateTimePickerDueDate.Value, comboBoxPriority.Text, checkBoxCompleted.Checked));
            ClearFields();
            UpdateTaskList();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (listBoxTasks.SelectedItem == null)
            {
                MessageBox.Show("Выберите задачу!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Task task = (Task)listBoxTasks.SelectedItem;
            task.Title = textBoxTitle.Text;
            task.Description = textBoxDescription.Text;
            task.DueDate = dateTimePickerDueDate.Value;
            task.Priority = comboBoxPriority.Text;
            task.IsCompleted = checkBoxCompleted.Checked;

            ClearFields();
            UpdateTaskList();
        }

        private void BtnDeleteSelected_Click(object sender, EventArgs e)
        {
            if (listBoxTasks.SelectedItems.Count == 0)
            {
                MessageBox.Show("Выберите задачи!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить {listBoxTasks.SelectedItems.Count} задач?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var selected = listBoxTasks.SelectedItems.Cast<Task>().ToList();
                foreach (var task in selected) tasks.Remove(task);
                ClearFields();
                UpdateTaskList();
            }
        }

        private void BtnClear_Click(object sender, EventArgs e) => ClearFields();

        private void ListBoxTasks_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxTasks.SelectedItem != null)
            {
                Task task = (Task)listBoxTasks.SelectedItem;
                textBoxTitle.Text = task.Title;
                textBoxDescription.Text = task.Description;
                dateTimePickerDueDate.Value = task.DueDate;
                comboBoxPriority.Text = task.Priority;
                checkBoxCompleted.Checked = task.IsCompleted;
            }
        }

        private void FilterSortChanged(object sender, EventArgs e) => UpdateTaskList();
        private void TextBoxSearch_TextChanged(object sender, EventArgs e) => UpdateTaskList();

        private void ListBoxTasks_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            Task task = (Task)listBoxTasks.Items[e.Index];
            e.DrawBackground();
            Color textColor = (!task.IsCompleted && task.DueDate < DateTime.Now.Date) ? Color.Red : Color.Black;
            using (SolidBrush brush = new SolidBrush(textColor))
                e.Graphics.DrawString(task.ToString(), e.Font, brush, e.Bounds);
            e.DrawFocusRectangle();
        }
    }
}