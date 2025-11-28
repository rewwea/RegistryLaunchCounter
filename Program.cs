using System;
using Microsoft.Win32;
using System.Security;

namespace RegistryLaunchCounter
{
    class Program
    {
        static void Main(string[] args)
        {
            const string keyPath = @"Software\MyApp";
            const string valueName = "LaunchCount";

            try
            {
                // Открываем ключ (только если существует)
                RegistryKey myKey = Registry.CurrentUser.OpenSubKey(keyPath, writable: true);

                int launchCount = 0;

                // Если ключа нет — создаём
                if (myKey == null)
                {
                    Console.WriteLine("Ключ не найден. Создаю новый...");

                    myKey = Registry.CurrentUser.CreateSubKey(keyPath);

                    if (myKey == null)
                    {
                        Console.WriteLine("Ошибка: не удалось создать ключ реестра.");
                        return;
                    }

                    launchCount = 1;
                    myKey.SetValue(valueName, launchCount, RegistryValueKind.DWord);
                }
                else
                {
                    // Ключ есть — читаем параметр
                    object value = myKey.GetValue(valueName);

                    if (value == null)
                    {
                        Console.WriteLine("Параметр LaunchCount отсутствует. Создаю...");

                        launchCount = 1;
                        myKey.SetValue(valueName, launchCount, RegistryValueKind.DWord);
                    }
                    else
                    {
                        launchCount = (int)value;
                        Console.WriteLine($"Текущее значение LaunchCount: {launchCount}");

                        launchCount++;
                        myKey.SetValue(valueName, launchCount, RegistryValueKind.DWord);
                    }
                }

                Console.WriteLine($"Программа была запущена {launchCount} раз(а).");

                // Закрываем ключ
                myKey.Close();
            }
            catch (SecurityException)
            {
                Console.WriteLine("Ошибка безопасности: недостаточно прав для доступа к реестру.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Ошибка: доступ к записи в реестр запрещен.");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Ошибка ввода-вывода: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Неизвестная ошибка: {ex.Message}");
            }
        }
    }
}