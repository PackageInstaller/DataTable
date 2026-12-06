using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[DisallowMultipleComponent]
[ExecuteInEditMode]
public class FurnitureEffectSetting : MonoBehaviour
{
	[Tooltip("轮廓边颜色")]
	[Header("外描边")]
	public Color ContourEdgeColor = new Color(0.2609915f, 0.6871514f, 85f / 106f, 1f);

	[Tooltip("轮廓内部颜色")]
	public Color ContourInnerColor = new Color(0f, 0f, 0f, 0.3411765f);

	[Range(1f, 5f)]
	[Tooltip("轮廓宽度")]
	public float ContourEdgeWidth = 5f;

	[Tooltip("是否启用呼吸灯效果")]
	[Space(5f)]
	public bool EnableBreathingLamp = true;

	[Tooltip("闪烁速度")]
	[Range(0.1f, 5f)]
	public float BreathingSpeed = 0.5f;

	[CompilerGenerated]
	private bool FNFFLILGCDD__BackingField;

	[Header("Holographic")]
	public bool enableHolographicScanline = true;

	[ColorUsage(false, true)]
	public Color holographicColor = new Color(0.7443532f, 1.457003f, 1.654119f);

	[Range(0f, 1f)]
	public float holographicIntensity = 0.25f;

	public float holographicWidth = 550f;

	public float concealLerp = 0.55f;

	private bool CPMIFODOBEH;

	[Header("Dissolve")]
	public bool enableDisolve;

	[Range(0f, 1f)]
	public float scanProgress;

	public Texture2D noiseTex;

	public Vector2 noiseTexTilling = new Vector2(5f, 5f);

	public float noiseScale = 0.1f;

	[ColorUsage(false, true)]
	public Color edgeColor = new Color(240f / 255f, 4.988235f, 5.992157f, 1f);

	public float edgeWidth = 0.08f;

	public float scanDuration = 1f;

	public AnimationCurve animationCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	private float FJNKDECGJGP;

	private bool JJJMLCGCDEH;

	private bool NPBOMANLAPP;

	private Shader MBNCPHOJAFD;

	private List<Material> LPMIADLJBGL = new List<Material>();

	private List<Shader> ONFDBDDJOLN = new List<Shader>();

	private Renderer[] AJIMMKEHFMD;

	private Vector2 EALFJPEKBFL;

	private bool AEHODJMDLLG;

	public bool EDCGFGJODLK
	{
		[CompilerGenerated]
		get
		{
			return FNFFLILGCDD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FNFFLILGCDD__BackingField = value;
		}
	}
}
