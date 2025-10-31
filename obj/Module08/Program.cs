using System;
using System.Collections.Generic;

namespace DesignPatternsExample
{
    // -------------------------
    // Интерфейс напитков (Decorator)
    // -------------------------
    public interface IBeverage
    {
        double GetCost();
        string GetDescription();
    }

    // Базовый напиток
    public class Coffee : IBeverage
    {
        public double GetCost() => 50.0;
        public string GetDescription() => "Coffee";
    }

    public class Tea : IBeverage
    {
        public double GetCost() => 40.0;
        public string GetDescription() => "Tea";
    }

    // Абстрактный декоратор
    public abstract class BeverageDecorator : IBeverage
    {
        protected IBeverage _beverage;
        public BeverageDecorator(IBeverage beverage) { _beverage = beverage; }

        public virtual double GetCost() => _beverage.GetCost();
        public virtual string GetDescription() => _beverage.GetDescription();
    }

    // Конкретные декораторы
    public class MilkDecorator : BeverageDecorator
    {
        public MilkDecorator(IBeverage beverage) : base(beverage) { }
        public override double GetCost() => base.GetCost() + 10.0;
        public override string GetDescription() => base.GetDescription() + ", Milk";
    }

    public class SugarDecorator : BeverageDecorator
    {
        public SugarDecorator(IBeverage beverage) : base(beverage) { }
        public override double GetCost() => base.GetCost() + 5.0;
        public override string GetDescription() => base.GetDescription() + ", Sugar";
    }

    public class ChocolateDecorator : BeverageDecorator
    {
        public ChocolateDecorator(IBeverage beverage) : base(beverage) { }
        public override double GetCost() => base.GetCost() + 15.0;
        public override string GetDescription() => base.GetDescription() + ", Chocolate";
    }

    // Дополнительные декораторы
    public class VanillaDecorator : BeverageDecorator
    {
        public VanillaDecorator(IBeverage beverage) : base(beverage) { }
        public override double GetCost() => base.GetCost() + 12.0;
        public override string GetDescription() => base.GetDescription() + ", Vanilla";
    }

    public class CinnamonDecorator : BeverageDecorator
    {
        public CinnamonDecorator(IBeverage beverage) : base(beverage) { }
        public override double GetCost() => base.GetCost() + 8.0;
        public override string GetDescription() => base.GetDescription() + ", Cinnamon";
    }

    // -------------------------
    // Adapter: интерфейс и реализации
    // -------------------------
    public interface IPaymentProcessor
    {
        void ProcessPayment(double amount);
        void RefundPayment(double amount);
    }

    // Внутренняя система
    public class InternalPaymentProcessor : IPaymentProcessor
    {
        public void ProcessPayment(double amount)
            => Console.WriteLine($"[Internal] Processing payment of {amount} via internal system.");

        public void RefundPayment(double amount)
            => Console.WriteLine($"[Internal] Refunding payment of {amount} via internal system.");
    }

    // Сторонняя система A
    public class ExternalPaymentSystemA
    {
        public void MakePayment(double amount)
            => Console.WriteLine($"[External A] Making payment of {amount} via External Payment System A.");

        public void MakeRefund(double amount)
            => Console.WriteLine($"[External A] Making refund of {amount} via External Payment System A.");
    }

    // Сторонняя система B
    public class ExternalPaymentSystemB
    {
        public void SendPayment(double amount)
            => Console.WriteLine($"[External B] Sending payment of {amount} via External Payment System B.");

        public void ProcessRefund(double amount)
            => Console.WriteLine($"[External B] Processing refund of {amount} via External Payment System B.");
    }

    // Адаптеры
    public class PaymentAdapterA : IPaymentProcessor
    {
        private ExternalPaymentSystemA _external;
        public PaymentAdapterA(ExternalPaymentSystemA ext) { _external = ext; }
        public void ProcessPayment(double amount) => _external.MakePayment(amount);
        public void RefundPayment(double amount) => _external.MakeRefund(amount);
    }

    public class PaymentAdapterB : IPaymentProcessor
    {
        private ExternalPaymentSystemB _external;
        public PaymentAdapterB(ExternalPaymentSystemB ext) { _external = ext; }
        public void ProcessPayment(double amount) => _external.SendPayment(amount);
        public void RefundPayment(double amount) => _external.ProcessRefund(amount);
    }

    // -------------------------
    // Простая логика выбора платежного процессора (Factory/Selector)
    // -------------------------
    public static class PaymentProcessorSelector
    {
        // Пример: выбираем по валюте или региону
        // Правила — демонстрационные; в реальной системе используются конфиги/бизнес-правила.
        public static IPaymentProcessor SelectProcessor(string currency, string region)
        {
            // Примерные правила:
            // - Если валюта USD и регион "US" -> External A
            // - Если валюта EUR -> External B
            // - Иначе -> Internal
            if (!string.IsNullOrEmpty(region) && region.Equals("US", StringComparison.OrdinalIgnoreCase) && currency == "USD")
            {
                return new PaymentAdapterA(new ExternalPaymentSystemA());
            }
            if (currency == "EUR")
            {
                return new PaymentAdapterB(new ExternalPaymentSystemB());
            }
            // default
            return new InternalPaymentProcessor();
        }
    }

    // -------------------------
    // Клиент (Main) — тесты и демонстрация
    // -------------------------
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Decorator pattern: beverage examples ===");
            RunBeverageExamples();

            Console.WriteLine("\n=== Adapter pattern: payment examples ===");
            RunPaymentExamples();

            Console.WriteLine("\n=== Complex scenario: cafe order + payment ===");
            RunCombinedScenario();
        }

        static void RunBeverageExamples()
        {
            // 1) Coffee with milk, sugar, chocolate
            IBeverage beverage1 = new Coffee();
            beverage1 = new MilkDecorator(beverage1);
            beverage1 = new SugarDecorator(beverage1);
            beverage1 = new ChocolateDecorator(beverage1);
            PrintBeverage(beverage1);

            // 2) Tea with vanilla and cinnamon
            IBeverage beverage2 = new Tea();
            beverage2 = new VanillaDecorator(beverage2);
            beverage2 = new CinnamonDecorator(beverage2);
            PrintBeverage(beverage2);

            // 3) Coffee with double milk and sugar
            IBeverage beverage3 = new Coffee();
            beverage3 = new MilkDecorator(beverage3);
            beverage3 = new MilkDecorator(beverage3); // добавить молоко дважды
            beverage3 = new SugarDecorator(beverage3);
            PrintBeverage(beverage3);

            // 4) Empty base + only chocolate (демонстрация взаимозаменяемости)
            IBeverage beverage4 = new Coffee();
            beverage4 = new ChocolateDecorator(beverage4);
            PrintBeverage(beverage4);
        }

        static void PrintBeverage(IBeverage beverage)
        {
            Console.WriteLine($"{beverage.GetDescription()} : {beverage.GetCost():0.##}");
        }

        static void RunPaymentExamples()
        {
            // Internal
            var internalProcessor = new InternalPaymentProcessor();
            internalProcessor.ProcessPayment(100.0);
            internalProcessor.RefundPayment(25.0);

            // External A via adapter
            var adapterA = new PaymentAdapterA(new ExternalPaymentSystemA());
            adapterA.ProcessPayment(200.0);
            adapterA.RefundPayment(50.0);

            // External B via adapter
            var adapterB = new PaymentAdapterB(new ExternalPaymentSystemB());
            adapterB.ProcessPayment(300.0);
            adapterB.RefundPayment(75.0);

            // Selector examples
            var proc1 = PaymentProcessorSelector.SelectProcessor("USD", "US");
            proc1.ProcessPayment(500.0);

            var proc2 = PaymentProcessorSelector.SelectProcessor("EUR", "DE");
            proc2.ProcessPayment(600.0);

            var proc3 = PaymentProcessorSelector.SelectProcessor("KZT", "KZ");
            proc3.ProcessPayment(700.0);
        }

        static void RunCombinedScenario()
        {
            // Клиент собирает кофe с добавками
            IBeverage order = new Coffee();
            order = new MilkDecorator(order);
            order = new VanillaDecorator(order);
            order = new SugarDecorator(order);

            double total = order.GetCost();
            Console.WriteLine($"Order: {order.GetDescription()} -> Total cost: {total:0.##}");

            // Выбираем платёжный процессор по валюте/региону клиента
            string clientRegion = "US";
            string currency = "USD";
            IPaymentProcessor payment = PaymentProcessorSelector.SelectProcessor(currency, clientRegion);

            // Проводим оплату
            payment.ProcessPayment(total);

            // Допустим клиент просит возврат половины
            payment.RefundPayment(total / 2.0);
        }
    }
}
