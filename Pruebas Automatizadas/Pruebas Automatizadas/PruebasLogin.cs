using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium.Edge;
using SeleniumExtras.WaitHelpers;
using NUnit.Framework;
using System.Threading; // Necesario para Thread.Sleep

namespace Pruebas_Automatizadas
{
    public class PruebasLogin
    {
        private IWebDriver driver;
        private const string URL_LOGIN = "http://localhost:5216/Login"; // Asegúrate de que esta URL sea correcta.

        // Credenciales CORRECTAS del Agente
        private const string AGENTE_USUARIO_CORRECTO = "123456";
        private const string AGENTE_CLAVE_CORRECTA = "hola123";

        // Credenciales INCORRECTAS
        private const string USUARIO_INCORRECTO = "000000";
        private const string CLAVE_INCORRECTA = "clavemala";

        // Localizadores (¡Definidos por tu código Blazor!)
        private readonly By LOCATOR_CEDULA = By.Id("Cedula");
        private readonly By LOCATOR_CLAVE = By.Id("Clave");
        private readonly By LOCATOR_BOTON_LOGIN = By.Id("btnsesion");
        private readonly By LOCATOR_MODAL_ERROR = By.ClassName("modal-content");
        private readonly By LOCATOR_MENSAJE_ERROR = By.CssSelector(".modal-body p");


        [SetUp]
        public void Setup()
        {
            // 🚨 ¡CAMBIO CLAVE! Inicializar el EdgeDriver
            driver = new EdgeDriver(); // Ahora usa el controlador de Edge
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = System.TimeSpan.FromSeconds(5);
        }

        private void RealizarLogin(string cedula, string clave)
        {
            driver.Navigate().GoToUrl(URL_LOGIN);
            Thread.Sleep(1500); // Pausa de 1.5 segundos después de escribir la Cédula
            driver.FindElement(LOCATOR_CEDULA).SendKeys(cedula);
            Thread.Sleep(1500); // Pausa de 1.5 segundos después de escribir la Cédula
            driver.FindElement(LOCATOR_CLAVE).SendKeys(clave);
            Thread.Sleep(1500); // Pausa de 1.5 segundos después de escribir la Cédula
            driver.FindElement(LOCATOR_BOTON_LOGIN).Click();
            Thread.Sleep(1500); // Pausa de 1.5 segundos después de escribir la Cédula
        }

        // --- 1. CAMINO FELIZ (Credenciales Correctas) ---
        [Test]
        public void A_Agente_LoginExitoso_DebeNavegarAPanelAgente()
        {
            // ACT: Ejecutar el login con credenciales correctas
            RealizarLogin(AGENTE_USUARIO_CORRECTO, AGENTE_CLAVE_CORRECTA);

            // ASSERT: Verificar la redirección a la URL del Agente
            string urlEsperadaAgente = URL_LOGIN.Replace("/Login", "/Agente"); // Se asume la navegación a /Agente

            // Usamos una espera explícita para ser más robustos, esperando que la URL cambie
            WebDriverWait wait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(5));
            wait.Until(driver => driver.Url.Contains("/Agente"));

            Assert.That(driver.Url, Is.EqualTo(urlEsperadaAgente),
                "ERROR: El login exitoso no navegó a la URL esperada del Agente (/Agente).");
        }

        // --- 2. CAMINO MEDIO (Contraseña Incorrecta) ---
        [Test]
        public void B_LoginFallido_ClaveIncorrecta_DebeMostrarModalError()
        {
            // ACT: Ejecutar el login con usuario correcto y clave incorrecta
            RealizarLogin(AGENTE_USUARIO_CORRECTO, CLAVE_INCORRECTA);

            // ASSERT: Verificar el modal de error
            VerificarModalDeError();
        }

        // --- 3. CAMINO PEOR (Ambos Incorrectos) ---
        [Test]
        public void C_LoginFallido_CredencialesIncorrectas_DebeMostrarModalError()
        {
            // ACT: Ejecutar el login con credenciales completamente incorrectas
            RealizarLogin(USUARIO_INCORRECTO, CLAVE_INCORRECTA);

            // ASSERT: Verificar el modal de error
            VerificarModalDeError();
        }

        // Método auxiliar para verificar el modal de error
        private void VerificarModalDeError()
        {
            // 1. Esperar hasta que el modal sea visible (usando el atributo 'style="display: block;"')
            WebDriverWait wait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(5));
            IWebElement modal = wait.Until(ExpectedConditions.ElementIsVisible(LOCATOR_MODAL_ERROR));

            Assert.That(modal.Displayed, Is.True, "El modal de error no es visible después del intento de login fallido.");

            // 2. Verificar el mensaje de error
            IWebElement mensajeElemento = driver.FindElement(LOCATOR_MENSAJE_ERROR);
            string mensajeEsperado = "Cédula o clave incorrectos.";

            Assert.That(mensajeElemento.Text, Is.EqualTo(mensajeEsperado),
                $"El mensaje de error no coincide. Obtenido: {mensajeElemento.Text}");

            // 3. Cerrar el modal para limpiar el estado
            driver.FindElement(By.CssSelector(".modal-footer .btn")).Click();
            wait.Until(ExpectedConditions.InvisibilityOfElementLocated(LOCATOR_MODAL_ERROR));
        }

        [TearDown]
        public void Teardown()
        {
           // driver.Quit();
            driver.Dispose();

        }
    }
}