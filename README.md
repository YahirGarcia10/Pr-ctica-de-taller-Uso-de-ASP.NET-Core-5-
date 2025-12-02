# 📚 Sistema de Biblioteca Digital

Aplicación web para gestión de biblioteca desarrollada con **ASP.NET Core 8.0** y patrón **MVC**.

## ✅ Características Implementadas

### **Autenticación y Usuarios**
- ✅ Registro e inicio de sesión de usuarios
- ✅ Roles: Administrador y Usuario
- ✅ Cada usuario ve solo sus préstamos

### **Gestión de Libros (CRUD Completo)**
- ✅ **Crear**: Agregar nuevos libros con portadas
- ✅ **Leer**: Ver catálogo, detalles y búsqueda
- ✅ **Actualizar**: Editar información de libros
- ✅ **Eliminar**: Remover libros del sistema

### **Gestión de Préstamos**
- ✅ Solicitar préstamo de libros disponibles
- ✅ Ver préstamos activos, vencidos y devueltos
- ✅ Renovar y devolver préstamos
- ✅ Lista personalizada por usuario

### **Filtros y Búsqueda**
- ✅ **Libros**: Por categoría, estado, título, autor
- ✅ **Préstamos**: Por estado (activos, vencidos, devueltos)
- ✅ **Búsqueda avanzada**: Texto completo en múltiples campos

## 🚀 Tecnologías Utilizadas

- **Backend**: ASP.NET Core 8.0, C#
- **Frontend**: Bootstrap 5, jQuery, HTML5, CSS3
- **Base de datos**: SQLite con Entity Framework Core
- **Autenticación**: ASP.NET Core Identity
- **Patrón**: Modelo-Vista-Controlador (MVC)

## 📋 Instalación y Ejecución

### **Requisitos**
- .NET 8.0 SDK
- Visual Studio 2022 o VS Code

### **Pasos**
1. Clonar el repositorio
2. Restaurar paquetes NuGet:
   ```bash
   dotnet restore
