using Lens.Framework.UI;
using Lens.Gameplay.UI.EndingSelection;

namespace Lens.Gameplay.UI;

public class CellEndingCard : CellEndingCardBase
{
	protected LStatusCtrl m_stateController;

	protected const string STATE_CONTROLLER = "state_controller";

	public override void BindComponent()
	{
		base.BindComponent();
		m_stateController = bind.GetComponent<LStatusCtrl>("state_controller");
	}

	protected override void SetStatus(ECardCtrState state)
	{
		m_stateController.ChangeStatus((int)state);
	}
}
