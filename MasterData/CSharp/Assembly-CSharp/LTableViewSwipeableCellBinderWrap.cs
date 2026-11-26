using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

public struct LTableViewSwipeableCellBinderWrap<T> where T : class
{
	public BindDataComponent.BindData bindData;

	private T m_value;

	public T Add
	{
		set
		{
			BinderBase linker = UIBinding.GetLinker(bindData.binderType);
			if (value is UnityAction<Vector2>)
			{
				linker.SetActionVector2(bindData.obj, bindData.linkId, value as UnityAction<Vector2>);
			}
		}
	}

	public T Remove
	{
		set
		{
			BinderBase linker = UIBinding.GetLinker(bindData.binderType);
			if (value is UnityAction<Vector2>)
			{
				linker.RemoveActionVector2(bindData.obj, bindData.linkId, value as UnityAction<Vector2>);
			}
		}
	}

	public LTableViewSwipeableCellBinderWrap(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = null;
	}
}
