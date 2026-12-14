using System;
int age = 20;

if (age >= 21)
{
 Console.WriteLine("Доступ разрешён");
}

Console.WriteLine("Программа продолжает работу");


int age2 = 15;

if (age2 >= 18)
{
 Console.WriteLine("Доступ разрешён");
}
else
{
 Console.WriteLine("Доступ запрещён");
 Console.WriteLine($"Осталось ждать лет: {18 - age2}");
}


int age3 = 14;

if (age3 < 13)
{
 Console.WriteLine("Ребёнок");
}
else if (age3 < 18)
{
 Console.WriteLine("Подросток");
}
else if (age3 < 60)
{
 Console.WriteLine("Взрослый");
}
else
{
 Console.WriteLine("Пенсионер");
}


int age4 = 16;
double height = 1.4;
bool withAdult = true;

if (age4 >= 14 && height >= 1.5)
{
 Console.WriteLine("Можно кататься");
}
else if (age4 >= 14 && height < 1.5 && withAdult)
{
 Console.WriteLine("Можно кататься со взрослым");
}
else
{
 Console.WriteLine("Пока нельзя");
}


int day = 2;
string dayName;

switch (day)
{
 case 1:
 dayName = "Понедельник";
 break;
 case 2:
 dayName = "Вторник";
 break;
 default:
 dayName = "Другой день";
 break;
}

Console.WriteLine(dayName);


int number = 7;
string result = (number % 2 == 0) ? "чётное" : "нечётное";

Console.WriteLine(result);


// Самостоятельная задача А

Console.Write("Введите число: ");
int numberA = int.Parse(Console.ReadLine() ?? "");

if (numberA % 2 == 0)
{
 Console.WriteLine("Чётное");
}
else
{
 Console.WriteLine("Нечётное");
}


// Самостоятельная задача Г

Console.Write("Введите год: ");
int yearG = int.Parse(Console.ReadLine() ?? "");

if ((yearG % 4 == 0 && yearG % 100 != 0) || yearG % 400 == 0)
{
 Console.WriteLine("Високосный год");
}
else
{
 Console.WriteLine("Не високосный год");
}


// Индивидуальный вариант 1

Console.Write("Введите целое число: ");
int numberV1 = int.Parse(Console.ReadLine() ?? "");

if (numberV1 > 0)
{
 Console.WriteLine("Положительное");
}
else if (numberV1 < 0)
{
 Console.WriteLine("Отрицательное");
}
else
{
 Console.WriteLine("Ноль");
}


// Индивидуальный вариант 2

Console.Write("Введите возраст: ");
int ageV2 = int.Parse(Console.ReadLine() ?? "");

if (ageV2 >= 18)
{
 Console.WriteLine("Доступ разрешён");
}
else
{
 Console.WriteLine("Доступ запрещён");
}
