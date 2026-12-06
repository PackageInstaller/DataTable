public class AirBomberTeleportState : AITeleportState
{
	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		BeginProcess();
		BattleUI.inst.SelectUnitUIAnim.ShowSelectUnitUI(_unit);
		_movePerformData = ReadyCharacterMoveComponent.PrepareMove(_unit, _unit.model.pos, setActed: false);
	}

	protected override void BeginProcess()
	{
		_unit.RefreshSetCannotAttackSign();
	}
}
