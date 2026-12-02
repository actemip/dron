using UnityEngine; // Подключает модуль Unity или C#.
// Пустая строка для удобства чтения.
namespace SimulationCourse // Объявляет пространство имён проекта.
{ // Начинает блок кода.
    public sealed class GateCourse : MonoBehaviour // Объявляет класс компонента.
    { // Начинает блок кода.
        private static readonly Color PendingColor = new(0.25f, 0.38f, 0.48f); // Выполняет действие текущей строки.
        private static readonly Color NextColor = new(1f, 0.68f, 0.2f); // Выполняет действие текущей строки.
        private static readonly Color PassedColor = new(0.22f, 0.86f, 0.62f); // Выполняет действие текущей строки.
// Пустая строка для удобства чтения.
        [SerializeField] private Rigidbody _vehicle; // Задаёт настройку компонента в Unity.
        [SerializeField] private Gate[] _gates; // Задаёт настройку компонента в Unity.
        private bool _running; // Выполняет действие текущей строки.
// Пустая строка для удобства чтения.
        public int Passed { get; private set; } // Выполняет действие текущей строки.
        public int Total => _gates.Length; // Выполняет действие текущей строки.
        public bool Finished => Passed >= _gates.Length; // Выполняет действие текущей строки.
        public float Elapsed { get; private set; } // Выполняет действие текущей строки.
// Пустая строка для удобства чтения.
        private void Awake() // Вызывается при создании компонента.
        { // Начинает блок кода.
            for (int i = 0; i < _gates.Length; i++) _gates[i].Bind(this, i); // Выполняет действие текущей строки.
            RefreshColors(); // Выполняет действие текущей строки.
        } // Завершает блок кода.
// Пустая строка для удобства чтения.
        private void Update() // Обрабатывает кадр, физику или интерфейс.
        { // Начинает блок кода.
            if (_running && !Finished) Elapsed += Time.deltaTime; // Проверяет условие перед действием.
        } // Завершает блок кода.
// Пустая строка для удобства чтения.
        public void OnGateEntered(Gate gate, Rigidbody body) // Выполняет действие текущей строки.
        { // Начинает блок кода.
            if (body != _vehicle || Finished || gate.Index != Passed) return; // Проверяет условие перед действием.
            if (Vector3.Dot(body.linearVelocity, gate.transform.forward) <= 0f) return; // Проверяет условие перед действием.
            _running = true; // Выполняет действие текущей строки.
            Passed++; // Выполняет действие текущей строки.
            RefreshColors(); // Выполняет действие текущей строки.
        } // Завершает блок кода.
// Пустая строка для удобства чтения.
        private void RefreshColors() // Выполняет действие текущей строки.
        { // Начинает блок кода.
            for (int i = 0; i < _gates.Length; i++) // Выполняет действие текущей строки.
                _gates[i].SetColor(i < Passed ? PassedColor : i == Passed ? NextColor : PendingColor); // Выполняет действие текущей строки.
        } // Завершает блок кода.
    } // Завершает блок кода.
} // Завершает блок кода.
