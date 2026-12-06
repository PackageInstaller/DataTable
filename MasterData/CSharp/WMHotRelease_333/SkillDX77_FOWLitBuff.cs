using System.Collections.Generic;

public class SkillDX77_FOWLitBuff : BaseSkillStatus
{
	private BaseUnitCtrl _block;

	private BattleFogOfWarLogic _fow;

	private List<GridVector> _litGrids;

	private int _gridInt;

	public SkillDX77_FOWLitBuff(string param, MapGridItemCtrl gridTarget)
	{
		StatusId = 10077;
		GridTarget = gridTarget;
		InitEventListenerInfo(100, OnBlockBelongChanged, this);
		_block = GridTarget.block;
		_fow = MapCtrl.inst.FOWLogic;
		GridVector gridPos = gridTarget.gridPos;
		_gridInt = gridPos.ToInt();
		int range = 0;
		if (!string.IsNullOrEmpty(param))
		{
			range = int.Parse(param);
		}
		_litGrids = GridVectorHelper.GetRangeGrids(range, gridPos);
		_litGrids.Add(gridPos);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 100);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 100);
	}

	public void OnBlockBelongChanged(int id, IParam param)
	{
		UnitForcesChangedParam unitForcesChangedParam = param as UnitForcesChangedParam;
		if (unitForcesChangedParam.curUnitForces != unitForcesChangedParam.lastUnitForces)
		{
			List<BaseUnitCtrl> modifiedUnits = unitForcesChangedParam.modifiedUnits;
			if (modifiedUnits.Contains(_block))
			{
				bool lit = UnitForcesManager.Inst.IsPlayerFriend(unitForcesChangedParam.curUnitForces);
				FOWLitData battleData = BattleDataPool.Inst.GetBattleData<FOWLitData>();
				battleData.Init(_gridInt, lit, _litGrids);
				unitForcesChangedParam.PerformData.AppendPerform(battleData);
			}
		}
	}
}
