using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class MoonSetting : FunctionSetting
{
	public delegate void CallbackFunction(ref float angle, ref float verticalOffset, ref float timeAngle);

	[CustomEnum("月亮轨道参数来源", "Global：读取下方全局参数\\n WeatherCurve：读取天气主题曲线", new string[] { }, new string[] { })]
	public EMoonOrbitParameterMode orbitParameterMode;

	[SerializeField]
	public LightShadows shadow;

	[Header("Main Moon")]
	[SerializeField]
	[Range(0f, 360f)]
	[Tooltip("水平位置")]
	public float m_angle = 15f;

	[SerializeField]
	[Range(-1f, 1f)]
	[Tooltip("垂直位置偏移, 可以让月亮消失或常驻天空")]
	public float m_verticalOffset = -0.3f;

	[SerializeField]
	[Range(0f, 1f)]
	[Tooltip("轨道偏移，可以让月亮更早或者更晚的出现在天空")]
	public float m_orbitOffset = 0.015f;

	[SerializeField]
	[Range(-85f, 85f)]
	[Tooltip("轨道倾斜")]
	public float m_inclination = 35f;

	[NonSerialized]
	private float _weatherAngle = 15f;

	[NonSerialized]
	private float _weatherVerticalOffset = -0.3f;

	[NonSerialized]
	private float _weatherOrbitOffset = 0.015f;

	[NonSerialized]
	private float _weatherInclination = 35f;

	[NonSerialized]
	private bool _weatherOrbitParametersReady;

	[Tooltip("月亮旋转")]
	[SerializeField]
	[Range(-180f, 180f)]
	public float m_rotation;

	[Tooltip("月相, 圆缺")]
	[SerializeField]
	[Range(-1f, 1f)]
	public float m_phase;

	[Tooltip("限制光源角度")]
	public Vector2 angleLimit = new Vector2(35f, 145f);

	public Light light;

	[Tooltip("大于0时实际亮度会被限制在0.001以上，防止灯光消失")]
	public float lightIntensity;

	[Header("StarRing")]
	public bool showStarRing;

	[Tooltip("跟随月亮轨道，关闭后使用独立轨道参数")]
	public bool m_starRingFollowMoon = true;

	[Range(-85f, 85f)]
	[Tooltip("独立倾角（仅 followMoon 关闭时生效）")]
	public float m_starRingInclination;

	[Range(0f, 360f)]
	[Tooltip("独立水平角（仅 followMoon 关闭时生效）")]
	public float m_starRingAngle;

	[Range(0f, 1f)]
	public float m_starRingWidth = 0.01f;

	[Range(0f, 1f)]
	public float m_starRingShape;

	public Color m_starRingStarColor = Color.white;

	[Range(0f, 1f)]
	public float m_starRingStarGrayScale;

	[Range(0f, 1f)]
	public float m_starRingStarSize = 0.2f;

	[Range(0f, 50f)]
	public float m_starRingStarDensity = 1f;

	[Range(0f, 5f)]
	public float m_starRingStarBrightness = 1f;

	[Range(0f, 1f)]
	public float m_starRingStarBlinking;

	[Header("卫星")]
	public bool showSatellite;

	public Satellite satellite1;

	public Satellite satellite2;

	private readonly int _MoonAngle = Shader.PropertyToID("_MoonAngle");

	private readonly int _MoonPhase = Shader.PropertyToID("_MoonPhase");

	private readonly int _G_MoonDir = Shader.PropertyToID("_G_MoonDir");

	private readonly int _G_SunDir2 = Shader.PropertyToID("_G_SunDir2");

	private readonly int _MoonVector = Shader.PropertyToID("_MoonVector");

	private readonly int _MoonLightVector = Shader.PropertyToID("_MoonLightVector");

	private readonly int _ShowParam = Shader.PropertyToID("_ShowParam");

	private readonly int _StarRingParam = Shader.PropertyToID("_StarRingParam");

	private readonly int _StarRingSize = Shader.PropertyToID("_StarRingSize");

	private readonly int _StarRingDensity = Shader.PropertyToID("_StarRingDensity");

	private readonly int _StarRingBrightness = Shader.PropertyToID("_StarRingBrightness");

	private readonly int _StarRingBlinking = Shader.PropertyToID("_StarRingBlinking");

	private readonly int _StarRingGrayScale = Shader.PropertyToID("_StarRingGrayScale");

	private readonly int _StarRingColor = Shader.PropertyToID("_StarRingColor");

	private readonly int _Satellite1Dir = Shader.PropertyToID("_Satellite1Dir");

	private readonly int _Satellite1Color = Shader.PropertyToID("_Satellite1Color");

	private readonly int _Satellite2Dir = Shader.PropertyToID("_Satellite2Dir");

	private readonly int _Satellite2Color = Shader.PropertyToID("_Satellite2Color");

	private Vector3 _lastEulerAngles;

	public Vector3 eulerAngles { get; private set; }

	public float rotation => m_rotation;

	public event CallbackFunction calibration;

	public void SetWeatherOrbitParameters(float angle, float verticalOffset, float orbitOffset, float inclination)
	{
		_weatherAngle = angle;
		_weatherVerticalOffset = verticalOffset;
		_weatherOrbitOffset = orbitOffset;
		_weatherInclination = inclination;
		_weatherOrbitParametersReady = true;
	}

	private void EnsureComponents(GameObject controller)
	{
		if (light == null)
		{
			Transform transform = controller.transform.Find("Moon");
			if (transform == null)
			{
				GameObject gameObject = new GameObject("Moon");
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
	}

	private Vector3 GetMoonEularAngle(float itod, float moonAngle, float vOffset, float orbitOffset, float inclination, bool angleClamp = true, float speed = 1f)
	{
		Quaternion quaternion = Quaternion.Euler(0f - inclination, 0f, 0f);
		Vector3 vector = quaternion * Vector3.up;
		Vector3 vector2 = quaternion * Vector3.forward;
		Quaternion quaternion2 = Quaternion.AngleAxis(moonAngle, Vector3.up);
		Vector3 vector3 = quaternion2 * vector;
		Vector3 axis = quaternion2 * vector2;
		float num = itod * speed + orbitOffset * 2400f;
		float v;
		if (angleClamp)
		{
			v = MathUtils.MapRangeNoClamp(num, 0f, 2400f, 0f, 1f);
			v = MathUtils.Fraction(v) * 360f + 180f;
		}
		else
		{
			v = MathUtils.Fraction(num / 2400f) * 360f + 180f;
		}
		return MathUtils.RoatetFromXVector(MathUtils.RotateAroundAxis(vector3, v, axis) + new Vector3(0f, 0f - vOffset, 0f));
	}

	public override void Update(GameObject controller, WeatherTimes weatherTimes)
	{
		EnsureComponents(controller);
		if (orbitParameterMode == EMoonOrbitParameterMode.WeatherCurve && !_weatherOrbitParametersReady)
		{
			return;
		}
		_weatherOrbitParametersReady = false;
		float timeAngle = weatherTimes.internalTimeOfDay;
		bool flag = orbitParameterMode == EMoonOrbitParameterMode.WeatherCurve;
		float angle = (flag ? _weatherAngle : m_angle);
		float verticalOffset = (flag ? _weatherVerticalOffset : m_verticalOffset);
		calibration?.Invoke(ref angle, ref verticalOffset, ref timeAngle);
		float orbitOffset = (flag ? _weatherOrbitOffset : m_orbitOffset);
		float num = (flag ? _weatherInclination : m_inclination);
		eulerAngles = GetMoonEularAngle(timeAngle, angle, verticalOffset, orbitOffset, num, angleClamp: false);
		if (eulerAngles != _lastEulerAngles)
		{
			_lastEulerAngles = eulerAngles;
			Vector3 vector = Quaternion.Euler(eulerAngles) * Vector3.forward;
			Vector3 rotationXVector = GetRotationXVector(eulerAngles);
			Vector3 vector2 = LimitEulerAngle(eulerAngles, angleLimit);
			vector2.z = rotation;
			light.transform.eulerAngles = vector2;
			Shader.SetGlobalVector(_G_MoonDir, -vector);
			Shader.SetGlobalVector(_MoonVector, eulerAngles);
			Shader.SetGlobalVector(_MoonLightVector, rotationXVector);
			if (lightIntensity <= 0f || weatherTimes.isSun2Moon)
			{
				light.shadows = LightShadows.None;
				light.enabled = false;
			}
			else
			{
				light.enabled = true;
				light.shadows = shadow;
				RenderSettings.sun = light;
				UniversalRenderPipeline.Tod = false;
				if (vector.y < 0f)
				{
					Shader.SetGlobalVector(_G_SunDir2, -vector);
				}
			}
		}
		UpdateEffect(weatherTimes);
		Material skybox = RenderSettings.skybox;
		if (skybox != null)
		{
			Vector3 vector3 = Quaternion.Euler(GetMoonEularAngle(timeAngle, satellite1.angle, 0f, satellite1.orbitOffset, satellite1.inclination, angleClamp: false, satellite1.speed)) * Vector3.forward;
			Vector3 vector4 = Quaternion.Euler(GetMoonEularAngle(timeAngle, satellite2.angle, 0f, satellite2.orbitOffset, satellite2.inclination, angleClamp: false, satellite2.speed)) * Vector3.forward;
			skybox.SetVector(_Satellite1Dir, new Vector4(0f - vector3.x, 0f - vector3.y, 0f - vector3.z, satellite1.size));
			skybox.SetVector(_Satellite2Dir, new Vector4(0f - vector4.x, 0f - vector4.y, 0f - vector4.z, satellite2.size));
			skybox.SetColor(_Satellite1Color, new Color(satellite1.color.r, satellite1.color.g, satellite1.color.b, satellite1.brightness));
			skybox.SetColor(_Satellite2Color, new Color(satellite2.color.r, satellite2.color.g, satellite2.color.b, satellite2.brightness));
			skybox.SetVector(_ShowParam, new Vector4(showStarRing ? 1 : 0, showSatellite ? 1 : 0, 0f, 0f));
			float x = (m_starRingFollowMoon ? num : m_starRingInclination);
			float y = (m_starRingFollowMoon ? angle : m_starRingAngle);
			skybox.SetVector(_StarRingParam, new Vector4(x, y, m_starRingWidth, m_starRingShape));
			skybox.SetFloat(_StarRingSize, m_starRingStarSize);
			skybox.SetFloat(_StarRingDensity, m_starRingStarDensity);
			skybox.SetFloat(_StarRingBrightness, m_starRingStarBrightness);
			skybox.SetFloat(_StarRingBlinking, m_starRingStarBlinking);
			skybox.SetFloat(_StarRingGrayScale, m_starRingStarGrayScale);
			skybox.SetColor(_StarRingColor, m_starRingStarColor);
		}
	}

	private void UpdateEffect(WeatherTimes weatherTimes)
	{
		Shader.SetGlobalFloat(_MoonAngle, m_rotation);
		Shader.SetGlobalFloat(_MoonPhase, m_phase * 2f);
		angleLimit.x = Mathf.Clamp(angleLimit.x, -180f, 180f);
		angleLimit.y = Mathf.Clamp(angleLimit.y, -180f, 180f);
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
