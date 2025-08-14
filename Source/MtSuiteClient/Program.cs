namespace MtSuiteClient
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Type type = typeof(Devreon.MtSuite.Client.IMtSuiteMetaManagerRestClient);
            Console.WriteLine($"Type: {type.FullName}");
        }
    }
}
