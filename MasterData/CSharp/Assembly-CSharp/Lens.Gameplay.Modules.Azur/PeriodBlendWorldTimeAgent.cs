using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Modules.Azur;

public class PeriodBlendWorldTimeAgent : WorldTimeAgent
{
	private static List<float> kTimeOfDayPeroid = new List<float> { 0f, 600f, 1000f, 1400f, 1800f, 2000f, 2400f };

	private static float kTimeOfDayTransitionInterval = 12f;

	private float m_WeatherTOD;

	private bool m_WeatherTODDirty;

	public override void OnReset()
	{
		base.OnReset();
		m_WeatherTOD = 0f;
		m_WeatherTODDirty = false;
	}

	public override void Tick(float deltaTime)
	{
		if (deltaTime != 0f)
		{
			base.Tick(deltaTime);
			float num = EvaluateWeatherTOD(m_TimeOfDay);
			if (!(math.abs(m_WeatherTOD - num) < 0.01f))
			{
				m_WeatherTOD = num;
				m_WeatherTODDirty = true;
			}
		}
	}

	public override void SetTimeOfDayTickFactor(float tickFactor)
	{
		base.SetTimeOfDayTickFactor(tickFactor);
		m_WeatherTODDirty = true;
	}

	private static float EvaluateWeatherTOD(float timeOfDay)
	{
		float num = WorldTimeUtil.NormalizeTimeOfDay(timeOfDay);
		if (kTimeOfDayPeroid.Count < 2)
		{
			return num;
		}
		int num2 = kTimeOfDayPeroid.Count - 2;
		for (int i = 0; i < kTimeOfDayPeroid.Count - 1; i++)
		{
			if (num < kTimeOfDayPeroid.get_Item(i + 1))
			{
				num2 = i;
				break;
			}
		}
		float num3 = kTimeOfDayPeroid.get_Item(num2);
		float num4 = kTimeOfDayPeroid.get_Item(num2 + 1);
		if (kTimeOfDayTransitionInterval <= 0f)
		{
			return num3;
		}
		float num5 = Mathf.Max(num3, num4 - kTimeOfDayTransitionInterval);
		if (num < num5)
		{
			return num3;
		}
		float num6 = num4 - num5;
		float t = ((num6 <= 0f) ? 1f : Mathf.Clamp01((num - num5) / num6));
		float num7 = Mathf.Lerp(num3, num4, t);
		if (!(math.abs(num7 - num4) < 0.1f))
		{
			return num7;
		}
		return num4;
	}

	public override bool GetWeatherTimeOfDay(out float _timeOfDay)
	{
		_timeOfDay = WorldTimeUtil.NormalizeTimeOfDay(m_WeatherTOD);
		bool weatherTODDirty = m_WeatherTODDirty;
		m_WeatherTODDirty = false;
		return weatherTODDirty;
	}

	public override void SetTimeOfDay(float timeOfDay)
	{
		base.SetTimeOfDay(timeOfDay);
		m_WeatherTOD = EvaluateWeatherTOD(m_TimeOfDay);
		m_WeatherTODDirty = true;
	}

	public void SetTimeOfDayBlend(float3 blending)
	{
		blending.z = Mathf.Clamp01(blending.z);
		float num = math.lerp(blending.x, blending.y, blending.z);
		base.SetTimeOfDay(num - (float)m_NowDayDisplay * TimeDefine.DAY_TIME_MAX);
		float2 float5 = math.floor(blending.xy / TimeDefine.DAY_TIME_MAX) * TimeDefine.DAY_TIME_MAX;
		blending.x = EvaluateWeatherTOD(blending.x) + float5.x;
		blending.y = EvaluateWeatherTOD(blending.y) + float5.y;
		m_WeatherTOD = EvaluateBlendedWeatherTOD(blending);
		m_WeatherTODDirty = true;
	}

	private static float EvaluateBlendedWeatherTOD(float3 blending)
	{
		float num = math.lerp(blending.x, blending.y, blending.z);
		if (Mathf.Approximately(blending.x, blending.y) || blending.z <= 0f || blending.z >= 1f)
		{
			return num;
		}
		float dAY_TIME_MAX = TimeDefine.DAY_TIME_MAX;
		float num2 = Mathf.Floor(num / dAY_TIME_MAX) * dAY_TIME_MAX;
		if (num - num2 >= 600f)
		{
			return num;
		}
		float num3 = Mathf.Max(num2, Mathf.Min(blending.x, blending.y));
		float num4 = Mathf.Min(num2 + 600f, Mathf.Max(blending.x, blending.y));
		if (num4 <= num3)
		{
			return num;
		}
		float x = Mathf.InverseLerp(num3, num4, num);
		return math.lerp(num3, num4, math.smoothstep(0f, 1f, x));
	}
}
