using UnityEngine; // Подключает типы Unity.
namespace SimulationCourse // Объединяет скрипты проекта.
{ // Начинает пространство имён.
    [RequireComponent(typeof(Rigidbody))] // Требует физическое тело.
    public sealed class DroneAutoLevel : MonoBehaviour // Стабилизирует наклон корпуса.
    { // Начинает класс.
        [SerializeField, Min(0f)] private float returnGain = 8f; // Настраивает силу возврата к горизонту.
        [SerializeField, Min(0f)] private float dampingGain = 3f; // Настраивает гашение вращения.
        private Rigidbody _body; // Хранит Rigidbody дрона.
        private void Awake() => _body = GetComponent<Rigidbody>(); // Получает физическое тело при запуске.
        private void FixedUpdate() // Выполняет стабилизацию на шаге физики.
        { // Начинает расчёт стабилизатора.
            if (Vector3.Dot(transform.up, Vector3.up) <= 0f) return; // Не применяет коррекцию, если дрон перевёрнут вверх ногами.
            Quaternion error = Quaternion.Normalize(Quaternion.FromToRotation(transform.up, Vector3.up)); // Находит кратчайший поворот корпуса к горизонту.
            error.ToAngleAxis(out float angleDegrees, out Vector3 axis); // Получает угол ошибки и ось коррекции.
            if (angleDegrees > 180f) angleDegrees -= 360f; // Выбирает кратчайшее направление поворота.
            float angleRadians = angleDegrees * Mathf.Deg2Rad; // Переводит угол в радианы для физического расчёта.
            Vector3 tiltVelocity = Vector3.ProjectOnPlane(_body.angularVelocity, transform.up); // Отделяет скорость наклона от рыскания.
            Vector3 correction = axis * (angleRadians * returnGain) - tiltVelocity * dampingGain; // Объединяет возврат к горизонту и торможение наклона.
            _body.AddTorque(correction, ForceMode.Acceleration); // Прикладывает корректирующий угловой момент.
        } // Завершает расчёт стабилизатора.
    } // Завершает класс.
} // Завершает пространство имён.
