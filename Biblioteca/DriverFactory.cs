using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Appium.Enums;
using OpenQA.Selenium.Appium.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MobileAutomation.Biblioteca
{

    public class DriverFactory
    {
        private static AndroidDriver Driver;

        public static IWebDriver GetDriver()
        {
            if (Driver == null)
            {
                Uri ServerUri = new Uri(Environment.GetEnvironmentVariable("APPIUM_HOST") ?? "http://127.0.0.1:4723/");
                var DriverOptions = new AppiumOptions()
                {
                    AutomationName = AutomationName.AndroidUIAutomator2,
                    PlatformName = "Android",
                    DeviceName = "Android Emulator",
                };

                DriverOptions.AddAdditionalAppiumOption("appPackage", "com.sec.android.app.popupcalculator");
                DriverOptions.AddAdditionalAppiumOption("appActivity", "Calculator");
                // NoReset assumes the app com.google.android is preinstalled on the emulator
                DriverOptions.AddAdditionalAppiumOption("noReset", true);

                Driver = new AndroidDriver(ServerUri, DriverOptions, TimeSpan.FromSeconds(180));
                Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            }

            return Driver;
        }
        public static void LimparDriver()
        {
            Driver = null;
        }

        public void TesteInicial()
        {
            GetDriver();
        }

    }
}