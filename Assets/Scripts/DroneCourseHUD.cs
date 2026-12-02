using UnityEngine; // Подключает типы Unity для интерфейса и физики.
using UnityEngine.InputSystem; // Даёт возможность прочитать клавишу сброса с новой системой ввода.
namespace SimulationCourse // Объединяет скрипты курса дрона.
{ // Начинает пространство имён.
    public sealed class DroneCourseHUD : MonoBehaviour // Рисует экранную информацию о полёте.
    { // Начинает компонент HUD.
        [SerializeField] private GateCourse _course; // Ссылка на трассу для отображения счётчика и времени.
        [SerializeField] private Rigidbody _drone; // Ссылка на дрон для отображения высоты и скорости.
        private GUIStyle _panel, _title, _body, _status; // Хранит стили фона, заголовка, текста и статуса.
        private void OnGUI() // Рисует интерфейс поверх игрового изображения.
        { // Начинает отрисовку интерфейса.
            EnsureStyles(); // Создаёт стили перед их использованием.
            GUILayout.BeginArea(new Rect(24, 22, 380, 222), _panel); // Размещает основную панель в левом верхнем углу.
            GUILayout.Label("DRONE COURSE  /  FLIGHT SCHOOL", _title); // Выводит заголовок курса.
            GUILayout.Space(5); // Добавляет небольшой отступ после заголовка.
            GUILayout.Label($"GATES     {_course.Passed:00} / {_course.Total:00}       TIME     {_course.Elapsed:0.0}s", _body); // Показывает число рамок и прошедшее время.
            GUILayout.Label(_course.Finished ? "COURSE COMPLETE  •  CLEAN RUN" : "NEXT GATE  •  FOLLOW THE LIGHT", _status); // Сообщает о завершении или следующей рамке.
            GUILayout.Space(9); // Добавляет отступ перед подсказками.
            GUILayout.Label("W / S     pitch & move forward / back", _body); // Показывает клавиши тангажа.
            GUILayout.Label("A / D     roll     •     Q / E     yaw", _body); // Показывает клавиши крена и рыскания.
            GUILayout.Label("SPACE     rise     •     CTRL / C     descend", _body); // Показывает клавиши изменения высоты.
            GUILayout.Label("R     reset position", _body); // Показывает клавишу возврата на старт.
            GUILayout.EndArea(); // Завершает размещение основной панели.
            GUILayout.BeginArea(new Rect(24, Screen.height - 52, 300, 34)); // Размещает показания высоты внизу слева.
            GUILayout.Label($"ALT  {_drone.position.y:0.0} m     VERTICAL  {_drone.linearVelocity.y:+0.0;-0.0;0.0} m/s", _body); // Выводит высоту и вертикальную скорость.
            GUILayout.EndArea(); // Завершает размещение показаний высоты.
        } // Завершает отрисовку интерфейса.
        private void Update() // Проверяет клавишу сброса каждый кадр.
        { // Начинает обработку сброса.
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame) // Проверяет, нажата ли R в этом кадре.
            { // Начинает возврат дрона на старт.
                _drone.position = new Vector3(0f, 2.5f, -5f); // Перемещает дрон в стартовую позицию.
                _drone.rotation = Quaternion.identity; // Возвращает дрон к исходному направлению.
                _drone.linearVelocity = Vector3.zero; // Останавливает поступательное движение.
                _drone.angularVelocity = Vector3.zero; // Останавливает вращение.
            } // Завершает возврат дрона на старт.
        } // Завершает обработку клавиши сброса.
        private void EnsureStyles() // Создаёт оформление HUD при первом вызове.
        { // Начинает подготовку стилей.
            if (_panel != null) return; // Не создаёт стили повторно.
            _panel = new GUIStyle(GUI.skin.box) { padding = new RectOffset(18, 18, 14, 14), alignment = TextAnchor.UpperLeft }; // Создаёт панель с внутренними отступами и выравниванием.
            _panel.normal.background = MakeTexture(new Color(0.035f, 0.07f, 0.11f, 0.88f)); // Устанавливает тёмный полупрозрачный фон панели.
            _title = new GUIStyle(GUI.skin.label) { fontSize = 13, fontStyle = FontStyle.Bold, normal = { textColor = new Color(0.36f, 0.91f, 0.78f) } }; // Настраивает крупный цветной заголовок.
            _body = new GUIStyle(GUI.skin.label) { fontSize = 13, normal = { textColor = new Color(0.82f, 0.88f, 0.93f) } }; // Настраивает основной светлый текст.
            _status = new GUIStyle(_body) { fontStyle = FontStyle.Bold, normal = { textColor = new Color(1f, 0.72f, 0.35f) } }; // Настраивает выделенный текст статуса.
        } // Завершает подготовку стилей.
        private static Texture2D MakeTexture(Color color) // Создаёт одноцветную текстуру для фона.
        { // Начинает создание текстуры.
            var texture = new Texture2D(1, 1); // Создаёт текстуру размером один пиксель.
            texture.SetPixel(0, 0, color); // Задаёт цвет единственного пикселя.
            texture.Apply(); // Применяет изменения пикселя к текстуре.
            return texture; // Возвращает готовую текстуру.
        } // Завершает создание текстуры.
    } // Завершает компонент HUD.
} // Завершает пространство имён.
