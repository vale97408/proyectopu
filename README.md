# LEEME WACHO

Cada vez que se agregue una clase nueva en la carpeta `Model/`, seguí estos pasos en orden:

1. **Agregar el mapeo en la clase `Data/AppDbContext.cs`:**
   Dentro de la clase `AppDbContext`, agregá la propiedad `DbSet<T>` correspondiente al nuevo modelo (por ejemplo, si la clase se llama `Usuario`):
   ```csharp
   public DbSet<Usuario> Usuarios => Set<Usuario>();
   ```

2. **Guardar los cambios y crear la migración:**
   Desde la terminal en `backend/biblioteca`, ejecutá:
   ```powershell
   dotnet ef migrations add NombreDeLaMigracion
   ```
   *(Usá un nombre nuevo cada vez, por ejemplo luego del add poner `AddUsuario`, sin repetir nombres anteriores como `AddLibros`).*

3. **Verificar la carpeta `Migrations/`:**
   Chequeá que dentro de la carpeta `Migrations/` se haya creado el archivo (una clase C#) con la fecha y el nombre que le diste en el comando en el paso 2.

4. **Subir los cambios a Neon:**
   Ejecutá el comando para aplicar la migración en la base de datos (luego de este paso chequear que en neon se haya creado la tabla):
   ```powershell
   dotnet ef database update
   ```