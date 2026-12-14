using System;

namespace Lab2_1__OOP
{
    public class MyTimeException : Exception
    {
        public MyTimeException(string message) : base(message) { }
    }

    // Виняток для виходу компонентів часу за допустимі межі (напр. 25 годин або 75 хвилин)
    public class InvalidTimeComponentException : MyTimeException
    {
        public int Hours { get; }
        public int Minutes { get; }
        public int Seconds { get; }

        public InvalidTimeComponentException(string message, int h, int m, int s)
            : base(message)
        {
            Hours = h;
            Minutes = m;
            Seconds = s;
        }
    }

    // Нащадок InvalidTimeComponentException: виникає, коли хоча б один компонент < 0
    public class NegativeTimeComponentException : InvalidTimeComponentException
    {
        public NegativeTimeComponentException(string message, int h, int m, int s)
            : base(message, h, m, s) { }
    }

    // Виняток при неможливості виконати дію над об'єктом (напр. null або некоректний зсув)
    public class TimeOperationException : MyTimeException
    {
        public TimeOperationException(string message) : base(message) { }
    }

    public class MyTime
    {
        public int Hour { get; private set; }
        public int Minute { get; private set; }
        public int Second { get; private set; }

        public MyTime(int h, int m, int s)
        {
            // Спочатку перевіряємо на від'ємні значення (вужчий виняток)
            if (h < 0 || m < 0 || s < 0)
            {
                throw new NegativeTimeComponentException(
                    $"Компоненти часу не можуть бути від'ємними ({h}:{m}:{s}).", h, m, s);
            }

            // Потім перевіряємо на перевищення верхньої межі (ширший виняток)
            if (h > 23 || m > 59 || s > 59)
            {
                throw new InvalidTimeComponentException(
                    $"Компоненти часу перевищують допустимі межі ({h}:{m}:{s}).", h, m, s);
            }

            Hour = h;
            Minute = m;
            Second = s;
        }

        public override string ToString()
        {
            return $"{Hour}:{Minute:D2}:{Second:D2}";
        }

        public static int TimeSinceMidnight(MyTime t)
        {
            if (t == null)
                throw new TimeOperationException("Неможливо обчислити час: передано порожнє посилання (null).");

            return t.Hour * 3600 + t.Minute * 60 + t.Second;
        }

        public static MyTime TimeSinceMidnight(int seconds)
        {
            int secondsPerDay = 86400;
            seconds %= secondsPerDay;
            if (seconds < 0)
                seconds += secondsPerDay;

            int h = seconds / 3600;
            int m = (seconds / 60) % 60;
            int s = seconds % 60;

            return new MyTime(h, m, s);
        }

        public static MyTime AddOneSecond(MyTime t) => TimeSinceMidnight(TimeSinceMidnight(t) + 1);
        public static MyTime AddOneMinute(MyTime t) => TimeSinceMidnight(TimeSinceMidnight(t) + 60);
        public static MyTime AddOneHour(MyTime t) => TimeSinceMidnight(TimeSinceMidnight(t) + 3600);

        public static MyTime AddSeconds(MyTime t, int s)
        {
            if (t == null)
                throw new TimeOperationException("Неможливо додати секунди до null-об'єкта.");

            // За змістом методу "AddSeconds" забороняємо від'ємне додавання
            if (s < 0)
                throw new TimeOperationException($"Метод AddSeconds не приймає від'ємну кількість секунд ({s}).");

            long total = (long)TimeSinceMidnight(t) + s;
            total %= 86400;
            return TimeSinceMidnight((int)total);
        }

        public static int Difference(MyTime mt1, MyTime mt2)
        {
            if (mt1 == null || mt2 == null)
                throw new TimeOperationException("Для обчислення різниці обидва моменти часу мають бути ініціалізовані.");

            int diff = TimeSinceMidnight(mt1) - TimeSinceMidnight(mt2);
            diff %= 86400;
            if (diff > 43200) diff -= 86400;
            else if (diff < -43200) diff += 86400;

            return Math.Abs(diff);
        }

        public static string WhatLesson(MyTime mt)
        {
            int seconds = TimeSinceMidnight(mt); 
            int[] starts = { 8 * 3600, 9 * 3600 + 40 * 60, 11 * 3600 + 20 * 60, 13 * 3600, 14 * 3600 + 40 * 60, 16 * 3600 + 10 * 60 };
            int[] ends = { 9 * 3600 + 20 * 60, 11 * 3600, 12 * 3600 + 40 * 60, 14 * 3600 + 20 * 60, 16 * 3600, 17 * 3600 + 30 * 60 };

            if (seconds < starts[0]) return "пари ще не почалися";

            for (int i = 0; i < starts.Length; i++)
            {
                if (seconds >= starts[i] && seconds < ends[i])
                    return $"{i + 1}-а пара";
                if (i < starts.Length - 1 && seconds >= ends[i] && seconds < starts[i + 1])
                    return $"перерва між {i + 1}-ю та {i + 2}-ю парами";
            }

            if (seconds < ends[5]) return "перерва між 5-ю та 6-ю парами";
            return "пари вже скінчилися";
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            //Автоматичне виправлення аргументів
            Console.WriteLine("=== 1. Автоматичне виправлення некоректного часу ===");
            MyTime time1 = null;
            int rawH = 26, rawM = 75, rawS = 130; // Перевищено межі

            try
            {
                time1 = new MyTime(rawH, rawM, rawS);
            }
            catch (InvalidTimeComponentException ex)
            {
                Console.WriteLine($"[Помилка]: {ex.Message}");
                Console.WriteLine("Виконується автоматичне переведення надлишкових секунд/хвилин/годин...");

                // Автоматично переводимо передані значення в загальну кількість секунд
                // і формуємо коректний об'єкт через TimeSinceMidnight
                int totalSeconds = ex.Hours * 3600 + ex.Minutes * 60 + ex.Seconds;
                time1 = MyTime.TimeSinceMidnight(totalSeconds);
            }
            Console.WriteLine($"Результат після автовиправлення: {time1} ({MyTime.WhatLesson(time1)})\n");


            //Перепитування в користувача
            Console.WriteLine("=== 2. Введення часу користувачем (із перепитуванням) ===");
            MyTime userTime = null;

            while (userTime == null)
            {
                try
                {
                    Console.Write("Введіть години (0-23): ");
                    int h = int.Parse(Console.ReadLine());

                    Console.Write("Введіть хвилини (0-59): ");
                    int m = int.Parse(Console.ReadLine());

                    Console.Write("Введіть секунди (0-59): ");
                    int s = int.Parse(Console.ReadLine());

                    // Може викинути NegativeTimeComponentException або InvalidTimeComponentException
                    userTime = new MyTime(h, m, s);
                }
                catch (NegativeTimeComponentException ex)
                {
                    // Спочатку ловимо більш конкретний виняток (нащадка)
                    Console.WriteLine($"[Від'ємний час]: {ex.Message} Час не може йти назад. Спробуйте ще раз.\n");
                }
                catch (InvalidTimeComponentException ex)
                {
                    // Потім ловимо батьківський виняток
                    Console.WriteLine($"[Вихід за межі]: {ex.Message} Перевірте діапазони (23:59:59). Спробуйте ще раз.\n");
                }
                catch (FormatException)
                {
                    Console.WriteLine("[Помилка вводу]: Будь ласка, вводьте лише цілі числа.\n");
                }
            }
            Console.WriteLine($"Успішно створено час: {userTime} -> {MyTime.WhatLesson(userTime)}\n");


            // Критична помилка операції (зупинка програми) 
            Console.WriteLine("=== 3. Критична помилка при роботі з об'єктами ===");
            try
            {
                MyTime uninitializedTime = null;
                int diff = MyTime.Difference(userTime, uninitializedTime);
                Console.WriteLine($"Різниця: {diff}");
            }
            catch (TimeOperationException ex)
            {
                Console.WriteLine($"[Критична помилка операції]: {ex.Message}");
                Console.WriteLine("Подальша робота неможлива. Програма завершується.");
                return;
            }
        }
    }
}