using System.Collections.Generic;

public class StoryTriggerBornPointBuff : BaseSkillStatus
{
	private string _unitParams;

	public StoryTriggerBornPointBuff(string param, MapGridItemCtrl gridTarget)
	{
		StatusId = 10056;
		GridTarget = gridTarget;
		_unitParams = param;
		InitEventListenerInfo(74, OnStoryTrigger, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 74);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		if (BattleEventSystem.Inst != null)
		{
			RemoveEventListener(performData, 74);
		}
	}

	private void OnStoryTrigger(int id, IParam param)
	{
		OnlyGridVectorParam onlyGridVectorParam = param as OnlyGridVectorParam;
		List<GridVector> pos = onlyGridVectorParam.pos;
		for (int i = 0; i < pos.Count; i++)
		{
			if (GridTarget.gridPos == pos.get_Item(i) && !GridTarget.hasUnit)
			{
				PerformData battleData = BattleDataPool.Inst.GetBattleData<PerformData>();
				RawSummonByGridParamCommand.CreateAndExcute(battleData, _unitParams, GridTarget.gridPos);
				IReadOnlyList<BattlePerformData> performList = battleData.GetPerformList();
				for (int j = 0; j < performList.Count; j++)
				{
					BattlePerformData battlePerformData = performList.get_Item(j);
					battlePerformData.OnPerform();
				}
				battleData.Clear();
				BattleDataPool.Inst.ClearBattleData(battleData);
				break;
			}
		}
	}
}
