
namespace FinancialAccounting.BLL
{
    [Serializable]
    public class FileDataBase
    {
        public string DatabasePath { get; set; } = "";
        public FileDataBase(string path)
        {
            DatabasePath = path;
        }
        public FileDataBase()
        {
            
        }
        public string GetFullPath()
        { 
            return Application.StartupPath + DatabasePath;
        }
    }
}
