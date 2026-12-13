using System;
using System.Collections.Generic;
using System.Text;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class WindowJumpIntent
{
	private List<object> m_params;

	public Action<WindowJumpIntent, bool> m_onBack;

	public UIIntent m_prevIntent;

	public WindowJumpIntent()
	{
		m_params = null;
	}

	public WindowJumpIntent PushParam<T>(T _1)
	{
		if (m_params == null)
		{
			m_params = new List<object>();
		}
		m_params.Add(_1);
		return this;
	}

	public WindowJumpIntent PushParam<T>(T _1, int _1)
	{
		if (m_params == null)
		{
			m_params = new List<object>();
		}
		if (m_params.Count > _1)
		{
			m_params.set_Item(_1, (object)_1);
		}
		for (int i = 0; i < _1 - m_params.Count; i++)
		{
			m_params.Add(null);
		}
		m_params.Add(_1);
		return this;
	}

	public T GetStructParam<T>(int _1) where T : struct
	{
		if (m_params == null || m_params.Count <= _1)
		{
			return default;
		}
		try
		{
			return (T)m_params.get_Item(_1);
		}
		catch
		{
			return default;
		}
	}

	public T GetClassParam<T>(int _1) where T : class
	{
		if (m_params == null || m_params.Count <= _1)
		{
			return null;
		}
		try
		{
			return m_params.get_Item(_1) as T;
		}
		catch
		{
			return null;
		}
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = ((m_prevIntent != null) ? m_prevIntent.TargetTaskName : string.Empty);
		stringBuilder.Append("prev Task is:" + text);
		stringBuilder.Append("; params count is:" + ((m_params != null) ? m_params.Count : 0));
		stringBuilder.Append($"; have callback:{m_onBack != null}");
		return stringBuilder.ToString();
	}
}
