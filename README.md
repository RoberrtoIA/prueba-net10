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

```docker-compose up -d --build```

## 📖Documentación y Pruebas

Una vez que los contenedores estén en ejecución, se accede a la interfaz de Swagger en la siguiente ruta:

👉 **http://localhost:8080/api-docs**

Allí estan todos los endpoints disponibles (`GET`, `POST`, `PUT`, `DELETE`), ver los esquemas de los DTOs y realizar pruebas directas contra la base de datos.

## 🛑 Detener la Aplicación

Para apagar los contenedores y limpiar la red, ejecutar:

```docker-compose down```
