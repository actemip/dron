using UnityEngine; // Подключает типы Unity.
namespace SimulationCourse // Объединяет скрипты курса.
{ // Начинает пространство имён.
    public sealed class GateCourse : MonoBehaviour // Проверяет последовательность прохождения рамок.
    { // Начинает класс.
        private static readonly Color PendingColor = new(0.25f, 0.38f, 0.48f); // Цвет рамок, до которых дрон ещё не долетел.
        private static readonly Color NextColor = new(1f, 0.68f, 0.2f); // Цвет следующей рамки.
        private static readonly Color PassedColor = new(0.22f, 0.86f, 0.62f); // Цвет уже пройденных рамок.
        [SerializeField] private Rigidbody _vehicle; // Ссылка на физическое тело дрона.
        [SerializeField] private Gate[] _gates; // Массив рамок в порядке пролёта.
        private bool _running; // Показывает, начался ли отсчёт времени.
        public int Passed { get; private set; } // Количество пройденных рамок.
        public int Total => _gates.Length; // Общее число рамок на трассе.
        public bool Finished => Passed >= _gates.Length; // Показывает, пройдены ли все рамки.
        public float Elapsed { get; private set; } // Время прохождения от первой рамки.
        private void Awake() // Настраивает трассу при запуске сцены.
        { // Начинает настройку рамок.
            for (int i = 0; i < _gates.Length; i++) _gates[i].Bind(this, i); // Назначает каждой рамке ссылку на трассу и её номер.
            RefreshColors(); // Устанавливает начальные цвета рамок.
        } // Завершает настройку.
        private void Update() // Обновляет время каждый кадр.
        { // Начинает обновление таймера.
            if (_running && !Finished) Elapsed += Time.deltaTime; // Считает секунды, пока трасса не завершена.
        } // Завершает обновление таймера.
        public void OnGateEntered(Gate gate, Rigidbody body) // Обрабатывает вход Rigidbody в триггер рамки.
        { // Начинает проверку пролёта.
            if (body != _vehicle || Finished || gate.Index != Passed) return; // Принимает только дрон и только следующую рамку.
            if (Vector3.Dot(body.linearVelocity, gate.transform.forward) <= 0f) return; // Требует движения вперёд вдоль оси рамки.
            _running = true; // Запускает таймер при первом успешном пролёте.
            Passed++; // Засчитывает чистый пролёт.
            RefreshColors(); // Обновляет подсветку трассы.
        } // Завершает проверку пролёта.
        private void RefreshColors() // Обновляет цвет рамок по их состоянию.
        { // Начинает обновление цветов.
            for (int i = 0; i < _gates.Length; i++) // Перебирает рамки по очереди.
                _gates[i].SetColor(i < Passed ? PassedColor : i == Passed ? NextColor : PendingColor); // Красит пройденные, следующую и ожидающие рамки.
        } // Завершает обновление цветов.
    } // Завершает класс трассы.
} // Завершает пространство имён.
