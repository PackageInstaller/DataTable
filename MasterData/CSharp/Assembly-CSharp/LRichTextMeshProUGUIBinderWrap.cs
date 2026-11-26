using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine.Events;

public struct LRichTextMeshProUGUIBinderWrap<T> where T : class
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
			case 300005:
				linker.SetString(bindData.obj, bindData.linkId, (string)(object)value);
				break;
			case 2100005:
				linker.SetString(bindData.obj, bindData.linkId, (string)(object)value);
				break;
			case 500005:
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
			if (value is UnityAction<string>)
			{
				linker.SetActionString(bindData.obj, bindData.linkId, value as UnityAction<string>);
			}
		}
	}

	public T Remove
	{
		set
		{
			BinderBase linker = UIBinding.GetLinker(bindData.binderType);
			if (value is UnityAction<string>)
			{
				linker.RemoveActionString(bindData.obj, bindData.linkId, value as UnityAction<string>);
			}
		}
	}

	public LRichTextMeshProUGUIBinderWrap(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = null;
	}
}
