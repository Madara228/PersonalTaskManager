using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace PersonalTaskManager
{
    public static class DataManager
    {
        private static readonly string FilePath = "tasks.xml";

        public static void SaveTasks(List<Task> tasks)
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(List<Task>));
                using (TextWriter writer = new StreamWriter(FilePath))
                {
                    serializer.Serialize(writer, tasks);
                }
            }
            catch { }
        }

        public static List<Task> LoadTasks()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(List<Task>));
                    using (TextReader reader = new StreamReader(FilePath))
                    {
                        return (List<Task>)serializer.Deserialize(reader);
                    }
                }
            }
            catch { }

            return new List<Task>();
        }
    }
}