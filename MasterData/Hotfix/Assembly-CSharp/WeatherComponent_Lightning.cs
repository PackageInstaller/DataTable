using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeatherComponent_Lightning : MonoBehaviour
{
	private WeatherMgr m_WeatherMgr;

	private Transform m_EffectRoot;

	public LineRenderer LightningBoltPrafab;

	public Transform EndingPointPrafab;

	public int LightningGenerationMinDistance = 130;

	public int LightningGenerationMaxDistance = 260;

	public int LightningGenerationY = 100;

	public int LightningGenerationXRange = 100;

	public int LightningGenerationZRange = 100;

	private LineRenderer LightningBolt;

	private List<Vector3> LightningPoints = new List<Vector3>();

	[HideInInspector]
	public bool AnimateLight;

	private float LightningLightIntensity;

	public Light LightningLightSource;

	public float LightningWidthFactor = 3f;

	public float LightningCurveMultipler = 1.45f;

	public AnimationCurve LightningCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	public float m_FlashSeconds = 0.5f;

	[Header("插值闪电光源方向?")]
	public bool m_LerpLightRotation = true;

	private Transform StartingPoint;

	private Transform EndingPoint;

	[HideInInspector]
	public int m_Segments = 45;

	[HideInInspector]
	public float Speed = 0.032f;

	[HideInInspector]
	public float Scale = 2f;

	[HideInInspector]
	public Transform PlayerTransform;

	[HideInInspector]
	public int BoltIntensity = 10;

	[HideInInspector]
	public float LightningSpeed = 0.1f;

	[HideInInspector]
	public float StaticIntensity = 0.05f;

	private Coroutine LightningCoroutine;

	private float m_FlashTimer;

	private float m_GenerateTimer;

	private float m_WidthTimer;

	private Material m_LightningMaterial;

	private Color m_LightningColor;

	private Color m_InitLightSourceColor;

	private Color m_ActiveLightColor;

	private Vector3 m_InitLightSourceEuler;

	private Vector3 m_ActiveLightEulerAngle;

	private float m_ActiveLightIntensity;

	private float m_MaxLightIntensity;

	private float PointIndex;

	private Vector3 m_LightningCurve;

	private bool Generated;

	private float LightningTime;

	private Perlin noise;

	private float CurrentIndex;

	private Vector3 Final;

	private void Awake()
	{
		LightningBolt = Object.Instantiate(LightningBoltPrafab, Vector3.zero, Quaternion.identity);
		LightningBolt.transform.SetParent(transform);
		LightningBolt.transform.localPosition = Vector3.zero;
		LightningBolt.name = "Lightning Renderer";
		EndingPoint = Object.Instantiate(EndingPointPrafab, Vector3.zero, Quaternion.identity);
		EndingPoint.transform.SetParent(transform);
		EndingPoint.name = "Lightning End Point";
		StartingPoint = new GameObject().transform;
		StartingPoint.transform.position = Vector3.zero;
		StartingPoint.SetParent(transform);
		StartingPoint.name = "Lightning Start Point";
		m_Segments = 20;
		LightningBolt.positionCount = m_Segments;
		PointIndex = 1f / (float)m_Segments;
		for (int i = 0; i < LightningBolt.positionCount; i++)
		{
			LightningPoints.Add(transform.position);
		}
		LightningBolt.enabled = false;
		m_LightningMaterial = LightningBolt.material;
		m_LightningMaterial.SetColor("_TintColor", LightningLightSource.color);
		m_LightningColor = m_LightningMaterial.GetColor("_TintColor");
		m_InitLightSourceColor = LightningLightSource.color;
		EndingPoint.gameObject.SetActive(value: false);
	}

	public void Init(WeatherMgr weatherMgr)
	{
		m_WeatherMgr = weatherMgr;
		PlayerTransform = m_WeatherMgr.GetMainCamera().transform;
		if (Application.isPlaying)
		{
			Vector3 vector = new Vector3(PlayerTransform.position.x, PlayerTransform.position.y, PlayerTransform.position.z) + new Vector3(Random.insideUnitSphere.x, 0f, Random.insideUnitSphere.z) * LightningGenerationMaxDistance;
			StartingPoint.position = vector + LightningGenerationY * Vector3.up;
			EndingPoint.position = vector;
		}
	}

	private void GeneratePoints()
	{
		m_GenerateTimer += Time.deltaTime;
		if (noise == null)
		{
			noise = new Perlin();
		}
		float x = Time.time * -0.01f;
		m_LightningMaterial.SetTextureOffset("_MainTex", new Vector2(x, 0f));
		float num = Time.time * 1f;
		float num2 = Time.time * 1f;
		float num3 = Time.time * 1f;
		if (!(m_GenerateTimer <= 1f))
		{
			return;
		}
		for (int i = 0; i < LightningBolt.positionCount; i++)
		{
			Vector3 vector = Vector3.Lerp(StartingPoint.position, EndingPoint.position, (float)i * PointIndex);
			Vector3 b = Vector3.Lerp(StartingPoint.position, EndingPoint.position, (float)i * PointIndex);
			Vector3 vector2 = new Vector3(noise.Noise(num + vector.x, num + vector.y, num + vector.z), noise.Noise(num2 + vector.x, num2 + vector.y, num2 + vector.z), noise.Noise(num3 + vector.x, num3 + vector.y, num3 + vector.z));
			int num4 = 8;
			vector += vector2 * num4;
			if (CurrentIndex % 5f == 0f)
			{
				m_LightningCurve = new Vector3(Random.Range(-4f, 4f), 0f, Random.Range(-4f, 4f)) + m_LightningCurve;
			}
			if (i <= 1)
			{
				Final = Vector3.Lerp(vector + m_LightningCurve * i, b, (float)i * PointIndex);
			}
			else
			{
				Final = Vector3.Lerp(vector + m_LightningCurve * i, b, (float)i * PointIndex);
			}
			LightningPoints.set_Item(i, Vector3.Lerp(Final, EndingPoint.position, (float)i * PointIndex));
			if (i == LightningBolt.positionCount - 1)
			{
				m_GenerateTimer = 2f;
			}
			LightningBolt.SetPosition(i, LightningPoints.get_Item(i));
			CurrentIndex++;
		}
	}

	private void Update()
	{
		if (!AnimateLight)
		{
			return;
		}
		LightningTime += Time.deltaTime * LightningCurveMultipler;
		float num = LightningCurve.Evaluate(LightningTime) * LightningLightIntensity;
		LightningLightSource.intensity = num;
		if (num > m_MaxLightIntensity)
		{
			m_MaxLightIntensity = num;
		}
		m_WeatherMgr.SetLightningCloud(num, LightningLightSource.color);
		if (m_MaxLightIntensity > num + 0.001f)
		{
			float num2 = m_MaxLightIntensity - num;
			float num3 = m_MaxLightIntensity - m_ActiveLightIntensity;
			float t = num2 / num3;
			LightningLightSource.color = Color.Lerp(m_InitLightSourceColor, m_ActiveLightColor, t);
			if (m_LerpLightRotation)
			{
				Vector3 euler = Vector3.Lerp(m_InitLightSourceEuler, m_ActiveLightEulerAngle, t);
				LightningLightSource.transform.rotation = Quaternion.Euler(euler);
			}
		}
		LightningLightSource.enabled = LightningLightSource.intensity > 0f;
		if (LightningTime >= 1f)
		{
			LightningTime = 0f;
			AnimateLight = false;
			LightningLightSource.intensity = 0f;
			m_WeatherMgr.ResetLightningCloud();
		}
	}

	public void GenerateLightning(float lightningIntensity)
	{
		Generated = true;
		Speed = LightningSpeed;
		Scale = BoltIntensity;
		LightningLightSource.color = m_InitLightSourceColor;
		Light activeLight = m_WeatherMgr.GetActiveLight();
		if (activeLight != null)
		{
			m_ActiveLightColor = activeLight.color;
			m_ActiveLightIntensity = activeLight.intensity;
			m_ActiveLightEulerAngle = activeLight.transform.eulerAngles;
			LightningLightSource.transform.rotation = activeLight.transform.rotation;
		}
		LightningLightIntensity = lightningIntensity;
		if (LightningCoroutine != null)
		{
			StopCoroutine(LightningCoroutine);
		}
		LightningCoroutine = StartCoroutine(DrawLightning());
	}

	private IEnumerator DrawLightning()
	{
		AnimateLight = true;
		LightningBolt.enabled = true;
		LightningBolt.widthMultiplier = 0f;
		CurrentIndex = 0f;
		m_GenerateTimer = 0.2f;
		m_LightningCurve = new Vector3(Random.Range(-10, 10), 0f, Random.Range(-10, 10));
		while (Generated)
		{
			m_FlashTimer += Time.deltaTime;
			GeneratePoints();
			LightningBolt.widthMultiplier = LightningWidthFactor;
			Color lightningColor = m_LightningColor;
			float intensity = LightningLightSource.intensity;
			lightningColor.a = Mathf.Lerp(1f, intensity / 1.75f, m_FlashTimer);
			m_LightningMaterial.SetColor("_TintColor", WeatherUtils.GetHDRColor(lightningColor, intensity * 0.5f));
			if (m_FlashTimer >= m_FlashSeconds)
			{
				m_WidthTimer += Time.deltaTime * 2f;
				Color lightningColor2 = m_LightningColor;
				lightningColor2.a = Mathf.Lerp(1f, 0f, m_WidthTimer);
				m_LightningMaterial.SetColor("_TintColor", WeatherUtils.GetHDRColor(lightningColor2, intensity * 0.5f));
				if (m_WidthTimer > 1f)
				{
					LightningBolt.widthMultiplier = 0f;
					Generated = false;
					m_WidthTimer = 0f;
				}
			}
			yield return null;
		}
		m_FlashTimer = 0f;
		LightningBolt.widthMultiplier = 0f;
		LightningBolt.enabled = false;
		Vector3 forward = PlayerTransform.transform.forward;
		float num = Random.Range(LightningGenerationMinDistance, LightningGenerationMaxDistance);
		Vector3 vector = new Vector3(PlayerTransform.position.x, PlayerTransform.position.y, PlayerTransform.position.z) + new Vector3(forward.x, 0f, forward.z) * num;
		Vector3 vector2 = 0.4f * new Vector3(Random.Range(-LightningGenerationXRange, LightningGenerationXRange), z: Random.Range(-LightningGenerationZRange, LightningGenerationZRange), y: Random.Range(0, LightningGenerationY));
		Vector3 vector3 = new Vector3(Random.Range(-LightningGenerationXRange, LightningGenerationXRange), 0f, Random.Range(-LightningGenerationZRange, LightningGenerationZRange));
		StartingPoint.position = vector + LightningGenerationY * Vector3.up + vector3;
		EndingPoint.position = vector + vector2;
		Color lightningColor3 = m_LightningColor;
		lightningColor3.a = Mathf.Lerp(1f, 0f, m_WidthTimer);
		m_LightningMaterial.SetColor("_TintColor", lightningColor3);
	}
}
