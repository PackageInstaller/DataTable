using Lens.Framework.UI;
using Lens.Gameplay.UI.EndingSelection;

namespace Lens.Gameplay.UI;

public class CellEndingCard_Qiandai : CellEndingCardBase
{
	protected LUIStateController m_statusController;

	protected const string STATE_CONTROLLER = "state_controller";

	public override void BindComponent()
	{
		base.BindComponent();
		m_statusController = bind.GetComponent<LUIStateController>("state_controller");
	}

	protected override void SetStatus(ECardCtrState state)
	{
		m_statusController.ChangeStatus((int)state);
	}

	protected override string GetUnlockAnim()
	{
		return "anim_ScenarioEndingSelection_unlock_cul104001";
	}

	protected override string GetSelectedAnim()
	{
		return "anim_EndingSelection_select_cul104001";
	}

	protected override string GetDeselectAnim()
	{
		return "anim_EndingSelection_changeNormal_cul104001";
	}
}
