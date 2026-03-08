namespace module7cw;

public abstract class ReportGenerator
{
    public abstract void CreateReport();
}

public class PDFReport : ReportGenerator
{
    public override void CreateReport()
    {
        Console.WriteLine("create PDF");
    }
}

public class ExcellReport : ReportGenerator
{
    public override void CreateReport()
    {
        Console.WriteLine("create excell");
    }
}

public class HTMLReport : ReportGenerator
{
    public override void CreateReport()
    {
        Console.WriteLine("create html");
    }
}
