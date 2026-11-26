using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine.Events;

public struct LScrollListViewSampleAnimBinderWrap<T> where T : class
{
	public BindDataComponent.BindData bindData;

	private T m_value;

	public T Add
	{
		set
		{
			BinderBase linker = UIBinding.GetLinker(bindData.binderType);
			if (value is UnityAction<int>)
			{
				linker.SetActionInt32(bindData.obj, bindData.linkId, value as UnityAction<int>);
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
		}
	}

	public LScrollListViewSampleAnimBinderWrap(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = null;
	}
}
