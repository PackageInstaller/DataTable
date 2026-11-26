using Azur.Gameplay.UI;
using Lens.Framework.UI;

public struct CanvasBinderWrap<T> where T : class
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
			if (bindData.linkId == 100005)
			{
				linker.SetString(bindData.obj, bindData.linkId, (string)(object)value);
			}
			m_value = value;
		}
	}

	public CanvasBinderWrap(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = null;
	}
}
