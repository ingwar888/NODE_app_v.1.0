using Microsoft.EntityFrameworkCore;// Необходимые библиотеки для Entity Framework
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project_node// Пространство имён
{
    class DeviceData : DbContext// Основной класс для обозначения параметра приборов, наследуемый от класса DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)// Метод по использованию СУБД Sqlite и созданию бд по приборам
        {
            optionsBuilder.UseSqlite("Data Source=devices.db");
        }
        // Создание таблиц класса 
        public DbSet<Device> Devices { get; set; }
        public DbSet<Manufacture> Manufactures { get; set; }
        public DbSet<DeviceType> DeviceTypes { get; set; }
        public DbSet<Signal_Type> Signal_Types { get; set; }
        public DbSet<Parameter> Parameters { get; set; }
        public DbSet<Status> Statuss { get; set; }
        public DbSet<List_Check> List_Checks { get; set; }
        public DbSet<Units> Unitss { get; set; }
        public DbSet<Objecttt> Objecttts { get; set; }
    }

    public class Device// Основной класс для обозначения параметра приборов
    {
        public Device() { }// Конструктор по умолчанию
        public Device(string NAME, int MAN_ID, int TYP_ID, string ACC_CLASS, int SIG_ID, int PAR_ID, int STAT_ID, string DATA_INTRO, string DATA_LAST, int INTER, int UNI_ID, int OBJ_ID)
        {// Конструктор с параметрами
            // Присвоение данных по прибору
            Name = NAME;
            ManufactureId = MAN_ID;
            DeviceTypeId = TYP_ID;
            accuracy_class = ACC_CLASS;
            Signal_TypeId = SIG_ID;
            ParameterId = PAR_ID;
            StatusId = STAT_ID;
            date_introduction = DATA_INTRO;
            date_last_check = DATA_LAST;
            List_CheckId = INTER;
            UnitsId = UNI_ID;
            ObjectttId = OBJ_ID;
        }
        // Создание полей класса для создания данных о приборе
        public int Id { get; set; }
        public string Name { get; set; }
        public int ManufactureId { get; set; }
        public Manufacture Manufacture { get; set; }
        public int DeviceTypeId { get; set; }
        public DeviceType DeviceType { get; set; }
        public string accuracy_class { get; set; }
        public int Signal_TypeId { get; set; }
        public Signal_Type Signal_Type { get; set; }
        public int ParameterId { get; set; }
        public Parameter Parameter { get; set; }
        public int StatusId { get; set; }
        public Status Status { get; set; }
        public string date_introduction { get; set; }
        public string date_last_check { get; set; }
        public int List_CheckId { get; set; }
        public List_Check List_Check { get; set; }
        public int UnitsId { get; set; }
        public Units Units { get; set; }
        public int ObjectttId { get; set; }
        public Objecttt Objecttt { get; set; }
        public byte[]? Photo { get; set; }
    }

    // Зависимые классы, имеющий внешний ключ
    public class Manufacture
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Country { get; set; }
        public List<Device> Devices { get; set; } = new();
    }
    public class DeviceType
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Device> Devices { get; set; } = new();
    }
    public class Signal_Type
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Device> Devices { get; set; } = new();
    }
    public class Parameter
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Device> Devices { get; set; } = new();
    }
    public class Status
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Device> Devices { get; set; } = new();
    }
    public class List_Check
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Device> Devices { get; set; } = new();
    }
    public class Units
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Device> Devices { get; set; } = new();
    }
    public class Objecttt
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Device> Devices { get; set; } = new();
    }
}
