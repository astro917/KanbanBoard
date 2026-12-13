using System.Collections.Generic;
using System.IO;
using System.Web.Script.Serialization;
using KanbanBoard.Models;

namespace KanbanBoard.Services
{
    public static class FileService
    {
        private const string FilePath = "kanban_data.json";

        public static void SaveData(IEnumerable<TaskItem> tasks)
        {
            var serializer = new JavaScriptSerializer();
            string json = serializer.Serialize(tasks);
            File.WriteAllText(FilePath, json);
        }

        public static List<TaskItem> LoadData()
        {
            if (!File.Exists(FilePath)) return new List<TaskItem>();
            string json = File.ReadAllText(FilePath);
            var serializer = new JavaScriptSerializer();
            return serializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
        }
    }
}