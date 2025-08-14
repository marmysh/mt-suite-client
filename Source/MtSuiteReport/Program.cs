namespace MtSuiteReport
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Type type = typeof(Devreon.Mt.Report.Contracts.Shared.DbMetaDealEntryEnum);
            Console.WriteLine($"Type: {type.FullName}");
        }
    }
}
