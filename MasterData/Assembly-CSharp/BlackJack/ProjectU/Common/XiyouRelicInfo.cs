using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class XiyouRelicInfo : IEquatable<XiyouRelicInfo>
{
	public int m_id;

	public ulong m_insId;

	public List<int> m_paramsInt = new List<int>();

	public XiyouRelicInfo(int _1, ulong _1)
	{
		m_id = _1;
		m_insId = _1;
	}

	public void _0024Qnb(XiyouRelicInfo _1)
	{
		if (_1 != null)
		{
			m_id = _1.m_id;
			m_insId = _1.m_insId;
			m_paramsInt.Clear();
			m_paramsInt.AddRange(_1.m_paramsInt);
		}
	}

	public XiyouRelicInfo _0024rnb()
	{
		XiyouRelicInfo xiyouRelicInfo = new XiyouRelicInfo(m_id, m_insId);
		xiyouRelicInfo._0024Qnb(this);
		return xiyouRelicInfo;
	}

	public ConfigDataXiyouRelicsInfo _0024Rnb()
	{
		return ConfigDataLoader.Instance.GetConfigDataXiyouRelicsInfo(m_id);
	}

	public XiyouRelicsFuncType _0024snb()
	{
		return _0024Rnb().FuncType;
	}

	public int _0024Snb(int _1)
	{
		if (m_paramsInt.Count > _1)
		{
			return m_paramsInt.get_Item(_1);
		}
		return 0;
	}

	public void _0024tnb(int _1, int _1)
	{
		while (m_paramsInt.Count <= _1)
		{
			m_paramsInt.Add(0);
		}
		m_paramsInt.set_Item(_1, _1);
	}

	public bool Equals(XiyouRelicInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (this == _1)
		{
			return true;
		}
		if (m_id == _1.m_id)
		{
			return BattleHepler._0024peb(m_paramsInt, _1.m_paramsInt);
		}
		return false;
	}

	public override bool Equals(object _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (this == _1)
		{
			return true;
		}
		if (_1.GetType() != GetType())
		{
			return false;
		}
		return Equals((XiyouRelicInfo)_1);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
