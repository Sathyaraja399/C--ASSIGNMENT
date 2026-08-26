using System;

class Program
{
    static void Main()
    {
        bool usernameValid = true;
        bool passwordValid = true;

        // && : Both conditions must be true
        bool loginSuccessful = usernameValid && passwordValid;

        // || : At least one condition must be true
        bool atLeastOneValid = usernameValid || passwordValid;

        // ! : Opposite value
        bool oppositeUsername = !usernameValid;
        bool oppositePassword = !passwordValid;

        if (loginSuccessful)
        {
            Console.WriteLine("Access Granted");
        }
        else
        {
            Console.WriteLine("Access Denied");
        }

        Console.WriteLine("At least one condition is true: " + atLeastOneValid);
        Console.WriteLine("Opposite of username valid: " + oppositeUsername);
        Console.WriteLine("Opposite of password valid: " + oppositePassword);
    }
}