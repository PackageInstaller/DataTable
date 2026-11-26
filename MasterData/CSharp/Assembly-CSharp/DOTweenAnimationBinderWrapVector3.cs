using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

public struct DOTweenAnimationBinderWrapVector3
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
			if (bindData.linkId == 140001)
			{
				linker.SetVector3(bindData.obj, bindData.linkId, value);
			}
			m_value = value;
		}
	}

	public DOTweenAnimationBinderWrapVector3(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = default;
	}
}
