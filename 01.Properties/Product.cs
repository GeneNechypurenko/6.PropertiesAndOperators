namespace Shop;

internal class Product
{
    private decimal price;                            // поле, у якому властивість Price зберігає значення

    // Автовластивість лише для читання: присвоїти можна тільки в конструкторі, поле компілятор створює сам
    public string Name { get; }

    // Прочитати може будь-хто, змінити — лише методи цього класу
    public int Stock { get; private set; }

    // Повна властивість: get і set — методи доступу до поля price
    public decimal Price
    {
        get => this.price;
        set
        {
            if (value <= 0)                           // value — значення, яке присвоюють: laptop.Price = 23500
            {
                throw new ArgumentOutOfRangeException(nameof(Price), "Ціна має бути більшою за 0");
            }
            this.price = value;
        }
    }

    // Обчислювана властивість: поля немає, значення рахується при кожному читанні
    public decimal StockValue => this.Price * this.Stock;

    public Product(string name, decimal price, int stock)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Назва товару не може бути порожньою", nameof(name));
        }
        this.Name = name;
        this.Price = price;                           // через властивість: спрацює перевірка з set
        this.Stock = stock;
    }

    public void Sell(int quantity)
    {
        if (quantity > this.Stock)
        {
            throw new InvalidOperationException($"Недостатньо «{this.Name}» на складі: є {this.Stock}, потрібно {quantity}");
        }
        this.Stock -= quantity;                       // private set дозволяє змінювати всередині класу
    }
}
