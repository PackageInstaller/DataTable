using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class cellNormalStar : UIModule
{
	protected const string ACTIVE_TYPE1_FULL = "active_Type1_Full";

	protected const string ACTIVE_TYPE1_EMPTY = "active_Type1_empty";

	protected GameObjectBinderWrapBool m_activeType1Full;

	protected GameObjectBinderWrapBool m_activeType1Empty;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeType1Full = new GameObjectBinderWrapBool("active_Type1_Full", bind);
		m_activeType1Empty = new GameObjectBinderWrapBool("active_Type1_empty", bind);
	}

	public override void Created()
	{
	}

	public void Refresh(bool bActive)
	{
		m_activeType1Full.Value = bActive;
		m_activeType1Empty.Value = !bActive;
	}
}
