using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

public struct LCaptureContainerBinderWrapVector2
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
			if (bindData.linkId == 10000)
			{
				linker.SetVector2(bindData.obj, bindData.linkId, value);
			}
			m_value = value;
		}
	}

	public LCaptureContainerBinderWrapVector2(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = default;
	}
}
