# LEEME GUACHO

Cada vez que agregues una clase nueva en la carpeta `Model/`, seguí estos pasos en orden:

1. **Agregar el mapeo en `Data/AppDbContext.cs`:**
   Dentro de la clase `AppDbContext`, agregá la propiedad `DbSet<T>` correspondiente al nueva clase en model (por ejemplo, si la clase se llama `Usuario`):
   ```csharp
   public DbSet<Usuario> Usuarios => Set<Usuario>();
   ```

2. **Guardar los cambios y crear la migración:**
   Desde la terminal parado en `backend/biblioteca`, ejecutá:
   ```powershell
   dotnet ef migrations add NombreDeLaMigracion
   ```
   *(IMPORTANTE: Usá un nombre nuevo cada vez en este comando, por ejemplo si ya usamos `AddLibro = NombreDeLaMigracion (para la clase libro)`, no podemos volver a repetir ese nombre en el comando, poner por ejemplo `AddUsuarios`).*

3. **Verificar la carpeta `Migrations/`:**
   Luego de ejecutar el comando anteriror, chequeá que dentro de la carpeta `Migrations/` se haya creado el archivo (una clase C#) con la fecha y el nombre que le diste en el comando en el paso 2.

4. **Subir los cambios a Neon:**
   Luego ejecutar este comando:
   ```powershell
   dotnet ef database update
   ```
   Con esto habremos logrado crear una nueva tabla (en este caso Usuarios) en la base de datos de NEON - corroborar entrando en la nube (grupo 11):