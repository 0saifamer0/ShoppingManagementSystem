namespace ShoppingSystem
{
    internal class Program
    {
        static List<string> cartItems = new List<string>(); // Cart

        static Dictionary<string, double> stock = new Dictionary<string, double>() // Stock
        {
            {"Laptop" , 30000},
            {"PC" , 40000},
            {"IPhone" , 10000},
            {"Camera" , 1500},
            {"TV" , 2500}
        };

        static Stack<string> actions = new Stack<string>(); // Customer Actions (Add or remove or checkout)

        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the shopping system");

            while (true)
            {
                Console.WriteLine("====================================");
                Console.WriteLine("1. Add item to cart");
                Console.WriteLine("2. View cart items");
                Console.WriteLine("3. Remove item from cart");
                Console.WriteLine("4. Checkout");
                Console.WriteLine("5. Undo last action");
                Console.WriteLine("6. Exit");

                Console.WriteLine("Enter your choice number:");

                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        AddItemToCart();
                        break;
                    case 2:
                        ViewCartItems();
                        break;
                    case 3:
                        RemoveItemFromCart();
                        break;
                    case 4:
                        Checkout();
                        break;
                    case 5:
                        UndoAction();
                        break;
                    case 6:
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Invalid number entered, Please try again");
                        break;
                }
            }
        }

        static void AddItemToCart()
        {
            Console.WriteLine("Available items:");

            foreach (var item in stock)
            {
                Console.WriteLine($"Item: {item.Key} Price: {item.Value}");
            }

            Console.WriteLine("Enter item name to add");
            string itemToAdd = Console.ReadLine();

            if (stock.ContainsKey(itemToAdd))
            {
                cartItems.Add(itemToAdd);
                actions.Push($"Item {itemToAdd} added to cart");
                Console.WriteLine($"Item {itemToAdd} is added successfully");
            }
            else
            {
                Console.WriteLine("Item is out of stock or not available");
            }
        }

        static void ViewCartItems()
        {
            Console.WriteLine("Your cart items:");

            if (cartItems.Any())
            {
                var itemPriceCollection = GetCartItemsAndPrices();

                foreach (var item in itemPriceCollection)
                {
                    Console.WriteLine($"Item:{item.Item1} Price:{item.Item2}");
                }
            }
            else
            {
                Console.WriteLine("Cart is empty");
            }
        }

        static IEnumerable<Tuple<string, double>> GetCartItemsAndPrices()
        {
            var cartPrices = new List<Tuple<string, double>>();

            foreach (var item in cartItems)
            {
                double price;

                bool foundItem = stock.TryGetValue(item, out price);

                if (foundItem)
                {
                    Tuple<string, double> itemPrice = new Tuple<string, double>(item, price);

                    cartPrices.Add(itemPrice);
                }
            }

            return cartPrices;
        }

        static void RemoveItemFromCart()
        {
            ViewCartItems();

            if (cartItems.Any())
            {
                Console.WriteLine("Enter item name to remove");
                string itemToRemove = Console.ReadLine();

                if (cartItems.Contains(itemToRemove))
                {
                    cartItems.Remove(itemToRemove);
                    actions.Push($"Item {itemToRemove} removed from cart");
                    Console.WriteLine($"Item {itemToRemove} is removed successfully");
                }
                else
                {
                    Console.WriteLine("Item doesn't exist in cart");
                }
            }
            else
            {
                Console.WriteLine("Cart is empty");
            }
        }

        static void Checkout()
        {
            if (cartItems.Any())
            {
                var itemsInCart = GetCartItemsAndPrices();

                double totalPrice = 0;

                foreach (var item in itemsInCart)
                {
                    Console.WriteLine($"Item:{item.Item1} Price: {item.Item2}");

                    totalPrice += item.Item2;
                }

                Console.WriteLine($"Total Price to pay {totalPrice}");
                Console.WriteLine("Please proceed to payment\nThank you for shopping with us");

                cartItems.Clear();
                actions.Push("Checkout");
            }
            else
            {
                Console.WriteLine("Cart is empty");
            }
        }

        static void UndoAction()
        {
            if (actions.Any())
            {
                string lastAction = actions.Pop();

                Console.WriteLine($"Your last action is: {lastAction}");

                var actionArray = lastAction.Split();

                if (actionArray.Contains("added"))
                {
                    cartItems.Remove(actionArray[1]);
                    Console.WriteLine("Undo done successfully");
                }
                else if (actionArray.Contains("removed"))
                {
                    cartItems.Add(actionArray[1]);
                    Console.WriteLine("Undo done successfully");
                }
                else
                {
                    Console.WriteLine("Checkout can't bo undo, Please ask for refund");
                }
            }
        }
    }
}
