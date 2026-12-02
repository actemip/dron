using UnityEngine; // Подключает модуль Unity или C#.
// Пустая строка для удобства чтения.
namespace SimulationCourse // Объявляет пространство имён проекта.
{ // Начинает блок кода.
    [RequireComponent(typeof(Rigidbody))] // Указывает обязательный компонент объекта.
    public sealed class DroneAutoLevel : MonoBehaviour // Объявляет класс компонента.
    { // Начинает блок кода.
        [SerializeField, Min(0f)] private float returnGain = 8f; // Задаёт настройку компонента в Unity.
        [SerializeField, Min(0f)] private float dampingGain = 3f; // Задаёт настройку компонента в Unity.
// Пустая строка для удобства чтения.
        private Rigidbody _body; // Выполняет действие текущей строки.
        private void Awake() => _body = GetComponent<Rigidbody>(); // Вызывается при создании компонента.
// Пустая строка для удобства чтения.
        private void FixedUpdate() // Обрабатывает кадр, физику или интерфейс.
        { // Начинает блок кода.
            if (Vector3.Dot(transform.up, Vector3.up) <= 0f) return; // Проверяет условие перед действием.
            Quaternion error = Quaternion.Normalize(Quaternion.FromToRotation(transform.up, Vector3.up)); // Выполняет действие текущей строки.
            error.ToAngleAxis(out float angleDegrees, out Vector3 axis); // Выполняет действие текущей строки.
            if (angleDegrees > 180f) angleDegrees -= 360f; // Проверяет условие перед действием.
            float angleRadians = angleDegrees * Mathf.Deg2Rad; // Выполняет действие текущей строки.
            Vector3 tiltVelocity = Vector3.ProjectOnPlane(_body.angularVelocity, transform.up); // Выполняет действие текущей строки.
            Vector3 correction = axis * (angleRadians * returnGain) - tiltVelocity * dampingGain; // Выполняет действие текущей строки.
            _body.AddTorque(correction, ForceMode.Acceleration); // Выполняет действие текущей строки.
        } // Завершает блок кода.
    } // Завершает блок кода.
} // Завершает блок кода.
