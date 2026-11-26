using Azur.Gameplay.UI;

namespace Lens.Framework.UI;

public struct BinderWrap2<T>
{
	public readonly BindDataComponent.BindData bindData1;

	public readonly BindDataComponent.BindData bindData2;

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
		}
	}

	public static implicit operator T(BinderWrap2<T> wrap)
	{
		return wrap.m_value;
	}

	public override string ToString()
	{
		return string.Format("{0}({1})", "BinderWrap2", m_value);
	}

	internal BinderWrap2(in BinderWrap<T> wrap, string nodeName2, BindDataComponent bind)
	{
		bindData1 = wrap.bindData1;
		bind.GetBinder(nodeName2, out bindData2);
		m_value = default;
		if (!string.IsNullOrEmpty(bindData2.binderType))
		{
			BinderDispatcher<T>.CheckType(in bindData2);
		}
	}

	public BinderWrap3<T> AddBind(string nodeName, BindDataComponent bind)
	{
		return new BinderWrap3<T>(this, nodeName, bind);
	}
}
