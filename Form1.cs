using Microsoft.EntityFrameworkCore;// Необходимые библиотеки для Entity Framework
using System;// Для Sqlite
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;
using System.Linq;
using System.Windows.Forms;// Для Windows Forms

namespace project_node// Пространство имён
{
    public partial class Form1 : Form// Класс для основной формы Form1
    {
        public static bool buttonWasClicked = false;// Кнопка для переключения языков (русский, английский)
        public static int number_devices_add = 0;// Счётчик для отображения всех довабленных элементов
        public static int number_devices_remove = 0;// Счётчик для отображения всех удалённых элементов

        public Form1()// Конструктор основной формы Form1
        {
            InitializeComponent();// Инициализация всех компанентов
            this.FormBorderStyle = FormBorderStyle.FixedSingle;// Ограничение размера окна
            this.MaximizeBox = false;// Запрет на развёртывание окна на полную 

            using (DeviceData deviceData = new DeviceData())
            {
                //deviceData.Database.EnsureDeleted();// Очистка всех таблиц базы данных
                deviceData.Database.EnsureCreated();// Создание всех таблиц базы данных и создание самой бд

                RefreshDeviceGrid();// Функция для загрузка таблицы из бд в элемент DataGridView
            }
            dataGridView1.Columns["Name"]!.Width = 120;// Выставление ширины необходимых колонок в таблице 
            dataGridView1.Columns["accuracy_class"]!.Width = 65;
            dataGridView1.Columns["SignalType"]!.Width = 65;
            dataGridView1.Columns["Parameter"]!.Width = 85;
            dataGridView1.Columns["Status"]!.Width = 130;
            dataGridView1.Columns["date_last_check"]!.Width = 110;
            dataGridView1.Columns["Units"]!.Width = 85;
            dataGridView1.Columns["ObjectName"]!.Width = 200;

            ClearDetailLabels();// Очистка всех меток деталей при запуске
        }

        public void RefreshDeviceGrid()// Функция для загрузка таблицы из бд в элемент DataGridView
        {
            using (DeviceData context = new DeviceData())
            {
                var deviceList = context.Devices// Создаётся проекция, в которой названия навигационных свойств становятся плоскими строковыми полями
                    .Select(d => new// Добавление поле бд в таблицу
                    {
                        d.Id,                  // Нужны для операций удаления/редактирования
                        d.Name,
                        Manufacturer = d.Manufacture.Name,
                        DeviceType = d.DeviceType.Name,
                        d.accuracy_class,
                        SignalType = d.Signal_Type.Name,
                        Parameter = d.Parameter.Name,
                        Status = d.Status.Name,
                        d.date_introduction,
                        d.date_last_check,
                        ListCheck = d.List_Check.Name,
                        Units = d.Units.Name,
                        ObjectName = d.Objecttt.Name,
                        d.Photo               // массив типа byte[] для отображения картинки
                    })
                    .ToList();// Преобразование в таблицу

                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;// Режим для выделения всей строки целиком по щелчку
                dataGridView1.DataSource = deviceList;// Передача таблицы в элемент DataGridView
                ConfigureDeviceColumns();// Функция для редактирование отображения колонок
            }
        }

        private void ConfigureDeviceColumns()// Функция для редактирование отображения колонок
        {
            // Скрываем Id и Photo – их не нужно показывать в виде текста
            dataGridView1.Columns["Id"]!.Visible = false;
            dataGridView1.Columns["Photo"]!.Visible = false;

            // Русские заголовки по умолчанию
            SetRussianHeaders();

            // Можно оставить универсальный код, который выставляет ширины и т.д., здесь пропущен
        }

        private void SetRussianHeaders()// Функция для изменения заголовков калонок на русском языке
        {
            dataGridView1.Columns["Name"]!.HeaderText = "Наименование";
            dataGridView1.Columns["Manufacturer"]!.HeaderText = "Производитель";
            dataGridView1.Columns["DeviceType"]!.HeaderText = "Тип";
            dataGridView1.Columns["accuracy_class"]!.HeaderText = "Класс точности";
            dataGridView1.Columns["SignalType"]!.HeaderText = "Тип сигнала";
            dataGridView1.Columns["Parameter"]!.HeaderText = "Параметр";
            dataGridView1.Columns["Status"]!.HeaderText = "Статус";
            dataGridView1.Columns["date_introduction"]!.HeaderText = "Дата ввода в эксплуатацию";
            dataGridView1.Columns["date_last_check"]!.HeaderText = "Дата последней проверки";
            dataGridView1.Columns["ListCheck"]!.HeaderText = "Интервал проверки";
            dataGridView1.Columns["Units"]!.HeaderText = "Единицы измерения";
            dataGridView1.Columns["ObjectName"]!.HeaderText = "Объект";
        }

        private void SetEnglishHeaders()// Функция для изменения заголовков колонок на английском языке
        {
            dataGridView1.Columns["Name"]!.HeaderText = "Name";
            dataGridView1.Columns["Manufacturer"]!.HeaderText = "Manufacturer";
            dataGridView1.Columns["DeviceType"]!.HeaderText = "Type";
            dataGridView1.Columns["accuracy_class"]!.HeaderText = "Accuracy class";
            dataGridView1.Columns["SignalType"]!.HeaderText = "Type signal";
            dataGridView1.Columns["Parameter"]!.HeaderText = "Parameter";
            dataGridView1.Columns["Status"]!.HeaderText = "Status";
            dataGridView1.Columns["date_introduction"]!.HeaderText = "Date of commissioning";
            dataGridView1.Columns["date_last_check"]!.HeaderText = "Date of last check";
            dataGridView1.Columns["ListCheck"]!.HeaderText = "Check interval";
            dataGridView1.Columns["Units"]!.HeaderText = "Units of measurement";
            dataGridView1.Columns["ObjectName"]!.HeaderText = "Object";
        }

        private void button1_Click(object sender, EventArgs e)// Функция кнопки Добавление в Form1
        {
            Device device = new Device();// Создание нового прибора
            Form2 add_form = new Form2(device);// Создание новой формы добавления прибора
            if (add_form.ShowDialog() == DialogResult.OK)// Если в форме Form2 нажата кнопка Добавить, то прибор добавляется в таблицу бд
            {
                using (DeviceData context = new DeviceData())
                {
                    context.Devices.Add(device);// Добавление прибора
                    number_devices_add++;// Увеличения счётчика по тому, сколько всего добавлено приборов
                    label3.Text = $"{number_devices_add}";// Вывод сколько всего добавлено приборов
                    context.SaveChanges();// Сохранение записей
                }
                RefreshDeviceGrid();// Обновление отображения колонок
            }
        }

        private void button2_Click(object sender, EventArgs e)// Функция кнопки Удаление в Form1
        {
            if (dataGridView1.SelectedRows.Count == 0)// Если удаляемый прибор не был выбран
            {
                MessageBox.Show(// То выводится сообщение
                    buttonWasClicked ? "Select a device to delete." : "Выберите прибор для удаления.",// В зависимости какой язык выбран
                    "",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            dynamic selectedRow = dataGridView1.SelectedRows[0].DataBoundItem!;// Извлекается Id из анонимного типа, к которому привязана строка
            int deviceId = selectedRow.Id;// Присвоение этого Id

            string message = buttonWasClicked// Вывод сообщения о точности удаления прибора
                ? "Are you sure you want to delete this device?"
                : "Вы уверены, что хотите удалить этот прибор?";
            if (MessageBox.Show(message, "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;// Если при ответе выбирается Нет, то происходит возвращение на главную форму Form1

            using (DeviceData context = new DeviceData())
            {
                var deviceToDelete = context.Devices.Find(deviceId);// Проводится поиск выбранного прибора для удаления
                if (deviceToDelete != null)// Если прибор точно есть для удаления
                {
                    context.Devices.Remove(deviceToDelete);// Удаление прибора
                    number_devices_add--;// Уменьшение счётчика по тому, сколько всего добавлено приборов
                    if (number_devices_add < 0)// Если изначально приборов добавленных было мало и при следующем удалении их станет ещё меньше в отрицательную сторону
                    {
                        number_devices_add = 0;// Присвоение сколько всего добавлено приборов к 0
                    }
                    number_devices_remove++;// Увеличение счётчика по тому, сколько всего удалено приборов
                    label3.Text = $"{number_devices_add}";// Отображение сколько всего добавлено приборов
                    label7.Text = $"{number_devices_remove}";// Отображение сколько всего удалено приборов
                    context.SaveChanges();// Сохранение записей
                    if (pictureBox1.Image != null)// Если фото прибора не было загружено
                    {
                        pictureBox1.Image.Dispose();// Кэш фото очищается
                        pictureBox1.Image = null;// И прибор удаляется с фото
                    }
                }
                RefreshDeviceGrid();// Обновление отображения колонок
            }
        }

        private void button3_Click(object sender, EventArgs e)// Функция кнопки Редактирование в Form1
        {
            if (dataGridView1.SelectedRows.Count == 0)// Если редактируемый прибор не был выбран
            {
                MessageBox.Show(// То выводится сообщение
                    buttonWasClicked ? "Select a device to edit." : "Выберите прибор для редактирования.",// В зависимости какой язык выбран
                    "",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            dynamic selectedRow = dataGridView1.SelectedRows[0].DataBoundItem!;// Извлекается Id из анонимного типа, к которому привязана строка
            int deviceId = selectedRow.Id;// Присвоение этого Id

            Device deviceToEdit;// Создаётся объект для прибора по редактированию
            using (DeviceData context = new DeviceData())
            {
                deviceToEdit = context.Devices.FirstOrDefault(d => d.Id == deviceId)!;// Идёт поиск по нахождению существующего Id с изменяемым Id прибора
                if (deviceToEdit == null)// Если такого прибора не существует
                {
                    MessageBox.Show(// То выводится сообщение
                        buttonWasClicked ? "Device not found." : "Прибор не найден.",// В зависимости какой язык выбран
                        "",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }
            }

            Form2 editForm = new Form2(deviceToEdit);// В Form2 создаётся новое окно для редактирование выбранного прибора
            if (editForm.ShowDialog() == DialogResult.OK)// Если прибор отредактирован и нажата кнопка Добавить
            {
                using (DeviceData context = new DeviceData())
                {
                    context.Devices.Update(deviceToEdit);// То обнавляются данные по прибору
                    context.SaveChanges();// Сохранение записей
                }
                RefreshDeviceGrid();// Обновление отображения колонок
            }
        }

        private void button5_Click(object sender, EventArgs e)// Функция кнопки Информация в Form1
        {
            if (buttonWasClicked)// Если кнопка EN нажата в Form1, то выводится сообщение о версии программы на английском языке
            {
                MessageBox.Show("                  Information about programm\n\n    Version: ver.1.0\n    Name: 'Node'\n    Language: english\n    " +
                "Purpose: Registration, control,\n    storage of automatic measuring instruments\n\n    Developer: ingwar888\n    Website: ingwar.ru\n    Mail: gfudysbbwj@yandex.ru\n    GitHub: https://github.com/ingwar888",
                    " ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else// Если кнопка Ru нажата в Form1, то выводится сообщение о версии программы на русском языке
            {
                MessageBox.Show("                    Информация о программе\n\n    Версия: ver.1.0\n    Наименование: 'Узел'\n    Язык: русский\n    " +
                    "Назначение: Регистрация, контроль,\n    хранение измерительных приборов автоматики\n\n    Разработчик: ingwar888\n    WEB-сайт: ingwar.ru\n    Почта: gfudysbbwj@yandex.ru\n    GitHub: https://github.com/ingwar888",
                        " ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void button4_Click_1(object sender, EventArgs e)// Функция по переключению на английский язык
        {
            buttonWasClicked = true;// Если кнопка EN нажата в Form1
            Text = "Node";
            label1.Text = "List Devices";
            label4.Text = "Statistics";
            label5.Text = "Total added :";
            label6.Text = "Total deleted :";
            button1.Text = "Addition";
            button2.Text = "Removal";
            button3.Text = "Editing";
            button5.Text = "Information";
            SetEnglishHeaders();// Выставление заголовков колонок на английский язык
        }

        private void button6_Click(object sender, EventArgs e)// Функция по переключению на русский язык
        {
            buttonWasClicked = false;// Если кнопка RU нажата в Form1
            Text = "Узел";
            label1.Text = "Список приборов";
            label4.Text = "Статистика";
            label5.Text = "Всего добавлено :";
            label6.Text = "Всего удалено :";
            button1.Text = "Добавление";
            button2.Text = "Удаление";
            button3.Text = "Редактирование";
            button5.Text = "Информация";
            SetRussianHeaders();// Выставление заголовков колонок на русский язык
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)// Функция по отображении фото прибора и его деталей в Form1
        {
            if (dataGridView1.SelectedRows.Count > 0)// Если бы ли выбрана хоть одна строка в таблице
            {
                var photodata = dataGridView1.SelectedRows[0].Cells["Photo"].Value;// Вызов записи в колонке Фото
                var bytes = photodata as byte[];// Преобразование переменной в массив byte
                if (bytes != null && bytes.Length > 0)// Если массив byte не пустой и в нём есть запись
                {
                    using (MemoryStream ms = new MemoryStream(bytes))
                    {
                        pictureBox1.Image = Image.FromStream(ms);// То в элементе pictureBox отображается фото прибора
                    }
                }
                else// В противном случае, если фото для прибора нет в таблице, то оно не отображается
                {
                    if (pictureBox1.Image != null)
                    {
                        pictureBox1.Image.Dispose();// Кэш фото очищается
                        pictureBox1.Image = null;
                    }
                }
                dynamic selectedRow = dataGridView1.SelectedRows[0].DataBoundItem!;// Заполняются метки значениями из выбранной строки
                UpdateDetailLabels(selectedRow);// Обновление меток по прибору
            }
            else
            {
                if (pictureBox1.Image != null)// В противном случае, если фото для прибора нет в таблице, то оно не отображается
                {
                    pictureBox1.Image.Dispose();// Кэш фото очищается
                    pictureBox1.Image = null;
                }
                ClearDetailLabels();// Очищаются все метки детального просмотра
            }
        }

        private void UpdateDetailLabels(dynamic row)// Функция по отображению данных выбранного прибора в метках формы Form1
        {
            // Преобразуются все значения в строки; null заменяются пустой строкой
            label2.Text = row.Name?.ToString() ?? "";
            label8.Text = row.Manufacturer?.ToString() ?? "";
            label9.Text = row.DeviceType?.ToString() ?? "";
            label10.Text = row.accuracy_class?.ToString() ?? "";

            label11.Text = row.SignalType?.ToString() ?? "";
            label12.Text = row.Parameter?.ToString() ?? "";
            label13.Text = row.Status?.ToString() ?? "";
            label14.Text = row.date_introduction?.ToString() ?? "";

            label15.Text = row.date_last_check?.ToString() ?? "";
            label16.Text = row.ListCheck?.ToString() ?? "";
            label17.Text = row.Units?.ToString() ?? "";
            label18.Text = row.ObjectName?.ToString() ?? "";
        }

        private void ClearDetailLabels()// Функция по очищению всех меток детального просмотра
        {
            label2.Text = label8.Text = label9.Text = label10.Text = "";
            label11.Text = label12.Text = label13.Text = label14.Text = "";
            label15.Text = label16.Text = label17.Text = label18.Text = "";
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}
