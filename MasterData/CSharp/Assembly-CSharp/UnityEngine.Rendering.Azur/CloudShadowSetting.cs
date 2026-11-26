using System;
using UnityEngine.Serialization;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class CloudShadowSetting : FunctionSetting
{
	public bool isEnable;

	[DefaultReference("Assets/Arts/Scene/Common/Others/Weather/Texture/tex_CloudShadow__s0.png", typeof(Texture))]
	public Texture cloudShadowTexture;

	[FormerlySerializedAs("cloudShadowPositionScope")]
	public Vector2 cloudShadowRange = new Vector2(0f, 1f);

	public Vector2 cloudShadowSize = Vector2.one * 10f;

	public Vector2 cloudShadowSpeed = Vector2.one * 10f;

	[Range(0f, 360f)]
	public float cloudRotateAngle;

	[Header("Distance Fade")]
	public float fadeStartDistance = 80f;

	public float fadeEndDistance = 120f;

	private static readonly int propCloudShadowTex = Shader.PropertyToID("_CloudShadowTex");

	private static readonly int propCloudShadowCenter = Shader.PropertyToID("_CloudShadowCenter");

	private static readonly int propCloudShadowSize = Shader.PropertyToID("_CloudShadowSize");

	private static readonly int propCloudShadowSpeed = Shader.PropertyToID("_CloudShadowSpeed");

	private static readonly int propCloudShadowPositionScope = Shader.PropertyToID("_CloudShadowPositionScope");

	private static readonly int propCloudRotateAngle = Shader.PropertyToID("_CloudRotateAngle");

	private static readonly int propCloudShadowFadeDistance = Shader.PropertyToID("_CloudShadowFadeDistance");

	private static readonly string enableCloudShadow = "_ENABLE_CLOUD_SHADOW";

	public override void Update(GameObject obj, WeatherTimes weatherTimes)
	{
		if (isEnable)
		{
			Shader.SetGlobalTexture(propCloudShadowTex, cloudShadowTexture);
			Shader.SetGlobalVector(propCloudShadowSize, cloudShadowSize);
			Shader.SetGlobalVector(propCloudShadowSpeed, cloudShadowSpeed);
			Shader.SetGlobalVector(propCloudShadowPositionScope, cloudShadowRange);
			Shader.SetGlobalFloat(propCloudRotateAngle, cloudRotateAngle);
			Shader.SetGlobalVector(propCloudShadowFadeDistance, new Vector2(fadeStartDistance, fadeEndDistance));
			Shader.EnableKeyword(enableCloudShadow);
		}
		else
		{
			Shader.DisableKeyword(enableCloudShadow);
		}
	}

	public void Disable()
	{
		Shader.DisableKeyword(enableCloudShadow);
	}
}
