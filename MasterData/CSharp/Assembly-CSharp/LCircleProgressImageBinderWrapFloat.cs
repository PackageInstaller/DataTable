using Azur.Gameplay.UI;
using Lens.Framework.UI;

public struct LCircleProgressImageBinderWrapFloat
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
			case 80006:
				linker.SetSingle(bindData.obj, bindData.linkId, value);
				break;
			case 110006:
				linker.SetSingle(bindData.obj, bindData.linkId, value);
				break;
			case 130006:
				linker.SetSingle(bindData.obj, bindData.linkId, value);
				break;
			case 210006:
				linker.SetSingle(bindData.obj, bindData.linkId, value);
				break;
			case 500006:
				linker.SetSingle(bindData.obj, bindData.linkId, value);
				break;
			case 520006:
				linker.SetSingle(bindData.obj, bindData.linkId, value);
				break;
			case 540006:
				linker.SetSingle(bindData.obj, bindData.linkId, value);
				break;
			}
			m_value = value;
		}
	}

	public LCircleProgressImageBinderWrapFloat(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = 0f;
	}
}
