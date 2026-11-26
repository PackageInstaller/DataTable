using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class SkyLightGISetting : FunctionSetting
{
	[Tooltip("GI开关")]
	public bool giEnable;

	[Tooltip("太阳光GI强度")]
	public float directGiIntensity = 1.5f;

	[Tooltip("GI二次反弹强度")]
	public float indirectBounceIntensity = 1f;

	[Tooltip("自发光GI强度")]
	public float emissionBounceIntensity = 2f;

	[Tooltip("局部光源GI强度")]
	public float localLightIntensity = 2f;

	[Range(0f, 1f)]
	[Tooltip("天光遮蔽强度")]
	public float skyLightingVisibility = 0.2f;

	[Range(0f, 1f)]
	[Tooltip("天光混合gi的强度")]
	public float skyLightingBlendGI = 0.3f;

	[Range(0f, 1f)]
	[Tooltip("植被接受gi强度")]
	public float plantsGiIntensity = 0.6f;

	[Tooltip("skybox gi类型")]
	public SkyLightGiVolume.SkyLightSource skyLightSource;

	[Tooltip("自定义skybox")]
	public Cubemap customSkyBox;
}
