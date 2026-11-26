using Azur.Gameplay.UI;
using Lens.Framework.UI;

public struct LCircleProgressImageBinderWrapInt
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
			case 530004:
				linker.SetInt32(bindData.obj, bindData.linkId, value);
				break;
			case 600004:
				linker.SetInt32(bindData.obj, bindData.linkId, value);
				break;
			}
			m_value = value;
		}
	}

	public LCircleProgressImageBinderWrapInt(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = 0;
	}
}
