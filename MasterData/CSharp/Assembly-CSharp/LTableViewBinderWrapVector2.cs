using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

public struct LTableViewBinderWrapVector2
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
			case 110000:
				linker.SetVector2(bindData.obj, bindData.linkId, value);
				break;
			case 120000:
				linker.SetVector2(bindData.obj, bindData.linkId, value);
				break;
			}
			m_value = value;
		}
	}

	public LTableViewBinderWrapVector2(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = default;
	}
}
