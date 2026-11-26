using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

public struct LRatingBinderWrap<T> where T : class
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
			case 10008:
				linker.SetSprite(bindData.obj, bindData.linkId, (Sprite)(object)value);
				break;
			case 20008:
				linker.SetSprite(bindData.obj, bindData.linkId, (Sprite)(object)value);
				break;
			}
			m_value = value;
		}
	}

	public LRatingBinderWrap(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = null;
	}
}
