using UnityEngine; // Подключает модуль Unity или C#.
// Пустая строка для удобства чтения.
namespace SimulationCourse // Объявляет пространство имён проекта.
{ // Начинает блок кода.
    public sealed class DroneCameraFollow : MonoBehaviour // Объявляет класс компонента.
    { // Начинает блок кода.
        [SerializeField] private Transform _target; // Задаёт настройку компонента в Unity.
        [SerializeField] private Vector3 _offset = new(0f, 7f, -12f); // Задаёт настройку компонента в Unity.
        [SerializeField, Min(0.1f)] private float _smooth = 4f; // Задаёт настройку компонента в Unity.
// Пустая строка для удобства чтения.
        private void LateUpdate() // Обрабатывает кадр, физику или интерфейс.
        { // Начинает блок кода.
            if (_target == null) return; // Проверяет условие перед действием.
            Vector3 desired = _target.position + _offset; // Выполняет действие текущей строки.
            transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * _smooth); // Выполняет действие текущей строки.
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(_target.position + Vector3.up * 1.5f - transform.position), Time.deltaTime * _smooth); // Выполняет действие текущей строки.
        } // Завершает блок кода.
    } // Завершает блок кода.
} // Завершает блок кода.
