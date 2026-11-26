using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine.Events;

public struct LDynamicChildBinderWrap<T> where T : class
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
			case 20005:
				linker.SetString(bindData.obj, bindData.linkId, (string)(object)value);
				break;
			case 30005:
				linker.SetString(bindData.obj, bindData.linkId, (string)(object)value);
				break;
			case 70005:
				linker.SetString(bindData.obj, bindData.linkId, (string)(object)value);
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

	public LDynamicChildBinderWrap(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = null;
	}
}
