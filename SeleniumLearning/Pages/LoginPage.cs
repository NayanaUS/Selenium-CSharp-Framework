using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

public class LoginPage
{
    IWebDriver driver;
    WebDriverWait wait;

    public LoginPage(IWebDriver driver)
    {
        this.driver = driver;
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
    }

    By username = By.Id("username");
    By password = By.Id("password");
    By loginButton = By.TagName("button");
    By message = By.Id("message");

    public void EnterUsername(string user)
    {
        wait.Until(d => d.FindElement(username)).SendKeys(user);
    }

    public void EnterPassword(string pass)
    {
        wait.Until(d => d.FindElement(password)).SendKeys(pass);
    }

    public void ClickLogin()
    {
        wait.Until(d => d.FindElement(loginButton)).Click();
    }

    public string GetMessage()
    {
        return wait.Until(d => d.FindElement(message)).Text;
    }
}