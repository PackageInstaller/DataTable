using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class PropertiesCache : IPropertiesGet, IPropertiesCalculater, IPropertiesProvider
{
	private static readonly List<PropertiesId> _0024YK = new List<PropertiesId>
	{
		PropertiesId.PropertiesId_Attack_F,
		PropertiesId.PropertiesId_Spirit_F,
		PropertiesId.PropertiesId_PhysicDefend_F,
		PropertiesId.PropertiesId_MagicDefend_F,
		PropertiesId.PropertiesId_CriticalRate_F,
		PropertiesId.PropertiesId_HpMax_F,
		PropertiesId.PropertiesId_HealAdd_F,
		PropertiesId.PropertiesId_HealAdd_S
	};

	private Dictionary<PropertiesId, Fix64> _0024zK = new Dictionary<PropertiesId, Fix64>(EqualityComparer.m_propertiesIdComparer);

	protected int m_propertiesGroupMask;

	protected int m_propertiesGroupIdMin;

	public PropertiesCache(IPropertiesGet p1)
	{
		foreach (PropertiesId item in _0024YK)
		{
			_0024Lw(item, p1._0024LGC(item));
		}
		_0024Jw();
		_0024kw();
	}

	public Fix64 _0024LGC(PropertiesId p1, PropertieDependency p2 = null)
	{
		return _0024Kw(p1);
	}

	private void _0024Jw()
	{
		foreach (KeyValuePair<PropertiesId, Fix64> item in _0024zK)
		{
			m_propertiesGroupMask |= PropertiesCalculater._0024rw(item.Key);
		}
	}

	private void _0024kw()
	{
		m_propertiesGroupIdMin = int.MaxValue;
		foreach (KeyValuePair<PropertiesId, Fix64> item in _0024zK)
		{
			int num = PropertiesCalculater._0024Rw(item.Key);
			if (num < m_propertiesGroupIdMin)
			{
				m_propertiesGroupIdMin = num;
			}
		}
	}

	public Fix64 _0024Kw(PropertiesId p1)
	{
		_0024zK.TryGetValue(p1, out var value);
		return value;
	}

	private Fix64 _0024lw(PropertiesId p1, Fix64 p2)
	{
		if (_0024zK.TryGetValue(p1, out var value))
		{
			_0024zK.set_Item(p1, p2);
		}
		else
		{
			_0024zK.Add(p1, p2);
		}
		return value;
	}

	public bool _0024CoC(int p1)
	{
		return (m_propertiesGroupMask & (1 << p1)) != 0;
	}

	public bool _0024doC(PropertiesId p1)
	{
		return _0024zK.ContainsKey(p1);
	}

	public int _0024DoC()
	{
		return m_propertiesGroupMask;
	}

	public bool _0024eoC(PropertiesId p1, out Fix64 p2)
	{
		return _0024zK.TryGetValue(p1, out p2);
	}

	public bool _0024EoC(PropertiesId p1, out Fix64 p2)
	{
		return _0024zK.TryGetValue(p1, out p2);
	}

	public bool _0024foC(PropertiesId p1, out Fix64 p2)
	{
		return _0024zK.TryGetValue(p1, out p2);
	}

	public bool _0024FoC(PropertiesId p1, out Fix64 p2)
	{
		p2 = Fix64.One;
		if (_0024zK.TryGetValue(p1, out p2))
		{
			p2 *= Fix64.One + p2;
			return true;
		}
		return false;
	}

	public bool _0024goC(PropertiesId p1, out Fix64 p2)
	{
		p2 = Fix64.One;
		if (_0024zK.TryGetValue(p1, out p2))
		{
			p2 *= Fix64.One - p2;
			return true;
		}
		return false;
	}

	public void _0024GoC(Action<int> p1)
	{
	}

	public void _0024hoC(Action<int> p1)
	{
	}

	protected void _0024Lw(PropertiesId p1, Fix64 p2)
	{
		_0024zK.Add(p1, p2);
	}

	public void _0024mw(PropertiesCache p1)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (PropertiesId item in _0024YK)
		{
			if (p1._0024Kw(item) > _0024Kw(item))
			{
				_0024lw(item, p1._0024Kw(item));
			}
		}
	}
}
