using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;

class LoginTest
{
    static void Main()
    {
        IWebDriver driver = new ChromeDriver();

        driver.Navigate().GoToUrl("file:///D:/AutomationProjects/login.html");
        driver.Manage().Window.Maximize();

        // Create object of Page
        LoginPage loginPage = new LoginPage(driver);

        // Perform actions
        loginPage.EnterUsername("admin");
        loginPage.EnterPassword("1234");
        loginPage.ClickLogin();

        string message = loginPage.GetMessage();

        Console.WriteLine(message);

        if (message.Contains("Login Successful"))
        {
            Console.WriteLine("Test Passed ✅");
        }
        else
        {
            Console.WriteLine("Test Failed ❌");
        }

        driver.Quit();
    }
}