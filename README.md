# LEEME GUACHO

# Para poder conectar mi proyecto local con la base de datos de Neon (evitamos usar appseting.json)

1. Abrí la consola en la carpeta `backend\biblioteca` y ejecutá:
   ```powershell
   dotnet user-secrets init
   ```
   **Salida esperada:** Algo como `Set UserSecretsId to '<guid>' for MSBuild project '...biblioteca.csproj'.`

2. Aceede a la base de datos en neon, para ello en la pagina principal hace click en los 3 puntos al final de la fila (librostock), luego click en dashboard, acto seguido mirar en la parte superiror derecha, arriba del boton que dice connect, veras que dice production, hay que cambiarlo por dev, luego de lo anterior hacer click en connect, inmediatamente veras la cadena de conexion, presiona show password y copia la clave (el codigo que dejo abajo está prearmado, solo hay que cambiar donde dice `TU_PASSWORD` por la que copiaron antes):
   ```powershell
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=ep-broad-glitter-b6avk6yd-pooler.c-2.sa-east-1.aws.neon.tech;Port=5432;Database=neondb;Username=neondb_owner;Password=TU_PASSWORD;SSL Mode=Require;Trust Server Certificate=true"
   ```
   **Salida esperada:** Algo como `Successfully saved ConnectionStrings:DefaultConnection = Host=... to the secret store.`

3. Chequeá que el secreto quedó guardado correctamente:
   ```powershell
   dotnet user-secrets list
   ```
   **Salida esperada:** Algo como `ConnectionStrings:DefaultConnection = Host=...;SSL Mode=Require;Trust Server Certificate=true`

4. Chequeá que el proyecto compile sin errores antes de levantarlo:
   ```powershell
   dotnet build
   ```
   **Salida esperada:** `Compilacion realizada correctamente en x seg (en verde)`.

5. Levantá la API, y por ejemplo agrega un nuevo usuario con swagger, luego fijate si se carga el registro dentro de la tabla que tenemos en NEON.


# Para crear tablas en la base de datos de neon, pero desde nuestro proyecto 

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

   
# inverso, creamos tablas desde neon y creamos lo necesario en nuestro proyecto para el mapeo (creacion de la clase correspondiente y más...)
