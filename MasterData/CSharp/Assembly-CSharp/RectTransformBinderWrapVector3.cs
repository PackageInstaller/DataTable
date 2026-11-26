using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

public struct RectTransformBinderWrapVector3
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
			case 60001:
				linker.SetVector3(bindData.obj, bindData.linkId, value);
				break;
			case 90001:
				linker.SetVector3(bindData.obj, bindData.linkId, value);
				break;
			case 100001:
				linker.SetVector3(bindData.obj, bindData.linkId, value);
				break;
			case 110001:
				linker.SetVector3(bindData.obj, bindData.linkId, value);
				break;
			case 120001:
				linker.SetVector3(bindData.obj, bindData.linkId, value);
				break;
			case 130001:
				linker.SetVector3(bindData.obj, bindData.linkId, value);
				break;
			case 140001:
				linker.SetVector3(bindData.obj, bindData.linkId, value);
				break;
			case 150001:
				linker.SetVector3(bindData.obj, bindData.linkId, value);
				break;
			case 180001:
				linker.SetVector3(bindData.obj, bindData.linkId, value);
				break;
			}
			m_value = value;
		}
	}

	public RectTransformBinderWrapVector3(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = default;
	}
}
