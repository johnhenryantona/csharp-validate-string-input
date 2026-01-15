string? readResult;
bool validEntry = false;
Console.WriteLine("Enter your role name (Administrator, Manager, or User):");
do
{
    readResult = Console.ReadLine();

    if (readResult != null)
    {
        if (readResult == "Administrator" || readResult == "Manager" || readResult == "User")
        {
            validEntry = true;
            Console.WriteLine($"Your input value ({readResult}) has been accepted.");
        }
        else
        {
            Console.WriteLine($"The role name that you entered, \"{readResult}\" is not valid. Enter your role name (Administrator, Manager, or User):");
        }
    }
} while (validEntry == false);