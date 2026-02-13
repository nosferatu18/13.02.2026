using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13._02._2026
{
    class Program
    {

        static int CalculateSizeDiscount(double price)//узнать какую скидку мы будем использовать
        {
            if (price >= 10000)
                return 15;
            else if (price >= 5000)
                return 10;
            else
                return 5;
        }
        static double CalculaterfinalPrice(double price, double discount)//рассчитываем сколько будет скидка и какая стоимость с ней будет
        {
            double sumDisc = price * (discount / 100);
            double finelPrice = price - sumDisc;
            return finelPrice;
        }
        static void Ticket(double price)
        {
            double procent = CalculateSizeDiscount(price);
            double finalSum = CalculaterfinalPrice(price, procent);

            Console.WriteLine("Чек покупки");
            Console.WriteLine($"Сумма покупки {price}");
            Console.WriteLine($"скидка { procent}");
            Console.WriteLine($"к оплате {finalSum}");

        }
        static void Main(string[] args)
        {
            Console.WriteLine("Введите сумму покупки ");

            if(double.TryParse(Console.ReadLine(), out double price)) //обрабатвает с помощью трай парсе тоесть прога не ломается, а выводит соощение об ошибке; принимает в себя два параметра: 1- это то что пользователь вводит, а 2- то что трай парсе возвращает если удается преобразовать строку перед точкой 
            {
                Ticket(price);
            }
            else
            {
                Console.WriteLine("Ошибка неверный формат данных");
            }
        } 
    }
}
