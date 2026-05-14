using MiniProject.Models;

switch (choice)
{
    case "1": // Create Product
        Console.Write("Ad: "); string n = Console.ReadLine();
        Console.Write("Qiymət: "); decimal p = decimal.Parse(Console.ReadLine());
        Console.Write("Stok: "); byte s = byte.Parse(Console.ReadLine());
        myStore.CreateProduct(n, p, s);
        break;

    case "2": // Delete Product
        Console.Write("Silinəcək ID: ");
        if (int.TryParse(Console.ReadLine(), out int delId)) myStore.DeleteProduct(delId);
        break;

    case "3": // Get Product By Id
        Console.Write("Axtarılan ID: ");
        if (int.TryParse(Console.ReadLine(), out int getId)) myStore.GetProductById(getId);
        break;

    case "4": // Show All Product
        myStore.ShowAllProducts();
        break;

    case "5": // Refill Product
        Console.Write("Məhsul ID: ");
        int rId = int.Parse(Console.ReadLine());
        Console.Write("Artırılacaq miqdar: ");
        int count = int.Parse(Console.ReadLine());
        myStore.RefillProduct(rId, count);
        break;

    case "6": // Order Product
        myStore.OrderProduct();
        break;

    case "7": // Show All Orders
        myStore.ShowAllOrders();
        break;

    case "8": // Change Order Status
        Console.Write("Sifariş ID: ");
        if (int.TryParse(Console.ReadLine(), out int orderId)) myStore.ChangeOrderStatus(orderId);
        break;

    case "0":
        return; // Proqramdan çıxış

    default:
        Console.WriteLine("Yanlış seçim! Yenidən yoxlayın.");
        break;
}