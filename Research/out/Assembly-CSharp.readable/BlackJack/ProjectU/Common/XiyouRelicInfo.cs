using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class XiyouRelicInfo : IEquatable<XiyouRelicInfo>
{
	public int m_id;

	public ulong m_insId;

	public List<int> m_paramsInt = new List<int>();

	public XiyouRelicInfo(int p1, ulong p2)
	{
		m_id = p1;
		m_insId = p2;
	}

	public void _0024WNb(XiyouRelicInfo p1)
	{
		if (p1 != null)
		{
			m_id = p1.m_id;
			m_insId = p1.m_insId;
			m_paramsInt.Clear();
			m_paramsInt.AddRange(p1.m_paramsInt);
		}
	}

	public XiyouRelicInfo _0024xNb()
	{
		XiyouRelicInfo xiyouRelicInfo = new XiyouRelicInfo(m_id, m_insId);
		xiyouRelicInfo._0024WNb(this);
		return xiyouRelicInfo;
	}

	public ConfigDataXiyouRelicsInfo _0024XNb()
	{
		return ConfigDataLoader.Instance.GetConfigDataXiyouRelicsInfo(m_id);
	}

	public XiyouRelicsFuncType _0024yNb()
	{
		return _0024XNb().FuncType;
	}

	public int _0024YNb(int p1)
	{
		if (m_paramsInt.Count > p1)
		{
			return m_paramsInt.get_Item(p1);
		}
		return 0;
	}

	public void _0024zNb(int p1, int p2)
	{
		while (m_paramsInt.Count <= p1)
		{
			m_paramsInt.Add(0);
		}
		m_paramsInt.set_Item(p1, p2);
	}

	public bool Equals(XiyouRelicInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (this == p1)
		{
			return true;
		}
		if (m_id == p1.m_id)
		{
			return BattleHepler._0024vEb(m_paramsInt, p1.m_paramsInt);
		}
		return false;
	}

	public override bool Equals(object p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (this == p1)
		{
			return true;
		}
		if (p1.GetType() != GetType())
		{
			return false;
		}
		return Equals((XiyouRelicInfo)p1);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
