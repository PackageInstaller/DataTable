namespace IQIGame.Onigao.GamePlay;

public class InteractStateStandby : InteractStateBase
{
	public override LevelInteractState stateId => LevelInteractState.Standby;

	public InteractStateStandby(LevelPlayRegionController regionCtrl)
		: base(regionCtrl)
	{
	}

	public override void OnInit()
	{
	}

	public override bool IsNextStateValid(LevelInteractState nextId)
	{
		return true;
	}

	public override void OnEnter(LevelInteractState prevStateId)
	{
		regionCtrl.entityCtrl.GetMainCharacter().StopMoveAnimImmediately();
	}

	public override void OnEvent(LevelInteractEvent eventId, params object[] args)
	{
		if (active && eventId == LevelInteractEvent.QuitStandbyState)
		{
			ChangeState(LevelInteractState.Operational);
		}
	}

	public override void OnExit()
	{
	}

	public override void Dispose()
	{
	}
}
