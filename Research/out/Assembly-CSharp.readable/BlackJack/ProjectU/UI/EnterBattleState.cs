namespace BlackJack.ProjectU.UI;

public class EnterBattleState : MapBaseState
{
	public EnterBattleState()
	{
		m_state = WorldMapOrEnterBattleState.EnterBattle;
	}

	public override void OnEnter()
	{
		CommonUITask.Instance.ClearChatNotice();
		base.OnEnter();
	}

	public override void OnExit()
	{
		base.OnExit();
	}
}
