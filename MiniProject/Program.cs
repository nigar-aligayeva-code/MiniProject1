using MiniProject.Models;

Store myStore = new Store();

while (true)
{
    Console.WriteLine("\n--- MENU ---");
    Console.WriteLine("1. Create Product");
    Console.WriteLine("2. Delete Product");
    Console.WriteLine("3. Get Product By Id");
    Console.WriteLine("4. Show All Product");
    Console.WriteLine("5. Refill Product");
    Console.WriteLine("6. Order Product");
    Console.WriteLine("7. Show All Orders");
    Console.WriteLine("8. Change Order Status");
    Console.WriteLine("0. Exit");
    Console.Write("Secim edin: ");

    string choice = Console.ReadLine();

    if (choice == "0") break;

    switch (choice)
    {
        case "1":
            Console.Write("Ad: "); string n = Console.ReadLine();
            Console.Write("Qiymet: "); decimal p = decimal.Parse(Console.ReadLine());
            Console.Write("Stok: "); byte s = byte.Parse(Console.ReadLine());
            myStore.CreateProduct(n, p, s);
            break;

        case "2":
            Console.Write("Silinecek ID: ");
            if (int.TryParse(Console.ReadLine(), out int delId)) myStore.DeleteProduct(delId);
            break;

        case "3":
            Console.Write("Axtarilan ID: ");
            if (int.TryParse(Console.ReadLine(), out int getId)) myStore.GetProductById(getId);
            break;

        case "4":
            myStore.ShowAllProducts();
            break;

        case "5":
            Console.Write("Mehsul ID: ");
            if (int.TryParse(Console.ReadLine(), out int rId))
            {
                Console.Write("Artirilacaq miqdar: ");
                int count = int.Parse(Console.ReadLine());
                myStore.RefillProduct(rId, count);
            }
            break;

        case "6":
            myStore.OrderProduct();
            break;

        case "7":
            myStore.ShowAllOrders();
            break;

        case "8":
            Console.Write("Sifaris ID: ");
            if (int.TryParse(Console.ReadLine(), out int orderId))
                myStore.ChangeOrderStatus(orderId);
            break;

        default:
            Console.WriteLine("Yanlis secim!");
            break;
    }
}