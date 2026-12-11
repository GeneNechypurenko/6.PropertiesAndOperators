namespace Shop;

internal class Cart
{
    private string[] names = new string[10];
    private int[] quantities = new int[10];

    public int Count { get; private set; }            // скільки різних товарів у кошику

    public void Add(string name, int quantity)
    {
        for (int i = 0; i < this.Count; i++)
        {
            if (this.names[i] == name)                // такий товар уже є — лише збільшуємо кількість
            {
                this.quantities[i] += quantity;
                return;
            }
        }
        if (this.Count == this.names.Length)
        {
            throw new InvalidOperationException("Кошик заповнений");
        }
        this.names[this.Count] = name;
        this.quantities[this.Count] = quantity;
        this.Count++;
    }

    // Індексатор: об'єкт індексують, як масив, — cart[0]. Оголошується через this[...]; set немає — лише читання
    public string this[int index]
    {
        get
        {
            if (index < 0 || index >= this.Count)     // перевіряємо за Count, а не за Length: далі масив порожній
            {
                throw new ArgumentOutOfRangeException(nameof(index), $"Рядка {index} у кошику немає, усього рядків: {this.Count}");
            }
            return this.names[index];
        }
    }

    // Перевантажений індексатор: інший тип параметра — cart["Мишка"] повертає кількість товару
    public int this[string name]
    {
        get
        {
            for (int i = 0; i < this.Count; i++)
            {
                if (this.names[i] == name)
                {
                    return this.quantities[i];
                }
            }
            return 0;                                 // товару немає в кошику — його кількість 0
        }
    }
}
