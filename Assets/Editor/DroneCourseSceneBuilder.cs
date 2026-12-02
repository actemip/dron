using System.Collections.Generic; // Подключает модуль Unity или C#.
using SimulationCourse; // Подключает модуль Unity или C#.
using UnityEditor; // Подключает модуль Unity или C#.
using UnityEditor.SceneManagement; // Подключает модуль Unity или C#.
using UnityEngine; // Подключает модуль Unity или C#.
using UnityEngine.SceneManagement; // Подключает модуль Unity или C#.
// Пустая строка для удобства чтения.
namespace SimulationCourse.Editor // Объявляет пространство имён проекта.
{ // Начинает блок кода.
    public static class DroneCourseSceneBuilder // Выполняет действие текущей строки.
    { // Начинает блок кода.
        private const string ScenePath = "Assets/Scenes/DroneCourse.unity"; // Выполняет действие текущей строки.
// Пустая строка для удобства чтения.
        [MenuItem("Simulation Course/Build Drone Course Scene")] // Задаёт настройку компонента в Unity.
        public static void BuildScene() // Выполняет действие текущей строки.
        { // Начинает блок кода.
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); // Выполняет действие текущей строки.
            RenderSettings.ambientLight = new Color(0.42f, 0.48f, 0.56f); // Выполняет действие текущей строки.
            RenderSettings.fog = true; // Выполняет действие текущей строки.
            RenderSettings.fogColor = new Color(0.72f, 0.79f, 0.84f); // Выполняет действие текущей строки.
            RenderSettings.fogMode = FogMode.Exponential; // Выполняет действие текущей строки.
            RenderSettings.fogDensity = 0.006f; // Выполняет действие текущей строки.
// Пустая строка для удобства чтения.
            Material groundMat = Material("Ground", new Color(0.13f, 0.19f, 0.24f)); // Выполняет действие текущей строки.
            Material deckMat = Material("Deck", new Color(0.19f, 0.27f, 0.32f)); // Выполняет действие текущей строки.
            Material droneMat = Material("Drone enamel", new Color(0.13f, 0.83f, 0.72f), 0.35f, 0.45f); // Выполняет действие текущей строки.
            Material darkMat = Material("Graphite", new Color(0.045f, 0.075f, 0.10f), 0.15f, 0.7f); // Выполняет действие текущей строки.
            Material rotorMat = Material("Rotor", new Color(0.9f, 0.95f, 0.96f), 0.2f, 0.3f); // Выполняет действие текущей строки.
            Material gateMat = Material("Gate pending", new Color(0.25f, 0.38f, 0.48f), 0.25f, 0.4f); // Выполняет действие текущей строки.
            Material trimMat = Material("Gate trim", new Color(0.14f, 0.29f, 0.37f), 0.2f, 0.45f); // Выполняет действие текущей строки.
// Пустая строка для удобства чтения.
            GameObject environment = new("Environment"); // Выполняет действие текущей строки.
            Cube("Flight deck", environment.transform, new Vector3(0, -0.22f, 33f), new Vector3(42, 0.4f, 100), deckMat, true); // Выполняет действие текущей строки.
            Cube("Ground", environment.transform, new Vector3(0, -1.2f, 33f), new Vector3(240, 1.4f, 150), groundMat, true); // Выполняет действие текущей строки.
            for (int x = -18; x <= 18; x += 3) // Выполняет действие текущей строки.
                Cube("Deck marking", environment.transform, new Vector3(x, -0.009f, 32f), new Vector3(0.025f, 0.02f, 86f), trimMat); // Выполняет действие текущей строки.
            for (int z = -10; z <= 75; z += 5) // Выполняет действие текущей строки.
                Cube("Deck marking", environment.transform, new Vector3(0, -0.008f, z), new Vector3(38f, 0.02f, 0.025f), trimMat); // Выполняет действие текущей строки.
// Пустая строка для удобства чтения.
            var lightObject = new GameObject("Key Light"); // Выполняет действие текущей строки.
            var light = lightObject.AddComponent<Light>(); // Выполняет действие текущей строки.
            light.type = LightType.Directional; // Выполняет действие текущей строки.
            light.intensity = 1.35f; // Выполняет действие текущей строки.
            light.color = new Color(0.81f, 0.9f, 1f); // Выполняет действие текущей строки.
            lightObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f); // Выполняет действие текущей строки.
// Пустая строка для удобства чтения.
            var drone = new GameObject("Drone"); // Выполняет действие текущей строки.
            drone.transform.position = new Vector3(0f, 2.5f, -5f); // Выполняет действие текущей строки.
            var body = drone.AddComponent<Rigidbody>(); // Выполняет действие текущей строки.
            body.mass = 1f; // Выполняет действие текущей строки.
            body.linearDamping = 0.08f; // Выполняет действие текущей строки.
            body.angularDamping = 1f; // Выполняет действие текущей строки.
            body.interpolation = RigidbodyInterpolation.Interpolate; // Выполняет действие текущей строки.
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic; // Выполняет действие текущей строки.
            drone.AddComponent<BoxCollider>().size = new Vector3(1.1f, 0.36f, 1.1f); // Выполняет действие текущей строки.
            Cube("Central shell", drone.transform, Vector3.zero, new Vector3(1.35f, 0.34f, 1.35f), droneMat); // Выполняет действие текущей строки.
            Cube("Nose marker", drone.transform, new Vector3(0, 0.22f, 0.45f), new Vector3(0.18f, 0.08f, 0.2f), rotorMat); // Выполняет действие текущей строки.
            Vector3[] arms = { new(-0.73f, 0.04f, -0.73f), new(0.73f, 0.04f, -0.73f), new(-0.73f, 0.04f, 0.73f), new(0.73f, 0.04f, 0.73f) }; // Выполняет действие текущей строки.
            foreach (Vector3 arm in arms) // Выполняет действие текущей строки.
            { // Начинает блок кода.
                Cube("Motor arm", drone.transform, arm * 0.48f, new Vector3(0.95f, 0.09f, 0.12f), darkMat).transform.localRotation = Quaternion.Euler(0, 45f * Mathf.Sign(arm.x * arm.z), 0); // Выполняет действие текущей строки.
                Cube("Motor", drone.transform, arm, new Vector3(0.34f, 0.18f, 0.34f), darkMat); // Выполняет действие текущей строки.
                Cube("Rotor blade", drone.transform, arm + Vector3.up * 0.14f, new Vector3(0.72f, 0.035f, 0.1f), rotorMat); // Выполняет действие текущей строки.
            } // Завершает блок кода.
            drone.AddComponent<DroneLift>(); // Выполняет действие текущей строки.
            drone.AddComponent<DroneManualAttitude>(); // Выполняет действие текущей строки.
            drone.AddComponent<DroneAutoLevel>(); // Выполняет действие текущей строки.
// Пустая строка для удобства чтения.
            var gatesRoot = new GameObject("Gate Corridor"); // Выполняет действие текущей строки.
            var gates = new List<Gate>(); // Выполняет действие текущей строки.
            float[] heights = { 2.5f, 3.4f, 2.7f, 3.6f, 2.9f }; // Выполняет действие текущей строки.
            for (int i = 0; i < heights.Length; i++) // Выполняет действие текущей строки.
                gates.Add(CreateGate(gatesRoot.transform, i, new Vector3(0, heights[i], 7f + i * 15f), gateMat, trimMat)); // Выполняет действие текущей строки.
// Пустая строка для удобства чтения.
            var courseRoot = new GameObject("Gate Course"); // Выполняет действие текущей строки.
            var course = courseRoot.AddComponent<GateCourse>(); // Выполняет действие текущей строки.
            var courseSO = new SerializedObject(course); // Выполняет действие текущей строки.
            courseSO.FindProperty("_vehicle").objectReferenceValue = body; // Выполняет действие текущей строки.
            SerializedProperty gateArray = courseSO.FindProperty("_gates"); // Выполняет действие текущей строки.
            gateArray.arraySize = gates.Count; // Выполняет действие текущей строки.
            for (int i = 0; i < gates.Count; i++) gateArray.GetArrayElementAtIndex(i).objectReferenceValue = gates[i]; // Выполняет действие текущей строки.
            courseSO.ApplyModifiedPropertiesWithoutUndo(); // Выполняет действие текущей строки.
// Пустая строка для удобства чтения.
            var cameraObject = new GameObject("Main Camera"); // Выполняет действие текущей строки.
            cameraObject.tag = "MainCamera"; // Выполняет действие текущей строки.
            var camera = cameraObject.AddComponent<Camera>(); // Выполняет действие текущей строки.
            camera.fieldOfView = 58f; // Выполняет действие текущей строки.
            camera.nearClipPlane = 0.1f; // Выполняет действие текущей строки.
            camera.farClipPlane = 220f; // Выполняет действие текущей строки.
            cameraObject.AddComponent<AudioListener>(); // Выполняет действие текущей строки.
            var follow = cameraObject.AddComponent<DroneCameraFollow>(); // Выполняет действие текущей строки.
            var followSO = new SerializedObject(follow); // Выполняет действие текущей строки.
            followSO.FindProperty("_target").objectReferenceValue = drone.transform; // Выполняет действие текущей строки.
            followSO.ApplyModifiedPropertiesWithoutUndo(); // Выполняет действие текущей строки.
            var hudObject = new GameObject("Flight HUD"); // Выполняет действие текущей строки.
            var hud = hudObject.AddComponent<DroneCourseHUD>(); // Выполняет действие текущей строки.
            var hudSO = new SerializedObject(hud); // Выполняет действие текущей строки.
            hudSO.FindProperty("_course").objectReferenceValue = course; // Выполняет действие текущей строки.
            hudSO.FindProperty("_drone").objectReferenceValue = body; // Выполняет действие текущей строки.
            hudSO.ApplyModifiedPropertiesWithoutUndo(); // Выполняет действие текущей строки.
// Пустая строка для удобства чтения.
            var startMarker = GameObject.CreatePrimitive(PrimitiveType.Cylinder); // Выполняет действие текущей строки.
            startMarker.name = "Launch pad"; // Выполняет действие текущей строки.
            startMarker.transform.position = new Vector3(0f, 0.02f, -5f); // Выполняет действие текущей строки.
            startMarker.transform.localScale = new Vector3(3f, 0.025f, 3f); // Выполняет действие текущей строки.
            startMarker.GetComponent<Renderer>().sharedMaterial = trimMat; // Выполняет действие текущей строки.
            Object.DestroyImmediate(startMarker.GetComponent<Collider>()); // Выполняет действие текущей строки.
// Пустая строка для удобства чтения.
            EditorSceneManager.SaveScene(scene, ScenePath); // Выполняет действие текущей строки.
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) }; // Выполняет действие текущей строки.
            Selection.activeGameObject = drone; // Выполняет действие текущей строки.
            Debug.Log($"Drone course created at {ScenePath}: one Rigidbody, five gates, controls and HUD."); // Выполняет действие текущей строки.
        } // Завершает блок кода.
// Пустая строка для удобства чтения.
        private static Gate CreateGate(Transform parent, int index, Vector3 position, Material frameMaterial, Material trimMaterial) // Выполняет действие текущей строки.
        { // Начинает блок кода.
            var root = new GameObject($"Frame {index + 1:00}"); // Выполняет действие текущей строки.
            root.transform.SetParent(parent); // Выполняет действие текущей строки.
            root.transform.position = position; // Выполняет действие текущей строки.
            var renderers = new List<Renderer>(); // Выполняет действие текущей строки.
            renderers.Add(Cube("Left post", root.transform, new Vector3(-2.625f, 0, 0), new Vector3(0.25f, 4.5f, 0.35f), frameMaterial, true).GetComponent<Renderer>()); // Выполняет действие текущей строки.
            renderers.Add(Cube("Right post", root.transform, new Vector3(2.625f, 0, 0), new Vector3(0.25f, 4.5f, 0.35f), frameMaterial, true).GetComponent<Renderer>()); // Выполняет действие текущей строки.
            renderers.Add(Cube("Top beam", root.transform, new Vector3(0, 2.125f, 0), new Vector3(5.5f, 0.25f, 0.35f), frameMaterial, true).GetComponent<Renderer>()); // Выполняет действие текущей строки.
            renderers.Add(Cube("Bottom beam", root.transform, new Vector3(0, -2.125f, 0), new Vector3(5.5f, 0.25f, 0.35f), frameMaterial, true).GetComponent<Renderer>()); // Выполняет действие текущей строки.
            Cube("Gate marker", root.transform, new Vector3(0, 0, 0.22f), new Vector3(5.4f, 0.035f, 0.035f), trimMaterial); // Выполняет действие текущей строки.
            var trigger = root.AddComponent<BoxCollider>(); // Выполняет действие текущей строки.
            trigger.isTrigger = true; // Выполняет действие текущей строки.
            trigger.size = new Vector3(5f, 4f, 0.55f); // Выполняет действие текущей строки.
            var gate = root.AddComponent<Gate>(); // Выполняет действие текущей строки.
            var so = new SerializedObject(gate); // Выполняет действие текущей строки.
            SerializedProperty frameArray = so.FindProperty("_frame"); // Выполняет действие текущей строки.
            frameArray.arraySize = renderers.Count; // Выполняет действие текущей строки.
            for (int i = 0; i < renderers.Count; i++) frameArray.GetArrayElementAtIndex(i).objectReferenceValue = renderers[i]; // Выполняет действие текущей строки.
            so.ApplyModifiedPropertiesWithoutUndo(); // Выполняет действие текущей строки.
            return gate; // Прерывает выполнение метода.
        } // Завершает блок кода.
// Пустая строка для удобства чтения.
        private static GameObject Cube(string name, Transform parent, Vector3 localPosition, Vector3 scale, Material material, bool collider = false) // Выполняет действие текущей строки.
        { // Начинает блок кода.
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube); // Выполняет действие текущей строки.
            cube.name = name; // Выполняет действие текущей строки.
            cube.transform.SetParent(parent, false); // Выполняет действие текущей строки.
            cube.transform.localPosition = localPosition; // Выполняет действие текущей строки.
            cube.transform.localScale = scale; // Выполняет действие текущей строки.
            cube.GetComponent<Renderer>().sharedMaterial = material; // Выполняет действие текущей строки.
            if (!collider) Object.DestroyImmediate(cube.GetComponent<Collider>()); // Проверяет условие перед действием.
            return cube; // Прерывает выполнение метода.
        } // Завершает блок кода.
// Пустая строка для удобства чтения.
        private static Material Material(string name, Color color, float metallic = 0f, float smoothness = 0.25f) // Выполняет действие текущей строки.
        { // Начинает блок кода.
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"); // Выполняет действие текущей строки.
            const string folder = "Assets/Materials"; // Выполняет действие текущей строки.
            if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder("Assets", "Materials"); // Проверяет условие перед действием.
            string path = $"{folder}/{name.Replace(' ', '_')}.mat"; // Выполняет действие текущей строки.
            var material = AssetDatabase.LoadAssetAtPath<Material>(path); // Выполняет действие текущей строки.
            if (material == null) // Проверяет условие перед действием.
            { // Начинает блок кода.
                material = new Material(shader) { name = name }; // Выполняет действие текущей строки.
                AssetDatabase.CreateAsset(material, path); // Выполняет действие текущей строки.
            } // Завершает блок кода.
            material.shader = shader; // Выполняет действие текущей строки.
            material.color = color; // Выполняет действие текущей строки.
            if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic); // Проверяет условие перед действием.
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness); // Проверяет условие перед действием.
            EditorUtility.SetDirty(material); // Выполняет действие текущей строки.
            return material; // Прерывает выполнение метода.
        } // Завершает блок кода.
    } // Завершает блок кода.
} // Завершает блок кода.
