using Azur.Gameplay.UI;
using Lens.Framework.UI;

public struct LCircleProgressImageBinderWrapBool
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
			case 30003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 60003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 70003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 90003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 120003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 150003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 160003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 180003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 190003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 200003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 510003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 550003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 560003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			}
			m_value = value;
		}
	}

	public LCircleProgressImageBinderWrapBool(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = false;
	}
}
