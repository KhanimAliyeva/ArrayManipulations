namespace ArrayManipulations;

public class Helper
{
    public void AddElement(ref int[] arr, int newElement)
    {
        int newSize = arr.Length + 1;


        int[] newArray = new int[newSize];
        for (int i = 0; i < arr.Length; i++)
        {
            newArray[i] = arr[i];
        }
        newArray[newSize - 1] = newElement;
        arr = newArray;
    }



    public static int[] ResizeArray(int[] arr, int newsize)
    {
        int[] ResizedArray = new int[newsize];
        int size;
        if (arr.Length < newsize)
        {
            size = arr.Length;
        }
        else
        {
            size = newsize;
        }

        for (int i = 0; i < size; i++)
        {
            ResizedArray[i] = arr[i];
        }

        return ResizedArray;

    }




    public void DeleteArrayElement(ref int[] arr, int index)
    {
        if (index < 0 || index >= arr.Length)
        {
            Console.WriteLine("Index is not found");
            return;
        }
        int newSize = arr.Length - 1;
        int[] newArray = new int[newSize];
        for (int i = 0, k = 0; i < arr.Length; i++)
        {
            if (i != index)
            {
                newArray[k++] = arr[i];
            }
        }
        arr = newArray;
    }
}
