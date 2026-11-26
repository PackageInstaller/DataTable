using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;

namespace Lens.Gameplay.UI;

public class CellCatchHud : UIModule
{
	private PetCatchHud m_hud;

	public override void BindComponent()
	{
		base.BindComponent();
		m_hud = bind.GetComponent<PetCatchHud>("cellCaptureHud");
	}

	public override void Created()
	{
	}

	public void SetMonster(EntityHandle monster)
	{
		m_hud?.SetTargetMonster(monster);
	}
}
