using UnityEngine; // Подключает модуль Unity или C#.
using UnityEngine.InputSystem; // Подключает модуль Unity или C#.
// Пустая строка для удобства чтения.
namespace SimulationCourse // Объявляет пространство имён проекта.
{ // Начинает блок кода.
    [RequireComponent(typeof(Rigidbody))] // Указывает обязательный компонент объекта.
    public sealed class DroneManualAttitude : MonoBehaviour // Объявляет класс компонента.
    { // Начинает блок кода.
        [SerializeField, Min(0f)] private float pitchAcceleration = 3f; // Задаёт настройку компонента в Unity.
        [SerializeField, Min(0f)] private float rollAcceleration = 3f; // Задаёт настройку компонента в Unity.
        [SerializeField, Min(0f)] private float yawAcceleration = 2f; // Задаёт настройку компонента в Unity.
// Пустая строка для удобства чтения.
        private Rigidbody _body; // Выполняет действие текущей строки.
// Пустая строка для удобства чтения.
        private void Awake() => _body = GetComponent<Rigidbody>(); // Вызывается при создании компонента.
// Пустая строка для удобства чтения.
        private void FixedUpdate() // Обрабатывает кадр, физику или интерфейс.
        { // Начинает блок кода.
            if (Keyboard.current == null) return; // Проверяет условие перед действием.
            float pitch = Axis(Keyboard.current.wKey.isPressed, Keyboard.current.sKey.isPressed); // Выполняет действие текущей строки.
            float roll = Axis(Keyboard.current.dKey.isPressed, Keyboard.current.aKey.isPressed); // Выполняет действие текущей строки.
            float yaw = Axis(Keyboard.current.eKey.isPressed, Keyboard.current.qKey.isPressed); // Выполняет действие текущей строки.
            _body.AddRelativeTorque(new Vector3(pitch * pitchAcceleration, yaw * yawAcceleration, -roll * rollAcceleration), ForceMode.Acceleration); // Выполняет действие текущей строки.
        } // Завершает блок кода.
// Пустая строка для удобства чтения.
        private static float Axis(bool positive, bool negative) => (positive ? 1f : 0f) - (negative ? 1f : 0f); // Выполняет действие текущей строки.
    } // Завершает блок кода.
} // Завершает блок кода.
