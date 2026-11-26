using Azur.Gameplay.UI;
using Lens.Framework.UI;

public struct LRichTextBinderWrapFloat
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
			case 30006:
				linker.SetSingle(bindData.obj, bindData.linkId, value);
				break;
			case 50006:
				linker.SetSingle(bindData.obj, bindData.linkId, value);
				break;
			case 120006:
				linker.SetSingle(bindData.obj, bindData.linkId, value);
				break;
			}
			m_value = value;
		}
	}

	public LRichTextBinderWrapFloat(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = 0f;
	}
}
