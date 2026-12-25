namespace BlackJack.ProjectU.Common;

public class BattleEventChooseDialogConfirm : BattleEvent
{
	public int ChooseItemId => (int)m_params[0];

	public BattleEventChooseDialogConfirm(int p1)
	{
		m_type = BattleEventType.BattleEventType_ChooseDialogConfirm;
		m_params[0] = p1;
	}
}
