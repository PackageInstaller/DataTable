using Azur.Gameplay.UI;
using Lens.Framework.UI;

public struct LRichTextBinderWrapBool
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
			case 60003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 70003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 100003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 140003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 150003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 170003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			case 180003:
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
				break;
			}
			m_value = value;
		}
	}

	public LRichTextBinderWrapBool(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = false;
	}
}
