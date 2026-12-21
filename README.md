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

Cuando tengamos una clase que fue creada manualmente por nosotros en la carpeta `Model/`, seguí estos pasos en orden para que puedas crear su tabla correspondiente en neon: (supongamos que agregamos la clase Usuario.cs)...

1. **Agregar el mapeo en `Data/AppDbContext.cs`:**
   Dentro de la clase `AppDbContext.cs`, agregá la propiedad `DbSet<T>` correspondiente para la nueva clase, en nuestro ejemplo debe quedar asi:
   ```csharp
   public DbSet<Usuario> Usuarios => Set<Usuario>();
   ```

2. **Guardar los cambios y crear la migración:**
   Desde la terminal parado en `backend/biblioteca`, ejecutá:
   ```powershell
   dotnet ef migrations add NombreDeLaMigracion
   ```
   *(nota: Usá un nombre nuevo cada vez en este comando, por ejemplo si ya usamos `MigracionLibros (para la clase libro)`, no podemos volver a repetir ese nombre en el comando en proximas agregaciones, poner por ejemplo `MigracionUsuarios`).*

3. **Verificar la carpeta `Migrations/`:**
   Luego de ejecutar el comando anteriror, chequeá que dentro de la carpeta `Migrations/` se haya creado el archivo (una clase C#) con la fecha y el nombre que le diste en el comando en el paso 2.

4. **Subir los cambios a Neon:**
   Luego ejecutar este comando:
   ```powershell
   dotnet ef database update
   ```
   Con esto habremos logrado crear una nueva tabla (en este caso Usuarios) en la base de datos de NEON - corroborar entrando en la nube (grupo 11):

   
# Lo inverso, creamos tablas desde neon y hacemos lo necesario para que se mapee la clase y todo lo necesario en nuestro proyecto

### 1. Asegurar que existen las carpetas temporales

Verificá que exista `TemporalScaffold` y dentro `TemporalScaffold\Model` y `TemporalScaffold\Context` (si clonaste el repo, deberían estar c/u con un archivo `.txt`). Esos archivos los puse a proposito, ya que estas carpetas al final de este proceso deberian quedar vacias, y como a git hub no podemos pushear carpetas vacias, entonces hago eso basicamente para que les queden las carpetas en el repo y no las tengan que crear. 

### 2. Ejecutar el scaffold hacia `TemporalScaffold`

Corré `dotnet ef dbcontext scaffold` apuntando a `Name=ConnectionStrings:DefaultConnection` y mandando los archivos a la carpeta temporal para no pisar tu `AppDbContext` ni tus modelos actuales, para ello en la consola (ajusta los parametros):

```powershell
dotnet ef dbcontext scaffold "Name=ConnectionStrings:DefaultConnection"  Npgsql.EntityFrameworkCore.PostgreSQL --table Tabla3 --output-dir TemporalScaffold/Model --context-dir TemporalScaffold/Context --context BorradorContext --no-onconfiguring 
```
--table Tabla3 (es el nombre de la tabla que tenemos en neon y para la cual no hay nada en nuestro proyecto local, ni clase ni nada).

--output-dir TemporalScaffold/Model (le idicamos que acá, en esa direccion se debe crear la clase Tabla.cs con atributos y todo).

--context-dir TemporalScaffold/Context (le indicamos que acá, en esa direccion se debe crear la clase de contexto).

--context BorradorContext (le indicamos que asi es como se va a llamar la clase de contexto dentro de TemporalScaffold/Context, en este caso BorradorContext.cs).

### 3. Mover los modelos nuevos a `Model\`

Realizado 2, revisá los archivos generados en `TemporalScaffold\Model\`:
* Mové (o copiá) únicamente los modelos de las tablas nuevas o modificadas hacia `Model\`.
* Ajustá el `namespace` si es necesario.
---

### 4. Integrar el mapeo en `Data\AppDbContext.cs`

ahora abrí la clase `BorradorContext.cs que está dentro de TemporalScaffold\Context\` y copiá en la clase `AppDbContext.cs que está en Data` lo siguiente :
1. Los nuevos `public virtual DbSet<...> ... { get; set; }` de las tablas nuevas.
2. Los bloques `modelBuilder.Entity<...>(entity => { ... });` dentro de `OnModelCreating`.

**Importante:** No copies el bloque `OnConfiguring` (porque tu `Program.cs` ya inyecta la conexión leyendo `user-secrets`).

---

### 5. Limpiar la carpeta temporal (TemporalScaffold)

Una vez que moviste e integraste todo, borrá los archivos `.cs` generados dentro de `TemporalScaffold\Model` y `TemporalScaffold\Context`, **dejando los `.txt`** para que Git conserve la estructura de carpetas.

### 6. Probar
Te queda probar tratando de cargar algun registro desde el proyecto local hacia la base en Neon, pero seguramente la nueva clase no tiene controller asi que debes hacerle una para probar xd

