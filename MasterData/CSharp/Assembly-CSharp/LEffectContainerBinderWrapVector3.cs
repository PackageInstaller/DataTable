using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

public struct LEffectContainerBinderWrapVector3
{
	public BindDataComponent.BindData bindData;

	private Vector3 m_value;

	public Vector3 Value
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
			case 20001:
				linker.SetVector3(bindData.obj, bindData.linkId, value);
				break;
			case 30001:
				linker.SetVector3(bindData.obj, bindData.linkId, value);
				break;
			case 40001:
				linker.SetVector3(bindData.obj, bindData.linkId, value);
				break;
			}
			m_value = value;
		}
	}

	public LEffectContainerBinderWrapVector3(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = default;
	}
}
