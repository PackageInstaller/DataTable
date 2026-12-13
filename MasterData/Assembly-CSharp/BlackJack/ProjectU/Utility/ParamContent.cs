using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Utility;

public class ParamContent
{
	private Dictionary<string, object> m_params = new Dictionary<string, object>();

	public void Clear()
	{
		m_params.Clear();
	}

	public void SetParams(Dictionary<string, object> _1)
	{
		foreach (KeyValuePair<string, object> item in _1)
		{
			SetParam(item.Key, item.Value);
		}
	}

	public void SetParam(string _1, object _1)
	{
		if (_1 == null)
		{
			if (TryGetParam(_1, out var _))
			{
				m_params.Remove(_1);
			}
		}
		else
		{
			m_params.set_Item(_1, _1);
		}
	}

	public void SetParam(string _1, int _1)
	{
		SetParam<int>(_1, _1);
	}

	public void SetParam(string _1, long _1)
	{
		SetParam<long>(_1, _1);
	}

	public void SetParam(string _1, uint _1)
	{
		SetParam<uint>(_1, _1);
	}

	public void SetParam(string _1, ulong _1)
	{
		SetParam<ulong>(_1, _1);
	}

	public void SetParam(string _1, short _1)
	{
		SetParam<short>(_1, _1);
	}

	public void SetParam(string _1, ushort _1)
	{
		SetParam<ushort>(_1, _1);
	}

	public void SetParam(string _1, char _1)
	{
		SetParam<char>(_1, _1);
	}

	public void SetParam(string _1, byte _1)
	{
		SetParam<byte>(_1, _1);
	}

	public void SetParam(string _1, sbyte _1)
	{
		SetParam<sbyte>(_1, _1);
	}

	public void SetParam(string _1, float _1)
	{
		SetParam<float>(_1, _1);
	}

	public void SetParam(string _1, double _1)
	{
		SetParam<double>(_1, _1);
	}

	public void SetParam(string _1, decimal _1)
	{
		SetParam<decimal>(_1, _1);
	}

	public void SetParam(string _1, DateTime _1)
	{
		SetParam<DateTime>(_1, _1);
	}

	public void SetParam(string _1, TimeSpan _1)
	{
		SetParam<TimeSpan>(_1, _1);
	}

	public void SetParam(string _1, Vector3 _1)
	{
		if (!TryGetParam(_1, out var _2) || (Vector3)_2 != _1)
		{
			m_params.set_Item(_1, (object)_1);
		}
	}

	public void SetParam(string _1, Vector2 _1)
	{
		if (!TryGetParam(_1, out var _2) || (Vector2)_2 != _1)
		{
			m_params.set_Item(_1, (object)_1);
		}
	}

	private void SetParam<T>(string _1, T _1) where T : struct, IEquatable<T>
	{
		if (!TryGetParam(_1, out var _2) || !((T)_2/*cast due to constrained. prefix*/).Equals(_1))
		{
			m_params.set_Item(_1, (object)_1);
		}
	}

	public bool TryGetParam(string _1, out object _1)
	{
		return m_params.TryGetValue(_1, out _1);
	}

	public T GetClassParam<T>(string _1) where T : class
	{
		if (TryGetParam(_1, out var _2))
		{
			return _2 as T;
		}
		return null;
	}

	public T GetStructParam<T>(string _1) where T : struct
	{
		if (TryGetParam(_1, out var _2))
		{
			return (T)_2;
		}
		return default;
	}
}
