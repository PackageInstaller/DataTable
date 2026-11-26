using Azur.Gameplay.UI;
using Lens.Framework.UI;

public struct LDragButtonBinderWrapBool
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
			case 70003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 80003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 530003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 540003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 550003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			}
			m_value = value;
		}
	}

	public LDragButtonBinderWrapBool(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = false;
	}
}
