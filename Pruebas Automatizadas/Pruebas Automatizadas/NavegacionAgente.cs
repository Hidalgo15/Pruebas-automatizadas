using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System.Threading;



namespace Pruebas_Automatizadas
{

    [TestFixture]
    public class ActualizarMulta
    {
        private IWebDriver driver;

        // URLs Base
        private const string URL_BASE = "http://localhost:5216";
        private const string URL_LOGIN = URL_BASE + "/Login";
        private const string URL_AGENTE = URL_BASE + "/Agente";
        private const string URL_AÑADIR_MULTA = URL_BASE + "/Agente/Añadir";
        // Nota: La URL de edición será dinámica: /Agente/Editar/{id}

        // Credenciales CORRECTAS del Agente
        private const string AGENTE_USUARIO_CORRECTO = "123456";
        private const string AGENTE_CLAVE_CORRECTA = "hola123";

        // Variables para el test de Actualización
        private const string NOMBRE_MULTA_ORIGINAL = "Multa para Edición Inicial";
        private const string NOMBRE_MULTA_EDITADA = "Multa Editada Exitosamente";

        // --- Localizadores Comunes (Reutilizados del Formulario) ---
        private readonly By LOCATOR_CEDULA = By.Id("Cedula");
        private readonly By LOCATOR_CLAVE = By.Id("Clave");
        private readonly By LOCATOR_BOTON_LOGIN = By.Id("btnsesion");
        private readonly By LOCATOR_BOTON_AGREGAR_MULTA = By.CssSelector("div.text-end > button.btn-primary"); // 🚨 Asumiendo que corregiste 'buttom'

        private readonly By LOCATOR_NOMBRE = By.Id("Nombre");
        private readonly By LOCATOR_DESCRIPCION = By.Id("Descripcion");
        private readonly By LOCATOR_LATITUD = By.Id("Latitud");
        private readonly By LOCATOR_LONGITUD = By.Id("Longitud");
        private readonly By LOCATOR_FOTO = By.Id("Foto");
        private readonly By LOCATOR_FECHA = By.Id("Fecha");
        private readonly By LOCATOR_CONCEPTO = By.Id("ConceptoId");
        private readonly By LOCATOR_BOTON_GUARDAR = By.CssSelector("button[type='submit']");

        // Asumiendo que este localizador de contenedor es estable para Blazor:
        private readonly By LOCATOR_CONTENEDOR_FORMULARIO = By.CssSelector("div.container > form");

        // --- Localizadores ESPECÍFICOS DE ACTUALIZACIÓN ---
        // Botón "Editar" en la primera fila de la tabla (usamos tr[1] para la multa recién creada)
        private readonly By LOCATOR_BOTON_EDITAR_FILA = By.XPath("//table/tbody/tr[1]//button[text()='Editar']");

        // Celda de Nombre en la primera fila (para verificar el cambio)
        private readonly By LOCATOR_CELDA_NOMBRE_FILA = By.XPath("//table/tbody/tr[1]/td[1]");


        // =========================================================
        // 1. INICIALIZACIÓN GLOBAL
        // =========================================================

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            driver = new EdgeDriver();
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = System.TimeSpan.FromSeconds(5);

            RealizarLogin(AGENTE_USUARIO_CORRECTO, AGENTE_CLAVE_CORRECTA);
        }

        // Método auxiliar para realizar el login
        private void RealizarLogin(string cedula, string clave)
        {
            driver.Navigate().GoToUrl(URL_LOGIN);

            WebDriverWait loginWait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(15));
            loginWait.Until(ExpectedConditions.ElementIsVisible(LOCATOR_CEDULA));

            driver.FindElement(LOCATOR_CEDULA).SendKeys(cedula);
            driver.FindElement(LOCATOR_CLAVE).SendKeys(clave);
            driver.FindElement(LOCATOR_BOTON_LOGIN).Click();

            // Esperar que la URL cambie a /Agente
            loginWait.Until(d => d.Url.Contains(URL_AGENTE));
            Thread.Sleep(2000); // Pausa para Blazor Server
        }

        // Método auxiliar para crear una multa (usa la versión estable de navegación directa)
        private void CrearMultaDePrueba(string nombreMulta)
        {
            // Navegamos directamente al formulario de añadir para asegurar estabilidad
            driver.Navigate().GoToUrl(URL_AÑADIR_MULTA);

            WebDriverWait wait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(15));

            // Esperamos la visibilidad del contenedor para asegurar la carga del componente Blazor
            wait.Until(ExpectedConditions.ElementIsVisible(LOCATOR_CONTENEDOR_FORMULARIO));
            Thread.Sleep(500);

            // Rellenamos los campos:
            driver.FindElement(LOCATOR_NOMBRE).SendKeys(nombreMulta);
            driver.FindElement(LOCATOR_DESCRIPCION).SendKeys("Descripción para el test de edición.");

            driver.FindElement(LOCATOR_LATITUD).Clear();
            driver.FindElement(LOCATOR_LATITUD).SendKeys("18.475");
            driver.FindElement(LOCATOR_LONGITUD).Clear();
            driver.FindElement(LOCATOR_LONGITUD).SendKeys("-69.931");

            driver.FindElement(LOCATOR_FOTO).SendKeys("http://ruta/a/foto_falsa.jpg");

            // Formato de fecha
            string fechaFormateada = DateTime.Now.ToString("dd/MM/yyyy");
            driver.FindElement(LOCATOR_FECHA).SendKeys(fechaFormateada);

            IWebElement selectConcepto = driver.FindElement(LOCATOR_CONCEPTO);
            SelectElement selector = new SelectElement(selectConcepto);
            selector.SelectByText("Exceso de velocidad"); // Asume que este concepto existe

            driver.FindElement(LOCATOR_BOTON_GUARDAR).Click();

            // Esperar que regrese a /Agente
            wait.Until(driver => driver.Url == URL_AGENTE);
        }

        // =========================================================
        // 2. PRUEBA DE ACTUALIZACIÓN
        // =========================================================

        [Test]
        public void G_Agente_ActualizarMulta_Exitoso()
        {
            // 1. **Preparación: Crear una multa**
            // Creamos una multa con un nombre conocido
            CrearMultaDePrueba(NOMBRE_MULTA_ORIGINAL);

            // Asegurarse de estar en la página /Agente para ver la tabla
            driver.Navigate().GoToUrl(URL_AGENTE);

            WebDriverWait wait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(10));

            // Esperar que el botón de edición esté disponible
            wait.Until(ExpectedConditions.ElementToBeClickable(LOCATOR_BOTON_EDITAR_FILA));

            // 2. **Paso 1: Navegar a la página de edición**
            driver.FindElement(LOCATOR_BOTON_EDITAR_FILA).Click();

            // 3. **Paso 2: Rellenar y Actualizar el Formulario**

            // Esperar la carga de la página de edición (URL dinámica)
            wait.Until(driver => driver.Url.Contains("/Agente/Editar/"));

            // Esperar el campo Nombre (o el contenedor del formulario de edición)
            wait.Until(ExpectedConditions.ElementIsVisible(LOCATOR_NOMBRE));
            Thread.Sleep(500); // Pausa por seguridad Blazor

            // 🚨 ACCIÓN CLAVE: Borrar el contenido actual y escribir el nuevo nombre
            IWebElement inputNombre = driver.FindElement(LOCATOR_NOMBRE);
            inputNombre.Clear();
            inputNombre.SendKeys(NOMBRE_MULTA_EDITADA);

            // (Opcional: puedes modificar más campos aquí si deseas, p.ej., Latitud/Longitud)

            // 4. **Paso 3: Guardar/Actualizar la Multa**
            driver.FindElement(LOCATOR_BOTON_GUARDAR).Click(); // El botón de guardar se convierte en 'Actualizar'

            // 5. **Paso 4: Verificación Final**

            // Esperar el regreso a la URL del agente
            wait.Until(driver => driver.Url == URL_AGENTE);

            // Esperar que la tabla se refresque y que el nombre actualizado sea visible
            IWebElement nombreActualizado = wait.Until(ExpectedConditions.ElementIsVisible(LOCATOR_CELDA_NOMBRE_FILA));

            // Verificar que el texto en la primera celda de la tabla coincide con el nombre editado
            Assert.That(nombreActualizado.Text, Is.EqualTo(NOMBRE_MULTA_EDITADA),
                "ERROR: El nombre de la multa en la tabla no se actualizó correctamente tras la edición.");
        }


        // =========================================================
        // 3. CLEANUP GLOBAL
        // =========================================================

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            driver.Dispose();
        }
    }
    }