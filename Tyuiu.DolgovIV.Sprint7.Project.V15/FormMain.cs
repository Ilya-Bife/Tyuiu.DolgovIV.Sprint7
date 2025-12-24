using Tyuiu.DolgovIV.Sprint7.Project.V15.Lib;

namespace Tyuiu.DolgovIV.Sprint7.Project.V15
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            openFileDialogContracts.Filter = "Значения, разделённые запятыми(*.csv)|*.csv|Все файлы(*.*)|*.*";
            openFileDialogStaff.Filter = "Значения, разделённые запятыми(*.csv)|*.csv|Все файлы(*.*)|*.*";
        }

        private DataService ds = new DataService();
        private string openFilePathContracts;
        private string openFilePathStaff;

        private void buttonAddFileContracts_Click(object sender, EventArgs e)
        {
            try
            {
                openFileDialogContracts.ShowDialog();
                openFilePathContracts = openFileDialogContracts.FileName;

                string[,] rawData = ds.LoadFromFileData(openFilePathContracts);
                dataGridViewContracts.Rows.Clear();

                for (int i = 0; i < rawData.GetLength(0); i++)
                {
                    string[] row = new string[rawData.GetLength(1)];
                    for (int j = 0; j < row.Length; j++)
                    {
                        row[j] = rawData[i, j];
                    }
                    dataGridViewContracts.Rows.Add(row);
                }

                MessageBox.Show("Данные договоров успешно загружены!", "Выполнено", MessageBoxButtons.OK, MessageBoxIcon.Information);

                UpdateStatistics();
                UpdateCharts();

                buttonSaveFileContracts.Enabled = true;
                buttonAddRowContracts.Enabled = true;
                buttonDelRowContracts.Enabled = true;
                buttonEditRowContracts.Enabled = true;
            }
            catch
            {
                MessageBox.Show("Ошибка при загрузке файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSaveFileContracts_Click(object sender, EventArgs e)
        {
            try
            {
                saveFileDialogContracts.FileName = "Contracts.csv";

                if (saveFileDialogContracts.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                string path = saveFileDialogContracts.FileName;
                File.WriteAllText(path, "");

                int rows = dataGridViewContracts.RowCount;
                int columns = dataGridViewContracts.ColumnCount;

                for (int i = 0; i < rows; i++)
                {
                    if (dataGridViewContracts.Rows[i].IsNewRow)
                        continue;

                    string str = "";
                    for (int j = 0; j < columns; j++)
                    {
                        var cellValue = dataGridViewContracts.Rows[i].Cells[j].Value;
                        string cellStr = cellValue?.ToString() ?? "";

                        if (j == columns - 1)
                        {
                            str += cellStr;
                        }

                        else
                        {
                            str += cellStr + ";";
                        }
                    }
                    File.AppendAllText(path, str + "\r\n", System.Text.Encoding.UTF8);
                }

                MessageBox.Show("Данные успешно сохранены", "Выполнено", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show("Ошибка при сохранении файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonAddRowContracts_Click(object sender, EventArgs e)
        {
            try
            {
                int newRowIndex = dataGridViewContracts.Rows.Add();

                if (newRowIndex >= 0)
                {
                    dataGridViewContracts.FirstDisplayedScrollingRowIndex = newRowIndex;
                    dataGridViewContracts.ClearSelection();
                    dataGridViewContracts.Rows[newRowIndex].Selected = true;
                }
                UpdateStatistics();
                UpdateCharts();
            }
            catch
            {
                MessageBox.Show("Ошибка при добавлении новой строки", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonEditRowContracts_Click(object sender, EventArgs e)
        {
            if (dataGridViewContracts.ReadOnly)
            {
                dataGridViewContracts.ReadOnly = false;
                MessageBox.Show("Режим редактирования включён.\nКликните по ячейке для изменения данных.", "Редактирование", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                dataGridViewContracts.ReadOnly = true;
                MessageBox.Show("Режим редактирования выключен.\nИзменения можно сохранить с помощью кнопки «Сохранить файл».", "Редактирование", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonDelRowContracts_Click(object sender, EventArgs e)
        {
            dataGridViewContracts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            if (dataGridViewContracts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите строку для удаления", "Выбор", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить выбранные строки?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                List<int> rowsToDelete = new List<int>();
                foreach (DataGridViewRow selectedRow in dataGridViewContracts.SelectedRows)
                {
                    rowsToDelete.Add(selectedRow.Index);
                }

                for (int i = rowsToDelete.Count - 1; i >= 0; i--)
                {
                    dataGridViewContracts.Rows.RemoveAt(rowsToDelete[i]);
                }

                dataGridViewContracts.ClearSelection();
                MessageBox.Show("Строка успешно удалена", "Выполнено", MessageBoxButtons.OK, MessageBoxIcon.Information);

                UpdateStatistics();
                UpdateCharts();
            }
            catch
            {
                MessageBox.Show("Ошибка удаления строки", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void buttonAddFileStaff_Click(object sender, EventArgs e)
        {
            try
            {
                openFileDialogStaff.ShowDialog();
                openFilePathStaff = openFileDialogStaff.FileName;

                string[,] rawData = ds.LoadFromFileData(openFilePathStaff);
                dataGridViewStaff.Rows.Clear();

                for (int i = 0; i < rawData.GetLength(0); i++)
                {
                    string[] row = new string[rawData.GetLength(1)];
                    for (int j = 0; j < row.Length; j++)
                    {
                        row[j] = rawData[i, j];
                    }
                    dataGridViewStaff.Rows.Add(row);
                }

                MessageBox.Show("Данные сотрудников успешно загружены", "Выполнено", MessageBoxButtons.OK, MessageBoxIcon.Information);

                UpdateStatistics();
                UpdateCharts();

                buttonSaveFileStaff.Enabled = true;
                buttonAddRowStaff.Enabled = true;
                buttonDelRowStaff.Enabled = true;
                buttonEditRowStaff.Enabled = true;
            }
            catch
            {
                MessageBox.Show("Ошибка при загрузке файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }











        private void buttonSaveFileStaff_Click(object sender, EventArgs e)
        {
            try
            {
                saveFileDialogStaff.FileName = "Staff.csv";

                if (saveFileDialogStaff.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                string path = saveFileDialogStaff.FileName;
                File.WriteAllText(path, "");

                int rows = dataGridViewStaff.RowCount;
                int columns = dataGridViewStaff.ColumnCount;

                for (int i = 0; i < rows; i++)
                {
                    if (dataGridViewStaff.Rows[i].IsNewRow)
                        continue;

                    string str = "";
                    for (int j = 0; j < columns; j++)
                    {
                        var cellValue = dataGridViewStaff.Rows[i].Cells[j].Value;
                        string cellStr = cellValue?.ToString() ?? "";

                        if (j == columns - 1)
                        {
                            str += cellStr;
                        }

                        else
                        {
                            str += cellStr + ";";
                        }
                    }
                    File.AppendAllText(path, str + "\r\n", System.Text.Encoding.UTF8);
                }

                MessageBox.Show("Данные успешно сохранены", "Выполнено", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show("Ошибка при сохранении файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonAddRowStaff_Click(object sender, EventArgs e)
        {
            try
            {
                int newRowIndex = dataGridViewStaff.Rows.Add();

                if (newRowIndex >= 0)
                {
                    dataGridViewStaff.FirstDisplayedScrollingRowIndex = newRowIndex;
                    dataGridViewStaff.ClearSelection();
                    dataGridViewStaff.Rows[newRowIndex].Selected = true;
                }
                UpdateStatistics();
                UpdateCharts();
            }
            catch
            {
                MessageBox.Show("Ошибка при добавлении новой строки", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonEditRowStaff_Click(object sender, EventArgs e)
        {
            if (dataGridViewStaff.ReadOnly)
            {
                dataGridViewStaff.ReadOnly = false;
                MessageBox.Show("Режим редактирования включён.\nКликните по ячейке для изменения данных.", "Редактирование", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                dataGridViewStaff.ReadOnly = true;
                MessageBox.Show("Режим редактирования выключен.\nИзменения можно сохранить с помощью кнопки «Сохранить файл».", "Редактирование", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonDelRowStaff_Click(object sender, EventArgs e)
        {
            dataGridViewStaff.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            if (dataGridViewStaff.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите строку для удаления", "Выбор", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить выбранные строки?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                List<int> rowsToDelete = new List<int>();
                foreach (DataGridViewRow selectedRow in dataGridViewStaff.SelectedRows)
                {
                    rowsToDelete.Add(selectedRow.Index);
                }

                for (int i = rowsToDelete.Count - 1; i >= 0; i--)
                {
                    dataGridViewStaff.Rows.RemoveAt(rowsToDelete[i]);
                }

                dataGridViewStaff.ClearSelection();
                MessageBox.Show("Строка успешно удалена", "Выполнено", MessageBoxButtons.OK, MessageBoxIcon.Information);

                UpdateStatistics();
                UpdateCharts();
            }
            catch
            {
                MessageBox.Show("Ошибка удаления строки", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        











        private void UpdateStatistics()
        {
            if (dataGridViewContracts.Rows.Count > 0)
            {
                int totalContracts = 0;
                double totalSum = 0;
                double maxSum = 0;
                double minSum = double.MaxValue;

                foreach (DataGridViewRow row in dataGridViewContracts.Rows)
                {
                    if (row.IsNewRow)
                    {
                        continue;
                    }

                    totalContracts++;

                    if (row.Cells[4].Value != null && double.TryParse(row.Cells[4].Value.ToString(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double sum))
                    {
                        totalSum += sum;
                        if (sum > maxSum)
                        {
                            maxSum = sum;
                        }

                        if (sum < minSum)
                        {
                            minSum = sum;
                        }
                    }
                }

                double avgSum = totalContracts > 0 ? totalSum / totalContracts : 0;

                labelTotalContracts.Text = $"Всего договоров: {totalContracts}";
                labelTotalSum.Text = $"Общая сумма: {totalSum:F2} руб.";
                labelAvgSum.Text = $"Средняя сумма: {avgSum:F2} руб.";
                labelMaxSum.Text = $"Максимальная сумма: {(maxSum > 0 ? maxSum.ToString("F2") : "0")} руб.";
                labelMinSum.Text = $"Минимальная сумма: {(minSum < double.MaxValue ? minSum.ToString("F2") : "0")} руб.";
            }
            else
            {
                labelTotalContracts.Text = "Всего договоров: 0";
                labelTotalSum.Text = "Общая сумма: 0 руб.";
                labelAvgSum.Text = "Средняя сумма: 0 руб.";
                labelMaxSum.Text = "Максимальная сумма: 0 руб.";
                labelMinSum.Text = "Минимальная сумма: 0 руб.";
            }

            if (dataGridViewStaff.Rows.Count > 0)
            {
                int totalEmployees = 0;
                double totalSalary = 0;
                double maxSalary = 0;
                double minSalary = double.MaxValue;

                foreach (DataGridViewRow row in dataGridViewStaff.Rows)
                {
                    if (row.IsNewRow) continue;
                    totalEmployees++;

                    if (row.Cells[5].Value != null &&
                        double.TryParse(row.Cells[5].Value.ToString(),
                        System.Globalization.NumberStyles.Float,
                        System.Globalization.CultureInfo.InvariantCulture,
                        out double salary))
                    {
                        totalSalary += salary;
                        if (salary > maxSalary) maxSalary = salary;
                        if (salary < minSalary) minSalary = salary;
                    }
                }

                double avgSalary = totalEmployees > 0 ? totalSalary / totalEmployees : 0;

                labelTotalStaff.Text = $"Всего сотрудников: {totalEmployees}";
                labelAvgSalary.Text = $"Средний оклад: {avgSalary:F2} руб.";
                labelMaxSalary.Text = $"Максимальный оклад: {(maxSalary > 0 ? maxSalary.ToString("F2") : "0")} руб.";
                labelMinSalary.Text = $"Минимальный оклад: {(minSalary < double.MaxValue ? minSalary.ToString("F2") : "0")} руб.";
            }
            else
            {
                labelTotalStaff.Text = "Всего сотрудников: 0";
                labelAvgSalary.Text = "Средний оклад: 0 руб.";
                labelMaxSalary.Text = "Максимальный оклад: 0 руб.";
                labelMinSalary.Text = "Минимальный оклад: 0 руб.";
            }
        }

        private void UpdateCharts()
        {
            UpdateContractTypesChart();
            UpdateSalaryChart();
        }

        private void UpdateContractTypesChart()
        {
            chartContractTypes.Series.Clear();
            chartContractTypes.Titles.Clear();

            var series = new System.Windows.Forms.DataVisualization.Charting.Series
            {
                Name = "Типы договоров",
                ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie
            };
            chartContractTypes.Series.Add(series);

            var contractTypes = new Dictionary<string, int>();

            foreach (DataGridViewRow row in dataGridViewContracts.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                string type = row.Cells[6]?.Value?.ToString() ?? "Не указан";

                if (!contractTypes.ContainsKey(type))
                {
                    contractTypes[type] = 0;
                }
                contractTypes[type]++;
            }

            foreach (var kvp in contractTypes)
            {
                if (kvp.Value > 0)
                {
                    series.Points.AddXY(kvp.Key, kvp.Value);
                }
            }
        }

        private void UpdateSalaryChart()
        {
            chartSalary.Series.Clear();
            chartSalary.Titles.Clear();

            var series = new System.Windows.Forms.DataVisualization.Charting.Series
            {
                Name = "Должности",
                ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie
            };
            chartSalary.Series.Add(series);

            var staffSalary = new Dictionary<string, int>();

            foreach (DataGridViewRow row in dataGridViewStaff.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                string salary = row.Cells[4]?.Value?.ToString() ?? "Не указан";

                if (!staffSalary.ContainsKey(salary))
                {
                    staffSalary[salary] = 0;
                }
                staffSalary[salary]++;
            }

            foreach (var kvp in staffSalary)
            {
                if (kvp.Value > 0)
                {
                    series.Points.AddXY(kvp.Key, kvp.Value);
                }
            }
        }

        private void ToolStripMenuItemHelp_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }

        private void ToolStripMenuItemCertificate_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Руководство пользователя:\n\n" +
                "1. Загрузите файлы\n" +
                "2. Для редактирования данных нажмите кнопку 'Редактировать'\n" +
                "3. Для сохранения изменений нажмите 'Сохранить файл'\n" +
                "**Статистика обновляется автоматически при загрузке файла**",
                "Руководство пользователя", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void FormMain_Load(object sender, EventArgs e)
        {
            textBoxSearchContracts.Text = "";
            textBoxSearchStaff.Text = "";

            dataGridViewContracts.Columns.Add("Code", "Шифр договора");
            dataGridViewContracts.Columns.Add("Organization", "Организация");
            dataGridViewContracts.Columns.Add("WorkStarts", "Дата начала работы");
            dataGridViewContracts.Columns.Add("WorkEnds", "Дата окончания работы");
            dataGridViewContracts.Columns.Add("ContractsSum", "Сумма договора");
            dataGridViewContracts.Columns.Add("Notes", "Примечания");
            dataGridViewContracts.Columns.Add("ContractType", "Вид договора");

            dataGridViewStaff.Columns.Add("Code", "Номер сотрудника");
            dataGridViewStaff.Columns.Add("Surname", "ФИО");
            dataGridViewStaff.Columns.Add("Adress", "Адрес");
            dataGridViewStaff.Columns.Add("PhoneNumber", "Телефонный номер");
            dataGridViewStaff.Columns.Add("Rank", "Должность");
            dataGridViewStaff.Columns.Add("Salary", "Оклад сотрудника");
            dataGridViewStaff.Columns.Add("WorkStarts", "Начало работы сотрудника");
            dataGridViewStaff.Columns.Add("WorkEnds", "Окончание работы сотрудника");
        }

        private void buttonSearchContracts_Click(object sender, EventArgs e)
        {
            string searchText = textBoxSearchContracts.Text.ToLower();

            foreach (DataGridViewRow row in dataGridViewContracts.Rows)
            {
                bool visible = false;

                if (!row.IsNewRow)
                {
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        if (cell.Value != null && cell.Value.ToString().ToLower().Contains(searchText))
                        {
                            visible = true;
                            break;
                        }
                    }
                    row.Visible = visible || string.IsNullOrEmpty(searchText);
                }

                
            }
        }

        private void buttonSearchStaff_Click(object sender, EventArgs e)
        {
            string searchText = textBoxSearchStaff.Text.ToLower();

            foreach (DataGridViewRow row in dataGridViewStaff.Rows)
            {
                bool visible = false;

                if (!row.IsNewRow)
                {
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        if (cell.Value != null && cell.Value.ToString().ToLower().Contains(searchText))
                        {
                            visible = true;
                            break;
                        }
                    }
                    row.Visible = visible || string.IsNullOrEmpty(searchText);
                }


            }
        }

        private void buttonRefreshContracts_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(openFilePathContracts))
            {
                buttonAddFileContracts_Click(sender, e);
            }
        }

        private void buttonRefreshStaff_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(openFilePathStaff))
            {
                buttonAddFileStaff_Click(sender, e);
            }
        }

        private void dataGridViewContracts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void menuStripMain_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void toolTipMain_Popup(object sender, PopupEventArgs e)
        {

        }
    }
}
