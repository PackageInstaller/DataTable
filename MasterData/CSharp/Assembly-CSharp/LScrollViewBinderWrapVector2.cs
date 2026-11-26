using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

public struct LScrollViewBinderWrapVector2
{
	public BindDataComponent.BindData bindData;

	private Vector2 m_value;

	public Vector2 Value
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
			case 50000:
				linker.SetVector2(bindData.obj, bindData.linkId, value);
				break;
			case 60000:
				linker.SetVector2(bindData.obj, bindData.linkId, value);
				break;
			}
			m_value = value;
		}
	}

	public LScrollViewBinderWrapVector2(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = default;
	}
}
