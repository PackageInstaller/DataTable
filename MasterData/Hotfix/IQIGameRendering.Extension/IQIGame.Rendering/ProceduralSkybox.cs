using Unity.Mathematics;
using UnityEngine;

namespace IQIGame.Rendering;

[ExecuteAlways]
[DisallowMultipleComponent]
public class ProceduralSkybox : MonoBehaviour
{
	public float loopTime = 6f;

	public Transform mainLight;

	[SerializeField]
	private ProceduralSkyboxData data;

	[SerializeField]
	private Material directSkyboxMaterial;

	private Material appliedDirectSkybox;

	private Material previousSkybox;

	public bool playOnAwake;

	public bool lightRotation = true;

	public Vector2 moonOffset;

	private const float SunReferenceDefaultDistance = 10f;

	private const float SunReferenceMinSqrDistance = 0.0001f;

	[SerializeField]
	private bool hasSunReferencePoint;

	[SerializeField]
	private Vector3 sunReferencePoint;

	[SerializeField]
	private bool hasSunOrbitState;

	[SerializeField]
	private Vector3 sunOrbitAxis = Vector3.right;

	[SerializeField]
	private Vector3 sunOrbitStartOffset = Vector3.forward;

	private CelLight light;

	private Material instancedMat;

	private Material instancedSourceMat;

	private const HideFlags InstancedMaterialHideFlags = HideFlags.DontSave;

	public bool UsesDirectSkyboxMaterial => directSkyboxMaterial != null;

	public Material DirectSkyboxMaterial
	{
		get
		{
			return directSkyboxMaterial;
		}
		set
		{
			if (!(directSkyboxMaterial == value))
			{
				directSkyboxMaterial = value;
				RefreshSkybox();
			}
		}
	}

	public bool HasSunReferencePoint => hasSunReferencePoint;

	public Vector3 SunReferencePoint => GetSunReferencePoint(OrbitTime01 * 360f);

	public Vector3 SunReferenceOffset
	{
		get
		{
			if (!(mainLight != null))
			{
				return sunReferencePoint;
			}
			return SunReferencePoint - mainLight.position;
		}
	}

	private CelLight Light
	{
		get
		{
			if (light == null)
			{
				light = mainLight?.GetComponent<CelLight>();
			}
			return light;
		}
	}

	public Material SkyboxMaterial
	{
		get
		{
			if (UsesDirectSkyboxMaterial)
			{
				return directSkyboxMaterial;
			}
			if (data == null)
			{
				return null;
			}
			if (!Enabled)
			{
				return data.side6Material;
			}
			if (data.proceduralMaterial == null)
			{
				return null;
			}
			if (instancedMat == null || instancedSourceMat != data.proceduralMaterial)
			{
				GameRender.DestroyUnityObject(instancedMat);
				instancedSourceMat = data.proceduralMaterial;
				instancedMat = new Material(data.proceduralMaterial)
				{
					name = data.proceduralMaterial.name + " (ProceduralSkybox Instance)",
					hideFlags = HideFlags.DontSave
				};
			}
			return instancedMat;
		}
	}

	public bool Enabled
	{
		get
		{
			if (!UsesDirectSkyboxMaterial && GameRenderLOD.Instance.GetState(GameRender.FeatureStateType.ProceduralSkyBox))
			{
				return data != null;
			}
			return false;
		}
	}

	public bool IsActive
	{
		get
		{
			if (Enabled && data != null && data.proceduralMaterial != null)
			{
				return mainLight != null;
			}
			return false;
		}
	}

	public float Time01 { get; private set; }

	public float OrbitTime01 { get; private set; }

	private bool IsNight => Time01 > 0.5f;

	private float DayTime01
	{
		get
		{
			if (!(NightTime01 > 0.2f))
			{
				return math.clamp(Time01 * 2f, 0f, 1f);
			}
			return 0f;
		}
	}

	private float NightTime01
	{
		get
		{
			if (!IsNight)
			{
				return 0f;
			}
			return math.saturate(Time01 * 2f - 1f);
		}
	}

	public string Time01Str => Time01.ToString("F2");

	public string DayTime01Str => DayTime01.ToString("F2");

	public string NightTime01Str => NightTime01.ToString("F2");

	private Color SunColor => data.sunColor.Evaluate(DayTime01);

	private Color MoonColor => data.moonColor.Evaluate(NightTime01);

	private Color SkyColor
	{
		get
		{
			if (!IsNight)
			{
				return data.daySkyColor.Evaluate(DayTime01);
			}
			return data.nightSkyColor.Evaluate(NightTime01);
		}
	}

	private Color SkyLineColor
	{
		get
		{
			if (!IsNight)
			{
				return data.daySkyLineColor.Evaluate(DayTime01);
			}
			return data.nightSkyLineColor.Evaluate(NightTime01);
		}
	}

	private Color SunMieColor => data.sunMieColor.Evaluate(DayTime01);

	private Color MoonMieColor => data.moonMieColor.Evaluate(NightTime01);

	private Color CloudDarkColor => data.cloudDarkColor.Evaluate(Time01);

	private Color CloudBrightColor => data.cloudBrightColor.Evaluate(Time01);

	private Color DirectionalLightColor => data.lightColor.Evaluate(Time01);

	private Color FogColor => data.fogColor.Evaluate(Time01);

	public ProceduralSkyboxData GetSourceData()
	{
		return data;
	}

	public void SetSourceData(ProceduralSkyboxData d)
	{
		if (!(data == d))
		{
			data = d;
			RefreshSkybox();
		}
	}

	private void OnEnable()
	{
		RefreshSkybox();
	}

	public void RefreshSkybox()
	{
		if (!isActiveAndEnabled)
		{
			return;
		}
		Weather.Instance.ClearProceduralSky(this);
		if (UsesDirectSkyboxMaterial)
		{
			ReleaseProceduralMaterial();
			if (appliedDirectSkybox == null || RenderSettings.skybox != appliedDirectSkybox)
			{
				previousSkybox = RenderSettings.skybox;
			}
			appliedDirectSkybox = directSkyboxMaterial;
			RenderSettings.skybox = appliedDirectSkybox;
			return;
		}
		ReleaseDirectSkybox();
		if (data != null)
		{
			Weather.Instance.SetProceduralSky(this);
		}
		else
		{
			ReleaseProceduralMaterial();
		}
		if (playOnAwake)
		{
			CaptureSunOrbitState();
			InnerSetTimeHour24(loopTime);
		}
	}

	private void OnDisable()
	{
		light = null;
		Weather.Instance.ClearProceduralSky(this);
		ReleaseDirectSkybox();
		ReleaseProceduralMaterial();
	}

	private void ReleaseDirectSkybox()
	{
		if (appliedDirectSkybox != null && RenderSettings.skybox == appliedDirectSkybox)
		{
			RenderSettings.skybox = ((previousSkybox != null) ? previousSkybox : null);
		}
		appliedDirectSkybox = null;
		previousSkybox = null;
	}

	private void ReleaseProceduralMaterial()
	{
		if (instancedMat != null && RenderSettings.skybox == instancedMat)
		{
			RenderSettings.skybox = null;
		}
		GameRender.DestroyUnityObject(instancedMat);
		instancedMat = null;
		instancedSourceMat = null;
	}

	public void SetLightAngle(Vector3 euler)
	{
		if (mainLight != null)
		{
			mainLight.eulerAngles = euler;
		}
	}

	public void ResetSunReferencePoint()
	{
		hasSunReferencePoint = false;
		hasSunOrbitState = false;
	}

	public void EnsureSunReferencePoint()
	{
		if (!hasSunReferencePoint && !(mainLight == null))
		{
			Vector3 vector = mainLight.forward * 10f;
			Vector3 normalized = vector.normalized;
			sunOrbitAxis = GetSunOrbitAxis(normalized);
			sunOrbitStartOffset = Quaternion.AngleAxis((0f - GetOrbitTime01(loopTime)) * 360f, sunOrbitAxis) * vector;
			sunReferencePoint = mainLight.position + sunOrbitStartOffset;
			hasSunReferencePoint = true;
			hasSunOrbitState = true;
		}
	}

	public void SetSunReferencePoint(Vector3 position)
	{
		if (mainLight == null)
		{
			sunReferencePoint = position;
			hasSunReferencePoint = true;
			hasSunOrbitState = false;
			return;
		}
		Vector3 vector = position - mainLight.position;
		if (vector.sqrMagnitude <= 0.0001f)
		{
			vector = mainLight.forward * 10f;
		}
		Vector3 normalized = vector.normalized;
		sunOrbitAxis = GetSunOrbitAxis(normalized);
		sunOrbitStartOffset = Quaternion.AngleAxis((0f - GetOrbitTime01(loopTime)) * 360f, sunOrbitAxis) * vector;
		sunReferencePoint = mainLight.position + sunOrbitStartOffset;
		hasSunReferencePoint = true;
		hasSunOrbitState = true;
		LookAtReferencePoint(position);
	}

	public void SetSunReferenceOffset(Vector3 offset)
	{
		if (mainLight == null)
		{
			SetSunReferencePoint(offset);
		}
		else
		{
			SetSunReferencePoint(mainLight.position + offset);
		}
	}

	public void CaptureSunOrbitState()
	{
		if (mainLight == null)
		{
			return;
		}
		EnsureSunReferencePoint();
		if (!hasSunOrbitState)
		{
			Vector3 vector = sunReferencePoint - mainLight.position;
			if (vector.sqrMagnitude <= 0.0001f)
			{
				vector = mainLight.forward * 10f;
			}
			sunOrbitStartOffset = vector;
			sunOrbitAxis = GetSunOrbitAxis(vector.normalized);
			hasSunOrbitState = true;
		}
	}

	private void SetLightByReferencePoint(float angle)
	{
		if (!(mainLight == null))
		{
			EnsureSunReferencePoint();
			if (!hasSunOrbitState)
			{
				CaptureSunOrbitState();
			}
			LookAtReferencePoint(GetSunReferencePoint(angle));
		}
	}

	private Vector3 GetSunReferencePoint(float angle)
	{
		if (mainLight == null)
		{
			return sunReferencePoint;
		}
		if (!hasSunReferencePoint)
		{
			return mainLight.position + mainLight.forward * 10f;
		}
		Vector3 vector = Quaternion.AngleAxis(angle, sunOrbitAxis) * sunOrbitStartOffset;
		return mainLight.position + vector;
	}

	private Vector3 GetSunOrbitAxis(Vector3 direction)
	{
		Vector3 vector = (hasSunOrbitState ? sunOrbitAxis : mainLight.right);
		vector = Vector3.ProjectOnPlane(vector, direction);
		if (vector.sqrMagnitude <= 0.0001f)
		{
			vector = Vector3.ProjectOnPlane(mainLight.right, direction);
		}
		if (vector.sqrMagnitude <= 0.0001f)
		{
			vector = Vector3.ProjectOnPlane(mainLight.up, direction);
		}
		if (vector.sqrMagnitude <= 0.0001f)
		{
			vector = Vector3.Cross(direction, Vector3.up);
		}
		if (vector.sqrMagnitude <= 0.0001f)
		{
			vector = Vector3.Cross(direction, Vector3.forward);
		}
		vector.Normalize();
		return vector;
	}

	private void LookAtReferencePoint(Vector3 targetPoint)
	{
		Vector3 vector = targetPoint - mainLight.position;
		if (!(vector.sqrMagnitude <= 0.0001f))
		{
			vector.Normalize();
			Vector3 upwards = Vector3.Cross(vector, sunOrbitAxis);
			if (upwards.sqrMagnitude <= 0.0001f)
			{
				upwards = Vector3.up;
			}
			mainLight.rotation = Quaternion.LookRotation(vector, upwards);
		}
	}

	public void ApplySkyTime()
	{
		if (IsActive)
		{
			if (lightRotation)
			{
				SetLightByReferencePoint(OrbitTime01 * 360f);
			}
			if (Light != null)
			{
				Light.directionalColor = DirectionalLightColor;
			}
			Material skyboxMaterial = SkyboxMaterial;
			skyboxMaterial.SetVector(GameRender.ShaderKeywords.CameraForward, Weather.Instance.CameraForward);
			skyboxMaterial.SetFloat(GameRender.ShaderKeywords.DayTime, Time01);
			skyboxMaterial.SetColor(GameRender.ShaderKeywords.SkySunColor, SunColor);
			skyboxMaterial.SetColor(GameRender.ShaderKeywords.SkyMoonColor, MoonColor);
			skyboxMaterial.SetColor(GameRender.ShaderKeywords.SkyColor, SkyColor);
			skyboxMaterial.SetColor(GameRender.ShaderKeywords.SkyLineColor, SkyLineColor);
			skyboxMaterial.SetColor(GameRender.ShaderKeywords.SunMieColor, SunMieColor);
			skyboxMaterial.SetColor(GameRender.ShaderKeywords.MoonMieColor, MoonMieColor);
			skyboxMaterial.SetColor(GameRender.ShaderKeywords.CloudDarkColor, CloudDarkColor);
			skyboxMaterial.SetColor(GameRender.ShaderKeywords.CloudBrightColor, CloudBrightColor);
			Shader.SetGlobalColor(GameRender.ShaderKeywords.SkyFogColor, FogColor);
			skyboxMaterial.SetVector(GameRender.ShaderKeywords.SkyMoonOffset, moonOffset);
		}
	}

	public void SyncSkyboxMaterialInstance()
	{
		if (!Enabled || data == null || data.proceduralMaterial == null)
		{
			return;
		}
		Material skyboxMaterial = SkyboxMaterial;
		if (!(skyboxMaterial == null) && !(skyboxMaterial == data.proceduralMaterial))
		{
			if (skyboxMaterial.shader != data.proceduralMaterial.shader)
			{
				skyboxMaterial.shader = data.proceduralMaterial.shader;
			}
			skyboxMaterial.CopyPropertiesFromMaterial(data.proceduralMaterial);
			skyboxMaterial.name = data.proceduralMaterial.name + " (ProceduralSkybox Instance)";
			skyboxMaterial.hideFlags = HideFlags.DontSave;
			if (Enabled)
			{
				RenderSettings.skybox = skyboxMaterial;
			}
			ApplySkyTime();
		}
	}

	public void SetTimeHour24(int hour)
	{
		if (!UsesDirectSkyboxMaterial)
		{
			CaptureSunOrbitState();
			InnerSetTimeHour24(hour);
		}
	}

	private void InnerSetTimeHour24(float hour)
	{
		OrbitTime01 = GetOrbitTime01(hour);
		float time = math.frac((hour - 6f) / 24f);
		Time01 = time;
		ApplySkyTime();
	}

	private static float GetOrbitTime01(float hour)
	{
		return math.frac(hour / 24f);
	}

	public int GetTimeHour()
	{
		return Mathf.FloorToInt(6f + Time01 * 24f) % 24;
	}
}
