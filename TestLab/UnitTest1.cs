using CalcClassBr;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace TestLab
{
    [TestClass]
    public class UnitTest1
    {
        //[TestMethod] // Тест: перевірка правильного ділення
        //public void Div_ValidInput_ReturnsCorrectResult()
        //{
        //    int result = CalcClass.Div(10, 2);
        //    Assert.AreEqual(5, result); 
        //}

        //[TestMethod]
        //[ExpectedException(typeof(DivideByZeroException))] // Тест: ділення на 0 має викинути DivideByZeroException
        //public void Div_DivideByZero_ThrowsDivideByZeroException()
        //{
        //    CalcClass.Div(10, 0); // Має викликати помилку: Error 09
        //}

        //[TestMethod]
        //[ExpectedException(typeof(ArgumentOutOfRangeException))] // Тест: переповнення має викинути ArgumentOutOfRangeException
        //public void Div_Overflow_ThrowsArgumentOutOfRangeException()
        //{
        //    CalcClass.Div(long.MaxValue, 1); // Значення виходить за межі int — помилка Error 06
        //}

        //[TestMethod] // Тест: межове значення int (максимальне допустиме)
        //public void Div_MaxIntValue_ReturnsCorrect()
        //{
        //    int result = CalcClass.Div(2147483647, 1); // Має повернути 2147483647
        //    Assert.AreEqual(2147483647, result);
        //}

        //[TestMethod]
        //[ExpectedException(typeof(ArgumentOutOfRangeException))] // Тест: -2147483648 / -1 = вихід за межі int
        //public void Div_MinIntDivideByMinusOne_ThrowsError06()
        //{
        //    CalcClass.Div(-2147483648, -1); // Має викликати помилку Error 06
        //}


        public TestContext TestContext { get; set; }

        [TestMethod]
        [DataSource(
    "System.Data.SqlClient",
    @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=myDB;Integrated Security=True",
    "DivTestCases",
    DataAccessMethod.Sequential)]

        public void Div_FromDatabase_Test()
        {
            long a = Convert.ToInt64(TestContext.DataRow["A"]);
            long b = Convert.ToInt64(TestContext.DataRow["B"]);
            object expectedResultObj = TestContext.DataRow["ExpectedResult"];
            object expectedExceptionObj = TestContext.DataRow["ExpectedException"];

            try
            {
                int actual = CalcClass.Div(a, b);

                if (expectedExceptionObj != DBNull.Value)
                {
                    Assert.Fail($"Очікувався виняток '{expectedExceptionObj}', але отримано результат {actual}");
                }

                int expected = Convert.ToInt32(expectedResultObj);
                Assert.AreEqual(expected, actual, $"Очікувано {expected}, але отримано {actual}");
            }
            catch (Exception ex)
            {
                if (expectedExceptionObj == DBNull.Value)
                {
                    Assert.Fail($"Неочікуваний виняток: {ex.GetType().Name}");
                }

                string expectedException = expectedExceptionObj.ToString();
                Assert.IsTrue(
                    ex.GetType().Name.Contains(expectedException),
                    $"Очікувався виняток '{expectedException}', але отримано '{ex.GetType().Name}'");
            }
        }
    }
}
