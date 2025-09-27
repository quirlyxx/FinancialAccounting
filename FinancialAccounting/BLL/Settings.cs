using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace FinancialAccounting.BLL
{
    public static class Settings
    {
        private const string _settingPath = "setting.xml";
        public static void SaveSetting(FileDataBase FileDataBase)
        { 
            XmlSerializer serializer = new XmlSerializer(typeof(FileDataBase));
            using (FileStream fs = new FileStream(_settingPath, FileMode.Create))
            {
                serializer.Serialize(fs, FileDataBase);
            }
        }
        public static FileDataBase? LoadSetting()
        {
            XmlSerializer serializer = new XmlSerializer(typeof(FileDataBase));
            using (FileStream fs = new FileStream(_settingPath, FileMode.Open))
            {
                return serializer.Deserialize(fs) as FileDataBase;
            }
        }
    }
}
