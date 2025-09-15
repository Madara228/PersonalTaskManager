using System;
using System.Windows.Media;

namespace PersonalTaskManager
{
    public class Task
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime Deadline { get; set; }
        public string Priority { get; set; }
        public string Complexity { get; set; }
        public string Status { get; set; }

        public Task()
        {
            Status = "Ожидает";
        }

        public bool ShouldNotify()
        {
            if (Status == "Выполнено") return false;

            TimeSpan timeUntilDeadline = Deadline.Date - DateTime.Today;
            return timeUntilDeadline.Days == 1;
        }

        public bool IsUrgent()
        {
            if (Status == "Выполнено") return false;

            TimeSpan timeUntilDeadline = Deadline.Date - DateTime.Today;
            return timeUntilDeadline.Days <= 1;
        }

        // Возвращаем готовую кисть вместо строки
        public Brush StatusColor
        {
            get
            {
                switch (Status)
                {
                    case "Выполнено":
                        return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF2ECC71"));
                    case "В процессе":
                        return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF3498DB"));
                    default:
                        if (IsUrgent())
                            return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFE74C3C"));
                        else
                            return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFBDC3C7"));
                }
            }
        }

        public override string ToString()
        {
            return $"{Title} (до {Deadline:dd.MM.yyyy}) - {Status}";
        }
    }
}