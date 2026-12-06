using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/Exponential Height Fog")]
public sealed class ExponentialHeightFog : VolumeComponent, IPostProcessComponent
{
	private struct FExponentialHeightFogSceneData
	{
		public float Height;

		public float Density;

		public float HeightFalloff;
	}

	[Tooltip("Enable linear fog.")]
	public BoolParameter LinearFogEnabled = new BoolParameter(value: true);

	[Tooltip("Linear fog color.")]
	public ColorParameter LinearFogColor = new ColorParameter(new Color(0.698f, 0.96f, 1f), hdr: false, showAlpha: false, showEyeDropper: true);

	[Tooltip("Linear fog start distance.")]
	public FloatParameter LinearFogStart = new FloatParameter(150f);

	[Tooltip("Linear fog end distance.")]
	public FloatParameter LinearFogEnd = new FloatParameter(600f);

	[Space(10f)]
	[Tooltip("Enable exponential height fog.")]
	public BoolParameter ExponentialHeightFogEnabled = new BoolParameter(value: true);

	[Tooltip("FogDensity.")]
	public ClampedFloatParameter FogDensity = new ClampedFloatParameter(0f, 0f, 1f);

	[Tooltip("FogHeightFalloff.")]
	public ClampedFloatParameter FogHeightFalloff = new ClampedFloatParameter(0f, 0.001f, 20f);

	[Tooltip("FogHeight.")]
	public ClampedFloatParameter FogHeight = new ClampedFloatParameter(10f, -100f, 100f);

	[Header("Second Fog data")]
	[Tooltip("SecondFogDensity.")]
	public ClampedFloatParameter SecondFogDensity = new ClampedFloatParameter(0f, 0f, 1f);

	[Tooltip("SecondFogHeightFalloff.")]
	public ClampedFloatParameter SecondFogHeightFalloff = new ClampedFloatParameter(0.2f, 0.001f, 2f);

	[Tooltip("FogHeightOffset.")]
	public ClampedFloatParameter FogHeightOffset = new ClampedFloatParameter(0f, 0f, 500f);

	[Space(10f)]
	[Tooltip("FogInScatteringColor.")]
	public ColorParameter FogInScatteringColor = new ColorParameter(new Color(0.447f, 0.638f, 1f), hdr: false, showAlpha: false, showEyeDropper: true);

	[Tooltip("FogMaxOpacity.")]
	public ClampedFloatParameter FogMaxOpacity = new ClampedFloatParameter(1f, 0f, 1f);

	[Tooltip("FogStartDistance.")]
	public ClampedFloatParameter FogStartDistance = new ClampedFloatParameter(0f, 0f, 50f);

	[Tooltip("FogCutoffDistance.")]
	public ClampedFloatParameter FogCutoffDistance = new ClampedFloatParameter(0f, 0f, 3000f);

	private const int NumFogs = 2;

	private const float MaxObserverHeightDifference = 65536f;

	private FExponentialHeightFogSceneData[] FogData = new FExponentialHeightFogSceneData[2];

	private float[] CollapsedFogParameter = new float[2];

	public static int _ExponentialHeightFogParametersIds = Shader.PropertyToID("_ExponentialHeightFogParameters");

	private Vector4[] _ExponentialHeightFogParameters = new Vector4[4];

	public bool IsActive()
	{
		if (active)
		{
			if (!LinearFogEnabled.value && !(FogDensity.value > 0f))
			{
				return SecondFogDensity.value > 0f;
			}
			return true;
		}
		return false;
	}

	public bool IsTileCompatible()
	{
		return false;
	}

	public void ReInitValue(CommandBuffer cmd)
	{
		_ExponentialHeightFogParameters[0] = Vector4.zero;
		_ExponentialHeightFogParameters[1] = Vector4.zero;
		_ExponentialHeightFogParameters[2] = Vector4.zero;
		_ExponentialHeightFogParameters[3] = Vector4.zero;
		cmd.SetGlobalVectorArray(_ExponentialHeightFogParametersIds, _ExponentialHeightFogParameters);
	}

	public void CaculateExponentialHeightFog(float CameraHeight, CommandBuffer cmd)
	{
		CameraHeight *= 100f;
		FogData[0].Height = FogHeight.value * 100f;
		FogData[1].Height = FogData[0].Height + FogHeightOffset.value * 100f;
		FogData[0].Density = FogDensity.value / 1000f;
		FogData[0].HeightFalloff = FogHeightFalloff.value / 1000f;
		FogData[1].Density = SecondFogDensity.value / 1000f;
		FogData[1].HeightFalloff = SecondFogHeightFalloff.value / 1000f;
		float num = float.MaxValue;
		for (int i = 0; i < 2; i++)
		{
			if (FogData[i].Density > 0f)
			{
				num = Mathf.Min(num, FogData[i].Height + 65536f);
			}
		}
		float num2 = Mathf.Min(CameraHeight, num);
		for (int j = 0; j < 2; j++)
		{
			float p = Mathf.Clamp((0f - FogData[j].HeightFalloff) * (num2 - FogData[j].Height), -125f, 126f);
			float num3 = Mathf.Pow(2f, p);
			CollapsedFogParameter[j] = FogData[j].Density * num3;
		}
		_ExponentialHeightFogParameters[0].x = CollapsedFogParameter[0];
		_ExponentialHeightFogParameters[0].y = FogData[0].HeightFalloff;
		_ExponentialHeightFogParameters[0].z = num;
		_ExponentialHeightFogParameters[0].w = FogStartDistance.value * 100f;
		_ExponentialHeightFogParameters[1].x = CollapsedFogParameter[1];
		_ExponentialHeightFogParameters[1].y = FogData[1].HeightFalloff;
		_ExponentialHeightFogParameters[1].z = FogData[1].Density;
		_ExponentialHeightFogParameters[1].w = FogData[1].Height;
		_ExponentialHeightFogParameters[2].x = FogData[0].Density;
		_ExponentialHeightFogParameters[2].y = FogData[0].Height;
		_ExponentialHeightFogParameters[2].z = 1f;
		_ExponentialHeightFogParameters[2].w = 0f;
		_ExponentialHeightFogParameters[3].x = FogInScatteringColor.value.linear.r;
		_ExponentialHeightFogParameters[3].y = FogInScatteringColor.value.linear.g;
		_ExponentialHeightFogParameters[3].z = FogInScatteringColor.value.linear.b;
		_ExponentialHeightFogParameters[3].w = 1f - FogMaxOpacity.value;
		cmd.SetGlobalVectorArray(_ExponentialHeightFogParametersIds, _ExponentialHeightFogParameters);
	}
}
