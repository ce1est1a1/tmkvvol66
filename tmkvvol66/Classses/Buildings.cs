namespace tmkv.Classes;

public class Building
{
    private int buildingId;
    private double height;
    private int floors;
    private int apartments;
    private int entrances;

    private static int lastId = 0;

    public Building(double h, int f, int a, int e)
    {
        lastId = lastId + 1;
        buildingId = lastId;
        height = h;
        floors = f;
        apartments = a;
        entrances = e;
    }

    public int GetId()
    {
        return buildingId;
    }

    public double GetHeight()
    {
        return height;
    }

    public int GetFloors()
    {
        return floors;
    }

    public int GetApartments()
    {
        return apartments;
    }

    public int GetEntrances()
    {
        return entrances;
    }

    public double GetFloorHeight()
    {
        return height / floors;
    }

    public int GetApartmentsPerEntrance()
    {
        return apartments / entrances;
    }

    public int GetApartmentsPerFloor()
    {
        return apartments / floors;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Здание ID: " + buildingId);
        Console.WriteLine("Высота: " + height + " м, этажей: " + floors);
        Console.WriteLine("Квартир: " + apartments + ", подъездов: " + entrances);
        Console.WriteLine("→ Этаж: " + Math.Round(GetFloorHeight(), 2) + " м");
        Console.WriteLine("→ Кв/подъезд: " + GetApartmentsPerEntrance());
        Console.WriteLine("→ Кв/этаж: " + GetApartmentsPerFloor());
    }
}