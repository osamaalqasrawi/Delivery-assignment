
using Deliveryy.Delivery;

Console.WriteLine("Which delivery service do you want?");
string deliveryWay = Console.ReadLine();

Console.WriteLine("How Far Distance");
double distance = Convert.ToDouble(Console.ReadLine());

Delivery delivery;

switch (deliveryWay)
{
    case "1":   
        delivery = new Drone(20,distance);
        break;

    case "2":
        delivery = new Car(10, distance);
        break;
    
            
    case "3":
        delivery = new Bike(5 , distance);
        break;

    default: 
        throw new Exception("Invalid delivery way");

}
    
Console.WriteLine( " Total Cost: " + delivery.CalculateCost());
