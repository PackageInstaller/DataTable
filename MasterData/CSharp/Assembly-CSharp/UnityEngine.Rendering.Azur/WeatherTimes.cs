using System;

namespace UnityEngine.Rendering.Azur;

[Serializable]
public class WeatherTimes
{
	public delegate void CallbackFunction(ref float timeOfDay);

	private static readonly int DayNightValue = Shader.PropertyToID("_DayNightValue");

	private static readonly int InteriorDayNightValue = Shader.PropertyToID("_InteriorDayNightValue");

	[Tooltip("在 Weather 界面绘制时间线")]
	[SerializeField]
	public bool m_debug;

	[Tooltip("日出时间(太阳处于地平线)")]
	[SerializeField]
	[Range(0f, 1799f)]
	public float m_dawnTime = 600f;

	[Tooltip("日落时间(太阳处于地平线)")]
	[SerializeField]
	[Range(2f, 2300f)]
	public float m_duskTime = 1800f;

	private const float changeTime = 0.5f;

	private const float transitionTimeScale = 0.02f;

	public bool isSun2Moon { get; private set; }

	public bool isTimelineMode { get; private set; }

	public float internalTimeOfDay { get; private set; }

	public float timeOfDay { get; private set; }

	public float animTime { get; private set; }

	public event CallbackFunction calibration;

	public void Update(float tod, bool _normalized = false)
	{
		float dAY_TIME_MAX = TimeDefine.DAY_TIME_MAX;
		tod %= dAY_TIME_MAX;
		calibration?.Invoke(ref tod);
		internalTimeOfDay = tod;
		SetAnimTime(_normalized ? (tod / dAY_TIME_MAX) : (1f - Mathf.Abs(internalTimeOfDay - 1200f) / 1200f));
	}

	public void SetAnimTime(float time)
	{
		animTime = time;
		SetCharacterDayNightChangeValue();
		SetFakeInteriorDayNightChangeValue();
	}

	private void SetCharacterDayNightChangeValue()
	{
		float value = 1f;
		if (!isTimelineMode)
		{
			value = Mathf.Clamp01((1f - Mathf.Abs(internalTimeOfDay - 1200f) / 1200f - 0.48f) / 0.04f);
		}
		Shader.SetGlobalFloat(DayNightValue, value);
	}

	private void SetFakeInteriorDayNightChangeValue()
	{
		Shader.SetGlobalFloat(InteriorDayNightValue, 1f - animTime);
	}

	public void SetSun2Moon(bool value)
	{
		isSun2Moon = value;
	}

	public void SetTimelineMode(bool value)
	{
		isTimelineMode = value;
	}

	public void RemoveAllTimeHandlers()
	{
		calibration = null;
	}

	public bool GetDayOrNight()
	{
		if (internalTimeOfDay >= TimeDefine.DAY_TIME_DWAN)
		{
			return internalTimeOfDay <= TimeDefine.DAY_TIME_DUST;
		}
		return false;
	}
}
