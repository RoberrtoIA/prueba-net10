# Prueba Técnica API RESTful

API RESTful construida con una arquitectura orientada a microservicios para la gestión de Usuarios y Tareas. El proyecto está completamente contenedorizado y documentado con Swagger.

## 🚀 Tecnologías Utilizadas

* **Framework:** .NET 10 (C#)
* **ORM:** Entity Framework Core
* **Base de Datos:** SQL Server
* **Orquestación:** Docker & Docker Compose
* **Documentación:** Swagger / OpenAPI

## ⚙️ Requisitos Previos

* [Docker Desktop](https://www.docker.com/products/docker-desktop/) instalado y ejecutándose.
* Puertos `8080` (API) y `1433` (SQL Server) libres en la máquina host.

## 🛠️ Instrucciones de Ejecución

1. Clona este repositorio:
   
   ```
   git clone https://github.com/RoberrtoIA/prueba-net10.git
   ```

2. Navega a la carpeta raíz del proyecto donde se encuentra el archivo `docker-compose.yml`

3. Levanta la infraestructura completa con el siguiente comando:

```
docker-compose up -d --build
```

## 📖Documentación y Pruebas

Una vez que los contenedores estén en ejecución, se accede a la interfaz de Swagger en la siguiente ruta:

👉 **http://localhost:8080/api-docs**

Allí estan todos los endpoints disponibles (`GET`, `POST`, `PUT`, `DELETE`), ver los esquemas de los DTOs y realizar pruebas directas contra la base de datos.

## 🛑 Detener la Aplicación

Para apagar los contenedores y limpiar la red, ejecutar:

```docker-compose down```

## Archivos utilizados y/o editados

1. Program.cs: Para agregar Swagger y ordenar los endpoints. Además, para configurar las migraciones al iniciar.

2. 20260822173816_InitialCreate.cs y AppDbContextModelSnapshot.cs: Las migraciones para no tener que ejecutar código SQL.

3. appsettings.json: Configuración de la base de datos.

4. Dockerfile: Generado automáticamente por Visual Studio, Dockeriza el proyecto .NET.

5. docker-compose.yml: Instrucciones del levantamiento de la imagen de SQL Server y llama al Dockerfile de la API.

6. Usuario.cs y Tarea.cs: Clases que son la representación de las entidades de la base de datos para el ORM.

7. UsuarioCreacionDTO.cs, UsuarioDTO.cs, TareaCreacionDTO.cs, TareaDTO.cs y ErrorRespuestaDTO.cs, TareaActualizarEstadoDTO: Clases para el mapeo de la respuesta de los endpoints.

8. UsuariosController.cs y TareasController.cs: Los controladores de los endpoints de los 2 recursos, Usuarios y Tareas, respectivamente.
