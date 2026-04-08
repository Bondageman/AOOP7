using System;

namespace MagazineEditorialChain
{
    public enum TaskType
    {
        MakingEdits,      
        LayoutDesign,     
        GraphicDesign     
    }

    public class MagazineTask
    {
        public string Title { get; set; }
        public TaskType Type { get; set; }

        public MagazineTask(string title, TaskType type)
        {
            Title = title;
            Type = type;
        }
    }

    public abstract class StaffMember
    {
        protected StaffMember Successor;

        public void SetSuccessor(StaffMember successor)
        {
            Successor = successor;
        }

        public abstract void HandleTask(MagazineTask task);
    }

    public class Editor : StaffMember
    {
        public override void HandleTask(MagazineTask task)
        {
            if (task.Type == TaskType.MakingEdits)
            {
                Console.WriteLine($"[Редактор] виконав завдання: {task.Title}");
            }
            else if (Successor != null)
            {
                Successor.HandleTask(task);
            }
        }
    }

    public class LayoutDesigner : StaffMember
    {
        public override void HandleTask(MagazineTask task)
        {
            if (task.Type == TaskType.LayoutDesign)
            {
                Console.WriteLine($"[Макетувальник] виконав завдання: {task.Title}");
            }
            else if (Successor != null)
            {
                Successor.HandleTask(task);
            }
        }
    }

    public class GraphicDesigner : StaffMember
    {
        public override void HandleTask(MagazineTask task)
        {
            if (task.Type == TaskType.GraphicDesign)
            {
                Console.WriteLine($"[Дизайнер] виконав завдання: {task.Title}");
            }
            else if (Successor != null)
            {
                Successor.HandleTask(task);
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var editor = new Editor();
            var layoutDesigner = new LayoutDesigner();
            var designer = new GraphicDesigner();

            editor.SetSuccessor(layoutDesigner);
            layoutDesigner.SetSuccessor(designer);

            var tasks = new[]
            {
                new MagazineTask("Виправити помилки у вступі", TaskType.MakingEdits),
                new MagazineTask("Створити обкладинку номера", TaskType.GraphicDesign),
                new MagazineTask("Розмістити текст по колонках", TaskType.LayoutDesign),
                new MagazineTask("Змінити шрифт заголовків", TaskType.MakingEdits)
            };

            Console.WriteLine("=== Робота редакції журналу ===\n");
            foreach (var task in tasks)
            {
                editor.HandleTask(task);
            }

            Console.WriteLine("\nВсі завдання розподілені.");
            Console.ReadKey();
        }
    }
}