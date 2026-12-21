using System.Diagnostics.Contracts;

Console.ForegroundColor = ConsoleColor.Magenta;
Console.WriteLine("ВИЗИТКА СИСТЕМЫ");
Console.ResetColor();

string studentName = "Февралёв Артём Александрович";
string studentGroup = "ПМБИ-261";
string favPL = "c++";
string yearsProgramming = "-";

Console.WriteLine("123");
Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("\n[Студент]");
Console.ResetColor();
Console.WriteLine($"Имя: {studentName}");
Console.WriteLine($"Группа: {studentGroup}");
Console.WriteLine($"Любимый язык программирования: {favPL}");
Console.WriteLine($"сколько лет вы программируете: {yearsProgramming}");
Console.WriteLine($"Дата: {DateTime.Now:dd.MM.yyyy HH:mm}");

Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("\n[Компьютер]");
Console.ResetColor();
Console.WriteLine($"Имя машины: {Environment.MachineName}");
Console.WriteLine($"Пользователь: {Environment.UserName}");
Console.WriteLine($"ОС: {Environment.OSVersion}");
Console.WriteLine($"64-битная ОС: {Environment.Is64BitOperatingSystem}");
Console.WriteLine($"Версия .NET: {Environment.Version}");

Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("\n[Процессор]");
Console.ResetColor();
Console.WriteLine($"Логических ядер: {Environment.ProcessorCount}");

Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("\n[Память]");
Console.ResetColor();
long workingSetMb = Environment.WorkingSet / 1024 / 1024;
Console.WriteLine($"Память процесса: {workingSetMb} МБ");
Console.WriteLine($"Размер указателя: {IntPtr.Size * 8} бит");

for(int i = 0; i<16; i++){
    ConsoleColor color = (ConsoleColor)i;
    Console.ForegroundColor = color;
    Console.WriteLine(color);
}

Console.ResetColor();