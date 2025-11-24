// See https://aka.ms/new-console-template for more information
Console.WriteLine("Welcome to Tab club!");
PrintClubRules(4);

static void PrintClubRules(int tabSize) {
    Console.WriteLine($"1. Each tab is represented by {tabSize} spaces.");
    Console.WriteLine("2. Always use tabs for indentation.");
    Console.WriteLine("3. No spaces allowed in the codebase.");
}
