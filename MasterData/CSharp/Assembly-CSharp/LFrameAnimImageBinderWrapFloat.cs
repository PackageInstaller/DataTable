using Azur.Gameplay.UI;
using Lens.Framework.UI;

public struct LFrameAnimImageBinderWrapFloat
{
	public BindDataComponent.BindData bindData;

	private float m_value;

	public float Value
	{
		get
		{
			return m_value;
		}
		set
		{
			BinderBase linker = UIBinding.GetLinker(bindData.binderType);
			if (bindData.linkId == 140006)
			{
				linker.SetSingle(bindData.obj, bindData.linkId, value);
			}
			m_value = value;
		}
	}

	public LFrameAnimImageBinderWrapFloat(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = 0f;
	}
}
