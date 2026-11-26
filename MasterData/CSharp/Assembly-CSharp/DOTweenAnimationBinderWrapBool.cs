using Azur.Gameplay.UI;
using Lens.Framework.UI;

public struct DOTweenAnimationBinderWrapBool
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
			case 50003:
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
			case 90003:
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
			case 190003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 230003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 240003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 250003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 260003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 270003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 280003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 290003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 300003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 380003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			}
			m_value = value;
		}
	}

	public DOTweenAnimationBinderWrapBool(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = false;
	}
}
