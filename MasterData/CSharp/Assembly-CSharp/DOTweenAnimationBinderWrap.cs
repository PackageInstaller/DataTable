using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

public struct DOTweenAnimationBinderWrap<T> where T : class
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
			case 40005:
				linker.SetString(bindData.obj, bindData.linkId, (string)(object)value);
				break;
			case 170005:
				linker.SetString(bindData.obj, bindData.linkId, (string)(object)value);
				break;
			case 220005:
				linker.SetString(bindData.obj, bindData.linkId, (string)(object)value);
				break;
			case 180010:
				linker.SetRect(bindData.obj, bindData.linkId, (Rect)(object)value);
				break;
			}
			m_value = value;
		}
	}

	public T Add
	{
		set
		{
			BinderBase linker = UIBinding.GetLinker(bindData.binderType);
			if (value is UnityAction)
			{
				linker.SetAction(bindData.obj, bindData.linkId, value as UnityAction);
			}
		}
	}

	public T Remove
	{
		set
		{
			BinderBase linker = UIBinding.GetLinker(bindData.binderType);
			if (value is UnityAction)
			{
				linker.RemoveAction(bindData.obj, bindData.linkId, value as UnityAction);
			}
		}
	}

	public DOTweenAnimationBinderWrap(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = null;
	}
}
