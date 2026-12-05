using NUnit.Framework;
using System;
using System.IO;

namespace KioskTests;

[TestFixture]
public class LoanKioskTests
{
    [SetUp]
    public void Setup()
    {
        Program.ResetPayment();
    }

    [Test]
    public void Test_ExpectInt_Returns_Positive_Integer()
    {
        var OriginalInp = Console.In;
        try
        {
            Console.SetIn(new StringReader("7\n"));
            Assert.That(Program.ExpectInt(), Is.EqualTo(7));
        }
        finally
        {
            Console.SetIn(OriginalInp);
        }
    }

    [Test]

    public void Test_ExpectInt_Retries_Until_Positive_Integer()
    {
        var OriginalInp = Console.In;
        var OriginalOut = Console.Out;
        try
        {
            var Output = new StringWriter();
            Console.SetIn(new StringReader("abc\n0\ntrue\n-1\n2"));
            Console.SetOut(Output);

            Assert.That(Program.ExpectInt(), Is.EqualTo(2));
            Assert.That(Output.ToString(), Does.Contain("Invalid datatype entered"));
            Assert.That(Output.ToString(), Does.Contain("Expected positive non-zero int"));
            Assert.That(Output.ToString(), Does.Contain("Invalid datatype entered"));
            Assert.That(Output.ToString(), Does.Contain("Expected positive non-zero int"));
        }
        finally
        {
            Console.SetIn(OriginalInp);
            Console.SetOut(OriginalOut);
        }
    }

    [Test]
    public void Test_FindItemIndex_Removes_Invalid_Cases()
    {
        Assert.That(Program.FindItemIndex("abcdefg"), Is.EqualTo(-1));
        Assert.That(Program.FindItemIndex("CAMERA"), Is.EqualTo(0));
        Assert.That(Program.FindItemIndex("  CameRa "), Is.EqualTo(0));
    }

    [Test]
    public void Test_Range_Exceptions_In_CalculateCharge()
    {
        Assert.That(Program.CalculateCharge(1, -4), Is.EqualTo(-1));
        Assert.That(Program.CalculateCharge(-16, 2), Is.EqualTo(-1));
    }

    [Test]
    public void Test_IsValidToken_Handles_Invalid_Cases()
    {
        Assert.That(Program.IsValidToken(-1), Is.EqualTo(false));
        Assert.That(Program.IsValidToken(1000), Is.EqualTo(false));
        Assert.That(Program.IsValidToken(50), Is.EqualTo(true));
        Assert.That(Program.IsValidToken(500), Is.EqualTo(true));
    }

    [Test]
    public void Test_ResetPayment_Clears_Total_After_Adding_Tokens()
    {
        Program.AddToken(100);
        Program.AddToken(50);
        Assert.That(Program.TotalPaid(), Is.EqualTo(150));
        Program.ResetPayment();
        Assert.That(Program.TotalPaid(), Is.EqualTo(0));
    }

    [Test]
    public void Test_AddToken_Rejects_Tokens_Over_Limit()
    {
        int ctr = 0;
        bool Run = true;
        while (Run)
        {
            ctr += 1;
            Run = Program.AddToken(50);
        }   
        Assert.That(ctr, Is.EqualTo(21));
        // 21 is correct outcome because 21st token should be rejected by AddToken()
    }
    // TotalPaid() relies on insertedCount which has been tested so is not needed

    [Test]
    public void Test_MakeRefund_Rejects_Out_Of_Range_Values()
    {
        Assert.That(Program.MakeRefund(-1), Is.EqualTo(new int[0]));
        Assert.That(Program.MakeRefund(0), Is.EqualTo(new int[0]));
        Assert.That(Program.MakeRefund(350), Is.EqualTo(new int[] {200, 100, 50}));
        Assert.That(Program.MakeRefund(-100), Is.EqualTo(new int[0]));
    }
    // ReadLoanDays() relies on ExpectInt() for valid cases and hase a range clamp 1-7, test skipped

    // TakePayment() relies on already tested functions

    // CompleteLoan() relies on CompleteCharge(), removing invalid cases
}