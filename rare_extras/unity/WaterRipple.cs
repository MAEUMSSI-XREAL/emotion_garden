using UnityEngine;

// 마음씨 레어 아이템 물 효과 (호수 rare_sadness_001 / 분수대 rare_joy_001)
// MeshRenderer가 있는 오브젝트에 붙이고, Layers에 물 머티리얼 순서와 흐르는 속도를 넣으면 됩니다.
//  - 호수:  [1] pond_water     flow (0.02, 0.012), wobble 0.03
//  - 분수대: [1] fountain_water flow (0.01, 0.03),  wobble 0.02   (수면 살랑)
//            [2] fountain_fall  flow (0, -0.6),      wobble 0      (물줄기 아래로 흐름)
// Reset 메뉴(컴포넌트 ⋮ → Reset)를 누르면 오브젝트 이름을 보고 위 값이 자동으로 들어갑니다.
[RequireComponent(typeof(Renderer))]
public class WaterRipple : MonoBehaviour
{
    [System.Serializable]
    public class Layer
    {
        public int materialIndex = 1;
        public Vector2 flowSpeed = new Vector2(0.02f, 0.012f);
        public float wobble = 0.03f;
        public float wobbleSpeed = 0.5f;
        [Tooltip("은은하게 반짝이는 정도 (0이면 끔)")] public float shimmer = 0.15f;
        [ColorUsage(false, true)] public Color glowColor = new Color(0.35f, 0.55f, 0.9f);
        [HideInInspector] public Material mat;
        [HideInInspector] public string tex;
    }

    public Layer[] layers = { new Layer() };

    void Reset()
    {
        if (name.Contains("joy_001"))
        {
            var gold = new Color(1.6f, 1.15f, 0.45f);
            layers = new[] {
                new Layer { materialIndex = 1, flowSpeed = new Vector2(0.01f, 0.03f), wobble = 0.02f, shimmer = 0.6f, glowColor = gold },
                new Layer { materialIndex = 2, flowSpeed = new Vector2(0f, -0.6f), wobble = 0f, shimmer = 0.8f, glowColor = gold },
            };
        }
    }

    void Start()
    {
        var mats = GetComponent<Renderer>().materials;
        foreach (var l in layers)
        {
            if (l.materialIndex >= mats.Length) continue;
            l.mat = mats[l.materialIndex];
            l.tex = l.mat.HasProperty("_BaseMap") ? "_BaseMap" : "_MainTex";   // URP / Built-in
            if (l.shimmer > 0f && l.mat.HasProperty("_EmissionColor")) l.mat.EnableKeyword("_EMISSION");
        }
    }

    void Update()
    {
        float t = Time.time;
        foreach (var l in layers)
        {
            if (l.mat == null) continue;
            Vector2 off = l.flowSpeed * t + new Vector2(Mathf.Sin(t * l.wobbleSpeed), Mathf.Cos(t * l.wobbleSpeed * 0.8f)) * l.wobble;
            l.mat.SetTextureOffset(l.tex, off);                       // URP Lit: 노멀맵도 _BaseMap 오프셋을 같이 씀
            if (l.mat.HasProperty("_BumpMap")) l.mat.SetTextureOffset("_BumpMap", off);
            if (l.shimmer > 0f && l.mat.HasProperty("_EmissionColor"))
                l.mat.SetColor("_EmissionColor", l.glowColor * (l.shimmer * (0.75f + 0.25f * Mathf.Sin(t * 1.3f))));
        }
    }
}
