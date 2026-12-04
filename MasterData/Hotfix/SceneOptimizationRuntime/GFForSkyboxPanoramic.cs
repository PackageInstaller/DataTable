using UnityEngine;

[ExecuteInEditMode]
public class GFForSkyboxPanoramic : MonoBehaviour
{
	public enum MyEnum
	{
		None,
		Sun,
		Moon
	}

	public bool MeshRendererMode;

	[MinMaxSlider(-1f, 1f)]
	public Vector2 FogAngleFade = new Vector2(0f, 1f);

	public Color FogColor = new Color(0.5f, 0.5f, 0.5f, 1f);

	public Color _Tint = new Color(0.5f, 0.5f, 0.5f, 1f);

	[Range(0f, 8f)]
	public float _Exposure = 1f;

	[Range(-1f, 1f)]
	public float _Saturation;

	[Range(-1f, 1f)]
	public float _Contrast;

	[Range(0f, 1f)]
	public float _SunSize = 0.04f;

	[Range(0f, 1f)]
	public float _SunSharp = 0.04f;

	[Range(0f, 10f)]
	public float _SunSizeConvergence = 5f;

	[Range(0f, 360f)]
	public float _Rotation;

	public MyEnum SunOrMoon;

	public Light sunLight;

	private Transform sun;

	private Material material;

	private void SyncHeighFog()
	{
	}

	public float Remap(float value, float from1, float to1, float from2, float to2)
	{
		return (value - from1) / (to1 - from1) * (to2 - from2) + from2;
	}

	private void OnEnable()
	{
		SetMaterial();
		if (sun != null)
		{
			Shader.SetGlobalVector("_SunForward", sun.forward);
		}
	}

	private void OnDisable()
	{
		material = null;
	}

	private void SetSkyboxMaterial()
	{
		material = RenderSettings.skybox;
		if (!(material == null) && !(sunLight == null))
		{
			sun = sunLight.transform;
			Vector4 vector = -sun.localToWorldMatrix.GetColumn(2);
			Vector4 value = new Vector4(vector.x, vector.y, vector.z, 0f);
			material.SetVector("_sunPos", value);
			Vector4 value2 = sunLight.color.linear;
			value2 *= sunLight.intensity;
			value2.w = sunLight.intensity;
			material.SetVector("_sunColor", value2);
			material.SetColor("_CustomFog", FogColor);
			material.SetFloat("_FogMinAngleFade", FogAngleFade.x);
			material.SetFloat("_FogMaxAngleFade", FogAngleFade.y);
			material.SetColor("_Tint", _Tint);
			material.SetFloat("_Exposure", _Exposure);
			material.SetFloat("_Saturation", _Saturation);
			material.SetFloat("_Contrast", _Contrast);
			material.SetFloat("_Rotation", _Rotation);
			material.SetFloat("_SunSize", _SunSize);
			material.SetFloat("_SunSharp", _SunSharp);
			material.SetFloat("_SunSizeConvergence", _SunSizeConvergence);
			if (SunOrMoon == MyEnum.Sun)
			{
				material.EnableKeyword("_SUN");
				material.DisableKeyword("_MOON");
			}
			else if (SunOrMoon == MyEnum.Moon)
			{
				material.DisableKeyword("_SUN");
				material.EnableKeyword("_MOON");
			}
			else
			{
				material.DisableKeyword("_SUN");
				material.DisableKeyword("_MOON");
			}
		}
	}

	private void SetEffectboxMaterial()
	{
		MeshRenderer component = transform.GetComponent<MeshRenderer>();
		if (component != null && component.sharedMaterial != null)
		{
			material = component.sharedMaterial;
			material.SetColor("_CustomFog", FogColor);
			material.SetFloat("_FogMinAngleFade", FogAngleFade.x);
			material.SetFloat("_FogMaxAngleFade", FogAngleFade.y);
			material.SetColor("_Tint", _Tint);
		}
	}

	public void SetMaterial()
	{
		if (!MeshRendererMode)
		{
			SetSkyboxMaterial();
		}
		else
		{
			SetEffectboxMaterial();
		}
	}

	private void Start()
	{
		SetMaterial();
	}

	private void Update()
	{
	}
}
