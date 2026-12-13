using System;

namespace BlackJack.BJFramework.Runtime.Prefab;

[AttributeUsage(AttributeTargets.Field)]
public class AutoBindAttribute : Attribute
{
	public enum InitState
	{
		NotInit,
		Active,
		Inactive
	}

	public readonly string m_path;

	public readonly InitState m_initState;

	public readonly bool m_optional;

	public AutoBindAttribute(string _1, InitState _1 = InitState.NotInit, bool _1 = false)
	{
		m_path = _1;
		m_initState = _1;
		m_optional = _1;
		if (_1.Contains("../"))
		{
			throw new Exception($"AutoBind不能使用../方式，如果必须请用AutoBindWithParent path:{_1}");
		}
	}

	protected AutoBindAttribute(string _1, bool _1, InitState _1 = InitState.NotInit, bool _1 = false)
	{
		m_path = _1;
		m_initState = _1;
		m_optional = _1;
	}
}
