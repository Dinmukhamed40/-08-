using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

// ---------------------------
// 1) REPORTS: Decorator Pattern
// ---------------------------

// Интерфейс отчета
public interface IReport
{
    string Generate();
}

// Пример строки данных: "2025-10-25,Order123,UserA,150.50"
public class SalesReport : IReport
{
    private List<string> _data;

    public SalesReport()
    {
        // Генерируем фиктивные строки продаж: дата, orderId, user, amount
        _data = new List<string>
        {
            "2025-10-20,Order100,UserA,120.50",
            "2025-10-21,Order101,UserB,75.00",
            "2025-10-22,Order102,UserC,200.00",
            "2025-10-23,Order103,UserA,15.99",
            "2025-10-24,Order104,UserD,500.00",
            "2025-10-25,Order105,UserB,42.42"
        };
    }

    public virtual string Generate()
    {
        // Возвращаем как многострочный CSV-подобный текст
        var sb = new StringBuilder();
        sb.AppendLine("Date,OrderId,User,Amount");
        foreach (var row in _data) sb.AppendLine(row);
        return sb.ToString();
    }

    // Для удобства декораторов: доступ к сырым строкам
    public List<string> GetRows() => _data.ToList();
}

public class UserReport : IReport
{
    private List<string> _data;
    public UserReport()
    {
        // Пример: userId, name, email, registrationDate
        _data = new List<string>
        {
            "UserA,Alex,alex@example.com,2024-02-10",
            "UserB,Bob,bob@example.com,2024-05-03",
            "UserC,Cara,cara@example.com,2025-01-12",
            "UserD,Dan,dan@example.com,2025-07-30"
        };
    }

    public string Generate()
    {
        var sb = new StringBuilder();
        sb.AppendLine("UserId,Name,Email,RegisteredAt");
        foreach (var row in _data) sb.AppendLine(row);
        return sb.ToString();
    }

    public List<string> GetRows() => _data.ToList();
}

// Абстрактный базовый декоратор
public abstract class ReportDecorator : IReport
{
    protected IReport _inner;
    public ReportDecorator(IReport inner) { _inner = inner; }
    public abstract string Generate();
}

// Date filter decorator
public class DateFilterDecorator : ReportDecorator
{
    private DateTime _from;
    private DateTime _to;

    public DateFilterDecorator(IReport inner, DateTime from, DateTime to) : base(inner)
    {
        _from = from.Date;
        _to = to.Date;
    }

    public override string Generate()
    {
        // Попытаемся получить исходные строки: если базовый - SalesReport, извлекаем и фильтруем.
        if (_inner is SalesReport sales)
        {
            var rows = sales.GetRows();
            var header = "Date,OrderId,User,Amount";
            var filtered = rows.Where(r =>
            {
                var parts = r.Split(',');
                if (DateTime.TryParse(parts[0], out var d))
                    return d.Date >= _from && d.Date <= _to;
                return false;
            }).ToList();

            var sb = new StringBuilder();
            sb.AppendLine(header);
            foreach (var r in filtered) sb.AppendLine(r);
            return sb.ToString();
        }

        // В общем случае — просто вернуть оригинал
        return _inner.Generate();
    }
}

// Sorting decorator (по указанному столбцу: "date" или "amount")
public class SortingDecorator : ReportDecorator
{
    private string _criterion; // "date" or "amount" or "user"
    private bool _descending;

    public SortingDecorator(IReport inner, string criterion, bool descending = false) : base(inner)
    {
        _criterion = criterion.ToLower();
        _descending = descending;
    }

    public override string Generate()
    {
        if (_inner is SalesReport sales)
        {
            var rows = sales.GetRows();
            var parsed = rows.Select(r =>
            {
                var p = r.Split(',');
                return new
                {
                    Raw = r,
                    Date = DateTime.Parse(p[0]),
                    Amount = decimal.Parse(p[3]),
                    User = p[2]
                };
            });

            IEnumerable<string> sorted;
            switch (_criterion)
            {
                case "date":
                    sorted = _descending ? parsed.OrderByDescending(x => x.Date).Select(x => x.Raw)
                                         : parsed.OrderBy(x => x.Date).Select(x => x.Raw);
                    break;
                case "amount":
                    sorted = _descending ? parsed.OrderByDescending(x => x.Amount).Select(x => x.Raw)
                                         : parsed.OrderBy(x => x.Amount).Select(x => x.Raw);
                    break;
                case "user":
                    sorted = _descending ? parsed.OrderByDescending(x => x.User).Select(x => x.Raw)
                                         : parsed.OrderBy(x => x.User).Select(x => x.Raw);
                    break;
                default:
                    sorted = rows;
                    break;
            }

            var sb = new StringBuilder();
            sb.AppendLine("Date,OrderId,User,Amount");
            foreach (var r in sorted) sb.AppendLine(r);
            return sb.ToString();
        }

        return _inner.Generate();
    }
}

// Csv export decorator — в нашем случае просто удостоверяемся, что выход в CSV-подобном виде
public class CsvExportDecorator : ReportDecorator
{
    public CsvExportDecorator(IReport inner) : base(inner) { }

    public override string Generate()
    {
        // Если внутренний уже возвращает CSV-like, просто вернуть
        var content = _inner.Generate();
        // В реальном приложении здесь можно формировать файл и вернуть путь или bytes.
        return content; // simulate CSV export
    }
}

// Pdf export decorator — симуляция: оборачиваем в блок "PDF CONTENT"
public class PdfExportDecorator : ReportDecorator
{
    public PdfExportDecorator(IReport inner) : base(inner) { }

    public override string Generate()
    {
        var content = _inner.Generate();
        var sb = new StringBuilder();
        sb.AppendLine("----- PDF START -----");
        sb.AppendLine(content);
        sb.AppendLine("----- PDF END -----");
        // В реальном мире: здесь использовали бы библиотеку для генерации настоящего PDF.
        return sb.ToString();
    }
}

// Дополнительные декораторы: фильтр по сумме
public class AmountFilterDecorator : ReportDecorator
{
    private decimal _minAmount;
    private decimal _maxAmount;

    public AmountFilterDecorator(IReport inner, decimal minAmount = 0m, decimal maxAmount = decimal.MaxValue) : base(inner)
    {
        _minAmount = minAmount;
        _maxAmount = maxAmount;
    }

    public override string Generate()
    {
        if (_inner is SalesReport sales)
        {
            var rows = sales.GetRows();
            var filtered = rows.Where(r =>
            {
                var p = r.Split(',');
                if (decimal.TryParse(p[3], out var a))
                    return a >= _minAmount && a <= _maxAmount;
                return false;
            });

            var sb = new StringBuilder();
            sb.AppendLine("Date,OrderId,User,Amount");
            foreach (var r in filtered) sb.AppendLine(r);
            return sb.ToString();
        }
        return _inner.Generate();
    }
}

// ReportBuilder — динамический выбор декораторов на основе опций
public class ReportBuilder
{
    private IReport _baseReport;
    private List<Func<IReport, IReport>> _decorators = new List<Func<IReport, IReport>>();

    public ReportBuilder(IReport baseReport)
    {
        _baseReport = baseReport;
    }

    public ReportBuilder AddDateFilter(DateTime from, DateTime to)
    {
        _decorators.Add(r => new DateFilterDecorator(r, from, to));
        return this;
    }

    public ReportBuilder AddSorting(string criterion, bool desc = false)
    {
        _decorators.Add(r => new SortingDecorator(r, criterion, desc));
        return this;
    }

    public ReportBuilder AddCsvExport()
    {
        _decorators.Add(r => new CsvExportDecorator(r));
        return this;
    }

    public ReportBuilder AddPdfExport()
    {
        _decorators.Add(r => new PdfExportDecorator(r));
        return this;
    }

    public ReportBuilder AddAmountFilter(decimal min, decimal max)
    {
        _decorators.Add(r => new AmountFilterDecorator(r, min, max));
        return this;
    }

    public IReport Build()
    {
        IReport result = _baseReport;
        foreach (var dec in _decorators)
            result = dec(result);
        return result;
    }
}

// ---------------------------
// 2) DELIVERY: Adapter Pattern
// ---------------------------

// Внутренний интерфейс доставки
public interface IInternalDeliveryService
{
    void DeliverOrder(string orderId);
    string GetDeliveryStatus(string orderId);
    decimal CalculateCost(string orderId); // добавлено для расчёта стоимости
}

// Внутренний сервис
public class InternalDeliveryService : IInternalDeliveryService
{
    public void DeliverOrder(string orderId)
    {
        Console.WriteLine($"[Internal] Start delivering {orderId} with internal courier...");
    }

    public string GetDeliveryStatus(string orderId)
    {
        return $"[Internal] Order {orderId} delivered";
    }

    public decimal CalculateCost(string orderId)
    {
        // Простая фиктивная логика
        return 5.00m; // базовая стоимость
    }
}

// Внешняя служба A (европейский стиль) — другой интерфейс
public class ExternalLogisticsServiceA
{
    public int ShipItem(int itemId)
    {
        Console.WriteLine($"[ExternalA] Shipping item {itemId}...");
        return itemId + 1000; // shipmentId
    }

    public string TrackShipment(int shipmentId)
    {
        return $"[ExternalA] Shipment {shipmentId} in transit";
    }

    public double QuotePrice(int itemId)
    {
        return 12.34; // fake quote
    }
}

// Adapter A
public class LogisticsAdapterA : IInternalDeliveryService
{
    private ExternalLogisticsServiceA _service;
    public LogisticsAdapterA(ExternalLogisticsServiceA service)
    {
        _service = service;
    }

    public void DeliverOrder(string orderId)
    {
        try
        {
            int itemId = Math.Abs(orderId.GetHashCode()) % 10000; // преобразование orderId -> int
            var shipmentId = _service.ShipItem(itemId);
            Console.WriteLine($"[AdapterA] Converted order {orderId} -> item {itemId} and shipped as {shipmentId}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[AdapterA] Error delivering {orderId}: {ex.Message}");
        }
    }

    public string GetDeliveryStatus(string orderId)
    {
        int itemId = Math.Abs(orderId.GetHashCode()) % 10000;
        int shipmentId = itemId + 1000;
        return _service.TrackShipment(shipmentId);
    }

    public decimal CalculateCost(string orderId)
    {
        int itemId = Math.Abs(orderId.GetHashCode()) % 10000;
        var q = _service.QuotePrice(itemId);
        return (decimal)q;
    }
}

// Внешняя служба B — другой интерфейс
public class ExternalLogisticsServiceB
{
    public string SendPackage(string packageInfo)
    {
        Console.WriteLine($"[ExternalB] Sending package: {packageInfo}");
        return "TRACK-" + Math.Abs(packageInfo.GetHashCode()).ToString();
    }

    public string CheckPackageStatus(string trackingCode)
    {
        return $"[ExternalB] Tracking {trackingCode}: delivered soon";
    }

    public decimal PriceForPackage(string packageInfo)
    {
        return 8.75m;
    }
}

// Adapter B
public class LogisticsAdapterB : IInternalDeliveryService
{
    private ExternalLogisticsServiceB _service;
    public LogisticsAdapterB(ExternalLogisticsServiceB service)
    {
        _service = service;
    }

    public void DeliverOrder(string orderId)
    {
        try
        {
            var packageInfo = $"Order:{orderId};Weight:1.2kg";
            var tracking = _service.SendPackage(packageInfo);
            Console.WriteLine($"[AdapterB] Sent {orderId}, tracking {tracking}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[AdapterB] Error: {ex.Message}");
        }
    }

    public string GetDeliveryStatus(string orderId)
    {
        var tracking = "TRACK-" + Math.Abs(("Order:"+orderId).GetHashCode()).ToString();
        return _service.CheckPackageStatus(tracking);
    }

    public decimal CalculateCost(string orderId)
    {
        var packageInfo = $"Order:{orderId};Weight:1.2kg";
        return _service.PriceForPackage(packageInfo);
    }
}

// Еще одна внешняя служба C (дополнительная) с уникальным интерфейсом
public class ExternalLogisticsServiceC
{
    public bool Dispatch(string jsonPayload)
    {
        Console.WriteLine($"[ExternalC] Dispatching payload: {jsonPayload}");
        return true;
    }

    public string Status(string id)
    {
        return $"[ExternalC] Status for {id}: unknown";
    }

    public int CostEstimate(string id)
    {
        return 20; // в тенге/долларах — фикция
    }
}

// Adapter C
public class LogisticsAdapterC : IInternalDeliveryService
{
    private ExternalLogisticsServiceC _service;
    public LogisticsAdapterC(ExternalLogisticsServiceC service)
    {
        _service = service;
    }

    public void DeliverOrder(string orderId)
    {
        try
        {
            var payload = $"{{\"order\": \"{orderId}\"}}";
            var ok = _service.Dispatch(payload);
            Console.WriteLine($"[AdapterC] Dispatch result for {orderId}: {ok}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[AdapterC] Error: {ex.Message}");
        }
    }

    public string GetDeliveryStatus(string orderId)
    {
        return _service.Status(orderId);
    }

    public decimal CalculateCost(string orderId)
    {
        return _service.CostEstimate(orderId);
    }
}

// Фабрика доставки
public enum DeliveryType { Internal, ExternalA, ExternalB, ExternalC }

public static class DeliveryServiceFactory
{
    public static IInternalDeliveryService Create(DeliveryType type)
    {
        switch (type)
        {
            case DeliveryType.Internal:
                return new InternalDeliveryService();
            case DeliveryType.ExternalA:
                return new LogisticsAdapterA(new ExternalLogisticsServiceA());
            case DeliveryType.ExternalB:
                return new LogisticsAdapterB(new ExternalLogisticsServiceB());
            case DeliveryType.ExternalC:
                return new LogisticsAdapterC(new ExternalLogisticsServiceC());
            default:
                throw new ArgumentException("Unknown delivery type");
        }
    }
}

// ---------------------------
// 3) Демонстрация / Client code
// ---------------------------
class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== DEMO: Reports with Decorators ===");
        IReport baseSales = new SalesReport();

        // Пользователь хочет: фильтрация по дате (21-24), сортировка по сумме (desc), экспорт в PDF
        var builder = new ReportBuilder(baseSales)
            .AddDateFilter(new DateTime(2025, 10, 21), new DateTime(2025, 10, 24))
            .AddSorting("amount", true)
            .AddPdfExport();

        var decoratedReport = builder.Build();
        Console.WriteLine(decoratedReport.Generate());

        // Другой пример: SalesReport -> filter by amount -> csv
        var cheapReport = new ReportBuilder(new SalesReport())
            .AddAmountFilter(0, 100)
            .AddCsvExport()
            .Build();
        Console.WriteLine("=== Cheap orders (CSV) ===");
        Console.WriteLine(cheapReport.Generate());

        Console.WriteLine("=== DEMO: Delivery Adapters & Factory ===");

        foreach (DeliveryType type in Enum.GetValues(typeof(DeliveryType)))
        {
            var service = DeliveryServiceFactory.Create(type);
            string orderId = "OrderXYZ";
            Console.WriteLine($"\nUsing {type}:");
            service.DeliverOrder(orderId);
            Console.WriteLine("Status: " + service.GetDeliveryStatus(orderId));
            Console.WriteLine("Cost estimate: " + service.CalculateCost(orderId));
        }

        Console.WriteLine("\n=== Done ===");
    }
}
