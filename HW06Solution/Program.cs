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

    1. 

    2. 

    3. 

    4. 

    5. 

*/
