public class BattleEndCheckState : BattleBaseState
{
	public override void Begin(BattleStateEventParam param)
	{
		RunType = StateRunType.Running;
		if (BaseBattleScene.inst.FromVideo)
		{
			End();
			return;
		}
		BattleEndCheckParam battleEndCheckParam = new BattleEndCheckParam();
		BattleEventSystem.Inst.DispatchEvent(48, battleEndCheckParam);
		if (battleEndCheckParam.IsEnd)
		{
			GameCamera.inst.ForbidDrag();
			GameCtrl.inst.ClearStateQueue();
			BattleCompleteEventParam battleCompleteEventParam = GameCtrl.inst.GetBattleCompleteEventParam(battleEndCheckParam.IsVictory, battleEndCheckParam.Delay);
			GameCtrl.inst.AddStateToQueue(BattleStateType.CompleteState, battleCompleteEventParam);
			End();
		}
		else
		{
			End();
		}
	}

	public override void End()
	{
		RunType = StateRunType.End;
	}
}
