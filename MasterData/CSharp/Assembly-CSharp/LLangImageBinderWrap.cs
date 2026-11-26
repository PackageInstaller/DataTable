using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

public struct LLangImageBinderWrap<T> where T : class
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
			case 10005:
				linker.SetString(bindData.obj, bindData.linkId, (string)(object)value);
				break;
			case 220005:
				linker.SetString(bindData.obj, bindData.linkId, (string)(object)value);
				break;
			case 20005:
				linker.SetString(bindData.obj, bindData.linkId, (string)(object)value);
				break;
			case 500005:
				linker.SetString(bindData.obj, bindData.linkId, (string)(object)value);
				break;
			case 40008:
				linker.SetSprite(bindData.obj, bindData.linkId, (Sprite)(object)value);
				break;
			case 50008:
				linker.SetSprite(bindData.obj, bindData.linkId, (Sprite)(object)value);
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
			if (value is UnityAction<bool>)
			{
				linker.SetActionBoolean(bindData.obj, bindData.linkId, value as UnityAction<bool>);
			}
		}
	}

	public T Remove
	{
		set
		{
			BinderBase linker = UIBinding.GetLinker(bindData.binderType);
			if (value is UnityAction<bool>)
			{
				linker.RemoveActionBoolean(bindData.obj, bindData.linkId, value as UnityAction<bool>);
			}
		}
	}

	public LLangImageBinderWrap(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = null;
	}
}
