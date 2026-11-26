using Azur.Gameplay.UI;
using Lens.Framework.UI;

public struct LTableViewSwipeableCellBinderWrapBool
{
	public BindDataComponent.BindData bindData;

	private bool m_value;

	public bool Value
	{
		get
		{
			return m_value;
		}
		set
		{
			BinderBase linker = UIBinding.GetLinker(bindData.binderType);
			if (bindData.linkId == 500003)
			{
				linker.SetBoolean(bindData.obj, bindData.linkId, value);
			}
			m_value = value;
		}
	}

	public LTableViewSwipeableCellBinderWrapBool(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = false;
	}
}
