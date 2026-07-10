# TrabajoPracticoFinal_1
# 🎬 MovieInsight - Análisis de Visualizaciones

**Examen Final - Laboratorio de Programación 1** **Carrera:** Analista de Sistemas de Computación  

---

## 📝 Descripción del Proyecto
**MovieInsight** es una aplicación de escritorio desarrollada en C# (Windows Forms) diseñada para registrar, analizar y extraer estadísticas sobre el comportamiento de los usuarios en una plataforma de streaming de películas. 

El objetivo principal del sistema es evaluar patrones estacionales en las preferencias de visualización a lo largo del año, procesando grandes volúmenes de datos simulados para descubrir qué géneros cinematográficos dominan cada mes.

## 🚀 Características del Sistema

El sistema cuenta con una interfaz gráfica centralizada mediante un `MenuStrip` que permite la navegación fluida entre los distintos módulos:

### ⚙️ Gestión de Datos
* **Carga Automática:** Generación dinámica de datos simulados (Random) para llenar las estructuras en memoria y facilitar las pruebas.
* **Alta de Géneros:** Formulario para registrar nuevos géneros cinematográficos validando la entrada de datos.
* **Registro de Visualizaciones:** Actualización en tiempo real de la base de datos en memoria para sumar nuevas reproducciones a un género y mes específico.

### 🔍 Consultas Individuales
* **Listado General:** Visualización completa del catálogo de géneros mediante `DataGridView`.
* **Consultas de Género:** Búsqueda rápida de la información (código y descripción completa) de un género específico.
* **Búsqueda Cruzada:** Consulta exacta de la cantidad de visualizaciones filtrando simultáneamente por Mes y por Género.

### 📊 Análisis y Estadísticas
* **Rendimiento Mensual:** Desglose del comportamiento de todos los géneros durante un mes específico (totales, promedios, máximos y mínimos).
* **Rendimiento por Género:** Evolución de un género a lo largo de los 12 meses del año.
* **Reportes Generales Anuales:** Paneles estadísticos consolidados que evalúan y comparan los picos de visualizaciones (géneros más/menos vistos por mes, y meses con mayor/menor tracción por género).

---

## 🧠 Estructuras de Datos Aplicadas

El corazón lógico de MovieInsight está construido sobre estructuras en memoria optimizadas para búsquedas cruzadas:

* **Vectores Paralelos:** Utilizados para almacenar los 12 meses del año y un catálogo de hasta 10 registros de tipo `RegistroGenero` (Código, Nombre, Descripción).
* **Matriz Bidimensional (10x12):** Estructura central de procesamiento lógico. Las 10 filas representan los géneros de películas y las 12 columnas representan los meses del año. Todas las estadísticas se calculan iterando dinámicamente sobre las coordenadas de esta matriz.

---

## 💻 Tecnologías Utilizadas
* **Lenguaje:** C#
* **Entorno:** Visual Studio / .NET Framework
* **Interfaz de Usuario:** Windows Forms (WinForms)

---

## 👩‍💻 Autor
**Stefi Randa** *Estudiante de Análisis de Sistemas*
