using UnityEngine; // Подключает типы Unity.
namespace SimulationCourse // Объединяет скрипты курса.
{ // Начинает пространство имён.
    public sealed class GateCourse : MonoBehaviour // Проверяет последовательность прохождения рамок.
    { // Начинает класс.
        private static readonly Color PendingColor = new(0.25f, 0.38f, 0.48f); // Задаёт цвет ещё не активированных ворот.
        private static readonly Color NextColor = new(1f, 0.68f, 0.2f); // Задаёт цвет следующих ворот.
        private static readonly Color PassedColor = new(0.22f, 0.86f, 0.62f); // Задаёт цвет пройденных ворот.
        [SerializeField] private Rigidbody _vehicle; // Ссылка на Rigidbody дрона.
        [SerializeField] private Gate[] _gates; // Список ворот в порядке пролёта.
        public int Passed { get; private set; } // Хранит количество пройденных ворот.
        private void Awake() // Настраивает трассу при запуске.
        { // Начинает настройку.
            for (int i = 0; i < _gates.Length; i++) _gates[i].Bind(this, i); // Назначает воротам трассу и порядок.
            RefreshColors(); // Показывает начальное состояние ворот.
        } // Завершает настройку.
        public void OnGateEntered(Gate gate, Rigidbody body) // Обрабатывает вход физического тела в рамку.
        { // Начинает проверку пролёта.
            if (body != _vehicle || gate.Index != Passed) return; // Засчитывает только дрон и только следующие по очереди ворота.
            if (Vector3.Dot(body.linearVelocity, gate.transform.forward) <= 0f) return; // Требует движение вперёд вдоль локальной оси рамки.
            Passed++; // Увеличивает число успешно пройденных ворот.
            RefreshColors(); // Обновляет подсветку трассы.
        } // Завершает обработку пролёта.
        private void RefreshColors() // Обновляет цвет всех ворот по их состоянию.
        { // Начинает обновление цветов.
            for (int i = 0; i < _gates.Length; i++) // Перебирает все ворота.
                _gates[i].SetColor(i < Passed ? PassedColor : i == Passed ? NextColor : PendingColor); // Подсвечивает пройденные, следующие и ожидающие ворота.
        } // Завершает обновление цветов.
    } // Завершает класс трассы.
} // Завершает пространство имён.
