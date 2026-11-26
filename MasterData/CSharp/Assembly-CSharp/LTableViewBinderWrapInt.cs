using Azur.Gameplay.UI;
using Lens.Framework.UI;

public struct LTableViewBinderWrapInt
{
	public BindDataComponent.BindData bindData;

	private int m_value;

	public int Value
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
			case 20004:
				linker.SetInt32(bindData.obj, bindData.linkId, value);
				break;
			case 160004:
				linker.SetInt32(bindData.obj, bindData.linkId, value);
				break;
			case 170004:
				linker.SetInt32(bindData.obj, bindData.linkId, value);
				break;
			case 200004:
				linker.SetInt32(bindData.obj, bindData.linkId, value);
				break;
			case 210004:
				linker.SetInt32(bindData.obj, bindData.linkId, value);
				break;
			case 10201:
				linker.SetListCount(bindData.obj, bindData.linkId, value);
				break;
			}
			m_value = value;
		}
	}

	public LTableViewBinderWrapInt(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = 0;
	}
}
