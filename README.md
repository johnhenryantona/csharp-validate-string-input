# csharp-validate-string-input

A C# console application demonstrating string input validation with specific allowed values.

## Description

This program prompts the user to enter a role name from a predefined list of valid options: "Administrator", "Manager", or "User". The application validates that the input exactly matches one of these three roles and continues prompting until valid input is received. This demonstrates string validation, null checking, and the importance of exact string matching in role-based systems.

## How to Run

```bash
dotnet run
```

## Example Output

### Successful Input
```
Enter your role name (Administrator, Manager, or User):
Manager
Your input value (Manager) has been accepted.
```

### Invalid Input with Retry
```
Enter your role name (Administrator, Manager, or User):
admin
The role name that you entered, "admin" is not valid. Enter your role name (Administrator, Manager, or User):
Admin
The role name that you entered, "Admin" is not valid. Enter your role name (Administrator, Manager, or User):
Administrator
Your input value (Administrator) has been accepted.
```

### Empty/Whitespace Input
```
Enter your role name (Administrator, Manager, or User):

Enter your role name (Administrator, Manager, or User):
   
Enter your role name (Administrator, Manager, or User):
User
Your input value (User) has been accepted.
```

## Valid Role Names

| Role | Description |
|------|-------------|
| Administrator | Full system access and permissions |
| Manager | Moderate access with team management capabilities |
| User | Standard user access with limited permissions |

**Important:** Role names are **case-sensitive**. Only exact matches are accepted.

## Concepts Demonstrated

### 1. String Validation with Exact Matching
Uses equality operator (`==`) to check for exact string matches:
```csharp
if (readResult == "Administrator" || readResult == "Manager" || readResult == "User")
```

### 2. Null Checking
Validates that input is not null before processing:
```csharp
if (readResult != null)
{
    // Safe to compare strings
}
```

**Why null checking matters:**
- `Console.ReadLine()` can return `null` in certain scenarios
- Prevents `NullReferenceException` when comparing strings
- Modern C# best practice for handling nullable reference types

### 3. Multiple OR Conditions
Combines multiple valid options using logical OR (`||`):
```csharp
condition1 || condition2 || condition3
```
If **any** condition is true, the entire expression is true.

### 4. Do-While Loop for Validation
Guarantees at least one prompt and continues until valid input:
```csharp
do {
    // Get and validate input
} while (validEntry == false);
```

### 5. Descriptive Error Messages
Provides clear feedback showing what was entered and what's expected:
```csharp
Console.WriteLine($"The role name that you entered, \"{readResult}\" is not valid...");
```

## Case Sensitivity in String Comparison

### Current Implementation (Case-Sensitive)
```csharp
"Administrator" == "Administrator" // ✅ True
"Administrator" == "administrator" // ❌ False
"Administrator" == "ADMINISTRATOR" // ❌ False
```

### Case-Insensitive Alternative
```csharp
if (readResult.Equals("Administrator", StringComparison.OrdinalIgnoreCase))
{
    // Accepts: Administrator, administrator, ADMINISTRATOR, AdMiNiStRaToR
}
```

### Which Should You Use?

**Use Case-Sensitive when:**
- Security is critical (passwords, API keys)
- Data integrity matters (database lookups)
- Standards require exact formatting

**Use Case-Insensitive when:**
- User convenience is priority
- Input is from non-technical users
- Case doesn't affect meaning

## Validation Approaches Comparison

### 1. Current Approach (Multiple OR)
```csharp
if (input == "Admin" || input == "Manager" || input == "User")
```
✅ Simple and readable  
❌ Verbose for many options

### 2. Array/List Contains
```csharp
string[] validRoles = { "Administrator", "Manager", "User" };
if (validRoles.Contains(readResult))
```
✅ Scalable for many options  
✅ Easy to maintain  
✅ Can be loaded from configuration

### 3. Switch Expression (C# 8.0+)
```csharp
bool isValid = readResult switch
{
    "Administrator" or "Manager" or "User" => true,
    _ => false
};
```
✅ Modern C# syntax  
✅ Concise and readable

### 4. HashSet (Best Performance)
```csharp
HashSet<string> validRoles = new() { "Administrator", "Manager", "User" };
if (validRoles.Contains(readResult))
```
✅ O(1) lookup time  
✅ Best for large datasets  
✅ Prevents duplicates

## Real-World Applications

This validation pattern is essential in:

- **Role-Based Access Control (RBAC)**: Validate user roles before granting permissions
- **Workflow Systems**: Ensure valid status transitions (Pending, Approved, Rejected)
- **Order Processing**: Validate order states (New, Processing, Shipped, Delivered)
- **Ticket Systems**: Validate priority levels (Low, Medium, High, Critical)
- **Game Development**: Validate character classes (Warrior, Mage, Rogue)
- **Survey Applications**: Validate multiple-choice responses
- **Configuration Systems**: Validate environment names (Development, Staging, Production)
- **File Processing**: Validate file types or extensions

## Enhanced Validation Examples

### Case-Insensitive with Trimming
```csharp
string input = readResult?.Trim() ?? "";
if (input.Equals("Administrator", StringComparison.OrdinalIgnoreCase) ||
    input.Equals("Manager", StringComparison.OrdinalIgnoreCase) ||
    input.Equals("User", StringComparison.OrdinalIgnoreCase))
{
    validEntry = true;
}
```

### Using Array with Case-Insensitive Search
```csharp
string[] validRoles = { "Administrator", "Manager", "User" };
if (validRoles.Any(role => role.Equals(readResult, StringComparison.OrdinalIgnoreCase)))
{
    validEntry = true;
}
```

### With Abbreviations Support
```csharp
string normalizedInput = readResult?.ToLower() ?? "";
validEntry = normalizedInput switch
{
    "administrator" or "admin" or "a" => true,
    "manager" or "mgr" or "m" => true,
    "user" or "usr" or "u" => true,
    _ => false
};
```

## Possible Enhancements

### 1. Add Role Descriptions
```csharp
switch (readResult)
{
    case "Administrator":
        Console.WriteLine("Administrator: Full system access");
        break;
    case "Manager":
        Console.WriteLine("Manager: Team management access");
        break;
    case "User":
        Console.WriteLine("User: Standard access");
        break;
}
```

### 2. Display Available Options Dynamically
```csharp
string[] validRoles = { "Administrator", "Manager", "User" };
Console.WriteLine($"Valid roles: {string.Join(", ", validRoles)}");
```

### 3. Suggest Similar Matches
```csharp
if (!validEntry && readResult != null)
{
    if (readResult.ToLower().Contains("admin"))
        Console.WriteLine("Did you mean 'Administrator'?");
    else if (readResult.ToLower().Contains("manage"))
        Console.WriteLine("Did you mean 'Manager'?");
}
```

### 4. Add Attempt Limit
```csharp
int attempts = 0;
const int maxAttempts = 3;

do
{
    // Validation logic
    
    if (!validEntry)
    {
        attempts++;
        if (attempts >= maxAttempts)
        {
            Console.WriteLine("Too many invalid attempts. Access denied.");
            return;
        }
    }
} while (!validEntry);
```

### 5. Load Valid Roles from Configuration
```csharp
// appsettings.json
{
    "ValidRoles": ["Administrator", "Manager", "User", "Guest"]
}

// Code
var validRoles = configuration.GetSection("ValidRoles").Get<string[]>();
```

## Common Pitfalls to Avoid

### ❌ No Null Check
```csharp
if (readResult == "Administrator") // Potential NullReferenceException
```

### ✅ Proper Null Check
```csharp
if (readResult != null && readResult == "Administrator")
```

### ❌ Case Sensitivity Issues
```csharp
// User enters "administrator" - rejected even though intent is clear
if (readResult == "Administrator")
```

### ✅ User-Friendly Case Handling
```csharp
if (readResult.Equals("Administrator", StringComparison.OrdinalIgnoreCase))
```

### ❌ Not Handling Whitespace
```csharp
// User enters " Administrator " - rejected due to spaces
if (readResult == "Administrator")
```

### ✅ Trim Whitespace
```csharp
if (readResult?.Trim() == "Administrator")
```

### ❌ No Validation Feedback
```csharp
// User doesn't know what went wrong
Console.WriteLine("Invalid input");
```

### ✅ Specific Error Messages
```csharp
Console.WriteLine($"'{readResult}' is not valid. Choose: Administrator, Manager, or User");
```

## Code Structure

```
Program.cs
├── Variable Initialization
│   ├── readResult (nullable string for user input)
│   └── validEntry (boolean flag for loop control)
├── Initial Prompt
└── Validation Loop (do-while)
    ├── Read Input
    ├── Null Check
    │   └── Value Validation
    │       ├── Check against valid roles (OR conditions)
    │       ├── Accept valid input
    │       └── Reject invalid input with feedback
    └── Loop Condition Check
```

## Security Considerations

### Why Exact Matching Matters
In role-based systems, incorrect role validation can lead to:
- **Privilege Escalation**: Users gaining unauthorized access
- **Data Breaches**: Accessing restricted information
- **System Compromise**: Performing administrative actions

### Best Practices
1. **Whitelist Approach**: Only allow known-good values (✅ Current implementation)
2. **Case Sensitivity**: Keep exact matching for security-critical systems
3. **Validation Logging**: Log invalid role attempts for security monitoring
4. **Sanitization**: Always validate before using in security contexts

```csharp
// Log invalid attempts
if (!validEntry)
{
    Logger.Warning($"Invalid role attempted: {readResult} at {DateTime.Now}");
}
```

## Learning Outcomes

After completing this project, you should understand:
- ✅ How to validate string input against allowed values
- ✅ How to properly check for null before string operations
- ✅ How to use multiple OR conditions for validation
- ✅ How to provide user-friendly error messages
- ✅ The importance of case sensitivity in security contexts
- ✅ How to implement do-while loops for input validation
- ✅ How nullable reference types work in modern C#

## Challenge Yourself

Try implementing these variations:
1. Make the validation case-insensitive
2. Support role abbreviations (Admin, Mgr, Usr)
3. Load valid roles from a text file
4. Add a "Guest" role with read-only access description
5. Implement fuzzy matching to suggest corrections
6. Create a method that returns a Role enum instead of string
7. Add multilingual role name support
8. Implement role hierarchy (Administrator > Manager > User)
