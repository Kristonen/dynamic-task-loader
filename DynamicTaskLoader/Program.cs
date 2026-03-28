// See https://aka.ms/new-console-template for more information

using DynamicTaskLoader;
using DynamicTaskLoader.tasks;
using DynamicTaskLoader.utils;

var tasks = TaskLoader.LoadTasks();

while (true)
{
    ShowTasks(tasks);
    int index = Input.GetInput($"Type the number of the task! (1 - {tasks.Length})", Input.MINANDMAX, 0, tasks.Length + 1);
    index -= 1;
    TaskMetaData taskData = tasks[index];
    Console.WriteLine($"{taskData.TaskMarker.Name}");
    ITask task = (ITask)Activator.CreateInstance(taskData.TaskType);
    task.ExecuteTask();
}

void ShowTasks(TaskMetaData[] tasks)
{
    Console.WriteLine("Choose a task!");
    for(int i = 0; i < tasks.Length; i++)
    {
        Console.WriteLine($"{i + 1}. {tasks[i].TaskMarker.Name} ({tasks[i].TaskMarker.Difficulty})");
    }
}
