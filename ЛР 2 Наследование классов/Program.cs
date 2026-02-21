using System;
using System.Collections.Generic;

namespace Laba2_Inheritance
{
       // Базовый класс
    class Publication
        {
            private string _author;
            private string _text;

            public string Author
            {
                get { return _author; }
                set { _author = value; }
            }

            public string Text
            {
                get { return _text; }
                set { _text = value; }
            }

            public Publication()
            {
                _author = "Неизвестен";
                _text = "Пусто";
            }

            public Publication(string author, string text)
            {
                _author = author;
                _text = text;
            }

            public virtual void Show()
            {
                Console.WriteLine($"Публикация: автор={Author}, содержание={Text}");
            }
        }

        // Производный класс Article
        class Article : Publication
        {
            private string _journal;
            private int _year;

            public string Journal
            {
                get { return _journal; }
                set { _journal = value; }
            }

            public int Year
            {
                get { return _year; }
                set
                {
                    if (value > 1900 && value <= DateTime.Now.Year)
                        _year = value;
                    else
                        _year = DateTime.Now.Year;
                }
            }

            public Article() : base()
            {
                _journal = "Неизвестный журнал";
                _year = DateTime.Now.Year;
            }

            public Article(string author, string text, string journal, int year) : base(author, text)
            {
                _journal = journal;
                Year = year;
            }

            public override void Show()
            {
                Console.WriteLine($"Статья: автор={Author}, журнал={Journal}, год={Year}, содержание={Text}");
            }
        }

        // Производный класс Textbook
        class Textbook : Publication
        {
            private string _grade;

            public string Grade
            {
                get { return _grade; }
                set { _grade = value; }
            }

            public Textbook() : base()
            {
                _grade = "Не указан";
            }

            public Textbook(string author, string text, string grade) : base(author, text)
            {
                _grade = grade;
            }

            public override void Show()
            {
                Console.WriteLine($"Учебник: автор={Author}, класс={Grade}, содержание={Text}");
            }
        }

        // Главный класс Program
        class Program
        {
            static void Main(string[] args)
            {
                Publication publication1 = new Publication("Иванов И.И.", "Общая информация");

                Article article1 = new Article("Петров П.П.", "Новые методы в программировании", "Кибернетика", 2023);
                Article article2 = new Article("Сидорова А.А.", "Искусственный интеллект", "Наука и жизнь", 2024);

                Textbook textbook1 = new Textbook("Морозов В.В.", "Основы C#", "10-11 класс");
                Textbook textbook2 = new Textbook("Смирнова Е.Е.", "Информатика", "9 класс");

                List<Publication> publications = new List<Publication>();

                publications.Add(publication1);
                publications.Add(article1);
                publications.Add(article2);
                publications.Add(textbook1);
                publications.Add(textbook2);

                Console.WriteLine("=== Список всех публикаций ===\n");

                int counter = 1;
                foreach (Publication publication in publications)
                {
                    Console.Write($"{counter}. ");
                    publication.Show();
                    Console.WriteLine();
                    counter++;
                }

                Console.WriteLine("\n=== Демонстрация полиморфизма ===\n");

                Publication reference;

                reference = article1;
                Console.Write("Ссылка на Статья -> ");
                reference.Show();

                reference = textbook2;
                Console.Write("Ссылка на Учебник -> ");
                reference.Show();

                Console.WriteLine("\nНажмите любую клавишу для выхода...");
                Console.ReadKey();
            }
        }
    
}