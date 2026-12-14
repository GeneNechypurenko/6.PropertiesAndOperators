/*
    ======================================================================================================================================
                                              ДОМАШНЄ ЗАВДАННЯ 06 тема: властивості, індексатори
    ======================================================================================================================================
*/

using Shop;                                           // PromoCode і PromoCampaign — в окремих файлах

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

// ===================================== РІВЕНЬ 1 =====================================

PromoCode winter = new PromoCode("WINTER10", 10, 2);
decimal[] orders = { 2000, 1500, 3000 };
foreach (decimal total in orders)
{
    try
    {
        decimal toPay = winter.Apply(total);
        Console.WriteLine($"Замовлення {total} грн → {toPay} грн, залишилось використань: {winter.UsesLeft}");
    }
    catch (InvalidOperationException ex)              // третє замовлення: використань не лишилося
    {
        Console.WriteLine(ex.Message);
    }
}

try
{
    winter.Percent = 70;                              // set перевіряє значення — знижка лишається 10 %
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine(ex.Message);
}

// ===================================== РІВЕНЬ 2 =====================================

PromoCampaign campaign = new PromoCampaign();
campaign.Add(new PromoCode("WINTER10", 10, 2));
campaign.Add(new PromoCode("STUDENT5", 5, 100));
campaign.Add(new PromoCode("VIP20", 20, 1));

decimal orderTotal = 2400;
Console.Write($"Замовлення на {orderTotal} грн. Промокод: ");
string input = (Console.ReadLine() ?? "").Trim();
PromoCode? promo = campaign[input];
if (promo is null)
{
    Console.WriteLine($"Промокод не знайдено, до сплати {orderTotal} грн");
}
else
{
    try
    {
        Console.WriteLine($"До сплати: {promo.Apply(orderTotal)} грн");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"{ex.Message}, до сплати {orderTotal} грн");
    }
}

/*
    1. Чому Percent — повна властивість з полем, а Code — автовластивість?
    2. Чому в UsesLeft приватний set, а не звичайний?
    3. Чому властивості IsActive не потрібне власне поле?
    4. Навіщо в конструкторі писати this.Percent = percent, а не this.percent = percent?
    5. (Рівень 2) Чому індексатор акції повертає тип PromoCode? зі знаком питання?

    ВІДПОВІДІ НА ЧАСТИНУ «ПОЯСНИ» (еталон для розбору)

    1. У Percent є перевірка: знижка має бути від 1 до 50 %. Перевірку пишуть у set, а значення тоді зберігають у власному
       полі. Code лише запам'ятовується в конструкторі й ніколи не змінюється, перевіряти нічого — тому автовластивість,
       поле для якої компілятор створює сам.

    2. Кількість використань має зменшуватися лише тоді, коли код справді застосували, — у методі Apply. Зі звичайним set
       будь-хто міг би написати winter.UsesLeft = 1000 і обійти ліміт. private set дозволяє читати значення звідусіль,
       а змінювати — лише методам класу.

    3. IsActive повністю залежить від UsesLeft: значення рахується при кожному читанні. Окреме поле bool довелося б оновлювати
       щоразу, коли змінюється UsesLeft, і одного разу забути — тоді код «вичерпано», а IsActive каже, що активний.

    4. this.Percent = percent викликає set, і перевірка 1–50 % спрацьовує вже під час створення: new PromoCode("X", 90, 1)
       кине виняток. Запис напряму в поле обійшов би перевірку, і промокод із неправильною знижкою був би створений.

    5. Покупець може ввести код, якого в акції немає, — тоді індексатор повертає null. Знак ? показує це в типі, і компілятор
       попередить, якщо викликати promo.Apply без перевірки на null.

*/
