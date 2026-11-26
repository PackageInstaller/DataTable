using Azur.Gameplay.UI;
using Lens.Framework.UI;

public struct LPaintingScalerBinderWrapInt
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
			if (bindData.linkId == 80004)
			{
				linker.SetInt32(bindData.obj, bindData.linkId, value);
			}
			m_value = value;
		}
	}

	public LPaintingScalerBinderWrapInt(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = 0;
	}
}
