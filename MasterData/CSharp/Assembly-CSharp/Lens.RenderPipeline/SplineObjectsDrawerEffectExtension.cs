using Azur.Gameplay.Core.Asset;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.RenderPipeline;

[ExecuteInEditMode]
public class SplineObjectsDrawerEffectExtension : SubEffectBase
{
	[Header("Effect Setting")]
	public Material material;

	public float time;

	public float playSpeed = 1f;

	[Range(0f, 1f)]
	public float turbulenceFrequency = 0.1f;

	[Space(20f)]
	public bool realtimeCurve = true;

	[Header("Total Setting")]
	public AnimationCurve sizeCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	public AnimationCurve transparencyCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	public AnimationCurve offsetScaleCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	public AnimationCurve turbulenceScaleCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[Header("Individual Setting")]
	public AnimationCurve brightnessCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	public AnimationCurve individualSizeCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	private const int texWidth = 256;

	private Texture2D transparencyTexture;

	private Texture2D brightnessTexture;

	private Texture2D sizeTexture;

	private Texture2D indivSizeTexture;

	private Texture2D offsetScaleTexture;

	private Texture2D turbulenceScaleTexture;

	private static readonly int _PlayTime = Shader.PropertyToID("_PlayTime");

	private static readonly int _SizeTexture = Shader.PropertyToID("_SizeTexture");

	private static readonly int _TransparencyTexture = Shader.PropertyToID("_TransparencyTexture");

	private static readonly int _BrightnessTexture = Shader.PropertyToID("_BrightnessTexture");

	private static readonly int _IndivSizeTexture = Shader.PropertyToID("_IndivSizeTexture");

	private static readonly int _OffsetScaleTexture = Shader.PropertyToID("_OffsetScaleTexture");

	private static readonly int _TurbulenceScaleTexture = Shader.PropertyToID("_TurbulenceScaleTexture");

	private static readonly int _TurbulenceFrequency = Shader.PropertyToID("_TurbulenceFrequency");

	private new void OnEnable()
	{
		Init();
		GenerateCurveTexture();
		if ((bool)material)
		{
			material.SetTexture(_TransparencyTexture, transparencyTexture);
			material.SetTexture(_BrightnessTexture, brightnessTexture);
			material.SetTexture(_SizeTexture, sizeTexture);
			material.SetTexture(_IndivSizeTexture, indivSizeTexture);
			material.SetTexture(_OffsetScaleTexture, offsetScaleTexture);
			material.SetTexture(_TurbulenceScaleTexture, turbulenceScaleTexture);
		}
	}

	private void Update()
	{
		if ((bool)material)
		{
			time += playSpeed * Time.deltaTime;
			material.SetFloat(_PlayTime, time);
			material.SetFloat(_TurbulenceFrequency, turbulenceFrequency);
		}
	}

	private void Init()
	{
		material = GetComponent<SplineObjectsDrawer>()?.material;
		transparencyTexture = AssetManager.Instance.NewTexture2D("SplineObjectsDrawerEffectExtension", 256, 1, TextureFormat.RHalf);
		transparencyTexture.wrapMode = TextureWrapMode.Repeat;
		brightnessTexture = AssetManager.Instance.NewTexture2D("SplineObjectsDrawerEffectExtension", 256, 1, TextureFormat.RHalf);
		brightnessTexture.wrapMode = TextureWrapMode.Repeat;
		sizeTexture = AssetManager.Instance.NewTexture2D("SplineObjectsDrawerEffectExtension", 256, 1, TextureFormat.RHalf);
		sizeTexture.wrapMode = TextureWrapMode.Repeat;
		indivSizeTexture = AssetManager.Instance.NewTexture2D("SplineObjectsDrawerEffectExtension", 256, 1, TextureFormat.RHalf);
		indivSizeTexture.wrapMode = TextureWrapMode.Repeat;
		offsetScaleTexture = AssetManager.Instance.NewTexture2D("SplineObjectsDrawerEffectExtension", 256, 1, TextureFormat.RHalf);
		offsetScaleTexture.wrapMode = TextureWrapMode.Repeat;
		turbulenceScaleTexture = AssetManager.Instance.NewTexture2D("SplineObjectsDrawerEffectExtension", 256, 1, TextureFormat.RHalf);
		turbulenceScaleTexture.wrapMode = TextureWrapMode.Repeat;
	}

	private void ReleaseTextures()
	{
		AssetManager.Instance.DestroyNewAsset(transparencyTexture);
		AssetManager.Instance.DestroyNewAsset(brightnessTexture);
		AssetManager.Instance.DestroyNewAsset(sizeTexture);
		AssetManager.Instance.DestroyNewAsset(indivSizeTexture);
		AssetManager.Instance.DestroyNewAsset(offsetScaleTexture);
		AssetManager.Instance.DestroyNewAsset(turbulenceScaleTexture);
		transparencyTexture = null;
		brightnessTexture = null;
		sizeTexture = null;
		indivSizeTexture = null;
		offsetScaleTexture = null;
		turbulenceScaleTexture = null;
	}

	private void GenerateCurveTexture()
	{
		for (int i = 0; i < 256; i++)
		{
			float num = (float)i * 1f / 256f;
			transparencyTexture.SetPixel(i, 0, Color.white * transparencyCurve.Evaluate(num));
			brightnessTexture.SetPixel(i, 0, Color.white * brightnessCurve.Evaluate(num));
			sizeTexture.SetPixel(i, 0, Color.white * sizeCurve.Evaluate(num));
			indivSizeTexture.SetPixel(i, 0, Color.white * individualSizeCurve.Evaluate(num));
			offsetScaleTexture.SetPixel(i, 0, Color.white * offsetScaleCurve.Evaluate(num));
			turbulenceScaleTexture.SetPixel(i, 0, Color.white * turbulenceScaleCurve.Evaluate(num));
		}
		transparencyTexture.Apply();
		brightnessTexture.Apply();
		sizeTexture.Apply();
		indivSizeTexture.Apply();
		offsetScaleTexture.Apply();
		turbulenceScaleTexture.Apply();
	}

	private void OnDisable()
	{
		ReleaseTextures();
	}

	private void OnDestroy()
	{
		ReleaseTextures();
	}
}
