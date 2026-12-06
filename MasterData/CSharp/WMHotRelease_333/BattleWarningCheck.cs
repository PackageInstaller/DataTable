using UnityEngine;

public static class BattleWarningCheck
{
	public static bool Check(PerformData performParam, BaseUnitCtrl target, GridVector checkPos)
	{
		AttackWarningCheckParam eventParamData = BattleDataPool.Inst.GetEventParamData<AttackWarningCheckParam>();
		eventParamData.Target = target;
		eventParamData.TargetPos = checkPos;
		eventParamData.PerformData = performParam;
		BattleEventSystem.Inst.DispatchEvent(45, eventParamData);
		BattleDataPool.Inst.ClearEventParamData(eventParamData);
		return performParam.IsWarning;
	}

	public static void CancelReadyAnim(PerformData performParam, BaseUnitCtrl attacker)
	{
		if ((performParam.IsWarning || performParam.IsFirstStrike) && attacker.model.unitForcesData.CanOperate && attacker.model.ArmyTypes.Contains(ArmyType.Air))
		{
			AnimState state = attacker.view.animCtrl.state;
			float animDuration = attacker.view.animCtrl.GetAnimDuration(state);
			animDuration = Mathf.Min(2f, animDuration);
			PlayAnimData.RawPlayUnitAnimWithDuration(performParam, attacker, attacker.view.animCtrl.GetBackAnimState(state), animDuration, performParam.PerformListCountBeforeWarning);
		}
	}

	public static void BackToReady(PerformData performParam, BaseUnitCtrl attacker)
	{
		if ((performParam.IsWarning || performParam.IsFirstStrike) && attacker.model.unitForcesData.CanOperate && attacker.model.ArmyTypes.Contains(ArmyType.Air))
		{
			AnimState state = attacker.view.animCtrl.state;
			float animDuration = attacker.view.animCtrl.GetAnimDuration(state);
			animDuration = Mathf.Min(2f, animDuration);
			PlayAnimData.RawPlayUnitAnimWithDuration(performParam, attacker, attacker.view.animCtrl.state, animDuration, performParam.GetPerformListCount());
		}
	}
}
