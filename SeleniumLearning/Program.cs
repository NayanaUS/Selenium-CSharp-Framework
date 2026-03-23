using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;

class Program
{
    static void Main()
    {
        IWebDriver driver = new ChromeDriver();

        driver.Navigate().GoToUrl("file:///D:/AutomationProjects/login.html");
        driver.Manage().Window.Maximize();

        driver.FindElement(By.Id("username")).SendKeys("admin");
        driver.FindElement(By.Id("password")).SendKeys("1234");
        driver.FindElement(By.TagName("button")).Click();

        // Explicit Wait
        WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

        IWebElement messageElement = wait.Until(
            d => driver.FindElement(By.Id("message"))
        );

        string message = messageElement.Text;

        Console.WriteLine(message);

        if (message.Contains("Login Successful"))
        {
            Console.WriteLine("Login Test Passed ✅");
        }
        else
        {
            Console.WriteLine("Login Test Failed ❌");
        }

        driver.Quit();
    }
}