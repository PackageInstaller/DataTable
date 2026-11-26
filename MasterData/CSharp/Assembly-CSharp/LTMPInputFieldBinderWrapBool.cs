using Azur.Gameplay.UI;
using Lens.Framework.UI;

public struct LTMPInputFieldBinderWrapBool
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
			case 110003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 160003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 170003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			}
			m_value = value;
		}
	}

	public LTMPInputFieldBinderWrapBool(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = false;
	}
}
