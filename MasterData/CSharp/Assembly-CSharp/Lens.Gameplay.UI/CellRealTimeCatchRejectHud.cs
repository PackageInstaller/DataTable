using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;

namespace Lens.Gameplay.UI;

public class CellRealTimeCatchRejectHud : UIModule
{
	private RealTimeCatchRejectHud m_hud;

	public override void BindComponent()
	{
		base.BindComponent();
		m_hud = bind.GetComponent<RealTimeCatchRejectHud>("cellRealTimeCatchRejectHud");
	}

	public override void Created()
	{
	}

	public void SetMonster(EntityHandle monster)
	{
		m_hud?.SetTargetMonster(monster);
	}

	public void Hide()
	{
		m_hud?.Hide();
	}
}
