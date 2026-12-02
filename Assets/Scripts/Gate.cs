using UnityEngine; // Подключает типы Unity.
namespace SimulationCourse // Объединяет скрипты курса.
{ // Начинает пространство имён.
    [RequireComponent(typeof(BoxCollider))] // Требует коллайдер-триггер на воротах.
    public sealed class Gate : MonoBehaviour // Передаёт событие пролёта трассе.
    { // Начинает класс.
        [SerializeField] private Renderer[] _frame; // Хранит визуальные перекладины для подсветки.
        private GateCourse _course; // Сохраняет ссылку на контроллер трассы.
        public int Index { get; private set; } // Хранит порядковый номер рамки.
        public void Bind(GateCourse course, int index) // Подключает ворота к трассе.
        { // Начинает привязку.
            _course = course; // Запоминает контроллер трассы.
            Index = index; // Запоминает место ворот в очереди.
            GetComponent<BoxCollider>().isTrigger = true; // Делает коллайдер ворот триггером.
        } // Завершает привязку.
        public void SetColor(Color color) // Меняет цвет перекладин рамки.
        { // Начинает окрашивание.
            foreach (Renderer part in _frame) // Перебирает части рамки.
                if (part != null) part.material.color = color; // Окрашивает существующую часть.
        } // Завершает окрашивание.
        private void OnTriggerEnter(Collider other) // Вызывается при входе коллайдера в рамку.
        { // Начинает проверку столкновения.
            if (_course == null || other.attachedRigidbody == null) return; // Игнорирует объекты без трассы или Rigidbody.
            _course.OnGateEntered(this, other.attachedRigidbody); // Передаёт трассе вошедшее физическое тело.
        } // Завершает проверку столкновения.
    } // Завершает класс ворот.
} // Завершает пространство имён.
