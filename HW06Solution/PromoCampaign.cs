namespace Shop;

// Рівень 2
internal class PromoCampaign
{
    private PromoCode[] codes = new PromoCode[10];

    public int Count { get; private set; }

    public void Add(PromoCode code)
    {
        if (this.Count == this.codes.Length)
        {
            throw new InvalidOperationException($"Акція вже має {this.codes.Length} промокодів");
        }
        this.codes[this.Count] = code;
        this.Count++;
    }

    //  5. (Рівень 2) Чому індексатор акції повертає тип PromoCode? зі знаком питання?
    public PromoCode? this[string code]
    {
        get
        {
            for (int i = 0; i < this.Count; i++)      // далі за Count масив порожній
            {
                // Покупець може ввести winter10 чи Winter10 — регістр не важливий
                if (string.Equals(this.codes[i].Code, code, StringComparison.OrdinalIgnoreCase))
                {
                    return this.codes[i];
                }
            }
            return null;
        }
    }
}
