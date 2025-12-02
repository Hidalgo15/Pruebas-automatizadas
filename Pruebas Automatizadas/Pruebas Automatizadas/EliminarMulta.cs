using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium.Edge;
using SeleniumExtras.WaitHelpers;
using NUnit.Framework;

namespace Pruebas_Automatizadas
{
    [TestFixture] // Atributo recomendado para clases que usan OneTimeSetUp
    public class EliminarMulta
    {
        private IWebDriver driver;

        // URLs
        private const string URL_BASE = "http://localhost:5216";
        private const string URL_LOGIN = URL_BASE + "/Login";
        private const string URL_AGENTE = URL_BASE + "/Agente";
        private const string URL_AÑADIR_MULTA = URL_BASE + "/Agente/Añadir";

        // Credenciales CORRECTAS del Agente
        private const string AGENTE_USUARIO_CORRECTO = "123456";
        private const string AGENTE_CLAVE_CORRECTA = "hola123";
        private const string NOMBRE_MULTA_PRUEBA = "Multa Temporal para Eliminar"; // Nombre único para la prueba

        // Localizadores comunes
        private readonly By LOCATOR_CEDULA = By.Id("Cedula");
        private readonly By LOCATOR_CLAVE = By.Id("Clave");
        private readonly By LOCATOR_BOTON_LOGIN = By.Id("btnsesion");
//        private readonly By LOCATOR_BOTON_AGREGAR_MULTA = By.CssSelector("div.text-end > button.btn-primary");

        private readonly By LOCATOR_BOTON_AGREGAR_MULTA = By.CssSelector("div.text-end > buttom.btn-primary");

        // Localizador de Anclaje de Contenido (NUEVO/REUTILIZADO)
        private readonly By LOCATOR_TITULO_AGREGADOS = By.XPath("//h2[text()='AGREGADOS']");

        // Localizadores del Formulario (Necesarios para CrearMultaDePrueba)
        private readonly By LOCATOR_NOMBRE = By.Id("Nombre");
        private readonly By LOCATOR_DESCRIPCION = By.Id("Descripcion");
        private readonly By LOCATOR_LATITUD = By.Id("Latitud");
        private readonly By LOCATOR_LONGITUD = By.Id("Longitud");
        private readonly By LOCATOR_FOTO = By.Id("Foto");
        private readonly By LOCATOR_FECHA = By.Id("Fecha");
        private readonly By LOCATOR_CONCEPTO = By.Id("ConceptoId");
        private readonly By LOCATOR_BOTON_GUARDAR = By.CssSelector("button[type='submit']");

        // Localizadores ESPECÍFICOS DE ELIMINACIÓN
        // Busca el botón 'Eliminar' en la primera fila de la tabla
        private readonly By LOCATOR_BOTON_ELIMINAR_FILA = By.XPath("//table/tbody/tr[1]//button[text()='Eliminar']");

        // Localizadores del Modal de Confirmación
        private readonly By LOCATOR_MODAL_CONFIRMACION = By.CssSelector(".modal[style*='display: block']");
        private readonly By LOCATOR_BOTON_ELIMINAR_MODAL = By.CssSelector(".modal-footer button.btn-danger");

        // Localizador del contenedor del formulario de añadir multa
        private readonly By LOCATOR_CONTENEDOR_FORMULARIO = By.CssSelector("div.container > form");


        // =========================================================
        // 1. INICIALIZACIÓN GLOBAL (Ejecuta solo UNA vez)
        // =========================================================

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            // Nota: Si el error persiste, la causa es el driver o la configuración de Blazor/sesión.
            // Asegúrate de tener los drivers de Edge actualizados.
            driver = new EdgeDriver();
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = System.TimeSpan.FromSeconds(5);

            RealizarLogin(AGENTE_USUARIO_CORRECTO, AGENTE_CLAVE_CORRECTA);
        }

        private void RealizarLogin(string cedula, string clave)
        {
            driver.Navigate().GoToUrl(URL_LOGIN);

            Thread.Sleep(500);
            driver.FindElement(LOCATOR_CEDULA).SendKeys(cedula);
            Thread.Sleep(500);
            driver.FindElement(LOCATOR_CLAVE).SendKeys(clave);
            Thread.Sleep(500);
            driver.FindElement(LOCATOR_BOTON_LOGIN).Click();

            // Esperamos que la URL cambie a /Agente para confirmar el login.
            WebDriverWait postLoginWait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(15));
            postLoginWait.Until(d => d.Url.Contains(URL_AGENTE));

            // Pausa para que Blazor Server complete la inicialización del DOM.
            Thread.Sleep(2000);
        }


        // =========================================================
        // 2. CONFIGURACIÓN POR TEST (Ejecuta antes del test G)
        // =========================================================

        [SetUp]
        public void SetupPorTest()
        {
            /*
            // Navegamos a la URL para recargar el estado inicial de la tabla
            driver.Navigate().GoToUrl(URL_AGENTE);

            // Esperamos que un elemento clave esté listo para la interacción, 
            // asegurando que el DOM de Blazor se ha estabilizado.
            WebDriverWait wait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(15));
            wait.Until(ExpectedConditions.ElementToBeClickable(LOCATOR_BOTON_AGREGAR_MULTA));*/

            // Navegamos a la URL para recargar el estado inicial de la tabla
            driver.Navigate().GoToUrl(URL_AGENTE);

            // 🚨 SOLUCIÓN CLAVE: Esperamos el TÍTULO "AGREGADOS" para asegurar que 
            // Blazor cargó el componente Agente (y no redirigió a /Login).
            WebDriverWait wait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(15));

            // 1. Esperamos por un elemento interno y seguro (el título).
            wait.Until(ExpectedConditions.ElementIsVisible(LOCATOR_TITULO_AGREGADOS));

            // 2. Esperamos que el botón esté listo para el clic.
            wait.Until(ExpectedConditions.ElementToBeClickable(LOCATOR_BOTON_AGREGAR_MULTA));
        }


        // =========================================================
        // 3. MÉTODOS AUXILIARES
        // =========================================================

        /// <summary>Crea una multa y regresa a /Agente.</summary>
        /// 
        /*
        private void CrearMultaDePrueba(string nombreMulta)
        {
            driver.Navigate().GoToUrl(URL_AÑADIR_MULTA);

            // 🚨 AJUSTE 1: Aumentamos el tiempo de espera a 15s para dar tiempo al servidor Blazor.
            WebDriverWait wait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(15));

            // 🚨 AJUSTE 2: Esperamos el contenedor del formulario completo, que indica que Blazor cargó el DOM.
            wait.Until(ExpectedConditions.ElementIsVisible(LOCATOR_CONTENEDOR_FORMULARIO));

            // Opcional: Pausa breve para que el InputDate se inicialice
            Thread.Sleep(500);

            // 1. Campos de Texto (InputText)
            // Ya no necesitamos esperar la visibilidad del LOCATOR_NOMBRE porque esperamos el contenedor.
            driver.FindElement(LOCATOR_NOMBRE).SendKeys(nombreMulta);
            driver.FindElement(LOCATOR_DESCRIPCION).SendKeys("Multa para eliminación.");
            driver.FindElement(LOCATOR_FOTO).SendKeys("http://ruta/a/foto_falsa.jpg");

            // 2. Campos Numéricos (InputNumber)
            driver.FindElement(LOCATOR_LATITUD).Clear();
            driver.FindElement(LOCATOR_LATITUD).SendKeys("18.475");

            driver.FindElement(LOCATOR_LONGITUD).Clear();
            driver.FindElement(LOCATOR_LONGITUD).SendKeys("-69.931");

            // 3. Campo de Fecha (InputDate)
            DateTime fechaFija = new DateTime(2025, 12, 1);
            string fechaFormateada = DateTime.Now.ToString("yyyy-MM-dd");
            // Asegurarse de que el campo de fecha esté interactivo
            driver.FindElement(LOCATOR_FECHA).Clear();
            driver.FindElement(LOCATOR_FECHA).SendKeys(fechaFormateada);

            // 4. InputSelect
            IWebElement selectConcepto = driver.FindElement(LOCATOR_CONCEPTO);
            SelectElement selector = new SelectElement(selectConcepto);
            selector.SelectByText("Exceso de velocidad");

            // 5. Guardar
            driver.FindElement(LOCATOR_BOTON_GUARDAR).Click();

            // Esperar que regrese a /Agente
            wait.Until(driver => driver.Url == URL_AGENTE);
        }
        */

        /// <summary>Cuenta el número de filas en la tabla que contienen el nombre de la multa.</summary>
        private int ContarMultasPorNombre(string nombre)
        {
            // Busca todas las celdas de la columna 'Nombre' que contengan el texto exacto.
            var filas = driver.FindElements(By.XPath($"//table/tbody//td[text()='{nombre}']"));
            return filas.Count;
        }


        // =========================================================
        // 4. PRUEBA DE ELIMINACIÓN
        // =========================================================

        [Test]
        public void G_Agente_EliminarMulta_Exitoso()
        {
            WebDriverWait wait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(10));

            // 1. **Prerrequisito: Asegurar que haya una multa para eliminar**
            // Si la multa de prueba no existe, la creamos.
            if (ContarMultasPorNombre(NOMBRE_MULTA_PRUEBA) == 0)
            {
                //CrearMultaDePrueba(NOMBRE_MULTA_PRUEBA);
                // Forzar un refresh del Setup para que el botón de eliminar sea accesible
                driver.Navigate().GoToUrl(URL_AGENTE);
                wait.Until(ExpectedConditions.ElementToBeClickable(LOCATOR_BOTON_AGREGAR_MULTA));
            }

            // Verificar que la multa de prueba existe
            Assert.That(ContarMultasPorNombre(NOMBRE_MULTA_PRUEBA), Is.GreaterThanOrEqualTo(1),
                "ERROR: Falló el prerrequisito. No se encontró la multa temporal para eliminar.");

            // 2. **Paso 1: Clic en el botón "Eliminar" de la primera fila**
            IWebElement eliminarBotonFila = driver.FindElement(LOCATOR_BOTON_ELIMINAR_FILA);
            eliminarBotonFila.Click();

            // 3. **Paso 2: Confirmar en el Modal**

            // Esperar a que el modal de confirmación aparezca
            wait.Until(ExpectedConditions.ElementIsVisible(LOCATOR_MODAL_CONFIRMACION));

            // Clic en el botón "Eliminar" dentro del modal
            IWebElement eliminarBotonModal = driver.FindElement(LOCATOR_BOTON_ELIMINAR_MODAL);
            eliminarBotonModal.Click();

            // 4. **Paso 3: Verificación Final**

            // Esperar a que el modal desaparezca
            wait.Until(ExpectedConditions.InvisibilityOfElementLocated(LOCATOR_MODAL_CONFIRMACION));

            // Esperar a que la tabla se recargue
            wait.Until(ExpectedConditions.ElementToBeClickable(LOCATOR_BOTON_AGREGAR_MULTA));

            // Verificar que la multa ya no existe en la tabla
            Assert.That(ContarMultasPorNombre(NOMBRE_MULTA_PRUEBA), Is.EqualTo(0),
                "ERROR: La multa fue eliminada, pero aún aparece en la tabla.");
        }


        // =========================================================
        // 5. CLEANUP GLOBAL (Ejecuta solo UNA vez al final)
        // =========================================================

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            driver.Quit(); 
            driver.Dispose();
        }
    }
}
