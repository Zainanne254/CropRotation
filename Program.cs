using System;

class Program
{
    static string GetNextCrop(string currentCrop)
    {
        if (currentCrop == "Tomatoes" || currentCrop == "Corn")
        {
            return "Beans";
        }
        else if (currentCrop == "Beans")
        {
            return "Carrots";
        }
        else
        {
            return "Lettuce";
        }
    }

    static void Main()
    {
        string[] gardenBeds = { "Tomatoes", "Beans", "Corn", "Carrots" };

        Console.WriteLine("Garden Crop Rotation Planner:\n");

        for (int i = 0; i < gardenBeds.Length; i++)
        {
            string currentCrop = gardenBeds[i];
            string nextCrop = GetNextCrop(currentCrop);

            Console.WriteLine("Bed " + (i + 1));
            Console.WriteLine("Current Crop: " + currentCrop);
            Console.WriteLine("Next Crop: " + nextCrop);
            Console.WriteLine();
        }
    }
}
