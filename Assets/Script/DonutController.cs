using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
[RequireComponent(typeof(Image))]
[RequireComponent(typeof(RectTransform))]
public class DonutController : MonoBehaviour {
    [Header("References")]
    [SerializeField] private Image targetImage;

    [Header("Material")]
    [SerializeField] private Material baseMaterial;

    [Header("Shape")]
    //Scaled Width / Height in UI units
    [SerializeField] private float size = 100f;
    // Ring thickness
    [SerializeField] private float thickness = 0.2f;

    //The % of the donuts displayed 0 being 0% and 1 being 100%
    [Header("Progress")]
    [SerializeField] private float progress = 1f;

    //Starting angle in degrees
    [Header("Angle")]
    [SerializeField] private float startAngle = 0f;

    //The based rectangle and it's material ( that form the donuts )
    private RectTransform rectTransform;
    private Material runtimeMaterial;

    //Shader property
    private static readonly int ThicknessId = Shader.PropertyToID("_Thickness");
    private static readonly int StartAngleId = Shader.PropertyToID("_StartAngle");
    private static readonly int AngleId = Shader.PropertyToID("_Angle");

    void Awake() {
        Init();
    }

    void OnEnable() {
        Init();
        Apply();
    }

    void OnValidate() {
        Init();
        Apply();
    }

    void Init() {
        //Quick test before initialization
        if (rectTransform == null) rectTransform = GetComponent<RectTransform>();
        if (targetImage == null) targetImage = GetComponent<Image>();
        if (runtimeMaterial == null) { 
            Material source = baseMaterial;
            if (source == null) source = targetImage.material;
            if (source == null || source.shader.name != "UI/Donut") {
                Shader shader = Shader.Find("UI/Donut");
                if (shader != null)
                    source = new Material(shader);
            }
            if (source == null) {
                Debug.LogError("Missing Donut shader");
                return;
            }

            runtimeMaterial = new Material(source);
            targetImage.material = runtimeMaterial;
        }
    }

    void Apply() {
        if (runtimeMaterial == null || rectTransform == null)
            return;

        //Resize UI object
        rectTransform.sizeDelta = new Vector2(size, size);
        //Set thickness
        runtimeMaterial.SetFloat(ThicknessId, thickness);

        //Convert progress to final angle
        float end = startAngle + Mathf.Clamp01(progress) * 360f;

        //Send angles to shader
        runtimeMaterial.SetFloat(StartAngleId, startAngle);
        runtimeMaterial.SetFloat(AngleId, end);
    }

    public void SetSize(float v) {
        size = Mathf.Max(1, v);
        Apply();
    }

    public void SetThickness(float v) {
        thickness = Mathf.Clamp(v, 0.001f, 0.9f);
        Apply();
    }
    //Define visible arc between start/end
    public void SetAngles(float start, float end) {
        startAngle = start;
        progress = Mathf.Clamp01((end - start) / 360f);
        Apply();
    }
}
