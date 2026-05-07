using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System;
using System.Reflection;

//Editor things only for inspector, prefab checks and asset/scriptcreation
#if UNITY_EDITOR
using UnityEditor;
#endif


[ExecuteAlways]
public class RadialMenu : MonoBehaviour
{
    [Header("Config")]
    [Min(1)] public int segments = 6;
    [Min(10f)] public float size = 200f;
    [Range(0.001f, 1f)] public float thickness = 0.25f;

    [Header("Spacing")]
    [Range(0f, 20f)] public float gapDegrees = 2f;

    [Header("Prefab")]
    public RadialSlice slicePrefab;

    [Header("Slice Content Prefabs")]
    public GameObject[] sliceContentPrefabs;

    [HideInInspector]
    public string[] sliceActionClassNames;
    
    // Stores the generated slices of the menu
    private readonly List<RadialSlice> slices = new();

//Prevents multiple queued rebuilds in editor
#if UNITY_EDITOR
    private bool rebuildQueued = false;
#endif

    // Called when the inspector values change
    void OnValidate() {
        if (segments < 1) segments = 1;
        ResizeArrays();

#if UNITY_EDITOR
        if (Application.isPlaying) return;
        if (PrefabUtility.IsPartOfPrefabAsset(gameObject)) return;
        if (!gameObject.scene.IsValid()) return;
        QueueBuild();
#endif
    }

#if UNITY_EDITOR
    void QueueBuild() {
        //If a rebuild is already scheduled we don't queue another one.
        if (rebuildQueued) return;
        rebuildQueued = true;
        EditorApplication.delayCall += () => {
            rebuildQueued = false;
            
            if (this == null) return;
            if (Application.isPlaying) return;
            if (PrefabUtility.IsPartOfPrefabAsset(gameObject)) return;
            if (!gameObject.scene.IsValid()) return;

            Build();
            EditorUtility.SetDirty(this);
        };
    }
#endif

    void ResizeArrays() {
        ResizePrefabArray();
        ResizeActionArray();
    }

    //Keeps prefab array synced with segment count
    void ResizePrefabArray() {
        if (sliceContentPrefabs == null || sliceContentPrefabs.Length != segments) {
            GameObject[] arr = new GameObject[segments];
            if (sliceContentPrefabs != null) {
                for (int i = 0; i < Mathf.Min(arr.Length, sliceContentPrefabs.Length); i++) {
                    arr[i] = sliceContentPrefabs[i];
                }
            }

            sliceContentPrefabs = arr;
        }
    }

    //Keeps action array synced with segment count
    void ResizeActionArray() {
        if (sliceActionClassNames == null || sliceActionClassNames.Length != segments) {
            string[] arr = new string[segments];
            if (sliceActionClassNames != null) {
                for (int i = 0; i < Mathf.Min(arr.Length, sliceActionClassNames.Length); i++) {
                    arr[i] = sliceActionClassNames[i];
                }
            }

            sliceActionClassNames = arr;
        }
    }
    //Deletes previously generated slices
    void ClearChildren() {
#if UNITY_EDITOR
        //We destroy required in editor mode
        while (transform.childCount > 0)
            DestroyImmediate(transform.GetChild(0).gameObject);
#else
        foreach (Transform t in transform)
            Destroy(t.gameObject);
#endif
    }

    //We rebuild the radial menu
    public void Build() {
        if (slicePrefab == null) return;

#if UNITY_EDITOR
        //Safety checks in editor mode
        if (!Application.isPlaying) {
            if (PrefabUtility.IsPartOfPrefabAsset(gameObject)) return;
            if (!gameObject.scene.IsValid()) return;
        }
#endif

        ResizeArrays();

        ClearChildren();
        slices.Clear();

        float sliceAngle = 360f / segments;
        float halfGap = gapDegrees * 0.5f;

        for (int i = 0; i < segments; i++) {
            RadialSlice slice = Instantiate(slicePrefab, transform);
            slice.name = "RadialSlice_" + (i + 1);

            float start = i * sliceAngle + halfGap;
            float end = (i + 1) * sliceAngle - halfGap;

            //Calling Radial slice function Apply to apply the geometry to slice
            slice.Apply(size, thickness, start, end);

            //Spawn content prefab inside slice
            if (sliceContentPrefabs[i] != null) {
                RectTransform root = slice.GetContentRoot();

#if UNITY_EDITOR
                //Keeps prefab link in editor
                GameObject content = (GameObject)PrefabUtility.InstantiatePrefab( sliceContentPrefabs[i], root);
#else
                GameObject content = Instantiate(sliceContentPrefabs[i], root);
#endif

                content.name = sliceContentPrefabs[i].name;

                RectTransform rt = content.GetComponent<RectTransform>();

                if (rt != null) {
                    rt.anchorMin = new Vector2(0.5f, 0.5f);
                    rt.anchorMax = new Vector2(0.5f, 0.5f);
                    rt.pivot = new Vector2(0.5f, 0.5f);
                    rt.anchoredPosition = Vector2.zero;
                    rt.localRotation = Quaternion.identity;
                    rt.localScale = Vector3.one;
                }
            }

            //Re-attach the action script
            if (!string.IsNullOrEmpty(sliceActionClassNames[i])) {
                Type t = FindType(sliceActionClassNames[i]);

                if (t != null)
                    slice.AttachActionToHitbox(t);
            }

            slices.Add(slice);
        }
    }
    
    //Finds a compiled class by name
    static Type FindType(string className) {
        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type type = assembly.GetType(className);

            if (type != null) return type;
        }

        return null;
    }

    //Returns ContentRoot of a slice
    public RectTransform GetContentRoot(int index) {
        if (index < 0 || index >= slices.Count) return null;

        return slices[index].GetContentRoot();
    }
}

#if UNITY_EDITOR
//Class to control the custom inspector only compiled in Unity editor
[CustomEditor(typeof(RadialMenu))]
public class RadialMenuEditor : Editor {
    SerializedProperty segments;
    SerializedProperty size;
    SerializedProperty thickness;
    SerializedProperty gapDegrees;
    SerializedProperty slicePrefab;
    SerializedProperty sliceContentPrefabs;

    void OnEnable() {
        segments = serializedObject.FindProperty("segments");
        size = serializedObject.FindProperty("size");
        thickness = serializedObject.FindProperty("thickness");
        gapDegrees = serializedObject.FindProperty("gapDegrees");
        slicePrefab = serializedObject.FindProperty("slicePrefab");
        sliceContentPrefabs = serializedObject.FindProperty("sliceContentPrefabs");
    }

    //Draws custom inspector UI
    public override void OnInspectorGUI() {
        serializedObject.Update();

        DrawDefaultInspector();

        RadialMenu menu = (RadialMenu)target;

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Actions", EditorStyles.boldLabel);

        for (int i = 0; i < sliceContentPrefabs.arraySize; i++)
        {
            SerializedProperty element = sliceContentPrefabs.GetArrayElementAtIndex(i);

            GameObject prefab = element.objectReferenceValue as GameObject;

            if (prefab == null) continue;

            EditorGUILayout.BeginHorizontal("box");
            GUILayout.Label("Slice " + (i + 1));

            bool hasAction = !string.IsNullOrEmpty(menu.sliceActionClassNames[i]);

            if (!hasAction) {
                if (GUILayout.Button("Create Action")) {
                    CreateAction(menu, prefab, i);
                }
            }
            else {
                if (GUILayout.Button("Remove Action")) {
                    RemoveAction(menu, i);
                }

                if (GUILayout.Button("Go To Script")) {
                    string path = "Assets/Script/" + menu.sliceActionClassNames[i] + ".cs";

                    MonoScript mono = AssetDatabase.LoadAssetAtPath<MonoScript>(path);

                    if (mono != null) {
                        Selection.activeObject = mono;
                        EditorGUIUtility.PingObject(mono);
                    }
                }
            }

            EditorGUILayout.EndHorizontal();
        }

        bool changed = serializedObject.ApplyModifiedProperties();

        //Rebuild if inspector changed
        if (changed) {
            menu.Build();
            EditorUtility.SetDirty(menu);
        }
    }

    //Creates action script file
    void CreateAction(RadialMenu menu, GameObject prefab, int index) {
        string folder = "Assets/Script";

        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

        string className = Sanitize(prefab.name) + "Slice" + (index + 1) + "Action";
        string path = folder + "/" + className + ".cs";

        if (!File.Exists(path)) {
            string code =
                $@"using UnityEngine;

                public class {className} : MonoBehaviour
                {{
                    public void Execute()
                    {{
                        Debug.Log(""{className} clicked."");
                    }}
                }}";

            File.WriteAllText(path, code, Encoding.UTF8);
            AssetDatabase.Refresh();
        }

        menu.sliceActionClassNames[index] = className;

        EditorUtility.SetDirty(menu);
        menu.Build();
    }

    //Removes action script file
    void RemoveAction(RadialMenu menu, int index) {
        string className = menu.sliceActionClassNames[index];

        if (string.IsNullOrEmpty(className)) return;

        string path ="Assets/Script/" + className + ".cs";

        if (File.Exists(path)) AssetDatabase.DeleteAsset(path);

        menu.sliceActionClassNames[index] = "";

        AssetDatabase.Refresh();

        EditorUtility.SetDirty(menu);
        menu.Build();

        Debug.Log(className + " removed.");
    }

    //Cleans prefab name into valid C# class name
    string Sanitize(string s) {
        StringBuilder sb = new StringBuilder();

        foreach(char c in s) {
            if (char.IsLetterOrDigit(c)) sb.Append(c);
        }

        if (sb.Length == 0) sb.Append("Radial");
        if (char.IsDigit(sb[0])) sb.Insert(0, "_");

        return sb.ToString();
    }
}
#endif