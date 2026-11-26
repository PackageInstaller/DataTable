using Azur.Gameplay.UI;

namespace Gameplay.UI.Page.Map.BigMap.Module.Collection;

public class CellBagTipStar : UIModule
{
	private const string GO_ACTIVE = "go_active";

	private GameObjectBinderWrapBool m_goActive;

	public override void BindComponent()
	{
		base.BindComponent();
		m_goActive = new GameObjectBinderWrapBool("go_active", bind);
	}

	public override void Created()
	{
		m_goActive.Value = true;
	}

	public void SetDataContent(bool isActive = true, int index = -1)
	{
		m_goActive.Value = isActive;
	}

	public void setDataContent(bool isActive = true, int index = -1)
	{
		SetDataContent(isActive, index);
	}
}
