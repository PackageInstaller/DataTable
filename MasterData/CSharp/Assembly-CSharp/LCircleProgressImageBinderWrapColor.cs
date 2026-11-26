using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

public struct LCircleProgressImageBinderWrapColor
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
			if (bindData.linkId == 170007)
			{
				linker.SetColor(bindData.obj, bindData.linkId, value);
			}
			m_value = value;
		}
	}

	public LCircleProgressImageBinderWrapColor(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = default;
	}
}
