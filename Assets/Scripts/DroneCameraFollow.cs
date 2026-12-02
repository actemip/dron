using UnityEngine; // Подключает Unity для работы с объектами и преобразованиями.
namespace SimulationCourse // Объединяет скрипты курса дрона.
{ // Начинает пространство имён.
    public sealed class DroneCameraFollow : MonoBehaviour // Следит камерой за дроном.
    { // Начинает компонент камеры.
        [SerializeField] private Transform _target; // Ссылка на объект дрона, за которым следует камера.
        [SerializeField] private Vector3 _offset = new(0f, 7f, -12f); // Задаёт положение камеры выше и позади цели.
        [SerializeField, Min(0.1f)] private float _smooth = 4f; // Настраивает скорость плавного следования камеры.
        private void LateUpdate() // Обновляет камеру после движения объектов.
        { // Начинает обновление положения камеры.
            if (_target == null) return; // Не выполняет слежение, если цель не назначена.
            Vector3 desired = _target.position + _offset; // Вычисляет желаемую позицию камеры относительно дрона.
            transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * _smooth); // Плавно перемещает камеру к желаемой позиции.
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(_target.position + Vector3.up * 1.5f - transform.position), Time.deltaTime * _smooth); // Плавно направляет камеру на точку чуть выше дрона.
        } // Завершает обновление положения камеры.
    } // Завершает компонент камеры.
} // Завершает пространство имён.
