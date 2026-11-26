using System;
using System.Collections.Generic;
using Lens.Gameplay.Managers.WorldScene;

namespace UnityEngine.Rendering.Azur.Weather;

[Serializable]
public class LightOutput : FunctionOutput
{
	public float[] groupIntensityArray = new float[3];

	public float[] tempArray = new float[3];

	private List<LightRender.LightData> m_group0WorldLights = new List<LightRender.LightData>();

	private List<LightRender.LightData> m_group1WorldLights = new List<LightRender.LightData>();

	private List<LightRender.LightData> m_group2WorldLights = new List<LightRender.LightData>();

	private LightSetting m_setting;

	private int m_curTickIndex;

	private bool m_forceUpdate;

	public static LightOutput _instance;

	[SerializeField]
	private int[] m_curTickIndices = new int[3];

	[SerializeField]
	private int[] m_curDynamicTickIndices = new int[3];

	private WeatherTimes m_prevTimes;

	private float m_preInternalTimeOfDay = float.MinValue;

	private float m_preAnimTime = float.MinValue;

	private static Func<LightRender.LightData, LightRender.LightData, bool> compare_bool = (LightRender.LightData a, LightRender.LightData b) => a.lightID > b.lightID;

	private int _G_Emission_Scale { get; } = Shader.PropertyToID("_G_Emission_Scale");

	private int _G_Emission_MaxGroup { get; } = Shader.PropertyToID("_G_Emission_MaxGroup");

	public void MarkForceUpdate()
	{
		m_forceUpdate = true;
	}

	public override void Mul(float mul)
	{
		for (int i = 0; i < groupIntensityArray.Length; i++)
		{
			groupIntensityArray[i] *= mul;
		}
	}

	public override void Mix(FunctionOutput output, float weight)
	{
		if (output == null)
		{
			for (int i = 0; i < groupIntensityArray.Length; i++)
			{
				groupIntensityArray[i] *= weight;
			}
			return;
		}
		LightOutput lightOutput = output as LightOutput;
		for (int j = 0; j < groupIntensityArray.Length; j++)
		{
			groupIntensityArray[j] += lightOutput.groupIntensityArray[j] * weight;
		}
	}

	public override void Update(GameObject obj, FunctionSetting setting, WeatherTimes time, bool isNull)
	{
		m_forceUpdate = m_forceUpdate || _instance != this;
		_instance = this;
		if (!m_forceUpdate && (Math.Abs(m_preInternalTimeOfDay - float.MinValue) < float.Epsilon || Math.Abs(m_preAnimTime - float.MinValue) < float.Epsilon))
		{
			m_preInternalTimeOfDay = time.internalTimeOfDay;
			m_preAnimTime = time.animTime;
		}
		else if (!m_forceUpdate && Math.Abs(m_preInternalTimeOfDay - time.internalTimeOfDay) < float.Epsilon && Math.Abs(m_preAnimTime - time.animTime) < float.Epsilon)
		{
			return;
		}
		m_setting = setting as LightSetting;
		UpdateStreamingLights();
		m_preInternalTimeOfDay = time.internalTimeOfDay;
		m_preAnimTime = time.animTime;
	}

	public void OnEditorLightUpdate()
	{
	}

	private void UpdateStreamingLights()
	{
		using (new WeatherProfilerScope("Weather - Update Streaming Light"))
		{
			if (m_setting == null)
			{
				return;
			}
			float[] array = tempArray;
			for (int i = 0; i < groupIntensityArray.Length; i++)
			{
				float num = groupIntensityArray[i];
				float num2 = Mathf.Clamp01(num - 0.5f) * 2f;
				float value = Mathf.Clamp01((num + 0.5f) * 2f - 1f);
				float num3 = num2 * 33f;
				if (i == 0)
				{
					Shader.SetGlobalFloat(_G_Emission_Scale, value);
					Shader.SetGlobalFloat(_G_Emission_MaxGroup, 32f);
				}
				array[i] = num3;
			}
			WorldSceneManager.UpdateLightIntensityByWeather(array);
		}
	}

	private void UpdateLight(List<LightRender.LightData> list, float lightIntensity, int ii)
	{
		if (list.Count == 0)
		{
			return;
		}
		using (new WeatherProfilerScope("Weather - LightCollector Update"))
		{
			float num = Mathf.Clamp01(lightIntensity - 0.5f) * 2f;
			float value = Mathf.Clamp01((lightIntensity + 0.5f) * 2f - 1f);
			float num2 = num * 33f;
			if (m_setting == null)
			{
				return;
			}
			list.Sort(OnSortActions2);
			if (ii == 0)
			{
				Shader.SetGlobalFloat(_G_Emission_Scale, value);
				Shader.SetGlobalFloat(_G_Emission_MaxGroup, 32f);
			}
			foreach (LightRender.LightData item in list)
			{
				if (item != null && item.light.transform.localScale.y != 0f)
				{
					Vector3 localScale = item.light.transform.localScale;
					int num3 = (int)localScale.x;
					float num4 = Mathf.Clamp01(num2 - (float)num3);
					item.light.intensity = localScale.z * num4;
				}
			}
		}
	}

	private static int OnSortActions2(LightRender.LightData x, LightRender.LightData y)
	{
		if (x.lightID == y.lightID)
		{
			return 0;
		}
		if (x.lightID < y.lightID)
		{
			return -1;
		}
		return 1;
	}

	private static void InsertionSort<T>(List<T> items, Func<T, T, bool> compare)
	{
	}

	public float GetGroupFadeId(int groupId)
	{
		float num = groupId switch
		{
			0 => groupIntensityArray[0], 
			1 => groupIntensityArray[1], 
			2 => groupIntensityArray[2], 
			_ => 0f, 
		};
		float num2 = Mathf.Clamp01(num - 0.5f) * 2f;
		float value = Mathf.Clamp01((num + 0.5f) * 2f - 1f);
		float result = num2 * 33f;
		if (groupId == 0)
		{
			Shader.SetGlobalFloat(_G_Emission_Scale, value);
			Shader.SetGlobalFloat(_G_Emission_MaxGroup, 32f);
		}
		return result;
	}

	public void Dispose()
	{
		if (m_group0WorldLights != null)
		{
			m_group0WorldLights.Clear();
			m_group0WorldLights = null;
		}
		if (m_group1WorldLights != null)
		{
			m_group1WorldLights.Clear();
			m_group1WorldLights = null;
		}
		if (m_group2WorldLights != null)
		{
			m_group2WorldLights.Clear();
			m_group2WorldLights = null;
		}
		m_setting = null;
	}
}
