using Azur.Gameplay.Core.Asset;
using UnityEngine;

[ExecuteInEditMode]
[DefaultExecutionOrder(1)]
public class SplineObjectsDrawerTrailExtension : MonoBehaviour
{
	[Header("Effect Setting")]
	private Material material;

	private MaterialPropertyBlock prop;

	public float time;

	public float playSpeed = 1f;

	public float twistStrength = 1f;

	public Vector2 randomLengthRange = Vector2.one * 0.2f;

	[Space(20f)]
	public bool realtimeCurve = true;

	[Header("Total Setting")]
	public AnimationCurve sizeCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	public AnimationCurve offsetScaleCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	public AnimationCurve twistCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	public AnimationCurve transparencyCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	public AnimationCurve brightnessCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	private const int texWidth = 512;

	private Texture2D transparencyTexture;

	private Texture2D brightnessTexture;

	private Texture2D sizeTexture;

	private Texture2D indivSizeTexture;

	private Texture2D offsetScaleTexture;

	private Texture2D trailInfoTexture;

	private int _PlayTime = Shader.PropertyToID("_PlayTime");

	private int _TwistStrength = Shader.PropertyToID("_TwistStrength");

	private int _RandomLengthRange = Shader.PropertyToID("_RandomLength");

	private int _TrailInfoTexture = Shader.PropertyToID("_TrailInfoTexture");

	private void OnEnable()
	{
		Init();
		GenerateCurveTexture();
		prop?.SetTexture(_TrailInfoTexture, trailInfoTexture);
		if (Application.isPlaying)
		{
			realtimeCurve = false;
		}
	}

	private void LateUpdate()
	{
		SetMaterialProperty();
	}

	private void SetMaterialProperty()
	{
		if (prop == null)
		{
			prop = GetComponent<SplineObjectsDrawer>()?.prop;
		}
		time += playSpeed * Time.deltaTime;
		prop?.SetFloat(_PlayTime, time);
		prop?.SetFloat(_TwistStrength, twistStrength);
		prop?.SetVector(_RandomLengthRange, randomLengthRange);
	}

	private void Init()
	{
		material = GetComponent<SplineObjectsDrawer>()?.material;
		prop = GetComponent<SplineObjectsDrawer>()?.prop;
		trailInfoTexture = AssetManager.Instance.NewTexture2D("SplineObjectsDrawerTrailExtension", 512, 1, TextureFormat.RGBAFloat);
		trailInfoTexture.wrapMode = TextureWrapMode.Repeat;
	}

	private void GenerateCurveTexture()
	{
		float num = 0f;
		for (int i = 0; i < 512; i++)
		{
			float num2 = (float)i * 1f / 512f;
			float num3 = Mathf.Floor(Mathf.Clamp01(transparencyCurve.Evaluate(num2)) * 255f);
			float num4 = Mathf.Clamp01(brightnessCurve.Evaluate(num2)) * 0.5f;
			float num5 = twistCurve.Evaluate(num2) * 0.01f;
			num += num5;
			Color color = new Color(sizeCurve.Evaluate(num2), offsetScaleCurve.Evaluate(num2), num4 + num3, num);
			trailInfoTexture.SetPixel(i, 0, color);
		}
		trailInfoTexture.Apply();
	}

	private void OnDisable()
	{
		if (transparencyTexture != null)
		{
			AssetManager.Instance.DestroyNewAsset(transparencyTexture);
		}
		if (brightnessTexture != null)
		{
			AssetManager.Instance.DestroyNewAsset(brightnessTexture);
		}
		if (sizeTexture != null)
		{
			AssetManager.Instance.DestroyNewAsset(sizeTexture);
		}
		if (indivSizeTexture != null)
		{
			AssetManager.Instance.DestroyNewAsset(indivSizeTexture);
		}
		if (offsetScaleTexture != null)
		{
			AssetManager.Instance.DestroyNewAsset(offsetScaleTexture);
		}
		if (trailInfoTexture != null)
		{
			AssetManager.Instance.DestroyNewAsset(trailInfoTexture);
		}
	}

	private void OnDestroy()
	{
		if (transparencyTexture != null)
		{
			AssetManager.Instance.DestroyNewAsset(transparencyTexture);
		}
		if (brightnessTexture != null)
		{
			AssetManager.Instance.DestroyNewAsset(brightnessTexture);
		}
		if (sizeTexture != null)
		{
			AssetManager.Instance.DestroyNewAsset(sizeTexture);
		}
		if (indivSizeTexture != null)
		{
			AssetManager.Instance.DestroyNewAsset(indivSizeTexture);
		}
		if (offsetScaleTexture != null)
		{
			AssetManager.Instance.DestroyNewAsset(offsetScaleTexture);
		}
		if (trailInfoTexture != null)
		{
			AssetManager.Instance.DestroyNewAsset(trailInfoTexture);
		}
	}
}
