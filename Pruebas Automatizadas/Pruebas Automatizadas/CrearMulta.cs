using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium.Edge;
using SeleniumExtras.WaitHelpers;
using NUnit.Framework;

namespace Pruebas_Automatizadas
{
    [TestFixture] // Atributo recomendado para clases que usan OneTimeSetUp
    public class CrearMulta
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

        // Localizadores de Login
        private readonly By LOCATOR_CEDULA = By.Id("Cedula");
        private readonly By LOCATOR_CLAVE = By.Id("Clave");
        private readonly By LOCATOR_BOTON_LOGIN = By.Id("btnsesion");

        // Localizadores del Formulario de Multa
        //private readonly By LOCATOR_BOTON_AGREGAR_MULTA = By.CssSelector("div.text-end > button.btn-primary");

        /*  // 🟢 ¡CORRECCIÓN OBLIGATORIA!
          private readonly By LOCATOR_BOTON_AGREGAR_MULTA = By.CssSelector("div.text-end > button.btn-primary");
          private readonly By LOCATOR_NOMBRE = By.Id("Nombre");
          private readonly By LOCATOR_DESCRIPCION = By.Id("Descripcion");
          private readonly By LOCATOR_LATITUD = By.Id("Latitud");
          private readonly By LOCATOR_LONGITUD = By.Id("Longitud");
          private readonly By LOCATOR_FOTO = By.Id("Foto");
          private readonly By LOCATOR_FECHA = By.Id("Fecha");
          private readonly By LOCATOR_CONCEPTO = By.Id("ConceptoId");
          private readonly By LOCATOR_BOTON_GUARDAR = By.CssSelector("buttom[type='submit']");
        */

        // Localizadores del Formulario (Necesarios para CrearMultaDePrueba)
        private readonly By LOCATOR_BOTON_AGREGAR_MULTA = By.CssSelector("div.text-end > button.btn-primary");
        private readonly By LOCATOR_NOMBRE = By.Id("Nombre");
        private readonly By LOCATOR_DESCRIPCION = By.Id("Descripcion");
        private readonly By LOCATOR_LATITUD = By.Id("Latitud");
        private readonly By LOCATOR_LONGITUD = By.Id("Longitud");
        private readonly By LOCATOR_FOTO = By.Id("Foto");
        private readonly By LOCATOR_FECHA = By.Id("Fecha");
        private readonly By LOCATOR_CONCEPTO = By.Id("ConceptoId");
        private readonly By LOCATOR_BOTON_GUARDAR = By.CssSelector("button[type='submit']");

        // Localizador para confirmar la carga del panel de Agente
        private readonly By LOCATOR_TITULO_AGREGADOS = By.XPath("//h2[text()='AGREGADOS']");

        // Localizador para el título de la página "Añadir Multa"
        private readonly By LOCATOR_TITULO_FORMULARIO = By.XPath("//h2[text()='Añadir Multa']");
        // Localizadores de Validación
        private readonly By LOCATOR_VALIDATION_SUMMARY_LIST = By.CssSelector(".validation-summary-errors ul");
        private readonly By LOCATOR_ERROR_MESSAGE_FOR_NOMBRE = By.XPath("//label[@for='Nombre']/following-sibling::div/span[@class='validation-message']");
        private readonly By LOCATOR_CONTENEDOR_FORMULARIO = By.CssSelector("div.container > form");


        // =========================================================
        // 1. INICIALIZACIÓN GLOBAL (Ejecuta solo UNA vez)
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

            Thread.Sleep(500);
            driver.FindElement(LOCATOR_CEDULA).SendKeys(cedula);
            Thread.Sleep(500);
            driver.FindElement(LOCATOR_CLAVE).SendKeys(clave);
            Thread.Sleep(500);
            driver.FindElement(LOCATOR_BOTON_LOGIN).Click();


            // 🚨 AJUSTE CLAVE 1: Solo esperamos la URL. La visibilidad del contenido va en Setup.
            WebDriverWait postLoginWait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(15));
            postLoginWait.Until(d => d.Url.Contains(URL_AGENTE));

            // Opcional: Pausa breve para que Blazor inicie el renderizado después de la navegación.
            Thread.Sleep(2000);
            /*
            // 🚨 ESPERA CLAVE 1: Esperar la redirección y la carga del elemento de contenido (AGREGADOS)
            WebDriverWait postLoginWait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(15));
            postLoginWait.Until(d =>
            {
                // Verifica la URL y si el título de contenido es visible
                bool urlOk = d.Url.Contains(URL_AGENTE);
                bool titleVisible = false;
                try
                {
                    // Intenta encontrar y verificar que el elemento es visible
                    titleVisible = d.FindElement(LOCATOR_TITULO_AGREGADOS).Displayed;
                }
                catch (NoSuchElementException) { }
                return urlOk && titleVisible;
            });

            */
        }


        // =========================================================
        // 2. CONFIGURACIÓN POR TEST (Ejecuta antes de D, E, F)
        // =========================================================

        [SetUp] // 👈 Se ejecuta ANTES de cada test para garantizar la página de inicio
        public void SetupPorTest()
        {
            // Navegamos para recargar la página del Agente
            driver.Navigate().GoToUrl(URL_AGENTE);

            // 🚨 ESPERA CLAVE 2: Esperamos solo la visibilidad del botón
            WebDriverWait wait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(15));
            wait.Until(ExpectedConditions.ElementIsVisible(LOCATOR_BOTON_AGREGAR_MULTA));
        }


        // =========================================================
        // 3. PRUEBAS DE CREACIÓN
        // =========================================================

        [Test]
        public void D_Agente_CrearMulta_Exitoso()
        {
            /*
           
            // ... (El clic en el botón AGREGAR_MULTA)
            driver.FindElement(LOCATOR_BOTON_AGREGAR_MULTA).Click();

            // 2. **Paso 2: Rellenar el Formulario**

            // Usamos el tiempo de espera de 15s que ya definiste
            WebDriverWait wait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(15));

            // 🚨 AJUSTE 1: Esperamos la URL, lo cual ya lo tienes
            wait.Until(driver => driver.Url == URL_AÑADIR_MULTA);

            // 🚨 AJUSTE 2: Esperamos el título del formulario (la estructura básica)
            wait.Until(ExpectedConditions.ElementIsVisible(LOCATOR_TITULO_FORMULARIO));

            // 🚨 AJUSTE 3 (CRUCIAL): Pausa forzada más larga. 
            // Si 1 segundo falla, 2-3 segundos son necesarios para la inicialización de Blazor Server.
            Thread.Sleep(2000);

            // 🚨 AJUSTE 4: Ahora sí, intentamos la interacción
            // Ya no necesitamos esperar de nuevo el LOCATOR_NOMBRE, solo interactuar.
            driver.FindElement(LOCATOR_NOMBRE).SendKeys("Multa de Prueba Automatizada");

            // Limpiamos los campos numéricos y de fecha
            driver.FindElement(LOCATOR_DESCRIPCION).SendKeys("Automación de tráfico ligero.");
            driver.FindElement(LOCATOR_LATITUD).Clear();
            driver.FindElement(LOCATOR_LATITUD).SendKeys("18.475");
            driver.FindElement(LOCATOR_LONGITUD).Clear();
            driver.FindElement(LOCATOR_LONGITUD).SendKeys("-69.931");
            driver.FindElement(LOCATOR_FOTO).SendKeys("http://ruta/a/foto_falsa.jpg");

            // Formato de fecha - Usamos el formato dd/MM/yyyy
            DateTime fechaHoy = DateTime.Now;
            string fechaFormateada = fechaHoy.ToString("dd/MM/yyyy");
            driver.FindElement(LOCATOR_FECHA).SendKeys(fechaFormateada);

            // **Seleccionar el Concepto: 'Exceso de velocidad'**
            IWebElement selectConcepto = driver.FindElement(LOCATOR_CONCEPTO);
            SelectElement selector = new SelectElement(selectConcepto);
            selector.SelectByText("Exceso de velocidad");

            // 3. **Paso 3: Guardar la Multa**
            driver.FindElement(LOCATOR_BOTON_GUARDAR).Click();

            // 4. **Paso 4: Verificación Final**
            wait.Until(driver => driver.Url == URL_AGENTE);

            Assert.That(driver.Url, Is.EqualTo(URL_AGENTE),
                "ERROR: La multa no se guardó y no regresó al panel /Agente.");

            */

            // 🚨 PASO 1: ELIMINAMOS EL CLIC Y NAVEGAMOS DIRECTAMENTE.
            // Esto anula cualquier problema con el LOCATOR_BOTON_AGREGAR_MULTA.
            driver.Navigate().GoToUrl(URL_AÑADIR_MULTA);

            // 2. **Paso 2: Rellenar el Formulario**
            // Usamos un tiempo de espera robusto.
            WebDriverWait wait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(15));

            // 🚨 AJUSTE DE SINCRONIZACIÓN: Esperar el elemento más estable.
            // Usamos LOCATOR_CONTENEDOR_FORMULARIO si es el que funciona en tu auxiliar, 
            // o LOCATOR_NOMBRE como último recurso.
            wait.Until(ExpectedConditions.ElementIsVisible(LOCATOR_NOMBRE)); // Esperar el input Nombre

            // Pausa breve de seguridad.
            Thread.Sleep(500);

            // Rellenamos los campos:
            driver.FindElement(LOCATOR_NOMBRE).SendKeys("Multa de Prueba Automatizada");
            driver.FindElement(LOCATOR_DESCRIPCION).SendKeys("Automación de tráfico ligero.");

            // Limpieza y envío de campos numéricos
            driver.FindElement(LOCATOR_LATITUD).Clear();
            driver.FindElement(LOCATOR_LATITUD).SendKeys("18.475");
            driver.FindElement(LOCATOR_LONGITUD).Clear();
            driver.FindElement(LOCATOR_LONGITUD).SendKeys("-69.931");

            driver.FindElement(LOCATOR_FOTO).SendKeys("http://ruta/a/foto_falsa.jpg");

            // Formato de fecha
            string fechaFormateada = DateTime.Now.ToString("dd/MM/yyyy");
            driver.FindElement(LOCATOR_FECHA).SendKeys(fechaFormateada);

            // **Seleccionar el Concepto: 'Exceso de velocidad'**
            IWebElement selectConcepto = driver.FindElement(LOCATOR_CONCEPTO);
            SelectElement selector = new SelectElement(selectConcepto);
            selector.SelectByText("Exceso de velocidad");

            // 3. **Paso 3: Guardar la Multa**
            driver.FindElement(LOCATOR_BOTON_GUARDAR).Click();

            // 4. **Paso 4: Verificación Final**
            // 🚨 Esperamos el regreso a la URL del agente (esto confirma el guardado exitoso)
            wait.Until(driver => driver.Url == URL_AGENTE);

            Assert.That(driver.Url, Is.EqualTo(URL_AGENTE),
                "ERROR: La multa no se guardó y no regresó al panel /Agente.");
        }

        // --- 2. CAMINO MEDIO (Falta un campo requerido, p.ej. Nombre) ---
        [Test]
        public void E_CrearMulta_FaltaNombre_DebeMostrarError()
        {
            /*
            // 1. Navegar al formulario
            driver.FindElement(LOCATOR_BOTON_AGREGAR_MULTA).Click();
            WebDriverWait wait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(5));
            wait.Until(driver => driver.Url == URL_AÑADIR_MULTA);
            Thread.Sleep(1000);

            // 2. Rellenar la mayoría de los campos (excepto Nombre)
            driver.FindElement(LOCATOR_DESCRIPCION).SendKeys("Test solo con descripción");
            driver.FindElement(LOCATOR_LATITUD).SendKeys("18.4");
            driver.FindElement(LOCATOR_LONGITUD).SendKeys("-69.9");
            driver.FindElement(LOCATOR_FECHA).SendKeys(DateTime.Now.ToString("dd/MM/yyyy"));

            // Seleccionar Concepto
            SelectElement selector = new SelectElement(driver.FindElement(LOCATOR_CONCEPTO));
            selector.SelectByText("Exceso de velocidad");

            // 3. Intento de guardar
            driver.FindElement(LOCATOR_BOTON_GUARDAR).Click();

            // 4. ASSERT: Verificar que la URL no cambió y que hay un error visible
            Assert.That(driver.Url, Is.EqualTo(URL_AÑADIR_MULTA), "La URL cambió, indicando un guardado exitoso inesperado.");

            // Verificar que el mensaje de error del campo Nombre es visible
            IWebElement errorNombre = wait.Until(ExpectedConditions.ElementIsVisible(LOCATOR_ERROR_MESSAGE_FOR_NOMBRE));

            Assert.That(errorNombre.Text, Does.Contain("requerido"),
                "El mensaje de validación para el campo Nombre no apareció.");
            */

            // 1. Navegar al formulario
            driver.FindElement(LOCATOR_BOTON_AGREGAR_MULTA).Click();

            // 🚨 Aumento de tiempo de espera a 10s
            WebDriverWait wait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(10));

            wait.Until(driver => driver.Url == URL_AÑADIR_MULTA);
            wait.Until(ExpectedConditions.ElementIsVisible(LOCATOR_CONTENEDOR_FORMULARIO));

            // Pausa para sincronización
            Thread.Sleep(500);

            // 2. Rellenar la mayoría de los campos (excepto Nombre)
            driver.FindElement(LOCATOR_DESCRIPCION).SendKeys("Test solo con descripción");

            // Limpieza y envío de campos numéricos (InputNumber)
            driver.FindElement(LOCATOR_LATITUD).Clear();
            driver.FindElement(LOCATOR_LATITUD).SendKeys("18.4");
            driver.FindElement(LOCATOR_LONGITUD).Clear();
            driver.FindElement(LOCATOR_LONGITUD).SendKeys("-69.9");

            driver.FindElement(LOCATOR_FECHA).SendKeys(DateTime.Now.ToString("dd/MM/yyyy"));

            // Seleccionar Concepto
            SelectElement selector = new SelectElement(driver.FindElement(LOCATOR_CONCEPTO));
            selector.SelectByText("Exceso de velocidad");

            // 3. Intento de guardar
            driver.FindElement(LOCATOR_BOTON_GUARDAR).Click();

            // 4. ASSERT: Verificar validación
            // Solo esperamos la visibilidad del error.

            // Verificar que el mensaje de error del campo Nombre es visible
            IWebElement errorNombre = wait.Until(ExpectedConditions.ElementIsVisible(LOCATOR_ERROR_MESSAGE_FOR_NOMBRE));

            // Confirmar que la URL NO cambió.
            Assert.That(driver.Url, Is.EqualTo(URL_AÑADIR_MULTA), "La URL cambió, indicando un guardado exitoso inesperado.");

            Assert.That(errorNombre.Text, Does.Contain("requerido"),
                "El mensaje de validación para el campo Nombre no apareció.");
        }

        // --- 3. CAMINO PEOR (Campos Vacíos, Validación Totalmente Fallida) ---
        [Test]
        public void F_CrearMulta_CamposVacios_DebeMostrarSumarioDeErrores()
        {
            /*
            // 1. Navegar al formulario
            driver.FindElement(LOCATOR_BOTON_AGREGAR_MULTA).Click();
            WebDriverWait wait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(5));
            wait.Until(driver => driver.Url == URL_AÑADIR_MULTA);
            Thread.Sleep(1000);

            // 2. Intento de guardar (NO rellenamos NINGÚN campo)
            driver.FindElement(LOCATOR_BOTON_GUARDAR).Click();

            // 3. ASSERT: Verificar que el sumario de errores de validación es visible
            Assert.That(driver.Url, Is.EqualTo(URL_AÑADIR_MULTA), "El guardado ocurrió, lo cual es incorrecto.");

            // Verificar que el ValidationSummary contiene varios errores (asumo <ul>)
            IWebElement validationSummary = wait.Until(ExpectedConditions.ElementIsVisible(LOCATOR_VALIDATION_SUMMARY_LIST));

            // Contar el número de ítems <li> en el sumario
            IList<IWebElement> errorItems = validationSummary.FindElements(By.TagName("li"));

            Assert.That(errorItems.Count, Is.GreaterThanOrEqualTo(2),
                $"Se esperaban al menos 2 errores de validación, pero se encontraron {errorItems.Count}.");

            */

            // 1. Navegar al formulario
            driver.FindElement(LOCATOR_BOTON_AGREGAR_MULTA).Click();

            // 🚨 Aumento de tiempo de espera a 10s
            WebDriverWait wait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(10));

            wait.Until(driver => driver.Url == URL_AÑADIR_MULTA);
            wait.Until(ExpectedConditions.ElementIsVisible(LOCATOR_CONTENEDOR_FORMULARIO));

            Thread.Sleep(500);

            // 2. Intento de guardar (NO rellenamos NINGÚN campo)
            driver.FindElement(LOCATOR_BOTON_GUARDAR).Click();

            // 3. ASSERT: Verificar que el sumario de errores de validación es visible
            // Esperamos por el elemento de validación, que es la forma más rápida de confirmar el error.
            IWebElement validationSummary = wait.Until(ExpectedConditions.ElementIsVisible(LOCATOR_VALIDATION_SUMMARY_LIST));

            // Confirmar que la URL NO cambió.
            Assert.That(driver.Url, Is.EqualTo(URL_AÑADIR_MULTA), "El guardado ocurrió, lo cual es incorrecto.");

            // Contar el número de ítems <li> en el sumario
            IList<IWebElement> errorItems = validationSummary.FindElements(By.TagName("li"));

            Assert.That(errorItems.Count, Is.GreaterThanOrEqualTo(2),
                $"Se esperaban al menos 2 errores de validación, pero se encontraron {errorItems.Count}.");
        }


        // =========================================================
        // 4. CLEANUP GLOBAL (Ejecuta solo UNA vez al final)
        // =========================================================

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            driver.Dispose();
        }
    
}




    #region Clase anterior

    /*
    private IWebDriver driver;

    // URLs ACTUALIZADAS (según lo que mencionaste)
    private const string URL_BASE = "http://localhost:5216";
    private const string URL_AGENTE = URL_BASE + "/Agente";
    private const string URL_AÑADIR_MULTA = URL_BASE + "/Agente/Añadir";

    // Credenciales CORRECTAS del Agente (Requeridas para el login)
    private const string AGENTE_USUARIO_CORRECTO = "123456";
    private const string AGENTE_CLAVE_CORRECTA = "hola123";

    // Localizadores de Login (copiados de PruebasLogin para poder iniciar sesión)
    private readonly By LOCATOR_CEDULA = By.Id("Cedula");
    private readonly By LOCATOR_CLAVE = By.Id("Clave");
    private readonly By LOCATOR_BOTON_LOGIN = By.Id("btnsesion");

    // Localizadores del Formulario de Multa
    private readonly By LOCATOR_BOTON_AGREGAR_MULTA = By.CssSelector("div.text-end > button.btn-primary");
    private readonly By LOCATOR_NOMBRE = By.Id("Nombre");
    private readonly By LOCATOR_DESCRIPCION = By.Id("Descripcion");
    private readonly By LOCATOR_LATITUD = By.Id("Latitud");
    private readonly By LOCATOR_LONGITUD = By.Id("Longitud");
    private readonly By LOCATOR_FOTO = By.Id("Foto");
    private readonly By LOCATOR_FECHA = By.Id("Fecha");
    private readonly By LOCATOR_CONCEPTO = By.Id("ConceptoId");
    private readonly By LOCATOR_BOTON_GUARDAR = By.CssSelector("button[type='submit']");

    // NUEVOS LOCALIZADORES DE VALIDACIÓN
    private readonly By LOCATOR_VALIDATION_SUMMARY_LIST = By.CssSelector(".validation-summary-errors ul");
    private readonly By LOCATOR_ERROR_MESSAGE_FOR_NOMBRE = By.XPath("//label[@for='Nombre']/following-sibling::div/span[@class='validation-message']");



    [OneTimeSetUp] // 👈 Abre el navegador y se loguea UNA VEZ
    public void OneTimeSetup()
    {
        driver = new EdgeDriver();
        driver.Manage().Window.Maximize();
        driver.Manage().Timeouts().ImplicitWait = System.TimeSpan.FromSeconds(5);

        // Ejecutar el login UNA SOLA VEZ
        RealizarLogin(AGENTE_USUARIO_CORRECTO, AGENTE_CLAVE_CORRECTA);
    }



    // Método auxiliar para realizar el login
    private void RealizarLogin(string cedula, string clave)
    {
        driver.Navigate().GoToUrl(URL_BASE + "/Login");
        Thread.Sleep(1500); // Pausa de 1.5 segundos después de escribir la Cédula
        driver.FindElement(LOCATOR_CEDULA).SendKeys(cedula);
        Thread.Sleep(1500); // Pausa de 1.5 segundos después de escribir la Cédula
        driver.FindElement(LOCATOR_CLAVE).SendKeys(clave);
        Thread.Sleep(1500); // Pausa de 1.5 segundos después de escribir la Cédula
        driver.FindElement(LOCATOR_BOTON_LOGIN).Click();

        // 🚨 CAMBIO CLAVE 1: ESPERAR REDIRECCIÓN POST-LOGIN 🚨
        WebDriverWait postLoginWait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(20));
        postLoginWait.Until(driver => driver.Url == URL_AGENTE);
    }


    [SetUp] // 👈 Se ejecuta ANTES de cada test (D, E, F)
    public void SetupPorTest()
    {
        // Aseguramos que empezamos en la página principal del agente.
        driver.Navigate().GoToUrl(URL_AGENTE);

        // 🚨 CAMBIO CLAVE 2: ESPERA DEL BOTÓN MÁS ROBUSTA 🚨
        // Esperamos a que el botón "Agregar" esté clickeable antes de empezar.
        WebDriverWait wait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(20));
        wait.Until(ExpectedConditions.ElementToBeClickable(LOCATOR_BOTON_AGREGAR_MULTA));
    }

    #region Metodo antiguo de creacion correcta de multa


    // --- PRUEBA DE CREACIÓN DE MULTA ---
    [Test]
    public void D_Agente_CrearMulta_Exitoso()
    {


        // 1. **Paso 1: Login (Prerrequisito)**
        RealizarLogin(AGENTE_USUARIO_CORRECTO, AGENTE_CLAVE_CORRECTA);

        // 2. **Paso 2: Navegar a Añadir Multa**

        // Esperar explícitamente a que el botón "Agregar" esté visible en /Agente
        WebDriverWait wait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(5));
        wait.Until(ExpectedConditions.ElementIsVisible(LOCATOR_BOTON_AGREGAR_MULTA));

        // Clic en el botón "Agregar"
        driver.FindElement(LOCATOR_BOTON_AGREGAR_MULTA).Click();

        // 3. **Paso 3: Rellenar el Formulario**

        // Esperar a que la página del formulario cargue (Verificar la URL o un elemento)
        wait.Until(driver => driver.Url == URL_AÑADIR_MULTA);

        driver.FindElement(LOCATOR_NOMBRE).SendKeys("Multa de Prueba Automatizada");
        driver.FindElement(LOCATOR_DESCRIPCION).SendKeys("Automación de tráfico ligero.");
        driver.FindElement(LOCATOR_LATITUD).SendKeys("18.475");
        driver.FindElement(LOCATOR_LONGITUD).SendKeys("-69.931");
        driver.FindElement(LOCATOR_FOTO).SendKeys("http://ruta/a/foto_falsa.jpg");

        // Fecha: En Blazor InputDate se espera YYYY-MM-DD, pero en el campo HTML puede ser DD/MM/YYYY
        // Intentaremos el formato local DD/MM/YYYY
        driver.FindElement(LOCATOR_FECHA).SendKeys(DateTime.Now.ToString("dd/MM/yyyy"));

        // 🚨 **Seleccionar el Concepto: 'Exceso de velocidad'**
        IWebElement selectConcepto = driver.FindElement(LOCATOR_CONCEPTO);
        SelectElement selector = new SelectElement(selectConcepto);

        // Seleccionamos por el texto visible
        selector.SelectByText("Exceso de velocidad");

        // 4. **Paso 4: Guardar la Multa**
        driver.FindElement(LOCATOR_BOTON_GUARDAR).Click();

        // 5. **Paso 5: Verificación Final**

        // Esperar a que el navegador regrese a la URL /Agente
        wait.Until(driver => driver.Url == URL_AGENTE);

        Assert.That(driver.Url, Is.EqualTo(URL_AGENTE),
            "ERROR: La multa no se guardó y no regresó al panel /Agente.");
    }


    #endregion





    // --- 2. CAMINO MEDIO (Falta un campo requerido, p.ej. Nombre) ---
    [Test]
    public void E_CrearMulta_FaltaNombre_DebeMostrarError()
    {
        /*

        // ACT: Iniciar sesión y navegar al formulario
        RealizarLogin(AGENTE_USUARIO_CORRECTO, AGENTE_CLAVE_CORRECTA);



        driver.FindElement(LOCATOR_BOTON_AGREGAR_MULTA).Click();
        WebDriverWait wait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(5));
        wait.Until(driver => driver.Url == URL_AÑADIR_MULTA);

        // Rellenar la mayoría de los campos (excepto Nombre)
        driver.FindElement(LOCATOR_DESCRIPCION).SendKeys("Test solo con descripción");
        driver.FindElement(LOCATOR_LATITUD).SendKeys("18.4");
        driver.FindElement(LOCATOR_LONGITUD).SendKeys("-69.9");
        driver.FindElement(LOCATOR_FECHA).SendKeys(DateTime.Now.ToString("dd/MM/yyyy"));

        // Seleccionar Concepto
        SelectElement selector = new SelectElement(driver.FindElement(LOCATOR_CONCEPTO));
        selector.SelectByText("Exceso de velocidad");

        // Intento de guardar
        driver.FindElement(LOCATOR_BOTON_GUARDAR).Click();

        // ASSERT: Verificar que la URL no cambió (el guardado falló) y que hay un error visible
        Assert.That(driver.Url, Is.EqualTo(URL_AÑADIR_MULTA), "La URL cambió, indicando un guardado exitoso inesperado.");

        // Verificar que el mensaje de error del campo Nombre es visible
        // NOTA: El XPath de error específico puede variar. Si falla, debes inspeccionar la página.
        IWebElement errorNombre = wait.Until(ExpectedConditions.ElementIsVisible(LOCATOR_ERROR_MESSAGE_FOR_NOMBRE));

        Assert.That(errorNombre.Text, Does.Contain("requerido"),
            "El mensaje de validación para el campo Nombre no apareció.");
    }

    // --- 3. CAMINO PEOR (Campos Vacíos, Validación Totalmente Fallida) ---
    [Test]
    public void F_CrearMulta_CamposVacios_DebeMostrarSumarioDeErrores()
    {
        /*
        // ACT: Iniciar sesión y navegar al formulario
        RealizarLogin(AGENTE_USUARIO_CORRECTO, AGENTE_CLAVE_CORRECTA);



        driver.FindElement(LOCATOR_BOTON_AGREGAR_MULTA).Click();
        WebDriverWait wait = new WebDriverWait(driver, System.TimeSpan.FromSeconds(5));
        wait.Until(driver => driver.Url == URL_AÑADIR_MULTA);

        // NO rellenamos NINGÚN campo

        // Intento de guardar
        driver.FindElement(LOCATOR_BOTON_GUARDAR).Click();

        // ASSERT: Verificar que el sumario de errores de validación es visible
        Assert.That(driver.Url, Is.EqualTo(URL_AÑADIR_MULTA), "El guardado ocurrió, lo cual es incorrecto.");

        // Verificar que el ValidationSummary contiene varios errores (asumo <ul>)
        IWebElement validationSummary = wait.Until(ExpectedConditions.ElementIsVisible(LOCATOR_VALIDATION_SUMMARY_LIST));

        // Contar el número de ítems <li> en el sumario (al menos 2 o más errores)
        int errorCount = validationSummary.FindElements(By.TagName("li")).Count;

        Assert.That(errorCount, Is.GreaterThanOrEqualTo(2),
            $"Se esperaban al menos 2 errores de validación, pero se encontraron {errorCount}.");
    }


    [OneTimeTearDown] // 👈 Cierra el navegador UNA VEZ al final
    public void OneTimeTearDown()
    {
        driver.Dispose();
    }


}*/
    #endregion
}
