using UnityEngine; // Подключает модуль Unity или C#.
// Пустая строка для удобства чтения.
namespace SimulationCourse // Объявляет пространство имён проекта.
{ // Начинает блок кода.
    [RequireComponent(typeof(BoxCollider))] // Указывает обязательный компонент объекта.
    public sealed class Gate : MonoBehaviour // Объявляет класс компонента.
    { // Начинает блок кода.
        [SerializeField] private Renderer[] _frame; // Задаёт настройку компонента в Unity.
        private GateCourse _course; // Выполняет действие текущей строки.
        public int Index { get; private set; } // Выполняет действие текущей строки.
// Пустая строка для удобства чтения.
        public void Bind(GateCourse course, int index) // Выполняет действие текущей строки.
        { // Начинает блок кода.
            _course = course; // Выполняет действие текущей строки.
            Index = index; // Выполняет действие текущей строки.
            GetComponent<BoxCollider>().isTrigger = true; // Выполняет действие текущей строки.
        } // Завершает блок кода.
// Пустая строка для удобства чтения.
        public void SetColor(Color color) // Выполняет действие текущей строки.
        { // Начинает блок кода.
            foreach (Renderer part in _frame) // Выполняет действие текущей строки.
                if (part != null) part.material.color = color; // Проверяет условие перед действием.
        } // Завершает блок кода.
// Пустая строка для удобства чтения.
        private void OnTriggerEnter(Collider other) // Выполняет действие текущей строки.
        { // Начинает блок кода.
            if (_course == null || other.attachedRigidbody == null) return; // Проверяет условие перед действием.
            _course.OnGateEntered(this, other.attachedRigidbody); // Выполняет действие текущей строки.
        } // Завершает блок кода.
    } // Завершает блок кода.
} // Завершает блок кода.
