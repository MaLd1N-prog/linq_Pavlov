using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LINQ_pavl
{
    public partial class Form1 : Form
    {
        private List<Department> departments;
        private List<Employ> employees;
        public Form1()
        {

            InitializeComponent();
            InitializeData();
            
        }
        private void InitializeData()
        {
      
            departments = new List<Department>()
            {
                new Department { Name = "Отдел закупок", Reg = "Германия" },
                new Department { Name = "Отдел продаж", Reg = "Испания" },
                new Department { Name = "Отдел маркетинга", Reg = "Испания" }
            };

            employees = new List<Employ>()
            {
                new Employ { Name = "Иванов", Department = "Отдел закупок" },
                new Employ { Name = "Петров", Department = "Отдел закупок" },
                new Employ { Name = "Сидоров", Department = "Отдел продаж" },
                new Employ { Name = "Лямин", Department = "Отдел продаж" },
                new Employ { Name = "Сидоренко", Department = "Отдел маркетинга" },
                new Employ { Name = "Кривоносов", Department = "Отдел продаж" }
            };
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = txtFilePath.Text;

                if (!File.Exists(filePath))
                {
                    MessageBox.Show("Файл не найден! Укажите правильный путь к файлу.",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

          
                string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
                var people = new List<Person>();

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    string[] parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                    if (parts.Length >= 5)
                    {
                        people.Add(new Person
                        {
                            LastName = parts[0],
                            FirstName = parts[1],
                            Patronymic = parts[2],
                            Age = int.Parse(parts[3]),
                            Weight = int.Parse(parts[4])
                        });
                    }
                }

                // LINQ запрос: люди младше 40 лет
                var youngPeople = people.Where(p => p.Age < 40).ToList();

                listBoxResults.Items.Clear();
                listBoxResults.Items.Add("=== ЛЮДИ МЛАДШЕ 40 ЛЕТ ===");
                listBoxResults.Items.Add("");

                if (youngPeople.Any())
                {
                    foreach (var person in youngPeople)
                    {
                        listBoxResults.Items.Add($"{person.FullName}");
                        listBoxResults.Items.Add($"  Возраст: {person.Age} лет, Вес: {person.Weight} кг");
                        listBoxResults.Items.Add("");
                    }

                    lblCount.Text = $"Найдено: {youngPeople.Count} чел.";
                }
                else
                {
                    listBoxResults.Items.Add("Люди младше 40 лет не найдены.");
                    lblCount.Text = "Найдено: 0 чел.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void listBoxResults_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblCount_Click(object sender, EventArgs e)
        {

        }

        private void txtFilePath_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnTask2A_Click(object sender, EventArgs e)
        {
            var employeeWithDept = from employee in employees
                                   join department in departments on employee.Department equals department.Name
                                   select new { Employee = employee, Department = department };

            var groupedByDepartment = from item in employeeWithDept
                                      group item by item.Department.Name into deptGroup
                                      select new
                                      {
                                          DepartmentName = deptGroup.Key,
                                          Employees = deptGroup.Select(x => x.Employee),
                                          Region = deptGroup.First().Department.Reg
                                      };

            listBoxResults.Items.Clear();
            listBoxResults.Items.Add("=== ГРУППИРОВКА ПО ОТДЕЛАМ ===");
            listBoxResults.Items.Add("");

            foreach (var group in groupedByDepartment.OrderBy(g => g.DepartmentName))
            {
                listBoxResults.Items.Add($"{group.DepartmentName} (Регион: {group.Region}):");

               
                foreach (var employee in group.Employees.OrderBy(emp => emp.Name))
                {
                    listBoxResults.Items.Add($"   {employee.Name}");
                }
                listBoxResults.Items.Add("");
            }

            int totalEmployees = employees.Count;
            lblCount.Text = $"Всего сотрудников: {totalEmployees}";
        }

        private void btnTask2B_Click(object sender, EventArgs e)
        {
            var employeesFromIRegion = from employee in employees
                                       join department in departments on employee.Department equals department.Name
                                       where department.Reg.StartsWith("И", StringComparison.OrdinalIgnoreCase)
                                       orderby employee.Name
                                       select new
                                       {
                                           employee.Name,
                                           employee.Department,
                                           department.Reg
                                       };

            listBoxResults.Items.Clear();
            listBoxResults.Items.Add("=== СОТРУДНИКИ ИЗ РЕГИОНОВ НА 'И' (Испания) ===");
            listBoxResults.Items.Add("");

            var employeesList = employeesFromIRegion.ToList();

            if (employeesList.Any())
            {
                foreach (var item in employeesList)
                {
                    listBoxResults.Items.Add($" {item.Name}");
                    listBoxResults.Items.Add($"   Отдел: {item.Department}");
                    listBoxResults.Items.Add($"   Регион: {item.Reg}");
                    listBoxResults.Items.Add("");
                }

                lblCount.Text = $"Найдено: {employeesList.Count} чел.";
            }
            else
            {
                listBoxResults.Items.Add("Сотрудники не найдены.");
                lblCount.Text = "Найдено: 0 чел.";
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                openFileDialog.FilterIndex = 1;
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    txtFilePath.Text = openFileDialog.FileName;
                }
            }
        }
    }
}
