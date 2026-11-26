using Azur.Gameplay.UI;

namespace Lens.Framework.UI;

public struct BinderWrap4<T>
{
	public readonly BindDataComponent.BindData bindData1;

	public readonly BindDataComponent.BindData bindData2;

	public readonly BindDataComponent.BindData bindData3;

	public readonly BindDataComponent.BindData bindData4;

	private T m_value;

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
			BinderDispatcher<T>.SetValue(in bindData2, value);
			BinderDispatcher<T>.SetValue(in bindData3, value);
			BinderDispatcher<T>.SetValue(in bindData4, value);
		}
	}

	public static implicit operator T(BinderWrap4<T> wrap)
	{
		return wrap.m_value;
	}

	public override string ToString()
	{
		return string.Format("{0}({1})", "BinderWrap4", m_value);
	}

	internal BinderWrap4(in BinderWrap3<T> wrap, string nodeName4, BindDataComponent bind)
	{
		bindData1 = wrap.bindData1;
		bindData2 = wrap.bindData2;
		bindData3 = wrap.bindData3;
		bind.GetBinder(nodeName4, out bindData4);
		m_value = default;
		if (!string.IsNullOrEmpty(bindData4.binderType))
		{
			BinderDispatcher<T>.CheckType(in bindData4);
		}
	}
}
