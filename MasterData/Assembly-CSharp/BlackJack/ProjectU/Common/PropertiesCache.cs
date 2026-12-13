using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class PropertiesCache : IPropertiesGet, IPropertiesCalculater, IPropertiesProvider
{
	private static readonly List<PropertiesId> _0024yK = new List<PropertiesId>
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

	private Dictionary<PropertiesId, Fix64> _0024YK = new Dictionary<PropertiesId, Fix64>(EqualityComparer.m_propertiesIdComparer);

	protected int m_propertiesGroupMask;

	protected int m_propertiesGroupIdMin;

	public PropertiesCache(IPropertiesGet _1)
	{
		foreach (PropertiesId item in _0024yK)
		{
			_0024Kw(item, _1._0024ubC(item));
		}
		_0024Iw();
		_0024jw();
	}

	public Fix64 _0024ubC(PropertiesId _1, PropertieDependency _1 = null)
	{
		return _0024Jw(_1);
	}

	private void _0024Iw()
	{
		foreach (KeyValuePair<PropertiesId, Fix64> item in _0024YK)
		{
			m_propertiesGroupMask |= PropertiesCalculater._0024qw(item.Key);
		}
	}

	private void _0024jw()
	{
		m_propertiesGroupIdMin = int.MaxValue;
		foreach (KeyValuePair<PropertiesId, Fix64> item in _0024YK)
		{
			int num = PropertiesCalculater._0024Qw(item.Key);
			if (num < m_propertiesGroupIdMin)
			{
				m_propertiesGroupIdMin = num;
			}
		}
	}

	public Fix64 _0024Jw(PropertiesId _1)
	{
		_0024YK.TryGetValue(_1, out var value);
		return value;
	}

	private Fix64 _0024kw(PropertiesId _1, Fix64 _1)
	{
		if (_0024YK.TryGetValue(_1, out var value))
		{
			_0024YK.set_Item(_1, _1);
		}
		else
		{
			_0024YK.Add(_1, _1);
		}
		return value;
	}

	public bool _0024HIC(int _1)
	{
		return (m_propertiesGroupMask & (1 << _1)) != 0;
	}

	public bool _0024iIC(PropertiesId _1)
	{
		return _0024YK.ContainsKey(_1);
	}

	public int _0024IIC()
	{
		return m_propertiesGroupMask;
	}

	public bool _0024jIC(PropertiesId _1, out Fix64 _1)
	{
		return _0024YK.TryGetValue(_1, out _1);
	}

	public bool _0024JIC(PropertiesId _1, out Fix64 _1)
	{
		return _0024YK.TryGetValue(_1, out _1);
	}

	public bool _0024kIC(PropertiesId _1, out Fix64 _1)
	{
		return _0024YK.TryGetValue(_1, out _1);
	}

	public bool _0024KIC(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.One;
		if (_0024YK.TryGetValue(_1, out _1))
		{
			_1 *= Fix64.One + _1;
			return true;
		}
		return false;
	}

	public bool _0024lIC(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.One;
		if (_0024YK.TryGetValue(_1, out _1))
		{
			_1 *= Fix64.One - _1;
			return true;
		}
		return false;
	}

	public void _0024LIC(Action<int> _1)
	{
	}

	public void _0024mIC(Action<int> _1)
	{
	}

	protected void _0024Kw(PropertiesId _1, Fix64 _1)
	{
		_0024YK.Add(_1, _1);
	}

	public void _0024lw(PropertiesCache _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (PropertiesId item in _0024yK)
		{
			if (_1._0024Jw(item) > _0024Jw(item))
			{
				_0024kw(item, _1._0024Jw(item));
			}
		}
	}
}
