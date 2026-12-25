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

	public void SetParams(Dictionary<string, object> p1)
	{
		foreach (KeyValuePair<string, object> item in p1)
		{
			SetParam(item.Key, item.Value);
		}
	}

	public void SetParam(string p1, object p2)
	{
		if (p2 == null)
		{
			if (TryGetParam(p1, out var _))
			{
				m_params.Remove(p1);
			}
		}
		else
		{
			m_params.set_Item(p1, p2);
		}
	}

	public void SetParam(string p1, int p2)
	{
		SetParam<int>(p1, p2);
	}

	public void SetParam(string p1, long p2)
	{
		SetParam<long>(p1, p2);
	}

	public void SetParam(string p1, uint p2)
	{
		SetParam<uint>(p1, p2);
	}

	public void SetParam(string p1, ulong p2)
	{
		SetParam<ulong>(p1, p2);
	}

	public void SetParam(string p1, short p2)
	{
		SetParam<short>(p1, p2);
	}

	public void SetParam(string p1, ushort p2)
	{
		SetParam<ushort>(p1, p2);
	}

	public void SetParam(string p1, char p2)
	{
		SetParam<char>(p1, p2);
	}

	public void SetParam(string p1, byte p2)
	{
		SetParam<byte>(p1, p2);
	}

	public void SetParam(string p1, sbyte p2)
	{
		SetParam<sbyte>(p1, p2);
	}

	public void SetParam(string p1, float p2)
	{
		SetParam<float>(p1, p2);
	}

	public void SetParam(string p1, double p2)
	{
		SetParam<double>(p1, p2);
	}

	public void SetParam(string p1, decimal p2)
	{
		SetParam<decimal>(p1, p2);
	}

	public void SetParam(string p1, DateTime p2)
	{
		SetParam<DateTime>(p1, p2);
	}

	public void SetParam(string p1, TimeSpan p2)
	{
		SetParam<TimeSpan>(p1, p2);
	}

	public void SetParam(string p1, Vector3 p2)
	{
		if (!TryGetParam(p1, out var p3) || (Vector3)p3 != p2)
		{
			m_params.set_Item(p1, (object)p2);
		}
	}

	public void SetParam(string p1, Vector2 p2)
	{
		if (!TryGetParam(p1, out var p3) || (Vector2)p3 != p2)
		{
			m_params.set_Item(p1, (object)p2);
		}
	}

	private void SetParam<T>(string p1, T p2) where T : struct, IEquatable<T>
	{
		if (!TryGetParam(p1, out var p3) || !((T)p3/*cast due to constrained. prefix*/).Equals(p2))
		{
			m_params.set_Item(p1, (object)p2);
		}
	}

	public bool TryGetParam(string p1, out object p2)
	{
		return m_params.TryGetValue(p1, out p2);
	}

	public T GetClassParam<T>(string p1) where T : class
	{
		if (TryGetParam(p1, out var p2))
		{
			return p2 as T;
		}
		return null;
	}

	public T GetStructParam<T>(string p1) where T : struct
	{
		if (TryGetParam(p1, out var p2))
		{
			return (T)p2;
		}
		return default;
	}
}
