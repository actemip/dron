using UnityEngine; // Подключает типы Unity.
using UnityEngine.InputSystem; // Подключает новую систему ввода.
namespace SimulationCourse // Объединяет скрипты проекта.
{ // Начинает пространство имён.
    [RequireComponent(typeof(Rigidbody))] // Требует физическое тело на объекте.
    public sealed class DroneManualAttitude : MonoBehaviour // Управляет наклоном корпуса.
    { // Начинает класс.
        [SerializeField, Min(0f)] private float pitchAcceleration = 4f; // Настраивает тангаж.
        [SerializeField, Min(0f)] private float rollAcceleration = 4f; // Настраивает крен.
        [SerializeField, Min(0f)] private float yawAcceleration = 2f; // Настраивает рыскание.
        private Rigidbody _body; // Сохраняет Rigidbody дрона.
        private void Awake() => _body = GetComponent<Rigidbody>(); // Находит Rigidbody при запуске.
        private void FixedUpdate() // Считывает управление на шаге физики.
        { // Начинает обработку управления.
            Keyboard keyboard = Keyboard.current; // Берёт активную клавиатуру.
            if (keyboard == null) return; // Пропускает кадр, если клавиатура недоступна.
            float pitch = Axis(keyboard.wKey.isPressed, keyboard.sKey.isPressed); // Считает команду тангажа по W и S.
            float roll = Axis(keyboard.aKey.isPressed, keyboard.dKey.isPressed); // Считает команду крена по A и D.
            float yaw = Axis(keyboard.eKey.isPressed, keyboard.qKey.isPressed); // Считает команду рыскания по E и Q.
            Vector3 torque = new Vector3(pitch * pitchAcceleration, yaw * yawAcceleration, roll * rollAcceleration); // Формирует ускорения по локальным осям корпуса.
            _body.AddRelativeTorque(torque, ForceMode.Acceleration); // Прикладывает момент в осях самого дрона.
        } // Завершает обработку управления.
        private static float Axis(bool positive, bool negative) => (positive ? 1f : 0f) - (negative ? 1f : 0f); // Преобразует две клавиши в значение от минус единицы до плюс единицы.
    } // Завершает класс.
} // Завершает пространство имён.
