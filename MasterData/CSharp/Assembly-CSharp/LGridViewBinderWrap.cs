using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

public struct LGridViewBinderWrap<T> where T : class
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
			if (value is UnityAction<int>)
			{
				linker.SetActionInt32(bindData.obj, bindData.linkId, value as UnityAction<int>);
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
			if (value is UnityAction<Vector2>)
			{
				linker.RemoveActionVector2(bindData.obj, bindData.linkId, value as UnityAction<Vector2>);
			}
			if (value is UnityAction<int>)
			{
				linker.RemoveActionInt32(bindData.obj, bindData.linkId, value as UnityAction<int>);
			}
			if (value is UnityAction)
			{
				linker.RemoveAction(bindData.obj, bindData.linkId, value as UnityAction);
			}
		}
	}

	public LGridViewBinderWrap(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = null;
	}
}
