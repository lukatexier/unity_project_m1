using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Reflection;

[ExecuteAlways]
[RequireComponent(typeof(Image))]
public class RadialSlice : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler {
    

    //Visual Prefab : Donut prefab, used for the slice shape
    [Header("Prefab")]
    [SerializeField] private DonutController donutPrefab;

    //Scale animation when mouse enters slice
    [Header("Hover FX")]
    [SerializeField] private float hoverScale = 1.08f;
    [SerializeField] private float hoverSpeed = 12f;

    //Invisible hitbox used for mouse detection
    [Header("Hitbox")]
    [SerializeField] private float hitboxSize = 60f;

    //Keeps icons upright or rotates with slice
    [Header("Content Rotation")]
    [SerializeField] private bool keepContentUpright = true;
    [SerializeField] private float contentAngleOffset = 0f;

    //Donus 
    private DonutController donutInstance;

    private RectTransform rect;
    private RectTransform contentRoot;
    private RectTransform hitbox;

    private Image rootImage;
    private Image hitboxImage;

    //Center of the button to place the ContentRoot prefab
    private Vector3 targetScale = Vector3.one;

    void Awake() {
        rect = GetComponent<RectTransform>();
        rootImage = GetComponent<Image>();
        SetupRootRaycast();
    }

    void OnEnable() {
        if (rect == null)
            rect = GetComponent<RectTransform>();

        if (rootImage == null)
            rootImage = GetComponent<Image>();

        SetupRootRaycast();
        Initialize();
    }

    void Update() {
        // animation
        if (rect != null)
            rect.localScale = Vector3.Lerp(rect.localScale,targetScale,Time.unscaledDeltaTime * hoverSpeed);
    }

    public void OnPointerEnter(PointerEventData eventData) {
        targetScale = Vector3.one * hoverScale;
    }

    public void OnPointerExit(PointerEventData eventData) {
        targetScale = Vector3.one;
    }

    public void OnPointerClick(PointerEventData eventData) {
        ExecuteAssignedAction();
    }

    void ExecuteAssignedAction() {
        if (hitbox == null)
            return;

        MonoBehaviour[] behaviours = hitbox.GetComponents<MonoBehaviour>();

        foreach (MonoBehaviour behaviour in behaviours) {
            if (behaviour == null)
                continue;

            //Execute first valid method found
            MethodInfo method = behaviour.GetType().GetMethod("Execute", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (method != null && method.GetParameters().Length == 0) {
                method.Invoke(behaviour, null);
                return;
            }
        }

        Debug.LogWarning(name + " clicked but no Execute() method found on Hitbox.");
    }

    //Dynamically attach the auto generated action script
    public void AttachActionToHitbox(System.Type type) {
        Initialize();

        if (hitbox == null || type == null)
            return;

        if (hitbox.GetComponent(type) == null)
            hitbox.gameObject.AddComponent(type);
    }

    void Initialize() {
        EnsureDonut();
        EnsureHitbox();
        EnsureContentRoot();
    }

    //Root image is invisible, no raycast needed
    void SetupRootRaycast() {
        if (rootImage != null) {
            rootImage.color = new Color(1f, 1f, 1f, 0f);
            rootImage.raycastTarget = false;
        }
    }

    //Ensure donut visual exists
    void EnsureDonut() {
        if (donutPrefab == null)
            return;

        if (donutInstance == null)
            donutInstance = GetComponentInChildren<DonutController>(true);

        if (donutInstance == null) {
            donutInstance = Instantiate(donutPrefab, transform);
            donutInstance.transform.localPosition = Vector3.zero;
            donutInstance.transform.localRotation = Quaternion.identity;
            donutInstance.transform.localScale = Vector3.one;
        }

        //Disable raycasts on visuals
        Graphic[] graphics = donutInstance.GetComponentsInChildren<Graphic>(true);

        foreach (Graphic g in graphics)
            g.raycastTarget = false;
    }

    void EnsureHitbox() {
        if (hitbox != null)
            return;

        Transform existing = transform.Find("Hitbox");

        if (existing != null) {
            hitbox = existing.GetComponent<RectTransform>();
            hitboxImage = existing.GetComponent<Image>();
            return;
        }

        GameObject go = new GameObject("Hitbox", typeof(RectTransform), typeof(Image));

        go.transform.SetParent(transform, false);

        hitbox = go.GetComponent<RectTransform>();
        hitboxImage = go.GetComponent<Image>();

        hitbox.anchorMin = new Vector2(0.5f, 0.5f);
        hitbox.anchorMax = new Vector2(0.5f, 0.5f);
        hitbox.pivot = new Vector2(0.5f, 0.5f);

        hitbox.localScale = Vector3.one;
        hitbox.localRotation = Quaternion.identity;

        //Invisible but clickable
        hitboxImage.color = new Color(1f, 1f, 1f, 0f);
        hitboxImage.raycastTarget = true;
    }

    //Ensure content root exists for icons/text
    void EnsureContentRoot() {
        if (contentRoot != null)
            return;

        Transform existing = transform.Find("ContentRoot");

        if (existing != null) {
            contentRoot = existing.GetComponent<RectTransform>();
            return;
        }

        GameObject go = new GameObject("ContentRoot", typeof(RectTransform));

        go.transform.SetParent(transform, false);

        contentRoot = go.GetComponent<RectTransform>();

        contentRoot.anchorMin = new Vector2(0.5f, 0.5f);
        contentRoot.anchorMax = new Vector2(0.5f, 0.5f);
        contentRoot.pivot = new Vector2(0.5f, 0.5f);
        contentRoot.sizeDelta = new Vector2(100f, 100f);
    }

    //Control the donuts geometry 
    public void Apply(float size, float thickness, float startAngle, float endAngle) {
        Initialize();

        rect.sizeDelta = new Vector2(size, size);

        if (donutInstance != null) {
            donutInstance.SetSize(size);
            donutInstance.SetThickness(thickness);
            donutInstance.SetAngles(startAngle, endAngle);
        }

        PositionElements(size, thickness, startAngle, endAngle);
    }

    // Compute slice center position
    void PositionElements(float size, float thickness, float startAngle, float endAngle) {
        float mid = (startAngle + endAngle) * 0.5f;
        float rad = mid * Mathf.Deg2Rad;
        float outer = size * 0.5f;
        float inner = outer * (1f - thickness);
        float radius = (outer + inner) * 0.5f;

        Vector2 pos = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * radius;

        //Position content
        if (contentRoot != null) {
            contentRoot.anchoredPosition = pos;

            if (keepContentUpright) {
                contentRoot.localRotation = Quaternion.Euler(0f, 0f, contentAngleOffset);
            }
            else {
                contentRoot.localRotation = Quaternion.Euler(0f, 0f, mid - 90f + contentAngleOffset);
            }
        }

        //Position hitbox
        if (hitbox != null) {
            hitbox.anchoredPosition = pos;
            hitbox.localRotation = Quaternion.identity;
            hitbox.localScale = Vector3.one;
            hitbox.sizeDelta = new Vector2(hitboxSize, hitboxSize);
        }
    }

    //Access point for RadialMenu
    public RectTransform GetContentRoot() {
        Initialize();
        return contentRoot;
    }
}
