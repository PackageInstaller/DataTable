using Azur.Gameplay.UI;
using Lens.Framework.UI;

public struct CanvasWebViewPrefabBinderWrapBool
{
	public BindDataComponent.BindData bindData;

	private bool m_value;

	public bool Value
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
			case 10003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 60003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 70003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 80003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 100003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 110003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 120003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 130003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			}
			m_value = value;
		}
	}

	public CanvasWebViewPrefabBinderWrapBool(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = false;
	}
}
