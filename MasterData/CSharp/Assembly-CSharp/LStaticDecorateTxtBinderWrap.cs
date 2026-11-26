using Azur.Gameplay.UI;
using Lens.Framework.UI;

public struct LStaticDecorateTxtBinderWrap<T> where T : class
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
			if (bindData.linkId == 10005)
			{
				linker.SetString(bindData.obj, bindData.linkId, (string)(object)value);
			}
			m_value = value;
		}
	}

	public LStaticDecorateTxtBinderWrap(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = null;
	}
}
