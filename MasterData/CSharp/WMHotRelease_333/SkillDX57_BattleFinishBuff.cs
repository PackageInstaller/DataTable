using System.Collections.Generic;

public class SkillDX57_BattleFinishBuff : BaseSkillStatus
{
	private List<int> _cardIds = new List<int>();

	public SkillDX57_BattleFinishBuff(string param, MapGridItemCtrl gridTarget)
	{
		StatusId = 10057;
		GridTarget = gridTarget;
		InitEventListenerInfo(3, OnUnitReachGrid, this);
		string[] array = param.Split('#');
		for (int i = 0; i < array.Length; i++)
		{
			_cardIds.Add(int.Parse(array[i]));
		}
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 3);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 3);
	}

	private void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (!(battleReachGridEvtParam.toPos != GridTarget.gridPos))
		{
			BaseUnitModel curUnit = GridTarget.curUnit;
			if ((_cardIds.Contains(curUnit.cardId) || _cardIds.Contains(0)) && !UnitForcesManager.Inst.IsPlayerFriend(curUnit.unitForce) && curUnit.curOccupyGrids.ContainsGridVector(GridTarget.gridPos))
			{
				DX57PerformData battleData = BattleDataPool.Inst.GetBattleData<DX57PerformData>();
				battleData.Init(GridTarget);
				battleData.PreExcute();
				battleReachGridEvtParam.PerformData.AppendPerform(battleData);
			}
		}
	}
}
