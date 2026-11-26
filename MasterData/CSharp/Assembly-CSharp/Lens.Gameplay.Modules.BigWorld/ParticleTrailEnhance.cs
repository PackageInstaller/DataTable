using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[ExecuteInEditMode]
public class ParticleTrailEnhance : MonoBehaviour
{
	public TrailRenderer trailRenderer;

	public float lifeTime = 1f;

	[Space(20f)]
	public bool lifeTimeCurveActive;

	public AnimationCurve lifeTimeCurve;

	[Space(20f)]
	public bool widthCurveActive;

	public AnimationCurve widthCurve;

	public AnimationCurve adjustWidthCurve;

	[Space(20f)]
	public bool gradientColorActive;

	public Gradient gradientColor;

	public Gradient multiGradientColor;

	public bool dieGradient;

	public float dieTime;

	public Gradient dieGradientColor;

	private float m_currentLifeTime;

	private Gradient m_currentGradientColor;

	private Gradient m_finalGradient;

	private GradientColorKey[] m_colorKeys;

	private GradientAlphaKey[] m_alphaKeys;

	private const int m_randomCount = 10;

	[Space(20f)]
	public float currentTime;

	private void Awake()
	{
		if (trailRenderer == null)
		{
			TryGetComponent<TrailRenderer>(out trailRenderer);
		}
		InitGradient();
	}

	private void Start()
	{
		ResetCurrentTime();
		m_currentLifeTime = lifeTime;
		m_currentGradientColor = multiGradientColor;
	}

	private void Update()
	{
		currentTime += Time.deltaTime;
		SetTimeByCurve();
		AdjustWidthByCurve();
		AdjustColorByGradient();
	}

	private void OnEnable()
	{
		ResetCurrentTime();
	}

	public void AdjustWidthByCurve()
	{
		if (!(trailRenderer == null) && widthCurveActive)
		{
			trailRenderer.widthCurve = widthCurve;
			trailRenderer.widthMultiplier = adjustWidthCurve.Evaluate(currentTime / lifeTime);
		}
	}

	public void AdjustColorByGradient()
	{
		if (!(trailRenderer == null) && gradientColorActive)
		{
			int num = Mathf.Min(8, 10);
			for (int i = 0; i < num; i++)
			{
				float time = (float)i * 1f / (float)(num - 1);
				Color color = gradientColor.Evaluate(time);
				Color color2 = m_currentGradientColor.Evaluate(currentTime / m_currentLifeTime);
				Color color3 = color * color2;
				m_colorKeys[i].time = time;
				m_alphaKeys[i].time = time;
				m_colorKeys[i].color = color3;
				m_alphaKeys[i].alpha = color.a * color2.a;
			}
			m_finalGradient.SetKeys(m_colorKeys, m_alphaKeys);
			trailRenderer.colorGradient = m_finalGradient;
		}
	}

	public void InitGradient()
	{
		m_finalGradient = new Gradient();
		int num = Mathf.Min(8, 10);
		m_colorKeys = new GradientColorKey[num];
		m_alphaKeys = new GradientAlphaKey[num];
	}

	public void UseNormalGradient()
	{
		m_currentLifeTime = lifeTime;
		m_currentGradientColor = multiGradientColor;
	}

	public void UseDieGradient()
	{
		if (dieGradient)
		{
			currentTime = 0f;
			m_currentLifeTime = dieTime;
			m_currentGradientColor = dieGradientColor;
		}
	}

	public void SetTimeByCurve()
	{
		if (!(trailRenderer == null) && lifeTimeCurveActive)
		{
			trailRenderer.time = lifeTimeCurve.Evaluate(currentTime / lifeTime);
		}
	}

	public void ResetCurrentTime()
	{
		currentTime = 0f;
	}
}
