using System.Collections.Generic;

public class BattleProcessEndState : BattleBaseState
{
	public override void Begin(BattleStateEventParam param)
	{
		RunType = StateRunType.Running;
		PerformProcessEndParam performProcessEndParam = param as PerformProcessEndParam;
		BaseUnitCtrl unit = performProcessEndParam.Unit;
		if (!unit.model.IsDead)
		{
			if (performProcessEndParam.setNotActed)
			{
				unit.UnitAI.SetNotActed();
			}
			else
			{
				unit.UnitAI.SetActed(performProcessEndParam.hasExtraAction);
			}
		}
		PerformData performData = BattleDataPool.Inst.GetBattleData<PerformData>();
		BattleProcessEndParam checkParam = BattleDataPool.Inst.GetEventParamData<BattleProcessEndParam>();
		checkParam.Type = performProcessEndParam.ProcessType;
		checkParam.Actor = performProcessEndParam.Unit;
		if (performProcessEndParam.PerformData != null)
		{
			checkParam.ProcessTargets.AddRange(performProcessEndParam.PerformData.Targets);
		}
		checkParam.SkillId = performProcessEndParam.SkillId;
		checkParam.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(47, checkParam);
		IReadOnlyList<BattlePerformData> performList = performData.GetPerformList();
		if (performList.Count > 0)
		{
			BaseBattleScene.inst.StartCoroutine(BattlePerformState.SpecialPerform(performList, () =>
			{
				performData.Clear();
				BattleDataPool.Inst.ClearBattleData(performData);
				BattleEventSystem.Inst.DispatchEvent(115, checkParam);
				BattleDataPool.Inst.ClearEventParamData(checkParam);
				End();
			}));
		}
		else
		{
			performData.Clear();
			BattleDataPool.Inst.ClearBattleData(performData);
			BattleEventSystem.Inst.DispatchEvent(115, checkParam);
			BattleDataPool.Inst.ClearEventParamData(checkParam);
			End();
		}
		if (!performProcessEndParam.hasExtraAction && UnitForcesManager.Inst.IsPlayerCorps(unit.model.unitForcesData) && UnitManager.Inst.GetNextPlayerCanActUnit(unit.model.unitForcesData, GameCamera.inst.GetCurFocusPos()) != null && unit.model.ArmySoldier != ArmySoldier.Barbette)
		{
			BattleEventSystem.Inst.DispatchEvent(-1, null);
		}
	}

	public override void End()
	{
		BaseBattleScene.inst.BattleStory.TriggerEvents(() =>
		{
			RunType = StateRunType.End;
		});
	}
}
