using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;// Для Windows Forms

namespace project_node// Пространство имён
{
    public partial class Form2 : Form// Класс для формы по добавлению прибора
    {
        Device device;// Создание нового прибора
        public string message_name = "";
        public string error = "";
        public Form2(Device _device)// Конструктор с параметрами для инициализации прибора
        {
            InitializeComponent();// Инициализация всех компанентов

            // Создание списков связанных таблиц для прибора
            List<Manufacture> Manufactures = null;// Производители
            List<DeviceType> DeviceTypes = null;// Типы прибора
            List<Signal_Type> Signal_Types = null;// Типы сигналов прибора
            List<Parameter> Parameters = null;// Измеряемый параметр
            List<Status> Statuss = null;// Статус готовности прибора
            List<List_Check> List_Checks = null;// Интервалы проверок прибора
            List<Units> Unitss = null;// Единицы измерения
            List<Objecttt> Objecttts = null;// Объекты, на которых находится прибор
            using (DeviceData data = new DeviceData())
            {
                // Выбор записей из таблиц бд для заполнения данных по прибору
                Manufactures = (from manuf in data.Manufactures select manuf).ToList<Manufacture>();
                DeviceTypes = (from typ in data.DeviceTypes select typ).ToList<DeviceType>();
                Signal_Types = (from sig in data.Signal_Types select sig).ToList<Signal_Type>();
                Parameters = (from par in data.Parameters select par).ToList<Parameter>();
                Statuss = (from sta in data.Statuss select sta).ToList<Status>();
                List_Checks = (from interv in data.List_Checks select interv).ToList<List_Check>();
                Unitss = (from uni in data.Unitss select uni).ToList<Units>();
                Objecttts = (from ob in data.Objecttts select ob).ToList<Objecttt>();
            }

            comboBox1.DataSource = DeviceTypes;// Передача в элемент comboBox данных из таблицы для заполнения сведений 
            comboBox1.DisplayMember = "Name";// Отображение имени записи
            comboBox1.ValueMember = "Id";// Присвоение по Id
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;

            comboBox2.DataSource = Signal_Types;// Передача в элемент comboBox данных из таблицы для заполнения сведений 
            comboBox2.DisplayMember = "Name";// Отображение имени записи
            comboBox2.ValueMember = "Id";// Присвоение по Id
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;

            comboBox3.DataSource = Parameters;// Передача в элемент comboBox данных из таблицы для заполнения сведений 
            comboBox3.DisplayMember = "Name";// Отображение имени записи
            comboBox3.ValueMember = "Id";// Присвоение по Id
            comboBox3.DropDownStyle = ComboBoxStyle.DropDownList;

            comboBox4.DataSource = Statuss;
            comboBox4.DisplayMember = "Name";
            comboBox4.ValueMember = "Id";
            comboBox4.DropDownStyle = ComboBoxStyle.DropDownList;

            comboBox5.DataSource = List_Checks;
            comboBox5.DisplayMember = "Name";
            comboBox5.ValueMember = "Id";
            comboBox5.DropDownStyle = ComboBoxStyle.DropDownList;

            comboBox6.DataSource = Unitss;
            comboBox6.DisplayMember = "Name";
            comboBox6.ValueMember = "Id";
            comboBox6.DropDownStyle = ComboBoxStyle.DropDownList;

            comboBox7.DataSource = Objecttts;
            comboBox7.DisplayMember = "Name";
            comboBox7.ValueMember = "Id";
            comboBox7.DropDownStyle = ComboBoxStyle.DropDownList;

            comboBox8.DataSource = Manufactures;
            comboBox8.DisplayMember = "Name";
            comboBox8.ValueMember = "Id";
            comboBox8.DropDownStyle = ComboBoxStyle.DropDownList;

            this.FormBorderStyle = FormBorderStyle.FixedSingle;// Ограничение размера окна
            this.MaximizeBox = false;// Запрет на развёртывание окна на полную 
            this.device = _device;// Присвоение прибора 

            if (device.Id != 0) // Редактирование существующего прибора по Id
            {
                this.Text = "Редактирование";
                button1.Text = "Сохранить";
                textBox1.Text = device.Name;
                comboBox8.SelectedValue = device.ManufactureId;
                comboBox1.SelectedValue = device.DeviceTypeId;
                maskedTextBox3.Text = device.accuracy_class.ToString();
                comboBox2.SelectedValue = device.Signal_TypeId;
                comboBox3.SelectedValue = device.ParameterId;
                comboBox4.SelectedValue = device.StatusId;
                maskedTextBox1.Text = device.date_introduction;
                maskedTextBox2.Text = device.date_last_check;
                comboBox5.SelectedValue = device.List_CheckId;
                comboBox6.SelectedValue = device.UnitsId;
                comboBox7.SelectedValue = device.ObjectttId;
                if (device.Photo != null && device.Photo.Length > 0)// Если для прибора присутствует фото 
                {
                    using (MemoryStream ms = new MemoryStream(device.Photo))
                    {
                        pictureBox1.Image = Image.FromStream(ms);// Добавление этого фото
                    }
                }
            }
            else
            {
                this.Text = "Добавление";
                button1.Text = "Добавить";
            }
            maskedTextBox1.SelectionStart = 0; maskedTextBox1.SelectionLength = 0;// Для данных элементов устанавливается действие по щелчку и перемещению в начало заполнения в элементе

            if (Form1.buttonWasClicked)// Если кнопка EN нажата в Form1
            {
                // То текстовые названия отображаются на английском языке
                label1.Text = "Device information";
                label2.Text = "Name";
                label3.Text = "Manufacturer";
                label4.Text = "Type";
                label5.Text = "Accuracy class";
                label6.Text = "Signal_Type";
                label7.Text = "Measured parameter";
                label8.Text = "Units of measurement";
                label9.Text = "Status";
                label10.Text = "Date of commissioning";
                label11.Text = "Date of last check";
                label12.Text = "Check interval";
                label13.Text = "Object";
                label14.Text = "Photo";
                button1.Text = "Add";
                button2.Text = "Cancel";
                button3.Text = "Download";
                message_name = "Please, input name of device!";
                error = "Error";
            }
            if (!Form1.buttonWasClicked)
            {
                message_name = "Пожалуйста, введите имя прибора!";
                error = "Ошибка";
            }
        }

        private void button2_Click(object sender, EventArgs e)// Функция по кнопке Отмена
        {
            DialogResult = DialogResult.Cancel;// Если нажата эта кнопка, то идёт переход в Form1 
            this.Close();// Окно закрывается
        }

        public void button1_Click(object sender, EventArgs e)// Функция по кнопке Добавление
        {
            // Происходят записи из элементов, в которые были введены данные
            device.Name = textBox1.Text;
            device.ManufactureId = (int)comboBox8.SelectedValue!;
            device.DeviceTypeId = (int)comboBox1.SelectedValue!;
            device.accuracy_class = maskedTextBox3.Text;
            device.Signal_TypeId = (int)comboBox2.SelectedValue!;
            device.ParameterId = (int)comboBox3.SelectedValue!;
            device.StatusId = (int)comboBox4.SelectedValue!;
            device.date_introduction = maskedTextBox1.Text;
            device.date_last_check = maskedTextBox2.Text;
            device.List_CheckId = (int)comboBox5.SelectedValue!;
            device.UnitsId = (int)comboBox6.SelectedValue!;
            device.ObjectttId = (int)comboBox7.SelectedValue!;

            if (textBox1.Text=="")
            {
                    MessageBox.Show(// То выводится сообщение
                    message_name,
                    error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            DialogResult = DialogResult.OK;// Кнопка ОК нажата
            this.Close();// Окно закрывается
        }

        private void maskedTextBox1_MouseClick(object sender, MouseEventArgs e)
        {
            maskedTextBox1.SelectionStart = 0;
            maskedTextBox1.SelectionLength = 0;
        }

        private void maskedTextBox2_Click(object sender, EventArgs e)
        {
            maskedTextBox2.SelectionStart = 0;
            maskedTextBox2.SelectionLength = 0;
        }

        private void maskedTextBox1_Click(object sender, EventArgs e)
        {
            maskedTextBox1.SelectionStart = 0;
            maskedTextBox1.SelectionLength = 0;
        }

        private void button3_Click(object sender, EventArgs e)// Функция по кнопке Загрузить
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();// Открытие окна в Windows для выбора фотографии 
            openFileDialog.Filter = "Image Files(*.jpg; *.jpeg; *.gif; *.bmp; *.png)|*.jpg; *.jpeg; *.gif; *.bmp; *.png";// Фильтрация по формату файла
            if (openFileDialog.ShowDialog() == DialogResult.OK)// Если нажата кнопка Добавить
            {
                byte[] bytes = File.ReadAllBytes(openFileDialog.FileName);// Идёт считывание массива byte для хранения фотографии прибора
                device.Photo = bytes;// Присвоение фото
                using (MemoryStream ms = new MemoryStream(bytes))
                {
                    pictureBox1.Image = Image.FromStream(ms);// Отображение в элементе pictureBox
                }
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void maskedTextBox3_Click(object sender, EventArgs e)
        {
            maskedTextBox3.SelectionStart = 0;
            maskedTextBox3.SelectionLength = 0;
        }
    }
}