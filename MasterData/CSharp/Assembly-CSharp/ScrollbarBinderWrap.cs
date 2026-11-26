using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine.Events;

public struct ScrollbarBinderWrap<T> where T : class
{
	public BindDataComponent.BindData bindData;

	private T m_value;

	public T Add
	{
		set
		{
			BinderBase linker = UIBinding.GetLinker(bindData.binderType);
			if (value is UnityAction<float>)
			{
				linker.SetActionSingle(bindData.obj, bindData.linkId, value as UnityAction<float>);
			}
		}
	}

	public T Remove
	{
		set
		{
			BinderBase linker = UIBinding.GetLinker(bindData.binderType);
			if (value is UnityAction<float>)
			{
				linker.RemoveActionSingle(bindData.obj, bindData.linkId, value as UnityAction<float>);
			}
		}
	}

	public ScrollbarBinderWrap(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = null;
	}
}
