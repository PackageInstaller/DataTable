using Azur.Gameplay.UI;
using Lens.Framework.UI;

public struct LGridViewBinderWrapFloat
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
			switch (bindData.linkId)
			{
			case 40006:
				linker.SetSingle(bindData.obj, bindData.linkId, value);
				break;
			case 50006:
				linker.SetSingle(bindData.obj, bindData.linkId, value);
				break;
			case 80006:
				linker.SetSingle(bindData.obj, bindData.linkId, value);
				break;
			case 90006:
				linker.SetSingle(bindData.obj, bindData.linkId, value);
				break;
			case 130006:
				linker.SetSingle(bindData.obj, bindData.linkId, value);
				break;
			case 140006:
				linker.SetSingle(bindData.obj, bindData.linkId, value);
				break;
			}
			m_value = value;
		}
	}

	public LGridViewBinderWrapFloat(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = 0f;
	}
}
