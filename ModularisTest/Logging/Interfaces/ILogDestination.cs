namespace ModularisTest.Logging.Interfaces
{
    public interface ILogDestination
    {
        void Write(string message, LogType type);
    }
}
