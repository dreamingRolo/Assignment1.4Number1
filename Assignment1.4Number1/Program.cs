/* Create a class named "Point" and 2 properties: X and Y coordinate. Instantiate
 * 2 points: P1 and P2. Create a method determine if P2 is to the right or on the left 
 * of P1 or on same axis, by comparing the x coordinates. (if p1.x is more than p2.x, 
 * it is to the right) */



Point P1 = new(5, 3);
Point P2 = new(2, 7);

Point.CompareTwoPoints(P1, P2);

class Point
{
    double XCoordinate { get; set; } 
    double YCoordinate { get; set; }

    public Point(int x, int y)
    {
        XCoordinate = x;
        YCoordinate = y;
    }

    public static void CompareTwoPoints(Point p1, Point p2)
    {
        if (p1.XCoordinate >  p2.XCoordinate)
        {
            Console.WriteLine("P2 is to the left of P1.");
        }
        else if (p1.XCoordinate < p2.XCoordinate)
        {
            Console.WriteLine("P2 is to the right of P1");
        }
        else
        {
            Console.WriteLine("P1 and P2 are on the same axis");
        }
    }

}





