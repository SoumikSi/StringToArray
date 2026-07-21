
/* Implement the split fun */
class StringArray
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter the string convert to array:");
        string str = Console.ReadLine();

        StringToArray(str);

    }

    public static void StringToArray(string str)
    {
        string[] arr = new string[str.Length];
        for(int i = 0; i < str.Length; i++)
        {
            arr[i] = str[i].ToString();

        }

        foreach(string s in arr)
        {
            Console.WriteLine(s);
        }
    }
}