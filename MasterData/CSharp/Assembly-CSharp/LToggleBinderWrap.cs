using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine.Events;

public struct LToggleBinderWrap<T> where T : class
{
	public BindDataComponent.BindData bindData;

	private T m_value;

	public T Add
	{
		set
		{
			BinderBase linker = UIBinding.GetLinker(bindData.binderType);
			if (value is UnityAction<bool>)
			{
				linker.SetActionBoolean(bindData.obj, bindData.linkId, value as UnityAction<bool>);
			}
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
			if (value is UnityAction<bool>)
			{
				linker.RemoveActionBoolean(bindData.obj, bindData.linkId, value as UnityAction<bool>);
			}
			if (value is UnityAction)
			{
				linker.RemoveAction(bindData.obj, bindData.linkId, value as UnityAction);
			}
		}
	}

	public LToggleBinderWrap(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = null;
	}
}
