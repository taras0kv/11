using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

// Використовуємо ваш простір імен
namespace lab_11_dod
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // ====================================================================
        // КЛАС-ІНІЦІАТОР ПОДІЇ: Battery Monitor
        // ====================================================================
        public class Battery
        {
            public int ChargeLevel { get; set; } // Рівень заряду у відсотках (0-100)

            public Battery()
            {
                ChargeLevel = 100; // Починаємо з повного заряду
            }

            // 1. ОГОЛОШЕННЯ ДЕЛЕГАТА
            public delegate void BatteryStatusHandler(string statusMessage);

            // 2. ЗМІННА ТИПУ ДЕЛЕГАТ
            // Зберігає адресу методу, який буде викликаний
            private BatteryStatusHandler listOfHandlers;

            // 3. МЕТОД РЕЄСТРАЦІЇ (аналог RegisterWithCarEngine)
            public void RegisterWithMonitor(BatteryStatusHandler metodToCall)
            {
                // Присвоєння: реєструємо ОДИН метод-обробник (як у Лаб. 11.1)
                listOfHandlers = metodToCall;
            }

            // 4. МЕТОД, ЯКИЙ ГЕНЕРУЄ ПОДІЇ (імітує розряд)
            public void Discharge(int delta)
            {
                if (ChargeLevel <= 0)
                {
                    // Якщо вже розряджена, виводимо фінальне повідомлення
                    if (listOfHandlers != null)
                        listOfHandlers("Увага! Батарея повністю розряджена (0%). Вимкнення.");
                    return;
                }

                ChargeLevel -= delta;

                // Перевірка стану та виклик делегата
                if (ChargeLevel <= 10)
                {
                    if (listOfHandlers != null)
                    {
                        listOfHandlers($"КРИТИЧНИЙ РІВЕНЬ! Залишилося: {ChargeLevel}%.");
                        // У цьому прикладі друге повідомлення не виводимо, щоб дотримуватися логіки Лаб 11.1 (один виклик делегата в основному логічному блоці)
                    }
                }
                else if (ChargeLevel <= 20)
                {
                    if (listOfHandlers != null)
                        listOfHandlers($"НИЗЬКИЙ РІВЕНЬ. Залишилося: {ChargeLevel}%.");
                }
                else
                {
                    if (listOfHandlers != null)
                        listOfHandlers($"Поточний заряд: {ChargeLevel}%.");
                }
            }
        }

        // ====================================================================
        // ОБРОБНИКИ ПОДІЙ ФОРМИ
        // ====================================================================

        // МЕТОД-ОБРОБНИК, ЯКИЙ ВІДПОВІДАЄ СИГНАТУРІ ДЕЛЕГАТА
        public void OnBatteryStatusEvent(string msg)
        {
            // Виводимо повідомлення у label1
            label1.Text = label1.Text + msg + " \n";
        }

        // Обробник натискання кнопки Start
        private void button1_Click(object sender, EventArgs e)
        {
            // Очищення перед початком
            label1.Text = "--- Початок моніторингу ---\n";

            // Створюємо об'єкт типу Battery
            Battery myBattery = new Battery();

            // Створюємо змінну делегата і вказуємо на метод-обробник
            Battery.BatteryStatusHandler myDelegat = new Battery.BatteryStatusHandler(OnBatteryStatusEvent);

            // Реєструємо обробник у об'єкті Battery
            myBattery.RegisterWithMonitor(myDelegat);

            // Імітуємо розряд (10 кроків по 10%)
            for (int i = 0; i < 11; i++)
            {
                myBattery.Discharge(10);

                // Додаємо невелику затримку для кращої візуалізації
                System.Threading.Thread.Sleep(100);
                Application.DoEvents(); // Оновлення інтерфейсу
            }

            OnBatteryStatusEvent("--- Моніторинг завершено ---");
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Залишаємо порожнім
        }
    }
}