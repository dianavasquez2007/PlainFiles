using PlainFiles.Core;
using System.Globalization;

const string usersFile = "Users.txt";
const string peopleFile = "People.csv";

var userRepo = new UserRepository(usersFile);
var personRepo = new PersonRepository(peopleFile);
var log = new LogWriter("log.txt");

var currentUser = Login(userRepo, log);
if (currentUser == null)
{
    Console.WriteLine("No fue posible iniciar sesión. Saliendo del sistema...");
    return;
}

var people = personRepo.GetAll();

string option;
do
{
    option = ShowMenu();
    Console.WriteLine();

    switch (option)
    {
        case "1":
            AddPerson(people, currentUser);
            break;

        case "2":
            EditPerson(people, currentUser);
            break;

        case "3":
            DeletePerson(people, currentUser);
            break;

        case "4":
            ListPeople(people);
            break;

        case "5":
            ReportByCity(people);
            break;

        case "6":
            personRepo.SaveAll(people);
            log.WriteLog("INFO", $"Usuario {currentUser} guardó el archivo de personas.");
            Console.WriteLine("Archivo guardado correctamente.");
            break;

        case "0":
            Console.WriteLine("Saliendo...");
            break;

        default:
            Console.WriteLine("Opción no válida.");
            break;
    }

    Console.WriteLine();
} while (option != "0");

personRepo.SaveAll(people);
log.WriteLog("INFO", $"Usuario {currentUser} salió del sistema guardando la información.");


string? Login(UserRepository repo, LogWriter logger)
{
    Console.WriteLine("LOGIN");

    var users = repo.GetAll();

 
    if (users.Count == 0)
    {
        Console.WriteLine("No hay usuarios registrados. Creando usuario por defecto 'admin'.");

        users.Add(new User
        {
            UserName = "admin",
            Password = "admin",
            IsBlocked = false
        });

        repo.SaveAll(users);
        
    }

    int attempts = 0;
    User? user = null;

    while (attempts < 3)
    {
        Console.Write("Usuario: ");
        var userName = Console.ReadLine() ?? string.Empty;

        Console.Write("Contraseña: ");
        var password = ReadPassword();

        user = users.FirstOrDefault(u =>
            u.UserName.Equals(userName, StringComparison.OrdinalIgnoreCase));

        if (user == null)
        {
            Console.WriteLine("Usuario no encontrado.");
            logger.WriteLog("ERROR", $"Intento de login con usuario inexistente: {userName}");
            attempts++;
        }
        else if (user.IsBlocked)
        {
            Console.WriteLine("Este usuario está bloqueado. Contacte al administrador.");
            logger.WriteLog("ERROR", $"Usuario bloqueado intentó ingresar: {userName}");
            return null;
        }
        else if (user.Password == password)
        {
            Console.WriteLine("Login exitoso.");
            logger.WriteLog("INFO", $"Usuario {userName} inició sesión correctamente.");
            return user.UserName;
        }
        else
        {
            Console.WriteLine("Contraseña incorrecta.");
            logger.WriteLog("ERROR", $"Contraseña incorrecta para usuario {userName}");
            attempts++;
        }

        if (attempts == 3 && user != null && !user.IsBlocked)
        {
            user.IsBlocked = true;
            repo.SaveAll(users);
            logger.WriteLog("ERROR", $"Usuario {user.UserName} bloqueado por exceder intentos de login.");
            Console.WriteLine("Ha superado el número máximo de intentos. El usuario ha sido bloqueado.");
            return null;
        }

        Console.WriteLine($"Intentos restantes: {3 - attempts}");
        Console.WriteLine();
    }

    return null;
}

string ShowMenu()
{
    Console.WriteLine(" ");
    Console.WriteLine("MENÚ PRINCIPAL");
    Console.WriteLine(" ");
    Console.WriteLine("1. Crear persona");
    Console.WriteLine("2. Editar persona");
    Console.WriteLine("3. Borrar persona");
    Console.WriteLine("4. Listar personas");
    Console.WriteLine("5. Informe por ciudad");
    Console.WriteLine("6. Guardar archivo");
    Console.WriteLine("0. Salir");
    Console.Write("Seleccione una opción: ");
    return Console.ReadLine() ?? "0";
}

void AddPerson(List<Person> list, string currentUserName)
{
    Console.WriteLine("CREAR PERSONA");

    int id;
    while (true)
    {
        Console.Write("ID (numérico y único): ");
        var idText = Console.ReadLine();
        if (!int.TryParse(idText, out id))
        {
            Console.WriteLine("El ID debe ser numérico.");
            continue;
        }
        if (list.Any(p => p.Id == id))
        {
            Console.WriteLine("Ya existe una persona con ese ID.");
            continue;
        }
        break;
    }

    string firstName;
    do
    {
        Console.Write("Nombre: ");
        firstName = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(firstName))
            Console.WriteLine("El nombre no pueden estar vacíos.");
    } while (string.IsNullOrWhiteSpace(firstName));

    string lastName;
    do
    {
        Console.Write("Apellido: ");
        lastName = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(lastName))
            Console.WriteLine("El apellido no pueden estar vacíos.");
    } while (string.IsNullOrWhiteSpace(lastName));

    string city;
    do
    {
        Console.Write("Ciudad: ");
        city = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(city))
            Console.WriteLine("La ciudad no puede estar vacía.");
    } while (string.IsNullOrWhiteSpace(city));

    string phone;
    do
    {
        Console.Write("Teléfono (solo dígitos, mínimo 7): ");
        phone = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(phone) || !phone.All(char.IsDigit) || phone.Length < 10)
        {
            Console.WriteLine("Teléfono inválido.");
            phone = "";
        }
    } while (string.IsNullOrWhiteSpace(phone));

    decimal balance;
    while (true)
    {
        Console.Write("Balance (número positivo): ");
        var balanceText = Console.ReadLine();
        if (!decimal.TryParse(balanceText, NumberStyles.Number, CultureInfo.InvariantCulture, out balance) || balance < 0)
        {
            Console.WriteLine("Balance inválido. Debe ser un número positivo.");
            continue;
        }
        break;
    }

    var person = new Person
    {
        Id = id,
        FirstName = firstName,
        LastName = lastName,
        City = city,
        Phone = phone,
        Balance = balance
    };

    list.Add(person);
    log.WriteLog("INFO", $"Usuario {currentUserName} creó persona Id={id}, Nombre={firstName} {lastName}");
    Console.WriteLine("Persona creada correctamente.");
}

void EditPerson(List<Person> list, string currentUserName)
{
    Console.WriteLine("EDITAR PERSONA");
    Console.Write("Digite el ID de la persona a editar: ");
    var idText = Console.ReadLine();

    if (!int.TryParse(idText, out var id))
    {
        Console.WriteLine("ID inválido.");
        return;
    }

    var person = list.FirstOrDefault(p => p.Id == id);
    if (person == null)
    {
        Console.WriteLine("No se encontró una persona con ese ID.");
        return;
    }

    Console.WriteLine($"Editando persona: {person.Id} - {person.FirstName} {person.LastName}");

    Console.Write($"Nombres ({person.FirstName}) [ENTER para mantener]: ");
    var input = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(input))
        person.FirstName = input;

    Console.Write($"Apellidos ({person.LastName}) [ENTER para mantener]: ");
    input = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(input))
        person.LastName = input;

    Console.Write($"Ciudad ({person.City}) [ENTER para mantener]: ");
    input = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(input))
        person.City = input;

    Console.Write($"Teléfono ({person.Phone}) [ENTER para mantener]: ");
    input = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(input))
    {
        if (input.All(char.IsDigit) && input.Length >= 7)
            person.Phone = input;
        else
            Console.WriteLine("Teléfono inválido. Se mantiene el anterior.");
    }

    Console.Write($"Balance ({person.Balance}) [ENTER para mantener]: ");
    input = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(input))
    {
        if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out var newBalance) && newBalance >= 0)
            person.Balance = newBalance;
        else
            Console.WriteLine("Balance inválido. Se mantiene el anterior.");
    }

    log.WriteLog("INFO", $"Usuario {currentUserName} editó persona Id={person.Id}");
    Console.WriteLine("Persona editada correctamente.");
}

void DeletePerson(List<Person> list, string currentUserName)
{
    Console.WriteLine("BORRAR PERSONA");
    Console.Write("Digite el ID de la persona a borrar: ");
    var idText = Console.ReadLine();

    if (!int.TryParse(idText, out var id))
    {
        Console.WriteLine("ID inválido.");
        return;
    }

    var person = list.FirstOrDefault(p => p.Id == id);
    if (person == null)
    {
        Console.WriteLine("No se encontró una persona con ese ID.");
        return;
    }

    Console.WriteLine($"Persona encontrada: {person.Id} - {person.FirstName} {person.LastName}, Ciudad: {person.City}, Teléfono: {person.Phone}, Balance: {person.Balance}");
    Console.Write("¿Está seguro que desea borrarla? (S/N): ");
    var confirm = Console.ReadLine();

    if (!string.IsNullOrWhiteSpace(confirm) && confirm.Trim().Equals("S", StringComparison.OrdinalIgnoreCase))
    {
        list.Remove(person);
        log.WriteLog("INFO", $"Usuario {currentUserName} borró persona Id={person.Id}");
        Console.WriteLine("Persona eliminada.");
    }
    else
    {
        Console.WriteLine("Operación cancelada.");
    }
}

void ListPeople(List<Person> list)
{
    Console.WriteLine("LISTA DE PERSONAS");
    Console.WriteLine("ID   | Nombres    | Apellidos    | Ciudad      | Teléfono      | Balance");

    foreach (var p in list)
    {
        Console.WriteLine($"{p.Id}    | {p.FirstName}     | {p.LastName}        | {p.City}    | {p.Phone}    | {p.Balance}");
    }
}

void ReportByCity(List<Person> list)
{
    Console.WriteLine("INFORME POR CIUDAD");

    var groups = list.GroupBy(p => p.City);
    decimal totalGeneral = 0;

    foreach (var g in groups)
    {
        Console.WriteLine($"\nCiudad: {g.Key}");
        Console.WriteLine("ID   | Nombres    | Apellidos    | Saldo");

        decimal subtotal = 0;
        foreach (var p in g)
        {
            Console.WriteLine($"{p.Id}    | {p.FirstName}     | {p.LastName}        | {p.Balance}");
            subtotal += p.Balance;
        }

        Console.WriteLine(" ");
        Console.WriteLine($"Total {g.Key}:                    {subtotal}");
        totalGeneral += subtotal;
    }

    Console.WriteLine($"\nTOTAL GENERAL: {totalGeneral}");
}

string ReadPassword()
{
    var password = string.Empty;
    ConsoleKey key;

    do
    {
        var keyInfo = Console.ReadKey(intercept: true);
        key = keyInfo.Key;

        if (key == ConsoleKey.Backspace && password.Length > 0)
        {
            password = password[..^1];
            Console.Write("\b \b");
        }
        else if (!char.IsControl(keyInfo.KeyChar))
        {
            password += keyInfo.KeyChar;
            Console.Write("*");
        }
    } while (key != ConsoleKey.Enter);

    Console.WriteLine();
    return password;
}