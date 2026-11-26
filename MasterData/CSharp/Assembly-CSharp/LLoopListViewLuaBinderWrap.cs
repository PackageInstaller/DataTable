using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine.Events;

public struct LLoopListViewLuaBinderWrap<T> where T : class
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
			if (bindData.linkId == 10011)
			{
				linker.SetSystemObject(bindData.obj, bindData.linkId, value);
			}
			m_value = value;
		}
	}

	public T Add
	{
		set
		{
			BinderBase linker = UIBinding.GetLinker(bindData.binderType);
			if (value is UnityAction<int>)
			{
				linker.SetActionInt32(bindData.obj, bindData.linkId, value as UnityAction<int>);
			}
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
			if (value is UnityAction<int>)
			{
				linker.RemoveActionInt32(bindData.obj, bindData.linkId, value as UnityAction<int>);
			}
			if (value is UnityAction<float>)
			{
				linker.RemoveActionSingle(bindData.obj, bindData.linkId, value as UnityAction<float>);
			}
		}
	}

	public LLoopListViewLuaBinderWrap(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = null;
	}
}
