using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

public struct TransformBinderWrapQuaternion
{
	public BindDataComponent.BindData bindData;

	private Quaternion m_value;

	public Quaternion Value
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
			case 50002:
				linker.SetQuaternion(bindData.obj, bindData.linkId, value);
				break;
			case 60002:
				linker.SetQuaternion(bindData.obj, bindData.linkId, value);
				break;
			}
			m_value = value;
		}
	}

	public TransformBinderWrapQuaternion(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = default;
	}
}
