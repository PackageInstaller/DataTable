using Azur.Gameplay.UI;

namespace Lens.Framework.UI;

public struct BinderWrap<T>
{
	public readonly BindDataComponent.BindData bindData1;

	private T m_value;

	public BindDataComponent.BindData bindData => bindData1;

	public T value
	{
		get
		{
			return m_value;
		}
		set
		{
			m_value = value;
			BinderDispatcher<T>.SetValue(in bindData1, value);
		}
	}

	public static implicit operator T(BinderWrap<T> wrap)
	{
		return wrap.m_value;
	}

	public override string ToString()
	{
		return string.Format("{0}({1})", "BinderWrap", m_value);
	}

	public BinderWrap(string nodeName, BindDataComponent bind)
	{
		bind.GetBinder(nodeName, out bindData1);
		m_value = default;
		BinderDispatcher<T>.CheckType(in bindData1);
	}

	public BinderWrap2<T> AddBind(string nodeName, BindDataComponent bind)
	{
		return new BinderWrap2<T>(this, nodeName, bind);
	}
}
