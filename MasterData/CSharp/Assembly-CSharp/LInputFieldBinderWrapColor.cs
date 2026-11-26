using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

public struct LInputFieldBinderWrapColor
{
	public BindDataComponent.BindData bindData;

	private Color m_value;

	public Color Value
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
			case 50007:
				linker.SetColor(bindData.obj, bindData.linkId, value);
				break;
			case 70007:
				linker.SetColor(bindData.obj, bindData.linkId, value);
				break;
			}
			m_value = value;
		}
	}

	public LInputFieldBinderWrapColor(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = default;
	}
}
