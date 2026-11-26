using Azur.Gameplay.UI;
using Lens.Framework.UI;

public struct LGuideMaskBinderWrap<T> where T : class
{
	public BindDataComponent.BindData bindData;

	private T m_value;

	public T Value
	{
		get
		{
			return m_value;
		}
		set
		{
			BinderBase linker = UIBinding.GetLinker(bindData.binderType);
			if (bindData.linkId == 10011)
			{
				linker.SetSystemObject(bindData.obj, bindData.linkId, value);
			}
			m_value = value;
		}
	}

	public LGuideMaskBinderWrap(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = null;
	}
}
