using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class JiuruTowerDataContainerBase : IJiuruTowerDataContainerBase
{
	protected JiuruTowerDataSectionBase m_dsBase;

	public virtual void _0024mve(JiuruTowerDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public int _0024fve(JiuruTowerType _1)
	{
		if (_1 != JiuruTowerType.JiuruTowerType_Main)
		{
			return m_dsBase.m_propertyChallengeTimes;
		}
		return m_dsBase.m_mainChallengeTimes;
	}

	public void _0024Fve(JiuruTowerType _1, int _1)
	{
		if (_1 == JiuruTowerType.JiuruTowerType_Main)
		{
			m_dsBase.m_mainChallengeTimes = _1;
		}
		else
		{
			m_dsBase.m_propertyChallengeTimes = _1;
		}
		m_dsBase._0024scd();
	}

	public int _0024gve(JiuruTowerType _1)
	{
		if (_1 != JiuruTowerType.JiuruTowerType_Main)
		{
			return m_dsBase.m_propertyLeftChallengeTimes;
		}
		return m_dsBase.m_mainLeftChallengeTimes;
	}

	public void _0024Gve(JiuruTowerType _1, int _1)
	{
		if (_1 == JiuruTowerType.JiuruTowerType_Main)
		{
			m_dsBase.m_mainLeftChallengeTimes = _1;
		}
		else
		{
			m_dsBase.m_propertyLeftChallengeTimes = _1;
		}
		m_dsBase._0024scd();
	}

	public void _0024hve()
	{
		m_dsBase.m_formations.Clear();
		m_dsBase._0024scd();
	}

	public int _0024Hve(JiuruTowerType _1)
	{
		int value = 0;
		m_dsBase.m_towerLevels.TryGetValue(_1, out value);
		return value;
	}

	public int _0024ive()
	{
		int num = 0;
		foreach (KeyValuePair<JiuruTowerType, int> towerLevel in m_dsBase.m_towerLevels)
		{
			if (towerLevel.Key != JiuruTowerType.JiuruTowerType_Main)
			{
				num += towerLevel.Value;
			}
		}
		return num;
	}

	public void _0024Ive(JiuruTowerType _1)
	{
		int value = 0;
		if (!m_dsBase.m_towerLevels.TryGetValue(_1, out value))
		{
			m_dsBase.m_towerLevels.set_Item(_1, 1);
		}
		else
		{
			m_dsBase.m_towerLevels.set_Item(_1, value + 1);
		}
		m_dsBase._0024scd();
	}

	public void _0024jve(int _1, List<int> _1)
	{
		JiuruTowerFormationInfo value = null;
		if (!m_dsBase.m_formations.TryGetValue(_1, out value))
		{
			value = new JiuruTowerFormationInfo(_1);
			m_dsBase.m_formations.set_Item(_1, value);
		}
		else
		{
			value.Formations.Clear();
		}
		foreach (int item in _1)
		{
			value.Formations.Add(item);
		}
		m_dsBase._0024scd();
	}

	public void _0024Jve(int _1)
	{
		m_dsBase.m_formations.Remove(_1);
		m_dsBase._0024scd();
	}

	public bool _0024kve(int _1 = 0)
	{
		int value = 0;
		if (!m_dsBase.m_towerLevels.TryGetValue(JiuruTowerType.JiuruTowerType_Main, out value))
		{
			return false;
		}
		ConfigDataJiuruTowerLevelInfo jiuruTowerLevelInfo = ConfigDataLoader.Instance.GetJiuruTowerLevelInfo(JiuruTowerType.JiuruTowerType_Main, value + 1);
		if (jiuruTowerLevelInfo == null)
		{
			return false;
		}
		if (m_dsBase.m_formations.ContainsKey(_1))
		{
			return false;
		}
		return m_dsBase.m_formations.Count + 1 == jiuruTowerLevelInfo.SubLevelList.Count;
	}

	public IEnumerable<int> _0024Kve(int _1)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, JiuruTowerFormationInfo> formation in m_dsBase.m_formations)
		{
			if (formation.Key != _1)
			{
				list.AddRange(formation.Value.Formations);
			}
		}
		return list;
	}

	public Dictionary<int, JiuruTowerFormationInfo> _0024lve()
	{
		return m_dsBase.m_formations;
	}

	public int _0024Lve()
	{
		int num = 0;
		foreach (KeyValuePair<JiuruTowerType, int> towerLevel in m_dsBase.m_towerLevels)
		{
			num += towerLevel.Value;
		}
		return num;
	}
}
