using System;
using Appium;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Support.Extensions;
using NUnit.Framework;
using Reqnroll;
using static MobileAutomation.Biblioteca.DriverFactory;

namespace MobileAutomation.Tests.StepDefinitions
{
    [Binding]
    public class CalculadoraStepDefinitions
    {
        [Then("Valido que aplicativo de calculadora foi iniciado")]
        public void ThenValidoQueAplicativoDeCalculadoraFoiIniciado()
        {
            Assert.True(GetDriver().FindElement(MobileBy.AccessibilityId("Alternar entre mais e menos")).Text.Equals("+/−"));
        }

        [When("Clico no numero Oito")]
        public void WhenClicoNoNumeroOito()
        {
            GetDriver().FindElement(MobileBy.AccessibilityId("8")).Click();
        }

        [When("Clico no botão mais")]
        public void WhenClicoNoBotaoMais()
        {
            GetDriver().FindElement(MobileBy.AccessibilityId("Mais")).Click();
        }

        [When("Seleciono o Numero Sete")]
        public void WhenSelecionoONumeroSete()
        {
            GetDriver().FindElement(MobileBy.AccessibilityId("7")).Click();
        }

        [When("Clico no botao Igual")]
        public void WhenClicoNoBotaoIgual()
       {
            GetDriver().FindElement(MobileBy.AccessibilityId("Cálculo")).Click();
        }

        [Then("Valido que resultado final foi o valor Quinze")]
        public void ThenValidoQueResultadoFinalFoiOValorQuinze()
        {
            Assert.True(GetDriver().FindElement(MobileBy.AndroidUIAutomator("new UiSelector().resourceId(\"com.sec.android.app.popupcalculator:id/calc_edt_formula\")")).Text.Equals("15 Resultado do cálculo"));
        }

        [When("Clico no botão multiplicacao")]
        public void WhenClicoNoBotaoMultiplicacao()
        {
            GetDriver().FindElement(MobileBy.AccessibilityId("Multiplicação")).Click();
        }

        [Then("Valido que resultado final foi o valor Quarenta e nove")]
        public void ThenValidoQueResultadoFinalFoiOValorQuarentaENove()
        {
            Assert.True(GetDriver().FindElement(MobileBy.AndroidUIAutomator("new UiSelector().resourceId(\"com.sec.android.app.popupcalculator:id/calc_edt_formula\")")).Text.Equals("49 Resultado do cálculo"));
        }
    }
}
