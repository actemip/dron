using UnityEngine; // Подключает модуль Unity или C#.
using UnityEngine.InputSystem; // Подключает модуль Unity или C#.
// Пустая строка для удобства чтения.
namespace SimulationCourse // Объявляет пространство имён проекта.
{ // Начинает блок кода.
    public sealed class DroneCourseHUD : MonoBehaviour // Объявляет класс компонента.
    { // Начинает блок кода.
        [SerializeField] private GateCourse _course; // Задаёт настройку компонента в Unity.
        [SerializeField] private Rigidbody _drone; // Задаёт настройку компонента в Unity.
        private GUIStyle _panel, _title, _body, _status; // Выполняет действие текущей строки.
// Пустая строка для удобства чтения.
        private void OnGUI() // Обрабатывает кадр, физику или интерфейс.
        { // Начинает блок кода.
            EnsureStyles(); // Выполняет действие текущей строки.
            GUILayout.BeginArea(new Rect(24, 22, 380, 222), _panel); // Выполняет действие текущей строки.
            GUILayout.Label("DRONE COURSE  /  FLIGHT SCHOOL", _title); // Выполняет действие текущей строки.
            GUILayout.Space(5); // Выполняет действие текущей строки.
            GUILayout.Label($"GATES     {_course.Passed:00} / {_course.Total:00}       TIME     {_course.Elapsed:0.0}s", _body); // Выполняет действие текущей строки.
            GUILayout.Label(_course.Finished ? "COURSE COMPLETE  •  CLEAN RUN" : "NEXT GATE  •  FOLLOW THE LIGHT", _status); // Выполняет действие текущей строки.
            GUILayout.Space(9); // Выполняет действие текущей строки.
            GUILayout.Label("W / S     pitch & move forward / back", _body); // Выполняет действие текущей строки.
            GUILayout.Label("A / D     roll     •     Q / E     yaw", _body); // Выполняет действие текущей строки.
            GUILayout.Label("SPACE     rise     •     CTRL / C     descend", _body); // Выполняет действие текущей строки.
            GUILayout.Label("R     reset position", _body); // Выполняет действие текущей строки.
            GUILayout.EndArea(); // Выполняет действие текущей строки.
            GUILayout.BeginArea(new Rect(24, Screen.height - 52, 300, 34)); // Выполняет действие текущей строки.
            GUILayout.Label($"ALT  {_drone.position.y:0.0} m     VERTICAL  {_drone.linearVelocity.y:+0.0;-0.0;0.0} m/s", _body); // Выполняет действие текущей строки.
            GUILayout.EndArea(); // Выполняет действие текущей строки.
        } // Завершает блок кода.
// Пустая строка для удобства чтения.
        private void Update() // Обрабатывает кадр, физику или интерфейс.
        { // Начинает блок кода.
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame) // Проверяет условие перед действием.
            { // Начинает блок кода.
                _drone.position = new Vector3(0f, 2.5f, -5f); // Выполняет действие текущей строки.
                _drone.rotation = Quaternion.identity; // Выполняет действие текущей строки.
                _drone.linearVelocity = Vector3.zero; // Выполняет действие текущей строки.
                _drone.angularVelocity = Vector3.zero; // Выполняет действие текущей строки.
            } // Завершает блок кода.
        } // Завершает блок кода.
// Пустая строка для удобства чтения.
        private void EnsureStyles() // Выполняет действие текущей строки.
        { // Начинает блок кода.
            if (_panel != null) return; // Проверяет условие перед действием.
            _panel = new GUIStyle(GUI.skin.box) { padding = new RectOffset(18, 18, 14, 14), alignment = TextAnchor.UpperLeft }; // Выполняет действие текущей строки.
            _panel.normal.background = MakeTexture(new Color(0.035f, 0.07f, 0.11f, 0.88f)); // Выполняет действие текущей строки.
            _title = new GUIStyle(GUI.skin.label) { fontSize = 13, fontStyle = FontStyle.Bold, normal = { textColor = new Color(0.36f, 0.91f, 0.78f) } }; // Выполняет действие текущей строки.
            _body = new GUIStyle(GUI.skin.label) { fontSize = 13, normal = { textColor = new Color(0.82f, 0.88f, 0.93f) } }; // Выполняет действие текущей строки.
            _status = new GUIStyle(_body) { fontStyle = FontStyle.Bold, normal = { textColor = new Color(1f, 0.72f, 0.35f) } }; // Выполняет действие текущей строки.
        } // Завершает блок кода.
// Пустая строка для удобства чтения.
        private static Texture2D MakeTexture(Color color) // Выполняет действие текущей строки.
        { // Начинает блок кода.
            var texture = new Texture2D(1, 1); // Выполняет действие текущей строки.
            texture.SetPixel(0, 0, color); // Выполняет действие текущей строки.
            texture.Apply(); // Выполняет действие текущей строки.
            return texture; // Прерывает выполнение метода.
        } // Завершает блок кода.
    } // Завершает блок кода.
} // Завершает блок кода.
