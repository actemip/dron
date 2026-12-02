using UnityEngine; // Подключает типы Unity для физики и компонентов.
using UnityEngine.InputSystem; // Даёт доступ к чтению клавиатуры через новую систему ввода.

namespace SimulationCourse // Группирует скрипты курса в одном пространстве имён.
{ // Начинает объявление пространства имён.
    [RequireComponent(typeof(Rigidbody))] // Требует Rigidbody для применения сил к дрону.
    public sealed class DroneLift : MonoBehaviour // Объявляет компонент тяги дрона.
    { // Начинает тело компонента.
        [SerializeField, Min(0f)] private float climbAcceleration = 7f; // Задаёт дополнительное ускорение набора или снижения высоты.
        private Rigidbody _body; // Хранит физическое тело дрона.
        private void Awake() => _body = GetComponent<Rigidbody>(); // Получает Rigidbody при запуске компонента.
        private void FixedUpdate() // Выполняется с частотой физического движка.
        { // Начинает расчёт тяги.
            Keyboard keyboard = Keyboard.current; // Получает текущую клавиатуру.
            float climb = 0f; // По умолчанию не меняет тягу по высоте.
            if (keyboard != null && keyboard.spaceKey.isPressed) climb += 1f; // Увеличивает газ при удержании пробела.
            if (keyboard != null && keyboard.leftCtrlKey.isPressed) climb -= 1f; // Уменьшает газ при удержании левого Ctrl.
            float acceleration = Mathf.Max(0f, -Physics.gravity.y + climb * climbAcceleration); // Компенсирует гравитацию и не допускает отрицательную тягу.
            _body.AddRelativeForce(Vector3.up * acceleration, ForceMode.Acceleration); // Прикладывает тягу вверх относительно корпуса дрона.
        } // Завершает расчёт тяги.
    } // Завершает компонент тяги.
} // Завершает пространство имён.
