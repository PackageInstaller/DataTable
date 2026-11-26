using Azur.Gameplay.UI;

namespace Lens.Framework.UI;

public struct BinderWrap3<T>
{
	public readonly BindDataComponent.BindData bindData1;

	public readonly BindDataComponent.BindData bindData2;

	public readonly BindDataComponent.BindData bindData3;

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
		}
	}

	public static implicit operator T(BinderWrap3<T> wrap)
	{
		return wrap.m_value;
	}

	public override string ToString()
	{
		return string.Format("{0}({1})", "BinderWrap3", m_value);
	}

	internal BinderWrap3(in BinderWrap2<T> wrap, string nodeName3, BindDataComponent bind)
	{
		bindData1 = wrap.bindData1;
		bindData2 = wrap.bindData2;
		bind.GetBinder(nodeName3, out bindData3);
		m_value = default;
		if (!string.IsNullOrEmpty(bindData3.binderType))
		{
			BinderDispatcher<T>.CheckType(in bindData3);
		}
	}

	public BinderWrap4<T> AddBind(string nodeName, BindDataComponent bind)
	{
		return new BinderWrap4<T>(this, nodeName, bind);
	}
}
