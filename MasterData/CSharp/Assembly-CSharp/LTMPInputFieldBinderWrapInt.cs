using Azur.Gameplay.UI;
using Lens.Framework.UI;

public struct LTMPInputFieldBinderWrapInt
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
			case 40004:
				linker.SetInt32(bindData.obj, bindData.linkId, value);
				break;
			case 110004:
				linker.SetInt32(bindData.obj, bindData.linkId, value);
				break;
			case 130004:
				linker.SetInt32(bindData.obj, bindData.linkId, value);
				break;
			case 140004:
				linker.SetInt32(bindData.obj, bindData.linkId, value);
				break;
			case 150004:
				linker.SetInt32(bindData.obj, bindData.linkId, value);
				break;
			}
			m_value = value;
		}
	}

	public LTMPInputFieldBinderWrapInt(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = 0;
	}
}
