using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

public struct LScrollFoldBinderWrap<T> where T : class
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
			switch (bindData.linkId)
			{
			case 20011:
				linker.SetSystemObject(bindData.obj, bindData.linkId, value);
				break;
			case 60005:
				linker.SetString(bindData.obj, bindData.linkId, (string)(object)value);
				break;
			case 70005:
				linker.SetString(bindData.obj, bindData.linkId, (string)(object)value);
				break;
			case 40012:
				linker.SetRectTransform(bindData.obj, bindData.linkId, (RectTransform)(object)value);
				break;
			case 50012:
				linker.SetRectTransform(bindData.obj, bindData.linkId, (RectTransform)(object)value);
				break;
			}
			m_value = value;
		}
	}

	public LScrollFoldBinderWrap(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = null;
	}
}
