using TodoApp.Models;

namespace TodoApp.Services
{
    public class TodoService
    {
        private static List<TodoItem> _items = new List<TodoItem>();
        private static int _nextId = 1;

        public List<TodoItem> GetAll() => _items;


        public void Add(string title)
        {
            var item = new TodoItem
            {
                Id = _nextId++,
                Title = title,
                IsDone = false
            };
            _items.Add(item);
        }

        public void MarkDone(int id)
        {
            var item = _items.FirstOrDefault(x => x.Id == id);
            if(item != null)
            {
                item.IsDone = true;
            }
        }

        public void Delete(int id )
        {
            var item = _items.FirstOrDefault(x => x.Id == id);
            if(item != null)
            {
                _items.Remove(item);
            }
        }

    }
}
