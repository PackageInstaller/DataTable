using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class SunSetting : FunctionSetting
{
	public delegate void CallbackFunction(ref float angle, ref float verticalOffset, ref float timeAngle);

	public ELightScrMode SourceMode;

	[CustomEnum("太阳轨道参数来源", "Global：读取下方全局参数\\n WeatherCurve：读取天气主题曲线", new string[] { }, new string[] { })]
	public ESunOrbitParameterMode orbitParameterMode;

	[Tooltip("限制光源角度")]
	public Vector2 angleLimit = new Vector2(35f, 145f);

	[SerializeField]
	public LightShadows shadow;

	[SerializeField]
	[Range(0f, 360f)]
	[Tooltip("水平位置")]
	public float m_angle = 90f;

	[SerializeField]
	[Range(-1f, 1f)]
	[Tooltip("垂直位置偏移")]
	public float m_verticalOffset;

	[SerializeField]
	[Range(0f, 4f)]
	[Tooltip("将太阳向地平线拉近")]
	public float m_extendDawnAndDust = 4f;

	[SerializeField]
	[Range(-85f, 85f)]
	[Tooltip("轨道倾斜")]
	public float m_inclination;

	[NonSerialized]
	private float _weatherAngle = 90f;

	[NonSerialized]
	private float _weatherVerticalOffset;

	[NonSerialized]
	private float _weatherExtendDawnAndDust = 4f;

	[NonSerialized]
	private float _weatherInclination;

	[NonSerialized]
	private bool _weatherOrbitParametersReady;

	public Light light;

	[Tooltip("大于0时实际亮度会被限制在0.001以上，防止灯光消失")]
	public float lightIntensity;

	public LensFlareComponentSRP sunLensFlare;

	private readonly int _G_SunDir = Shader.PropertyToID("_G_SunDir");

	private readonly int _G_SunDir2 = Shader.PropertyToID("_G_SunDir2");

	private readonly int _SunLightVector = Shader.PropertyToID("_SunLightVector");

	private Vector3 _lastEulerAngles;

	public Vector3 eulerAngles { get; private set; }

	public event CallbackFunction calibration;

	public void SetWeatherOrbitParameters(float angle, float verticalOffset, float extendDawnAndDust, float inclination)
	{
		_weatherAngle = angle;
		_weatherVerticalOffset = verticalOffset;
		_weatherExtendDawnAndDust = extendDawnAndDust;
		_weatherInclination = inclination;
		_weatherOrbitParametersReady = true;
	}

	private void EnsureComponents(GameObject controller)
	{
		if (light == null)
		{
			Transform transform = controller.transform.Find("Sun");
			if (transform == null)
			{
				GameObject gameObject = new GameObject("Sun");
				gameObject.transform.SetParent(controller.transform);
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localRotation = Quaternion.identity;
				gameObject.transform.localScale = Vector3.one;
				light = gameObject.AddComponent<Light>();
			}
			else
			{
				light = transform.GetComponent<Light>();
			}
			light.type = LightType.Directional;
		}
		if (sunLensFlare == null && !light.transform.TryGetComponent<LensFlareComponentSRP>(out sunLensFlare))
		{
			GameObject gameObject2 = new GameObject("Sun_LensFlare");
			gameObject2.transform.SetParent(light.transform);
			gameObject2.transform.localPosition = Vector3.zero;
			gameObject2.transform.localRotation = Quaternion.identity;
			gameObject2.transform.localScale = Vector3.one;
			sunLensFlare = gameObject2.AddComponent<LensFlareComponentSRP>();
		}
	}

	public override void Update(GameObject controller, WeatherTimes weatherTimes)
	{
		EnsureComponents(controller);
		if (orbitParameterMode == ESunOrbitParameterMode.WeatherCurve && !_weatherOrbitParametersReady)
		{
			return;
		}
		_weatherOrbitParametersReady = false;
		float timeOfDay = weatherTimes.timeOfDay;
		float internalTimeOfDay = weatherTimes.internalTimeOfDay;
		switch (SourceMode)
		{
		case ELightScrMode.Legacy:
			weatherTimes.SetSun2Moon(value: false);
			break;
		case ELightScrMode.Sun2Moon:
			weatherTimes.SetSun2Moon(value: true);
			break;
		}
		bool flag = orbitParameterMode == ESunOrbitParameterMode.WeatherCurve;
		float angle = (flag ? _weatherAngle : m_angle);
		float verticalOffset = (flag ? _weatherVerticalOffset : m_verticalOffset);
		float timeAngle = MathUtils.MapRangeNoClamp(internalTimeOfDay, 0f, 2400f, 0f, 360f);
		calibration?.Invoke(ref angle, ref verticalOffset, ref timeAngle);
		float v = (flag ? _weatherExtendDawnAndDust : m_extendDawnAndDust);
		float x = (flag ? _weatherInclination : m_inclination);
		Vector3 rot = new Vector3(x, 0f, 0f);
		Vector3 vector = MathUtils.RotateVector(Vector3.up, rot);
		Vector3 vector2 = MathUtils.RotateVector(Vector3.forward, rot);
		Vector3 vector3 = MathUtils.RotateAroundAxis(vector, angle, Vector3.up);
		Vector3 axis = MathUtils.RotateAroundAxis(vector2, angle, Vector3.up);
		float a = MathUtils.MapRangeClamped(v, 0f, 5f, 1f, 0.03f);
		float f = Mathf.Abs(MathUtils.Fraction(timeOfDay / 1200f) - 0.5f) * 2f;
		f = Mathf.Clamp01(Mathf.Pow(f, 2f));
		Vector3 b = new Vector3(1f, Mathf.Lerp(a, 1f, f), 1f);
		Vector3 a2 = MathUtils.RotateAroundAxis(vector3, timeAngle, axis);
		a2 += new Vector3(0f, 0f - verticalOffset, 0f);
		a2 = Vector3.Scale(a2, b);
		a2 = MathUtils.RoatetFromXVector(a2);
		eulerAngles = a2;
		Vector3 vector4 = Quaternion.Euler(eulerAngles) * Vector3.forward;
		Shader.SetGlobalVector(_G_SunDir, -vector4);
		Vector3 rotationXVector = GetRotationXVector(eulerAngles);
		Shader.SetGlobalVector(_SunLightVector, rotationXVector);
		sunLensFlare.transform.forward = vector4;
		Vector3 vector5 = LimitEulerAngle(eulerAngles, angleLimit);
		light.transform.eulerAngles = vector5;
		if (lightIntensity <= 0f || weatherTimes.isSun2Moon)
		{
			light.shadows = LightShadows.None;
			light.enabled = false;
			return;
		}
		light.enabled = true;
		light.shadows = shadow;
		RenderSettings.sun = light;
		UniversalRenderPipeline.Tod = true;
		if (vector4.y < 0f)
		{
			Shader.SetGlobalVector(_G_SunDir2, -vector4);
		}
	}

	private Vector3 GetRotationXVector(Vector3 vec)
	{
		vec = MathF.PI / 180f * vec;
		float num = Mathf.Sin(vec.x);
		float num2 = Mathf.Cos(vec.x);
		float num3 = Mathf.Sin(vec.y);
		float num4 = Mathf.Cos(vec.y);
		float z = num2 * num4;
		float x = num2 * num3;
		float num5 = num;
		return new Vector3(x, 0f - num5, z);
	}

	private Vector3 LimitEulerAngle(Vector3 eularAngle, Vector2 limit)
	{
		Vector3 result = eularAngle;
		result.x = Mathf.Clamp(result.x, limit.x, limit.y);
		return result;
	}
}
