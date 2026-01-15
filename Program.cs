/*
String Input Validation Program - Role Name Validator
Demonstrates string validation with specific allowed values, null checking, and multiple OR conditions.
Prompts the user to enter a valid role name (Administrator, Manager, or User) and validates
that the input exactly matches one of the allowed values.
*/

// Variable to store user input from console
// Nullable (?) to handle potential null return from ReadLine()
string? readResult;

// Flag to control the validation loop
// Remains false until valid role name is entered
bool validEntry = false;

// Display initial prompt with list of valid role names
Console.WriteLine("Enter your role name (Administrator, Manager, or User):");

// Do-while loop ensures prompt executes at least once
// Continues looping until validEntry becomes true
do
{
    // Read user input from console
    readResult = Console.ReadLine();

    // Null check to prevent NullReferenceException
    // ReadLine() can return null in certain scenarios (Ctrl+Z on Windows, redirected input)
    if (readResult != null)
    {
        // Validate input against allowed role names using exact string matching
        // Uses logical OR (||) to check if input matches ANY of the valid roles
        // Note: String comparison is case-sensitive ("admin" != "Administrator")
        if (readResult == "Administrator" || readResult == "Manager" || readResult == "User")
        {
            // Input matches one of the valid roles
            validEntry = true; // Set flag to exit loop
            Console.WriteLine($"Your input value ({readResult}) has been accepted.");
        }
        else
        {
            // Input is not null but doesn't match any valid role name
            // Show what was entered and re-prompt with valid options
            Console.WriteLine($"The role name that you entered, \"{readResult}\" is not valid. Enter your role name (Administrator, Manager, or User):");
        }
    }
    // Note: If readResult is null, loop continues without message (will re-prompt)
} while (validEntry == false); // Continue looping until valid input is received