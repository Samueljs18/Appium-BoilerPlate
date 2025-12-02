using Reqnroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MobileAutomation.Biblioteca.DriverFactory;

namespace MobileAutomation.Biblioteca
{
    [Binding]
    public class Hooks
    {
        [BeforeTestRun]
        public static void ConfiguracaoInicial()
        {
            GetDriver();
        }

        [AfterTestRun]
        public static void TearDownDriver()
        {
            if (GetDriver() != null)
            {
                GetDriver().Quit();
                GetDriver().Dispose();
                LimparDriver();
            }
        }

    }
}
