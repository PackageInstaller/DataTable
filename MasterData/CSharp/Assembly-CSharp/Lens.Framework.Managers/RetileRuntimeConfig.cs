using System;
using System.Collections.Generic;

namespace Lens.Framework.Managers;

public class RetileRuntimeConfig : IDisposable
{
	private string m_Name;

	private Dictionary<string, int> m_RetileRangeMaps = new Dictionary<string, int>();

	private Dictionary<string, int> m_EffectRetileParamMap = new Dictionary<string, int>();

	public bool IsValid
	{
		get
		{
			if (m_RetileRangeMaps != null)
			{
				return m_RetileRangeMaps.Count > 0;
			}
			return false;
		}
	}

	public RetileRuntimeConfig(string name)
	{
		m_Name = name;
	}

	public void UpdateData(List<QRetileRuntimeParam> retileParams)
	{
		m_RetileRangeMaps.Clear();
		m_EffectRetileParamMap.Clear();
		for (int i = 0; i < retileParams.Count; i++)
		{
			QRetileRuntimeParam qRetileRuntimeParam = retileParams.get_Item(i);
			m_RetileRangeMaps.set_Item(qRetileRuntimeParam.LevelName, qRetileRuntimeParam.RetileRange);
		}
	}

	public bool TryGetValue(string levelName, out int retileRange)
	{
		retileRange = 0;
		if (m_RetileRangeMaps == null)
		{
			return false;
		}
		bool flag = m_RetileRangeMaps.TryGetValue(levelName, out retileRange);
		if (flag)
		{
			m_EffectRetileParamMap.set_Item(levelName, retileRange);
		}
		return flag;
	}

	public void RestRecord()
	{
		m_EffectRetileParamMap.Clear();
	}

	public void StopRecord()
	{
		m_EffectRetileParamMap.Clear();
	}

	public void Dispose()
	{
		m_RetileRangeMaps.Clear();
		m_EffectRetileParamMap.Clear();
	}
}
