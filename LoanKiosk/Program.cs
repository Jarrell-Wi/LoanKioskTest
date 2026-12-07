// Campus Equipment Loan Kiosk - intentionally buggy assessment starter
// -----------------------------------------------------------------------------
// Behaviour specification for the FIXED program
//
// Equipment and daily loan charge:
//   1 / "Camera"       : 300p per day
//   2 / "Tripod"       : 150p per day
//   3 / "Audio Recorder": 250p per day
//
// Rules:
// - Equipment selection is case-insensitive and ignores leading/trailing spaces.
// - A loan lasts 1 to 7 days inclusive.
// - Accepted payment tokens (pence): 500, 200, 100, 50.
// - The user inserts tokens until the total paid is at least the loan charge.
// - Any overpayment is returned using the fewest possible accepted tokens.
// - Invalid selections, non-numeric input, negative values, unsupported tokens,
//   and storage limits must be handled without crashing.
// - Exact payment must produce "No refund due".
// - A refund value of zero or less should produce an empty array.
// - The fixed payment store can hold 20 tokens; attempts to exceed this
//   capacity must be rejected safely.
//
// Student task
// 1. Find and fix syntax/compilation, runtime, and logic errors.
// 2. Use breakpoints, stepping, watches, and exception information as evidence.
// 3. Make input/output robust using appropriate error handling.
// 4. Write meaningful unit tests for the public helper methods below.
//
// IMPORTANT: Keep the public method names and signatures unchanged as your 
// solution will be partly evaluated by unit tests defined by us, in addition 
// to the unit tests you will write. You may add private helper methods.
// -----------------------------------------------------------------------------

using System;
using System.Security.Principal;

public static class Program
{
    public static string[] ITEMS = { "Camera", "Tripod", "Audio Recorder" };
    public static int[] DAILY_RATES = { 300, 150, 250 }; // Tripod price fix
    public static int[] VALID_TOKENS = { 500, 200, 100, 50 };

    private static int[] insertedTokens = new int[20];
    private static int insertedCount = 0;

    // Returns 0..2 for a valid number/name, otherwise -1.

    // Whitespcace is stripped from the start and end of the string, and case is ignored.
    public static string StripLeading(string Word)
    {
        if (string.IsNullOrWhiteSpace(Word)){return "";}
        if (Word[0] == ' ' ){ return StripLeading(Word[1..]);}
        return Word;
    }
    public static string StripTrailing(string Word)
    {
        if (string.IsNullOrWhiteSpace(Word)){return "";}
        if (Word[^1] == ' '){ return StripTrailing(Word[0..^1]);}
        return Word;
    }
    // Returns a positive non-zero int, or throws an exception if no more input is available.
    public static int ExpectInt()
    {
        bool Invalid = true;
        while (Invalid)
        {
            string Expected = Console.ReadLine()!;
            if (Expected == null){ throw new InvalidOperationException("No more input available");}
            try
            {
                int Attempt = Convert.ToInt32(Expected);
                if (Attempt > 0) {return Attempt;}
                Console.WriteLine("Valid datatype entered\n>Expected positive non-zero int");
            }
            catch
            {
                Console.WriteLine("Invalid datatype entered\n>Expected int");
            }
        }
        return 0;
    }
    // Returns the index of item, -1 if not found
    public static int FindItemIndex(string userInput)
    {   
        if (string.IsNullOrWhiteSpace(userInput)) {return -1;} // remove potential causes for recursive crash

        userInput = StripTrailing(StripLeading(userInput.ToLower())); // normalise string and remove case sensitivity
        if (userInput == "1") return 0;
        if (userInput == "2") return 1; //semicolon
        if (userInput == "3") return 2;

        for (int i = 0; i < ITEMS.Length; i++)
        {
            if (ITEMS[i].ToLower() == userInput)
                return i;
        }
        return -1;
    }

    // Returns the total charge, or -1 for an invalid item or duration.
    public static int CalculateCharge(int itemIndex, int days)
    {
        if (itemIndex < 0 || itemIndex >= DAILY_RATES.Length) // >= to prevent OutOfRangError from 3
            return -1;

        if (days < 1 || days > 7) // swapped to OR to prevent invalid days from being accepted
            return -1;

        return DAILY_RATES[itemIndex] * days; // + -> *
    }

    public static bool IsValidToken(int token)
    {
        for (int i = 0; i <= VALID_TOKENS.Length - 1; i++) // prevent overflow in for loop
        {
            if (VALID_TOKENS[i] == token)
                return true;
        }
        return false;
    }

    // Clears payment state so a new transaction starts from zero.
    public static void ResetPayment()
    {
        insertedCount = 0;
    }

    // Returns true when the token was stored; false when storage is full.
    public static bool AddToken(int token)
    {
        if (insertedCount >= insertedTokens.Length) {return false;} // Prevent crash on 21st Token
        insertedTokens[insertedCount] = token;
        insertedCount++;
        return true;
    }

    public static int TotalPaid()
    {
        int total = 0;
        for (int i = 0; i <= insertedCount - 1; i++) // prevent OutOfRangeError when incrementing insertedCount to 20 
        {
            total += insertedTokens[i];
        }
        return total;
    }

    // Returns refund tokens in descending denomination order.
    // Examples: 350 -> [200, 100, 50], 0 -> [].
    public static int[] MakeRefund(int refundPence)
    {
        if (refundPence <= 0) { return new int[0];} // prevent allocation of negative size
        int[] refund = new int[refundPence / 50 + 1];
        int count = 0;

        while (refundPence >= 0)
        {
            bool tokenAdded = false;
            for (int i = 0; i < VALID_TOKENS.Length; i++)
            {
                int token = VALID_TOKENS[i];
                if (refundPence >= token)
                {
                    refund[count] = token;
                    count++;
                    refundPence = refundPence - token;
                    tokenAdded = true;
                    break;
                }
            }

            if (!tokenAdded)
                break;
        }

        int[] trimmed = new int[count];
        for (int i = 0; i < count; i++)
            trimmed[i] = refund[i];

        return trimmed;
    }

    public static int ReadLoanDays()
    {
        Console.Write("Loan duration in days (1-7): ");
        int days = ExpectInt();
        while (days > 7 || days < 1) {Console.WriteLine("not range 1-7"); days = ExpectInt();} // proper prevntion of time outside of day range
        return days;
    }

    public static void TakePayment(int charge)
    {
        Console.WriteLine($"Charge: {charge}p. Accepted tokens: 500, 200, 100, 50.");

        while (TotalPaid() < charge)
        {
            if (insertedCount == 20)
            {
                Console.WriteLine("Max amount of tokens reached, refunding payment"); // max token condition
                foreach (int i in MakeRefund(TotalPaid())){Console.WriteLine($">{i}");}
                ResetPayment();
                insertedTokens = new int[20];
                // reset payment state to allow user to start again
            }
            else
            {
                Console.Write("Insert token (p): ");
                int token = ExpectInt();

                if (!IsValidToken(token))
                {
                    Console.WriteLine("Unsupported token.");
                }
                else
                {
                    AddToken(token);
                }
            }
        }
        if (charge == TotalPaid()) {Console.WriteLine("No refund due.");}
        else if (TotalPaid() > charge) {foreach (int i in MakeRefund(TotalPaid() - charge)){Console.WriteLine($"{i}");}}
    }

    public static void CompleteLoan(int itemIndex, int days) // Changed to take 3 routes Insufficient Funds, Exact Payment and change dispensing
    {   // Get total cost
        int charge = CalculateCharge(itemIndex, days);
        // Check if valid charge, flag invalid loan details if not
        bool isValidCharge = charge >= 0;
        if (!isValidCharge) {Console.WriteLine("Invalid loan details"); return;}
        // Get total paid based on insertedTokens array sum
        int paid = TotalPaid();
        // Insufficient funds
        if (paid < charge)
        {
            Console.WriteLine("Insufficient payment, loan not confirmed.");
        }
        // Exact funds
        else if (paid == charge)
        {
            Console.WriteLine($"Loan confirmed: {ITEMS[itemIndex]} for {days} day(s). No refund due.");
        }
        // Overpayment, calculate refund and display using difference of paid and charge
        else
        {
            int refundDue = paid - charge;
            int[] refundTokens = MakeRefund(refundDue);
            Console.WriteLine($"Loan confirmed: {ITEMS[itemIndex]} for {days} day(s).");
            Console.WriteLine($"Refund due: {refundDue}p in {refundTokens.Length} token(s).");
        }
    }

    public static void Main(string[] args)
    {
        ResetPayment();

        Console.WriteLine("Campus Equipment Loan Kiosk");
        Console.WriteLine("1) Camera 300p/day  2) Tripod 150p/day  3) Audio Recorder 250p/day");
        Console.Write("Select equipment by number or name: ");

        string choice = Console.ReadLine()!;
        choice = StripLeading(StripTrailing(choice));
        int selectedItem = FindItemIndex(choice);

        if (selectedItem == -1)
        {
            Console.WriteLine("Unknown selection. Defaulting to Camera.");
            selectedItem = 0;
        }

        int days = ReadLoanDays();
        int charge = CalculateCharge(selectedItem, days);
        Console.WriteLine($"Selected {ITEMS[selectedItem]} for {days} day(s): {charge}p");

        TakePayment(charge);
        CompleteLoan(selectedItem, days);
        Console.WriteLine("Transaction complete.");
    }
}
