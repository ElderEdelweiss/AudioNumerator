using System;
using System.IO;
using System.Linq;
using TagLib;

namespace AudioNumerator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; //Для консоли устанавливается кодировка UTF-8, это нужно для адекватного отображения кириллицы
            while (true)
            {
                Console.Write("Путь к папке с треками: "); //Указание папки альбома, с которым планируется работать

                string MusicFolder = Console.ReadLine()?.Trim(' ', '"', '\''); // "?" - "Попытайся сделать то, что справа, но только если то, что слева, не null. Не дает программе ебнуться если что то написано не так
                                                                               // "Trim()" - Удаляет лишние символы, которые находятся, через запятую, между знаками "'"

                if (string.IsNullOrEmpty(MusicFolder) || !Directory.Exists(MusicFolder)) // Проверка. Если строка
                {
                    Console.WriteLine("Ошибка: Неверно указан путь или папки не существует");
                    Console.ReadLine();
                    Console.Clear();
                    continue;
                }

                // Условие не выполнено, значит программа закглядывает в папку и выполняет следующие действия
                var files = Directory.GetFiles(MusicFolder, "*.mp3") // "Получить файлы из папки "MusicFolder", но только mp3"
                                    .OrderBy(f  => Path.GetFileName(f), StringComparer.CurrentCultureIgnoreCase) // Уточнение, что сортировка не нужна
                                    .ToList(); // "Сделай из полученных файлов список"

                if (files.Count == 0) // Программа сравнит число файлов с нулем, если это число равно нулю, то ошибка и возврат в начало
                    {
                    Console.WriteLine("Ошибка: В указанной папке нет файлов с расширением mp3");
                    Console.ReadLine();
                    Console.Clear();
                    continue;
                    }

                Console.WriteLine($"Найдено {files.Count} треков:\r\n----------------------------------------------------"); // Подсчет кол-ва треков и проведение черты для визуальной разгрузки

                for (int i = 0; i < files.Count; i++) // i - кол-во треков, определяющееся по правилу "Если i меньше числа числа кол-ва треков, то прибавляем 1"
                    {
                    Console.WriteLine($"{i + 1:D2} - {Path.GetFileName(files[i])}"); // Вывод (номер трека в том порядке, в котором его прочитал скрипт) и (имя файла(не свойство title))
                    }

                // Ввод порядка

                Console.Write("Введите порядок чисел так, чтобы расставить\nтреки в желаемом вами порядке:");
                string userInput = Console.ReadLine() ?? ""; // Считывание того, что ввел пользователь

                if (string.IsNullOrWhiteSpace(userInput)) // Если введёная строка пуста, то скрипт скажет об этом и откатится до самого начала
                {
                    Console.WriteLine("Ошибка: Строка пуста");
                    Console.ReadLine();
                    Console.Clear();
                    continue;
                    }

                string[] stringNumbers = userInput.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries); // Разделение чисел запятыми или пробелами
                List<int> order = new List<int>();

                foreach (string s in stringNumbers)
                {
                    if (int.TryParse(s, out int num))
                    {
                        order.Add(num);
                    }
                    else
                    {
                        Console.WriteLine($"Внимание: '{s}' не число, программа идет дальше");
                    }
                }
                // Ввод тэгов
                Console.WriteLine("\nЗапись тегов...");
                int successCount = 0;

                for (int i = 0; i < order.Count; i++)
                {
                    int fileIndex = order[i] - 1; // Переводим номер пользователя (с 1) в индекс списка (с 0)

                    // Не ввел ли пользователь номер, которого нет
                    if (fileIndex < 0 || fileIndex >= files.Count)
                    {
                        Console.WriteLine($"[Ошибка] Трека с номером {order[i]} нет в списке.");
                        continue;
                    }

                    string targetFile = files[fileIndex];
                    uint newTrackNumber = (uint)(i + 1); // Новый номер трека (позиция в списке + 1)

                    try
                    {
                        // Открываем файл, пишем тег и сохраняем
                        using (var tagFile = TagLib.File.Create(targetFile))
                        {
                            tagFile.Tag.Track = newTrackNumber;
                            tagFile.Save();
                        }
                        Console.WriteLine($"Файлу {order[i]} установлен номер {newTrackNumber}");
                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка: Не удалось записать {order[i]}: {ex.Message}");
                    }
                }

                Console.WriteLine($"\nОбработано файлов: {successCount}");
                // ------------------------------------------

                Console.WriteLine("\nНажмите Enter, чтобы вернуться в начало...");
                Console.ReadLine();
                Console.Clear();

            }
        }
    }
}
