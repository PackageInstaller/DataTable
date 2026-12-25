using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class JiuruTowerDataContainerBase : IJiuruTowerDataContainerBase
{
	protected JiuruTowerDataSectionBase m_dsBase;

	public virtual void _0024vCE(JiuruTowerDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public int _0024oCE(JiuruTowerType p1)
	{
		if (p1 != JiuruTowerType.JiuruTowerType_Main)
		{
			return m_dsBase.m_propertyChallengeTimes;
		}
		return m_dsBase.m_mainChallengeTimes;
	}

	public void _0024OCE(JiuruTowerType p1, int p2)
	{
		if (p1 == JiuruTowerType.JiuruTowerType_Main)
		{
			m_dsBase.m_mainChallengeTimes = p2;
		}
		else
		{
			m_dsBase.m_propertyChallengeTimes = p2;
		}
		m_dsBase._0024wHd();
	}

	public int _0024pCE(JiuruTowerType p1)
	{
		if (p1 != JiuruTowerType.JiuruTowerType_Main)
		{
			return m_dsBase.m_propertyLeftChallengeTimes;
		}
		return m_dsBase.m_mainLeftChallengeTimes;
	}

	public void _0024PCE(JiuruTowerType p1, int p2)
	{
		if (p1 == JiuruTowerType.JiuruTowerType_Main)
		{
			m_dsBase.m_mainLeftChallengeTimes = p2;
		}
		else
		{
			m_dsBase.m_propertyLeftChallengeTimes = p2;
		}
		m_dsBase._0024wHd();
	}

	public void _0024qCE()
	{
		m_dsBase.m_formations.Clear();
		m_dsBase._0024wHd();
	}

	public int _0024QCE(JiuruTowerType p1)
	{
		int value = 0;
		m_dsBase.m_towerLevels.TryGetValue(p1, out value);
		return value;
	}

	public int _0024rCE()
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

	public void _0024RCE(JiuruTowerType p1)
	{
		int value = 0;
		if (!m_dsBase.m_towerLevels.TryGetValue(p1, out value))
		{
			m_dsBase.m_towerLevels.set_Item(p1, 1);
		}
		else
		{
			m_dsBase.m_towerLevels.set_Item(p1, value + 1);
		}
		m_dsBase._0024wHd();
	}

	public void _0024sCE(int p1, List<int> p2)
	{
		JiuruTowerFormationInfo value = null;
		if (!m_dsBase.m_formations.TryGetValue(p1, out value))
		{
			value = new JiuruTowerFormationInfo(p1);
			m_dsBase.m_formations.set_Item(p1, value);
		}
		else
		{
			value.Formations.Clear();
		}
		foreach (int item in p2)
		{
			value.Formations.Add(item);
		}
		m_dsBase._0024wHd();
	}

	public void _0024SCE(int p1)
	{
		m_dsBase.m_formations.Remove(p1);
		m_dsBase._0024wHd();
	}

	public bool _0024tCE(int p1 = 0)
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
		if (m_dsBase.m_formations.ContainsKey(p1))
		{
			return false;
		}
		return m_dsBase.m_formations.Count + 1 == jiuruTowerLevelInfo.SubLevelList.Count;
	}

	public IEnumerable<int> _0024TCE(int p1)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, JiuruTowerFormationInfo> formation in m_dsBase.m_formations)
		{
			if (formation.Key != p1)
			{
				list.AddRange(formation.Value.Formations);
			}
		}
		return list;
	}

	public Dictionary<int, JiuruTowerFormationInfo> _0024uCE()
	{
		return m_dsBase.m_formations;
	}

	public int _0024UCE()
	{
		int num = 0;
		foreach (KeyValuePair<JiuruTowerType, int> towerLevel in m_dsBase.m_towerLevels)
		{
			num += towerLevel.Value;
		}
		return num;
	}
}
