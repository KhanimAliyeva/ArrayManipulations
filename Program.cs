namespace ArrayManipulations;

public class Program
{
    static void Main(string[] args)
    {
        Helper helper = new Helper();



        int[] arr = { 1, 2, 3, 4 };
        helper.AddElement(ref arr, 7);
        Console.WriteLine(" New Array is : ");
        //helper.DeleteArrayElement(ref arr, 0);
    }
}
