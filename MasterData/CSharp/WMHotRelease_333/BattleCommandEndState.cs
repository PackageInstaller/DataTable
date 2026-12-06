using System.Collections.Generic;

public class BattleCommandEndState : BattleBaseState
{
	public override void Begin(BattleStateEventParam param)
	{
		RunType = StateRunType.Running;
		PerformProcessEndParam eventParam = param as PerformProcessEndParam;
		BaseUnitCtrl unit = eventParam.Unit;
		PerformData performData = BattleDataPool.Inst.GetBattleData<PerformData>();
		BattleProcessEndParam checkParam = new BattleProcessEndParam();
		checkParam.Type = eventParam.ProcessType;
		checkParam.Actor = eventParam.Unit;
		if (eventParam.PerformData != null)
		{
			checkParam.ProcessTargets.AddRange(eventParam.PerformData.Targets);
		}
		checkParam.SkillId = eventParam.SkillId;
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
				if (eventParam.PerformData != null)
				{
					eventParam.PerformData.Clear();
				}
				End();
			}));
		}
		else
		{
			performData.Clear();
			BattleDataPool.Inst.ClearBattleData(performData);
			BattleEventSystem.Inst.DispatchEvent(115, checkParam);
			if (eventParam.PerformData != null)
			{
				eventParam.PerformData.Clear();
			}
			End();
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
