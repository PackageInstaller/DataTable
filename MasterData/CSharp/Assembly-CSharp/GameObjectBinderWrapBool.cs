using Azur.Gameplay.UI;
using Lens.Framework.UI;

public struct GameObjectBinderWrapBool
{
	public BindDataComponent.BindData bindData;

	private bool m_value;

	private BinderBase m_binder;

	public bool Value
	{
		get
		{
			return m_value;
		}
		set
		{
			if (m_binder == null)
			{
				m_binder = UIBinding.GetLinker(bindData.binderType);
			}
			if (bindData.linkId == 10003)
			{
				m_binder.SetBoolean(bindData.obj, bindData.linkId, value);
			}
			m_value = value;
		}
	}

	public GameObjectBinderWrapBool(string NodeName, BindDataComponent bind)
	{
		bind.GetBinder(NodeName, out bindData);
		m_value = false;
		m_binder = UIBinding.GetLinker(bindData.binderType);
	}
}
