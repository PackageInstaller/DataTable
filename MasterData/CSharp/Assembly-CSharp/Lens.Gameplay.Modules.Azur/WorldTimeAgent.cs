using Lens.Framework;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Modules.Azur;

public class WorldTimeAgent : IClass
{
	protected float m_TimeOfDayCoeff;

	protected int m_NowDayDisplay;

	protected int m_NowHourDisplay;

	private float m_TimeOfDayTickFactorCoeff;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public EWorldTimeType WorldTimeType { get; set; }

	public float m_TimeOfDay { get; protected set; }

	public bool TimeSkipFlag { get; private set; }

	protected float m_TimeOfDayTickFactor { get; private set; } = 1f;

	public float TimeOfDay => m_TimeOfDay;

	public virtual void SetTimeOfDayTickFactor(float tickFactor)
	{
		m_TimeOfDayTickFactor = tickFactor * TimeDefine.WEATHER_SECOND_RATE;
		m_TimeOfDayTickFactorCoeff = m_TimeOfDayTickFactor * 36f;
	}

	public virtual void OnReset()
	{
		TimeSkipFlag = false;
		m_TimeOfDay = 0f;
		m_TimeOfDayCoeff = 0f;
		m_NowDayDisplay = 0;
		m_NowHourDisplay = 0;
		m_TimeOfDayTickFactor = 1f;
	}

	public void ClearTimeSkipFlag()
	{
		TimeSkipFlag = false;
	}

	public virtual void Tick(float deltaTime)
	{
		m_TimeOfDayCoeff += m_TimeOfDayTickFactorCoeff * deltaTime;
		m_TimeOfDay = m_TimeOfDayCoeff / 36f;
		RefreshHourAndDay();
	}

	public virtual void SetTimeOfDay(float timeOfDay)
	{
		m_TimeOfDay = timeOfDay;
		m_TimeOfDayCoeff = m_TimeOfDay * 36f;
		RefreshHourAndDay();
		TimeSkipFlag = true;
	}

	public void RefreshHourAndDay()
	{
		float dAY_TIME_MAX = TimeDefine.DAY_TIME_MAX;
		int num = Mathf.FloorToInt(m_TimeOfDay / dAY_TIME_MAX);
		m_TimeOfDay -= (float)num * dAY_TIME_MAX;
		m_NowDayDisplay += num;
		if (m_TimeOfDay < 0f)
		{
			m_TimeOfDay += dAY_TIME_MAX;
			m_NowDayDisplay--;
		}
		m_TimeOfDayCoeff = m_TimeOfDay * 36f;
		m_NowHourDisplay = Mathf.FloorToInt(m_TimeOfDay / 100f);
	}

	public virtual float GetDisplayTimeOfDay()
	{
		return m_TimeOfDay;
	}

	public virtual bool GetWeatherTimeOfDay(out float _timeOfDay)
	{
		_timeOfDay = m_TimeOfDay;
		return true;
	}

	public int GetHour()
	{
		return m_NowHourDisplay;
	}

	public int GetDay()
	{
		return m_NowDayDisplay;
	}

	public ETimePeriod GetTimePeriod()
	{
		return WorldTimeUtil.FromTimeOfDay(m_TimeOfDay);
	}
}
