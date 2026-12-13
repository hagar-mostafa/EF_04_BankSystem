
#region Notes 
/*

==> By default EF Core stores an enum as its number. HasConversion<string>() stores its name instead, and converts it back to the enum when reading.
==> Cascade when the child is only a part or detail of the parent and is worthless without it. Examples are an order's line items or a post's likes.
==> Restrict when the child is important on its own or is a historical record. The delete is refused while children exist, so you have to deal with them first.
 */
#endregion


public class  Program
{
    public static void Main(string[] args)
    {
        
    }
}