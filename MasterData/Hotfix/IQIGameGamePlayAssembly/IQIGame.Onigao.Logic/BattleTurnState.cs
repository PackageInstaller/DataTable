using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class BattleTurnState : BattleBaseState
{
	public override EBattleState stateId => EBattleState.Turn;

	public BattleTurnState(BattlePlayController playController)
		: base(playController)
	{
	}

	public override void OnInit()
	{
	}

	public override void OnEnter(EBattleState prevStateId)
	{
		BattleTurnQueueController.TurnPart current = playCtrl.queueCtrl.current;
		if (current == null)
		{
			LogicLog.LogError("进入Turn时不存在当前行动数据");
			ChangeState(EBattleState.TurnEnd);
			return;
		}
		Unit unit = ((current.curSkill == null) ? current.unit : current.curSkill.executor);
		if (unit.GetComponent<CustomPropertyComponent>(ETComponentType.CustomPropertyComponent).GetProperty<bool>(ECustomProperty.Charge) && !unit.GetComponent<ChargeComponent>(ETComponentType.ChargeComponent).ChargeReady(current))
		{
			ChangeState(EBattleState.TurnEnd);
		}
		else if (playCtrl.turnCtrl.Start(current) == EBattleTurnFlowResult.TurnComplete)
		{
			ChangeState(EBattleState.TurnEnd);
		}
	}

	public override void OnExit()
	{
		playCtrl.turnCtrl.Stop();
	}

	public override void Dispose()
	{
	}
}
