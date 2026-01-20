using System;
using System.Collections.Generic;
using System.Text;

namespace StudentEmploymentTracker.Models
{
    public class Questionnaire
    {
        public int StudentId { get; set; }
        public DateTime SubmissionDate { get; set; }
        public string Status { get; set; } = ""; // Инициализируем пустой строкой

        // Добавим конструктор для безопасности
        public Questionnaire()
        {
            Status = "";
        }

        // Если хочешь, можно добавить конструктор с параметрами
        public Questionnaire(int studentId, DateTime submissionDate, string status)
        {
            StudentId = studentId;
            SubmissionDate = submissionDate;
            Status = status ?? ""; // Защита от null
        }
    }
}
