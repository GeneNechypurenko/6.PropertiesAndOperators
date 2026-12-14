namespace Shop;

// Рівень 1
internal class PromoCode
{
    private int percent;

    //  1. Чому Percent — повна властивість з полем, а Code — автовластивість?
    public string Code { get; }

    public int Percent
    {
        get => this.percent;
        set
        {
            if (value < 1 || value > 50)
            {
                throw new ArgumentOutOfRangeException(nameof(Percent), "Знижка має бути від 1 до 50 %");
            }
            this.percent = value;
        }
    }

    //  2. Чому в UsesLeft приватний set, а не звичайний?
    public int UsesLeft { get; private set; }

    //  3. Чому властивості IsActive не потрібне власне поле?
    public bool IsActive => this.UsesLeft > 0;

    public PromoCode(string code, int percent, int maxUses)
    {
        this.Code = code;
        //  4. Навіщо в конструкторі писати this.Percent = percent, а не this.percent = percent?
        this.Percent = percent;
        this.UsesLeft = maxUses;
    }

    public decimal Apply(decimal total)
    {
        if (!this.IsActive)
        {
            throw new InvalidOperationException($"Промокод {this.Code} вичерпано");
        }
        this.UsesLeft--;
        return total * (100 - this.Percent) / 100;
    }
}
