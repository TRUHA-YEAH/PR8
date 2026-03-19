#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

public interface IReport
{
    string Generate();
}

public class SalesReport : IReport
{
    public string Generate() => "Sales Data: [Item1: $100, Item2: $200, Item3: $50]";
}

public class UserReport : IReport
{
    public string Generate() => "User Data: [User: Stanislav, User: Alex, User: Maria]";
}

public abstract class ReportDecorator : IReport
{
    protected readonly IReport? _report;

    protected ReportDecorator(IReport? report)
    {
        _report = report;
    }

    public virtual string Generate() => _report?.Generate() ?? string.Empty;
}

public class DateFilterDecorator : ReportDecorator
{
    public DateFilterDecorator(IReport? report) : base(report) { }
    public override string Generate() => base.Generate() + " | Filtered by Date: 2026-01-01 to 2026-03-19";
}

public class SortingDecorator : ReportDecorator
{
    public SortingDecorator(IReport? report) : base(report) { }
    public override string Generate() => base.Generate() + " | Sorted by Amount (Descending)";
}

public class AmountFilterDecorator : ReportDecorator
{
    public AmountFilterDecorator(IReport? report) : base(report) { }
    public override string Generate() => base.Generate() + " | Filtered by Amount > $100";
}

public class CsvExportDecorator : ReportDecorator
{
    public CsvExportDecorator(IReport? report) : base(report) { }
    public override string Generate() => $"CSV_START\n{base.Generate()}\nCSV_END";
}

public class PdfExportDecorator : ReportDecorator
{
    public PdfExportDecorator(IReport? report) : base(report) { }
    public override string Generate() => $"[PDF-Header]\n{base.Generate()}\n[PDF-Footer]";
}

public interface IInternalDeliveryService
{
    void DeliverOrder(string? orderId);
    string GetDeliveryStatus(string? orderId);
    double CalculateCost(string? orderId);
}

public class InternalDeliveryService : IInternalDeliveryService
{
    public void DeliverOrder(string? orderId) => Console.WriteLine($"Internal: Delivering order {orderId ?? "null"}");
    public string GetDeliveryStatus(string? orderId) => $"Internal Status for {orderId ?? "null"}: In Transit";
    public double CalculateCost(string? orderId) => 10.0;
}

public class ExternalLogisticsServiceA
{
    public void ShipItem(int itemId) => Console.WriteLine($"ServiceA: Shipping item {itemId}");
    public string TrackShipment(int shipmentId) => $"ServiceA Track: {shipmentId} is Processing";
}

public class ExternalLogisticsServiceB
{
    public void SendPackage(string? packageInfo) => Console.WriteLine($"ServiceB: Sending {packageInfo ?? "empty"}");
    public string CheckPackageStatus(string? trackingCode) => $"ServiceB Status: {trackingCode ?? "none"} Delivered";
}

public class ExternalLogisticsServiceC
{
    public void ExecuteDelivery(string? id, double weight) => Console.WriteLine($"ServiceC: Delivering {id} (Weight: {weight}kg)");
}

public class LogisticsAdapterA : IInternalDeliveryService
{
    private readonly ExternalLogisticsServiceA? _serviceA;
    public LogisticsAdapterA(ExternalLogisticsServiceA? service) => _serviceA = service;

    public void DeliverOrder(string? orderId)
    {
        if (int.TryParse(orderId, out int id)) _serviceA?.ShipItem(id);
        else Console.WriteLine("LogisticsAdapterA Error: Invalid ID format.");
    }

    public string GetDeliveryStatus(string? orderId)
    {
        if (int.TryParse(orderId, out int id)) return _serviceA?.TrackShipment(id) ?? "Error";
        return "LogisticsAdapterA Error: Cannot track.";
    }

    public double CalculateCost(string? orderId) => 15.50;
}

public class LogisticsAdapterB : IInternalDeliveryService
{
    private readonly ExternalLogisticsServiceB? _serviceB;
    public LogisticsAdapterB(ExternalLogisticsServiceB? service) => _serviceB = service;

    public void DeliverOrder(string? orderId) => _serviceB?.SendPackage(orderId);
    public string GetDeliveryStatus(string? orderId) => _serviceB?.CheckPackageStatus(orderId) ?? "Error";
    public double CalculateCost(string? orderId) => 12.00;
}

public class LogisticsAdapterC : IInternalDeliveryService
{
    private readonly ExternalLogisticsServiceC? _serviceC;
    public LogisticsAdapterC(ExternalLogisticsServiceC? service) => _serviceC = service;

    public void DeliverOrder(string? orderId) => _serviceC?.ExecuteDelivery(orderId, 5.0);
    public string GetDeliveryStatus(string? orderId) => "ServiceC: Status Unknown";
    public double CalculateCost(string? orderId) => 25.00;
}

public static class DeliveryServiceFactory
{
    public static IInternalDeliveryService GetDeliveryService(string? type) => type?.ToLower() switch
    {
        "internal" => new InternalDeliveryService(),
        "external_a" => new LogisticsAdapterA(new ExternalLogisticsServiceA()),
        "external_b" => new LogisticsAdapterB(new ExternalLogisticsServiceB()),
        "external_c" => new LogisticsAdapterC(new ExternalLogisticsServiceC()),
        _ => throw new ArgumentException("Invalid delivery service type")
    };
}

public class Program
{
    public static void Main()
    {
        IReport? report = new SalesReport();
        report = new DateFilterDecorator(report);
        report = new AmountFilterDecorator(report);
        report = new PdfExportDecorator(report);

        if (report != null) Console.WriteLine(report.Generate());

        string[] servicesToTest = { "internal", "external_a", "external_c" };
        foreach (var type in servicesToTest)
        {
            try
            {
                var service = DeliveryServiceFactory.GetDeliveryService(type);
                service.DeliverOrder("123");
                Console.WriteLine($"Cost: {service.CalculateCost("123")}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Factory Error: {ex.Message}");
            }
        }
    }
}