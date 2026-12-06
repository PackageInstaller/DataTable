using UnityEngine;

[CreateAssetMenu(fileName = "FurnitureEffectConfig", menuName = "TA Tools/创建家具交互效果配置")]
public class FurnitureEffectConfig : ScriptableObject
{
	[Header("Holographic(扫描线)")]
	[ColorUsage(false, true)]
	public Color holographicColor = new Color(0.7443532f, 1.457003f, 1.654119f);

	[Range(0f, 1f)]
	public float holographicIntensity = 0.028f;

	public float holographicWidth = 642f;

	public float concealLerp = 0.26f;

	[Header("Dissolve(溶解)")]
	public Texture2D patternTex;

	public Vector2 patternTexTilling = new Vector2(100f, 100f);

	public Texture2D noiseTex;

	public Vector2 noiseTexTilling = new Vector2(10f, 10f);

	public float noiseScale = 0.16f;

	[ColorUsage(false, true)]
	public Color edgeColor = new Color(240f / 255f, 4.988235f, 5.992157f, 1f);

	public float edgeWidth = 0.0749f;

	public float dissolveSpeed = 1f;
}
