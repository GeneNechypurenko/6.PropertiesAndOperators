namespace Shop;

// Сума грошей разом з валютою: 100 UAH і 100 USD — різні суми, тому складати їх не можна
internal readonly struct Money
{
    public decimal Amount { get; }
    public string Currency { get; }

    public Money(decimal amount, string currency)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Сума не може бути від'ємною");
        }
        this.Amount = amount;
        this.Currency = currency;
    }

    // Оператор — public static метод зі словом operator; обидва операнди — параметри (this немає)
    public static Money operator +(Money a, Money b)
    {
        Money.CheckSameCurrency(a, b);
        return new Money(a.Amount + b.Amount, a.Currency);
    }

    // Операнди можуть бути різних типів: Money * int — ціна, помножена на кількість
    public static Money operator *(Money price, int quantity) => new Money(price.Amount * quantity, price.Currency);

    // Оператори порівняння оголошують парами: > разом з <
    public static bool operator >(Money a, Money b)
    {
        Money.CheckSameCurrency(a, b);
        return a.Amount > b.Amount;
    }

    public static bool operator <(Money a, Money b)
    {
        Money.CheckSameCurrency(a, b);
        return a.Amount < b.Amount;
    }

    private static void CheckSameCurrency(Money a, Money b)
    {
        if (a.Currency != b.Currency)
        {
            throw new InvalidOperationException($"Суми в різних валютах: {a.Currency} і {b.Currency}");
        }
    }
}
