using System;
using System.Reflection;
class Everest{

    public static bool Check(string str)
    {
        var fuji = Assembly.Load("AWS.Horizon.Fuji").CreateInstance("AWS.Horizon.Fuji.FujiLibrary");
        // Use reflection to create MatterhornLibrary instance from AWS.Horizon.Matterhorn assembly
        Type matterhornType = Assembly.Load("AWS.Horizon.Matterhorn").GetType("AWS.Horizon.Matterhorn.MatterhornLibrary");
        dynamic matterhorn = Activator.CreateInstance(matterhornType);
        return ((dynamic)fuji).Check(str) || matterhorn.Check(str) || str == "everest";
    }
    
    static void Main(string[] args)
    {
        if (args.Length > 0)
        {
            Console.WriteLine("Check: " + Check(args[0]));
        }
        else
        {
            Console.WriteLine("Please provide an input.");
        }
    }
}