using Azur.Gameplay.UI;
using Lens.Framework.UI;

public struct CanvasWebViewPrefabBinderWrap<T> where T : class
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
			switch (bindData.linkId)
			{
			case 20005:
				linker.SetString(bindData.obj, bindData.linkId, (string)(object)value);
				break;
			case 30005:
				linker.SetString(bindData.obj, bindData.linkId, (string)(object)value);
				break;
			}
			m_value = value;
		}
	}

	public CanvasWebViewPrefabBinderWrap(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = null;
	}
}
