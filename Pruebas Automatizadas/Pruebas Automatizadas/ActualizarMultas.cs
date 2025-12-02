
namespace Pruebas_Automatizadas
{
    using NUnit.Framework;
    using OpenQA.Selenium;
    using OpenQA.Selenium.Edge;
    using OpenQA.Selenium.Support.UI;
    using SeleniumExtras.WaitHelpers;
    using System.Threading;

    [TestFixture]
    public class NavegacionAgente
    {
        private IWebDriver driver;

        // URLs
        private const string URL_BASE = "http://localhost:5216";
        private const string URL_LOGIN = URL_BASE + "/Login";
        private const string URL_AGENTE = URL_BASE + "/Agente";
        private const string URL_COMISION = URL_BASE + "/Agente/Comision";

        // Credenciales (reutilizadas de tus pruebas anteriores)
        private const string AGENTE_USUARIO_CORRECTO = "123456";
        private const string AGENTE_CLAVE_CORRECTA = "hola123";

        // Localizadores de Login
        private readonly By LOCATOR_CEDULA = By.Id("Cedula");
        private readonly By LOCATOR_CLAVE = By.Id("Clave");
        private readonly By LOCATOR_BOTON_LOGIN = By.Id("btnsesion");

        // Localizadores de Navegación
        // Enlace "Comision" en la barra de navegación (usando el texto del enlace)
        private readonly By LOCATOR_ENLACE_COMISION = By.XPath("//a[text()='Comision']");

        // Localizador para el título de la página de Comisiones
        private readonly By LOCATOR_TITULO_COMISION = By.XPath("//h2[text()='COMISION POR MES 💰']");


        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            driver = new EdgeDriver();
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = System.TimeSpan.FromSeconds(5);

            // Realizar Login antes de todas las pruebas
            RealizarLogin(AGENTE_USUARIO_CORRECTO, AGENTE_CLAVE_CORRECTA);
        }

        private void RealizarLogin(string cedula, string clave)
        {
            driver.Navigate().GoToUrl(URL_LOGIN);

            // Sinchronization for login fields
            WebDriverWait loginWait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(10));
            loginWait.Until(ExpectedConditions.ElementIsVisible(LOCATOR_CEDULA));

            driver.FindElement(LOCATOR_CEDULA).SendKeys(cedula);
            driver.FindElement(LOCATOR_CLAVE).SendKeys(clave);
            driver.FindElement(LOCATOR_BOTON_LOGIN).Click();

            // Esperar que la URL cambie a /Agente para confirmar el login.
            loginWait.Until(d => d.Url.Contains(URL_AGENTE));
            Thread.Sleep(2000); // Pausa para Blazor Server
        }

        // --- PRUEBA DE NAVEGACIÓN A COMISIONES ---
        [Test]
        public void A_Navegar_A_Comision_Desde_Agente()
        {
            // Asegurarse de estar en la página base /Agente
            driver.Navigate().GoToUrl(URL_AGENTE);

            WebDriverWait wait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(10));

            // 1. Esperar que el enlace de Comisiones sea clickeable
            wait.Until(ExpectedConditions.ElementToBeClickable(LOCATOR_ENLACE_COMISION));

            // 2. Hacer clic en el enlace de Comisiones
            driver.FindElement(LOCATOR_ENLACE_COMISION).Click();

            // 3. Verificar la Navegación

            // Esperar que la URL cambie a la página de Comisiones
            wait.Until(driver => driver.Url == URL_COMISION);

            // 4. Verificar el Contenido (Opcional, pero recomendado)

            // Esperar que el título de la página de Comisiones sea visible
            IWebElement tituloComision = wait.Until(ExpectedConditions.ElementIsVisible(LOCATOR_TITULO_COMISION));

            // Asertos finales
            Assert.That(driver.Url, Is.EqualTo(URL_COMISION),
                "La navegación falló, la URL no es la esperada.");

            Assert.That(tituloComision.Text, Does.Contain("COMISION POR MES"),
                "El contenido de la página de Comisiones no se cargó correctamente.");
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            driver.Dispose();
        }
    }
}