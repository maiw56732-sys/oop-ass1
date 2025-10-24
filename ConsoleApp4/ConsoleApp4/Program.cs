using System;

[Flags]
enum Permissions { None = 0, Read = 1, Write = 2, Delete = 4, Execute = 8 }

class Program
{
    static void Main()
    {
        Permissions userPerm = Permissions.Read | Permissions.Write;
        userPerm |= Permissions.Execute;
        userPerm &= ~Permissions.Write;
        bool hasDelete = userPerm.HasFlag(Permissions.Delete);
        Console.WriteLine(userPerm);
        Console.WriteLine("Has Delete: " + hasDelete);
    }
}
