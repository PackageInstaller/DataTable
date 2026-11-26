using Azur.Gameplay.UI;
using Lens.Framework.UI;

public struct LRoundedImageBinderWrapInt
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
			case 100004:
				linker.SetInt32(bindData.obj, bindData.linkId, value);
				break;
			case 610004:
				linker.SetInt32(bindData.obj, bindData.linkId, value);
				break;
			}
			m_value = value;
		}
	}

	public LRoundedImageBinderWrapInt(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = 0;
	}
}
