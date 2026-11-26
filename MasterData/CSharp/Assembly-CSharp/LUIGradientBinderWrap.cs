using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

public struct LUIGradientBinderWrap<T> where T : class
{
	public BindDataComponent.BindData bindData;

	private T m_value;

	public T Value
	{
		get
		{
			return m_value;
		}
		set
		{
			BinderBase linker = UIBinding.GetLinker(bindData.binderType);
			if (bindData.linkId == 10007)
			{
				linker.SetColors(bindData.obj, bindData.linkId, (Color[])(object)value);
			}
			m_value = value;
		}
	}

	public LUIGradientBinderWrap(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = null;
	}
}
