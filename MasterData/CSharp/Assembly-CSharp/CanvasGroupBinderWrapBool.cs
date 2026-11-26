using Azur.Gameplay.UI;
using Lens.Framework.UI;

public struct CanvasGroupBinderWrapBool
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
			case 20003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 30003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 40003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			}
			m_value = value;
		}
	}

	public CanvasGroupBinderWrapBool(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = false;
	}
}
