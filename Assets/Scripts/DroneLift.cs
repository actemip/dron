using UnityEngine; // Подключает модуль Unity или C#.
using UnityEngine.InputSystem; // Подключает модуль Unity или C#.
// Пустая строка для удобства чтения.
namespace SimulationCourse // Объявляет пространство имён проекта.
{ // Начинает блок кода.
    [RequireComponent(typeof(Rigidbody))] // Указывает обязательный компонент объекта.
    public sealed class DroneLift : MonoBehaviour // Объявляет класс компонента.
    { // Начинает блок кода.
        [SerializeField, Min(0f)] private float climbAcceleration = 12f; // Задаёт настройку компонента в Unity.
        [SerializeField, Min(0f)] private float verticalDamping = 4f; // Задаёт настройку компонента в Unity.
        [SerializeField, Min(0f)] private float maxVerticalSpeed = 5f; // Задаёт настройку компонента в Unity.
// Пустая строка для удобства чтения.
        private Rigidbody _body; // Выполняет действие текущей строки.
// Пустая строка для удобства чтения.
        private void Awake() => _body = GetComponent<Rigidbody>(); // Вызывается при создании компонента.
// Пустая строка для удобства чтения.
        private void FixedUpdate() // Обрабатывает кадр, физику или интерфейс.
        { // Начинает блок кода.
            float climb = 0f; // Выполняет действие текущей строки.
            if (Keyboard.current != null) // Проверяет условие перед действием.
            { // Начинает блок кода.
                if (Keyboard.current.spaceKey.isPressed) climb += 1f; // Проверяет условие перед действием.
                if (Keyboard.current.leftCtrlKey.isPressed || Keyboard.current.cKey.isPressed) climb -= 1f; // Проверяет условие перед действием.
            } // Завершает блок кода.
// Пустая строка для удобства чтения.
            float verticalSpeed = Vector3.Dot(_body.linearVelocity, Vector3.up); // Выполняет действие текущей строки.
            float hoverCorrection = -verticalSpeed * verticalDamping; // Выполняет действие текущей строки.
            float acceleration = Physics.gravity.magnitude + hoverCorrection + climb * climbAcceleration; // Выполняет действие текущей строки.
            acceleration = Mathf.Clamp(acceleration, 0f, Physics.gravity.magnitude + climbAcceleration); // Выполняет действие текущей строки.
            if (Mathf.Abs(verticalSpeed) > maxVerticalSpeed && Mathf.Sign(acceleration - Physics.gravity.magnitude) == Mathf.Sign(verticalSpeed)) // Проверяет условие перед действием.
                acceleration = Physics.gravity.magnitude; // Выполняет действие текущей строки.
// Пустая строка для удобства чтения.
            _body.AddForce(transform.up * acceleration, ForceMode.Acceleration); // Выполняет действие текущей строки.
        } // Завершает блок кода.
    } // Завершает блок кода.
} // Завершает блок кода.
