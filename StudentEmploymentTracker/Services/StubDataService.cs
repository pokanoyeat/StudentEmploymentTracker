using StudentEmploymentTracker.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentEmploymentTracker.Services
{
    public static class StubDataService
    {
        public static Dictionary<int, string> Specialties => new()
        {
            {1, "Информационные системы"},
            {2, "Экономика и бухгалтерский учет"},
            {3, "Право и организация социального обеспечения"},
            {4, "Медицинский колледж (сестринское дело)"}
        };

        // === ВСЕ СТУДЕНТЫ (35 шт. — из 123123123.txt)
        public static List<Student> GetStudents() => new()
        {
            new() { StudentId = 1,  GroupName = "ИС-21", Specialty = "Информационные системы", Phone = "+79120011111", BirthDate = new DateTime(2003, 1, 10), LastName = "Иванов", FirstName = "Алексей", Patronymic = "Сергеевич" },
            new() { StudentId = 2,  GroupName = "ИС-21", Specialty = "Информационные системы", Phone = "+79120011112", BirthDate = new DateTime(2003, 3, 22), LastName = "Петров", FirstName = "Дмитрий", Patronymic = "Андреевич" },
            new() { StudentId = 3,  GroupName = "ИС-22", Specialty = "Информационные системы", Phone = "+79120011113", BirthDate = new DateTime(2004, 5, 14), LastName = "Сидоров", FirstName = "Максим", Patronymic = "Викторович" },
            new() { StudentId = 4,  GroupName = "ИС-22", Specialty = "Информационные системы", Phone = "+79120011114", BirthDate = new DateTime(2004, 8, 30), LastName = "Кузнецов", FirstName = "Артём", Patronymic = "Игоревич" },
            new() { StudentId = 5,  GroupName = "ИС-23", Specialty = "Информационные системы", Phone = "+79120011115", BirthDate = new DateTime(2005, 2, 18), LastName = "Смирнов", FirstName = "Илья", Patronymic = "Павлович" },
            new() { StudentId = 6,  GroupName = "ЭБ-21", Specialty = "Экономика и бухгалтерский учет", Phone = "+79120011116", BirthDate = new DateTime(2003, 7, 5), LastName = "Попова", FirstName = "Анна", Patronymic = "Сергеевна" },
            new() { StudentId = 7,  GroupName = "ЭБ-21", Specialty = "Экономика и бухгалтерский учет", Phone = "+79120011117", BirthDate = new DateTime(2003, 11, 12), LastName = "Васильева", FirstName = "Екатерина", Patronymic = "Алексеевна" },
            new() { StudentId = 8,  GroupName = "ЭБ-22", Specialty = "Экономика и бухгалтерский учет", Phone = "+79120011118", BirthDate = new DateTime(2004, 1, 25), LastName = "Морозова", FirstName = "Мария", Patronymic = "Дмитриевна" },
            new() { StudentId = 9,  GroupName = "ЭБ-22", Specialty = "Экономика и бухгалтерский учет", Phone = "+79120011119", BirthDate = new DateTime(2004, 4, 9), LastName = "Новикова", FirstName = "Ольга", Patronymic = "Сергеевна" },
            new() { StudentId = 10, GroupName = "ПК-21", Specialty = "Право и организация социального обеспечения", Phone = "+79120011120", BirthDate = new DateTime(2003, 9, 17), LastName = "Лебедев", FirstName = "Игорь", Patronymic = "Валерьевич" },
            new() { StudentId = 11, GroupName = "ПК-21", Specialty = "Право и организация социального обеспечения", Phone = "+79120011121", BirthDate = new DateTime(2003, 12, 3), LastName = "Григорьев", FirstName = "Антон", Patronymic = "Сергеевич" },
            new() { StudentId = 12, GroupName = "ПК-22", Specialty = "Право и организация социального обеспечения", Phone = "+79120011122", BirthDate = new DateTime(2004, 6, 21), LastName = "Федоров", FirstName = "Роман", Patronymic = "Александрович" },
            new() { StudentId = 13, GroupName = "МК-21", Specialty = "Медицинский колледж (сестринское дело)", Phone = "+79120011123", BirthDate = new DateTime(2003, 4, 11), LastName = "Козлова", FirstName = "Татьяна", Patronymic = "Игоревна" },
            new() { StudentId = 14, GroupName = "МК-21", Specialty = "Медицинский колледж (сестринское дело)", Phone = "+79120011124", BirthDate = new DateTime(2003, 10, 28), LastName = "Николаева", FirstName = "Юлия", Patronymic = "Владимировна" },
            new() { StudentId = 15, GroupName = "МК-22", Specialty = "Медицинский колледж (сестринское дело)", Phone = "+79120011125", BirthDate = new DateTime(2004, 3, 15), LastName = "Орлова", FirstName = "Вера", Patronymic = "Андреевна" },
            new() { StudentId = 16, GroupName = "ИС-23", Specialty = "Информационные системы", Phone = "+79120011126", BirthDate = new DateTime(2005, 3, 12), LastName = "Михайлов", FirstName = "Александр", Patronymic = "Владимирович" },
            new() { StudentId = 17, GroupName = "ИС-23", Specialty = "Информационные системы", Phone = "+79120011127", BirthDate = new DateTime(2005, 6, 18), LastName = "Фролов", FirstName = "Никита", Patronymic = "Сергеевич" },
            new() { StudentId = 18, GroupName = "ИС-23", Specialty = "Информационные системы", Phone = "+79120011128", BirthDate = new DateTime(2005, 9, 25), LastName = "Яковлев", FirstName = "Даниил", Patronymic = "Романович" },
            new() { StudentId = 19, GroupName = "ИС-23", Specialty = "Информационные системы", Phone = "+79120011129", BirthDate = new DateTime(2005, 11, 3), LastName = "Козлов", FirstName = "Егор", Patronymic = "Андреевич" },
            new() { StudentId = 20, GroupName = "ЭБ-22", Specialty = "Экономика и бухгалтерский учет", Phone = "+79120011130", BirthDate = new DateTime(2004, 2, 14), LastName = "Сергеева", FirstName = "Анастасия", Patronymic = "Павловна" },
            new() { StudentId = 21, GroupName = "ЭБ-22", Specialty = "Экономика и бухгалтерский учет", Phone = "+79120011131", BirthDate = new DateTime(2004, 5, 20), LastName = "Романова", FirstName = "Полина", Patronymic = "Дмитриевна" },
            new() { StudentId = 22, GroupName = "ЭБ-22", Specialty = "Экономика и бухгалтерский учет", Phone = "+79120011132", BirthDate = new DateTime(2004, 7, 8), LastName = "Кузнецова", FirstName = "Виктория", Patronymic = "Олеговна" },
            new() { StudentId = 23, GroupName = "ЭБ-22", Specialty = "Экономика и бухгалтерский учет", Phone = "+79120011133", BirthDate = new DateTime(2004, 9, 15), LastName = "Гаврилова", FirstName = "Арина", Patronymic = "Ивановна" },
            new() { StudentId = 24, GroupName = "ПК-22", Specialty = "Право и организация социального обеспечения", Phone = "+79120011134", BirthDate = new DateTime(2004, 4, 2), LastName = "Ширяев", FirstName = "Артемий", Patronymic = "Валерьевич" },
            new() { StudentId = 25, GroupName = "ПК-22", Specialty = "Право и организация социального обеспечения", Phone = "+79120011135", BirthDate = new DateTime(2004, 8, 10), LastName = "Беляев", FirstName = "Матвей", Patronymic = "Петрович" },
            new() { StudentId = 26, GroupName = "ПК-22", Specialty = "Право и организация социального обеспечения", Phone = "+79120011136", BirthDate = new DateTime(2004, 10, 22), LastName = "Лебедев", FirstName = "Степан", Patronymic = "Александрович" },
            new() { StudentId = 27, GroupName = "ПК-22", Specialty = "Право и организация социального обеспечения", Phone = "+79120011137", BirthDate = new DateTime(2004, 12, 5), LastName = "Горбунов", FirstName = "Фёдор", Patronymic = "Сергеевич" },
            new() { StudentId = 28, GroupName = "МК-22", Specialty = "Медицинский колледж (сестринское дело)", Phone = "+79120011138", BirthDate = new DateTime(2004, 1, 28), LastName = "Захарова", FirstName = "Елизавета", Patronymic = "Владимировна" },
            new() { StudentId = 29, GroupName = "МК-22", Specialty = "Медицинский колледж (сестринское дело)", Phone = "+79120011139", BirthDate = new DateTime(2004, 3, 17), LastName = "Белова", FirstName = "Ангелина", Patronymic = "Алексеевна" },
            new() { StudentId = 30, GroupName = "МК-22", Specialty = "Медицинский колледж (сестринское дело)", Phone = "+79120011140", BirthDate = new DateTime(2004, 6, 9), LastName = "Краснова", FirstName = "София", Patronymic = "Михайловна" },
            new() { StudentId = 31, GroupName = "МК-22", Specialty = "Медицинский колледж (сестринское дело)", Phone = "+79120011141", BirthDate = new DateTime(2004, 8, 25), LastName = "Орлова", FirstName = "Мария", Patronymic = "Денисовна" },
            new() { StudentId = 32, GroupName = "ИС-24", Specialty = "Информационные системы", Phone = "+79120011142", BirthDate = new DateTime(2006, 1, 5), LastName = "Семенов", FirstName = "Арсений", Patronymic = "Григорьевич" },
            new() { StudentId = 33, GroupName = "ИС-24", Specialty = "Информационные системы", Phone = "+79120011143", BirthDate = new DateTime(2006, 3, 19), LastName = "Павлов", FirstName = "Тимофей", Patronymic = "Викторович" },
            new() { StudentId = 34, GroupName = "ЭБ-23", Specialty = "Экономика и бухгалтерский учет", Phone = "+79120011144", BirthDate = new DateTime(2006, 5, 11), LastName = "Андреева", FirstName = "Ксения", Patronymic = "Николаевна" },
            new() { StudentId = 35, GroupName = "ЭБ-23", Specialty = "Экономика и бухгалтерский учет", Phone = "+79120011145", BirthDate = new DateTime(2006, 7, 27), LastName = "Иванова", FirstName = "Валерия", Patronymic = "Романовна" }
        };

        // === АНКЕТЫ (по всем студентам — 35 шт.)
        public static List<Questionnaire> GetQuestionnaires() => new()
        {
            new() { StudentId = 1,  SubmissionDate = new DateTime(2025, 5, 20), Status = "Одобрена" },
            new() { StudentId = 2,  SubmissionDate = new DateTime(2025, 5, 22), Status = "Одобрена" },
            new() { StudentId = 3,  SubmissionDate = new DateTime(2025, 5, 25), Status = "Одобрена" },
            new() { StudentId = 4,  SubmissionDate = new DateTime(2025, 5, 26), Status = "Отправлена" },
            new() { StudentId = 5,  SubmissionDate = new DateTime(2025, 5, 18), Status = "Одобрена" },
            new() { StudentId = 6,  SubmissionDate = new DateTime(2025, 5, 21), Status = "Одобрена" },
            new() { StudentId = 7,  SubmissionDate = new DateTime(2025, 5, 27), Status = "Отправлена" },
            new() { StudentId = 8,  SubmissionDate = new DateTime(2025, 5, 19), Status = "Одобрена" },
            new() { StudentId = 9,  SubmissionDate = new DateTime(2025, 5, 23), Status = "Одобрена" },
            new() { StudentId = 10, SubmissionDate = new DateTime(2025, 5, 24), Status = "Одобрена" },
            new() { StudentId = 11, SubmissionDate = new DateTime(2025, 5, 17), Status = "Одобрена" },
            new() { StudentId = 12, SubmissionDate = new DateTime(2025, 5, 28), Status = "Черновик" },
            new() { StudentId = 13, SubmissionDate = new DateTime(2025, 5, 20), Status = "Одобрена" },
            new() { StudentId = 14, SubmissionDate = new DateTime(2025, 5, 26), Status = "Отправлена" },
            new() { StudentId = 15, SubmissionDate = new DateTime(2025, 5, 29), Status = "Одобрена" },
            new() { StudentId = 16, SubmissionDate = new DateTime(2025, 5, 22), Status = "Одобрена" },
            new() { StudentId = 17, SubmissionDate = new DateTime(2025, 5, 24), Status = "Одобрена" },
            new() { StudentId = 18, SubmissionDate = new DateTime(2025, 5, 27), Status = "Отправлена" },
            new() { StudentId = 19, SubmissionDate = new DateTime(2025, 5, 21), Status = "Одобрена" },
            new() { StudentId = 20, SubmissionDate = new DateTime(2025, 5, 25), Status = "Одобрена" },
            new() { StudentId = 21, SubmissionDate = new DateTime(2025, 5, 28), Status = "Черновик" },
            new() { StudentId = 22, SubmissionDate = new DateTime(2025, 5, 19), Status = "Одобрена" },
            new() { StudentId = 23, SubmissionDate = new DateTime(2025, 5, 23), Status = "Одобрена" },
            new() { StudentId = 24, SubmissionDate = new DateTime(2025, 5, 26), Status = "Отправлена" },
            new() { StudentId = 25, SubmissionDate = new DateTime(2025, 5, 20), Status = "Одобрена" },
            new() { StudentId = 26, SubmissionDate = new DateTime(2025, 5, 24), Status = "Одобрена" },
            new() { StudentId = 27, SubmissionDate = new DateTime(2025, 5, 29), Status = "Одобрена" },
            new() { StudentId = 28, SubmissionDate = new DateTime(2025, 5, 18), Status = "Одобрена" },
            new() { StudentId = 29, SubmissionDate = new DateTime(2025, 5, 22), Status = "Отправлена" },
            new() { StudentId = 30, SubmissionDate = new DateTime(2025, 5, 25), Status = "Одобрена" },
            new() { StudentId = 31, SubmissionDate = new DateTime(2025, 5, 27), Status = "Одобрена" },
            new() { StudentId = 32, SubmissionDate = new DateTime(2025, 5, 21), Status = "Черновик" },
            new() { StudentId = 33, SubmissionDate = new DateTime(2025, 5, 23), Status = "Одобрена" },
            new() { StudentId = 34, SubmissionDate = new DateTime(2025, 5, 26), Status = "Одобрена" },
            new() { StudentId = 35, SubmissionDate = new DateTime(2025, 5, 28), Status = "Отправлена" }
        };

        // === ОТЧЁТЫ (по 2 квартала × 4 спец. = 8 записей)
        public static List<Report> GetReports() => new()
        {
            // Q2
            new() { Period = "2025-Q2", SpecialtyId = 1, SpecialtyName = "Информационные системы", TotalStudents = 30, EmployedStudents = 18 },
            new() { Period = "2025-Q2", SpecialtyId = 2, SpecialtyName = "Экономика и бухгалтерский учет", TotalStudents = 25, EmployedStudents = 15 },
            new() { Period = "2025-Q2", SpecialtyId = 3, SpecialtyName = "Право и организация социального обеспечения", TotalStudents = 20, EmployedStudents = 12 },
            new() { Period = "2025-Q2", SpecialtyId = 4, SpecialtyName = "Медицинский колледж (сестринское дело)", TotalStudents = 18, EmployedStudents = 10 },

            // Q3
            new() { Period = "2025-Q3", SpecialtyId = 1, SpecialtyName = "Информационные системы", TotalStudents = 32, EmployedStudents = 22 },
            new() { Period = "2025-Q3", SpecialtyId = 2, SpecialtyName = "Экономика и бухгалтерский учет", TotalStudents = 27, EmployedStudents = 19 },
            new() { Period = "2025-Q3", SpecialtyId = 3, SpecialtyName = "Право и организация социального обеспечения", TotalStudents = 22, EmployedStudents = 16 },
            new() { Period = "2025-Q3", SpecialtyId = 4, SpecialtyName = "Медицинский колледж (сестринское дело)", TotalStudents = 20, EmployedStudents = 14 }
        };

        // === ПОЛЬЗОВАТЕЛИ (админ + специалисты + ВСЕ студенты)
        public static List<dynamic> GetUsers() => new()
        {
            // Админ и специалисты
            new { Login = "admin", Role = "admin" },
            new { Login = "specialist1", Role = "specialist" },
            new { Login = "specialist2", Role = "specialist" },

            // Все студенты — логин = фамилия в нижнем регистре
            new { Login = "ivanov", Role = "student" },
            new { Login = "petrov", Role = "student" },
            new { Login = "sidorov", Role = "student" },
            new { Login = "kuznetsov", Role = "student" },
            new { Login = "smirnov", Role = "student" },
            new { Login = "popova", Role = "student" },
            new { Login = "vasilieva", Role = "student" },
            new { Login = "morozova", Role = "student" },
            new { Login = "novikova", Role = "student" },
            new { Login = "lebedev_i", Role = "student" },
            new { Login = "grigorev", Role = "student" },
            new { Login = "fedorov", Role = "student" },
            new { Login = "kozlova_t", Role = "student" },
            new { Login = "nikolaeva", Role = "student" },
            new { Login = "orlova_v", Role = "student" },
            new { Login = "mikhailov", Role = "student" },
            new { Login = "frolov_n", Role = "student" },
            new { Login = "yakovlev", Role = "student" },
            new { Login = "kozlov_e", Role = "student" },
            new { Login = "sergeeva_a", Role = "student" },
            new { Login = "romanova", Role = "student" },
            new { Login = "kuznetsova_v", Role = "student" },
            new { Login = "gavrilova", Role = "student" },
            new { Login = "shiryaev", Role = "student" },
            new { Login = "belyaev", Role = "student" },
            new { Login = "lebedev_s", Role = "student" },
            new { Login = "gorbunov", Role = "student" },
            new { Login = "zaharova", Role = "student" },
            new { Login = "belova", Role = "student" },
            new { Login = "krasnova", Role = "student" },
            new { Login = "orlova_m", Role = "student" },
            new { Login = "semenov", Role = "student" },
            new { Login = "pavlov", Role = "student" },
            new { Login = "andreeva", Role = "student" },
            new { Login = "ivanova_v", Role = "student" }
        };
    }
}
