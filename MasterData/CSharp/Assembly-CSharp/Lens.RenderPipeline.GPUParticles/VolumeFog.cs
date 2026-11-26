using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Lens.RenderPipeline.GPUParticles;

[Serializable]
public class VolumeFog : BaseSetting
{
	[Header("Base")]
	[SerializeField]
	private Vector2 startSize = Vector2.one;

	[FormerlySerializedAs("_Albedo")]
	[SerializeField]
	[ColorUsage(true, true)]
	private Color albedo = Color.white;

	[SerializeField]
	[Range(0f, 5f)]
	private float windStrength;

	[FormerlySerializedAs("_SimpleNoiseScale")]
	[Header("Simple")]
	[SerializeField]
	[Min(0f)]
	private float simpleNoiseScale = 20f;

	[FormerlySerializedAs("_SimpleNoiseAnimation")]
	[SerializeField]
	private Vector3 simpleNoiseAnimation = new Vector3(-0.1f, 0.05f, 0f);

	[FormerlySerializedAs("_SimpleNoiseAmount")]
	[SerializeField]
	[Range(0f, 1f)]
	private float simpleNoiseAmount = 0.8f;

	[FormerlySerializedAs("_SimpleNoiseRemap")]
	[SerializeField]
	[Range(0f, 1f)]
	private float simpleNoiseRemap = 0.5f;

	[FormerlySerializedAs("_SimpleXNoiseScale")]
	[Header("Simple X")]
	[SerializeField]
	[Min(0f)]
	private float simpleXNoiseScale = 2f;

	[FormerlySerializedAs("_SimpleXNoiseAnimation")]
	[SerializeField]
	private Vector3 simpleXNoiseAnimation = new Vector3(0f, 0f, 0.01f);

	[FormerlySerializedAs("_SimpleXNoiseAmount")]
	[SerializeField]
	[Range(0f, 1f)]
	private float simpleXNoiseAmount;

	[FormerlySerializedAs("_SimpleXNoiseRemap")]
	[SerializeField]
	[Range(0f, 1f)]
	private float simpleXNoiseRemap = 0.5f;

	[FormerlySerializedAs("_VoronoiScale")]
	[Header("Vorornoi")]
	[SerializeField]
	[Min(0f)]
	private float voronoiScale = 5f;

	[FormerlySerializedAs("_VoronoiNoiseAnimation")]
	[SerializeField]
	private Vector3 voronoiNoiseAnimation = Vector3.zero;

	[FormerlySerializedAs("_VoronoiNoiseAmount")]
	[SerializeField]
	[Range(0f, 1f)]
	private float voronoiNoiseAmount = 0.6f;

	[FormerlySerializedAs("_VoronoiNoiseRemap")]
	[SerializeField]
	[Range(0f, 1f)]
	private float voronoiNoiseRemap = 0.2f;

	[FormerlySerializedAs("_CombinedNoiseRemap")]
	[Space(8f)]
	[SerializeField]
	[Range(0f, 1f)]
	private float combinedNoiseRemap;

	[FormerlySerializedAs("_SurfaceDepthFade")]
	[Header("Depth")]
	[SerializeField]
	[Min(0f)]
	private float surfaceDepthFade = 0.5f;

	[FormerlySerializedAs("_CameraDepthFadeRange")]
	[SerializeField]
	[Min(0f)]
	private float cameraDepthFadeRange = 2f;

	[FormerlySerializedAs("_CameraDepthFadeOffset")]
	[SerializeField]
	[Min(0f)]
	private float cameraDepthFadeOffset = 2f;

	[Header("Anim Time")]
	[SerializeField]
	private bool useAnimTime;

	[SerializeField]
	[GradientUsage(true)]
	private Gradient albedoCurve = new Gradient
	{
		colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(Color.white, 0f),
			new GradientColorKey(Color.white, 1f)
		}
	};

	[Header("Time Switch")]
	public TimeSwitchType timeSwitchType;

	public float fadeMinIntensity;

	public override int TypeIndex => 1;

	public override string Name => "Volume Fog";

	private int _Albedo { get; } = Shader.PropertyToID("_Albedo");

	private int _Tiles { get; } = Shader.PropertyToID("_Tiles");

	private int _SimpleNoiseScale { get; } = Shader.PropertyToID("_SimpleNoiseScale");

	private int _SimpleNoiseAnimation { get; } = Shader.PropertyToID("_SimpleNoiseAnimation");

	private int _SimpleNoiseAmount { get; } = Shader.PropertyToID("_SimpleNoiseAmount");

	private int _SimpleNoiseRemap { get; } = Shader.PropertyToID("_SimpleNoiseRemap");

	private int _SimplexNoiseScale { get; } = Shader.PropertyToID("_SimplexNoiseScale");

	private int _SimplexNoiseAnimation { get; } = Shader.PropertyToID("_SimplexNoiseAnimation");

	private int _SimplexNoiseAmount { get; } = Shader.PropertyToID("_SimplexNoiseAmount");

	private int _SimplexNoiseRemap { get; } = Shader.PropertyToID("_SimplexNoiseRemap");

	private int _VoronoiScale { get; } = Shader.PropertyToID("_VoronoiScale");

	private int _VoronoiNoiseAnimation { get; } = Shader.PropertyToID("_VoronoiNoiseAnimation");

	private int _VoronoiNoiseAmount { get; } = Shader.PropertyToID("_VoronoiNoiseAmount");

	private int _VoronoiNoiseRemap { get; } = Shader.PropertyToID("_VoronoiNoiseRemap");

	private int _CombinedNoiseRemap { get; } = Shader.PropertyToID("_CombinedNoiseRemap");

	private int _SurfaceDepthFade { get; } = Shader.PropertyToID("_SurfaceDepthFade");

	private int _CameraDepthFadeRange { get; } = Shader.PropertyToID("_CameraDepthFadeRange");

	private int _CameraDepthFadeOffset { get; } = Shader.PropertyToID("_CameraDepthFadeOffset");

	private int _TimeSwitch { get; } = Shader.PropertyToID("_TimeSwitch");

	private int _FadeMinIntensity { get; } = Shader.PropertyToID("_FadeMinIntensity");

	public override Mesh GetDefaultMesh()
	{
		return null;
	}

	public override Shader GetDefaultShader(int litType = 0)
	{
		return null;
	}

	public override Vector4 GetPos(Bounds bound)
	{
		Vector3 pointInBounds = Math.GetPointInBounds(bound);
		float w = UnityEngine.Random.Range(startSize.x, startSize.y);
		return new Vector4(pointInBounds.x, pointInBounds.y, pointInBounds.z, w);
	}

	public override float GetLifetime()
	{
		return 1f;
	}

	public override void UpdateProperty(Material mat)
	{
		mat.SetColor(_Albedo, albedo);
		mat.SetVector(_Tiles, new Vector4(0f, 0f, 0f, windStrength));
		mat.SetFloat(_SimpleNoiseScale, simpleNoiseScale);
		mat.SetVector(_SimpleNoiseAnimation, simpleNoiseAnimation);
		mat.SetFloat(_SimpleNoiseAmount, simpleNoiseAmount);
		mat.SetFloat(_SimpleNoiseRemap, simpleNoiseRemap);
		mat.SetFloat(_SimplexNoiseScale, simpleXNoiseScale);
		mat.SetVector(_SimplexNoiseAnimation, simpleXNoiseAnimation);
		mat.SetFloat(_SimplexNoiseAmount, simpleXNoiseAmount);
		mat.SetFloat(_SimplexNoiseRemap, simpleXNoiseRemap);
		mat.SetFloat(_VoronoiScale, voronoiScale);
		mat.SetVector(_VoronoiNoiseAnimation, voronoiNoiseAnimation);
		mat.SetFloat(_VoronoiNoiseAmount, voronoiNoiseAmount);
		mat.SetFloat(_VoronoiNoiseRemap, voronoiNoiseRemap);
		mat.SetFloat(_CombinedNoiseRemap, combinedNoiseRemap);
		mat.SetFloat(_SurfaceDepthFade, surfaceDepthFade);
		mat.SetFloat(_CameraDepthFadeRange, cameraDepthFadeRange);
		mat.SetFloat(_CameraDepthFadeOffset, cameraDepthFadeOffset);
		mat.SetFloat(_TimeSwitch, (float)timeSwitchType);
		mat.SetFloat(_FadeMinIntensity, fadeMinIntensity);
		if (timeSwitchType == TimeSwitchType.Off)
		{
			mat.DisableKeyword("_TIME_SWITCH");
			mat.DisableKeyword("_TIME_SWITCH_FADE");
		}
		else if (timeSwitchType == TimeSwitchType.GroupOnOff)
		{
			mat.EnableKeyword("_TIME_SWITCH");
			mat.DisableKeyword("_TIME_SWITCH_FADE");
		}
		else if (timeSwitchType == TimeSwitchType.FadeOnOff)
		{
			mat.DisableKeyword("_TIME_SWITCH");
			mat.EnableKeyword("_TIME_SWITCH_FADE");
		}
	}

	public override void UpdateTimeProperty(Material mat, float time)
	{
		if (useAnimTime)
		{
			mat.SetColor(_Albedo, albedoCurve.Evaluate(time));
		}
	}
}
