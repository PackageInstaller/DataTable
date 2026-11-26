using Azur.Gameplay.UI;
using Lens.Framework.UI;

public struct LSliderBinderWrapFloat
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
			case 20006:
				linker.SetSingle(bindData.obj, bindData.linkId, value);
				break;
			case 40006:
				linker.SetSingle(bindData.obj, bindData.linkId, value);
				break;
			case 50006:
				linker.SetSingle(bindData.obj, bindData.linkId, value);
				break;
			case 120006:
				linker.SetSingle(bindData.obj, bindData.linkId, value);
				break;
			case 70006:
				linker.SetSingle(bindData.obj, bindData.linkId, value);
				break;
			case 80006:
				linker.SetSingle(bindData.obj, bindData.linkId, value);
				break;
			}
			m_value = value;
		}
	}

	public LSliderBinderWrapFloat(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = 0f;
	}
}
