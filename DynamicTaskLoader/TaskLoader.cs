using DynamicTaskLoader.attributes;
using DynamicTaskLoader.tasks;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace DynamicTaskLoader
{
    public class TaskMetaData
    {
        public Type TaskType { get { return _taskType; } }
        public TaskMarker TaskMarker { get { return _taskMarker; } }

        private Type _taskType;
        private TaskMarker _taskMarker;

        public TaskMetaData(Type taskType, TaskMarker taskMarker)
        {
            _taskType = taskType;
            _taskMarker = taskMarker;
        }

        public override string ToString()
        {
            return $"Task: {_taskMarker.Name} \nDifficulty: {_taskMarker.Difficulty}";
        }
    }

    public class TaskLoader
    {
        public static TaskMetaData[] LoadTasks()
        {
            return Assembly.GetExecutingAssembly().GetTypes()
                .Where(type => type.GetCustomAttribute<TaskMarker>() != null && typeof(ITask).IsAssignableFrom(type))
                .Select(type => new TaskMetaData(type, type.GetCustomAttribute<TaskMarker>()))
                .ToArray();
        }
    }
}
