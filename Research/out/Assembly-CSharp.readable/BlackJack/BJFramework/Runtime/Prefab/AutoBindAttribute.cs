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

	public AutoBindAttribute(string p1, InitState p2 = InitState.NotInit, bool p3 = false)
	{
		m_path = p1;
		m_initState = p2;
		m_optional = p3;
		if (p1.Contains("../"))
		{
			throw new Exception($"AutoBind不能使用../方式，如果必须请用AutoBindWithParent path:{p1}");
		}
	}

	protected AutoBindAttribute(string p1, bool p2, InitState p3 = InitState.NotInit, bool p4 = false)
	{
		m_path = p1;
		m_initState = p3;
		m_optional = p4;
	}
}
