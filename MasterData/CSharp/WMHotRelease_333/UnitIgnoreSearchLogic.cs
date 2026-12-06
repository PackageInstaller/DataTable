using System.Collections.Generic;

public class UnitIgnoreSearchLogic : BaseSkillLogic
{
	private string _ignoreType = "0";

	private string _effectType = "1";

	private int _buffId = -1;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_ignoreType = data.SkillParamDic.get_Item("ignore_type").ToString();
		if (data.SkillParamDic.ContainsKey("effect_type"))
		{
			_effectType = data.SkillParamDic.get_Item("effect_type").ToString();
		}
		if (data.SkillParamDic.ContainsKey("buff_id"))
		{
			_buffId = int.Parse(data.SkillParamDic.get_Item("buff_id").ToString());
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		BeforeSearchPararm beforeSearchPararm = inputData.EventParam as BeforeSearchPararm;
		BaseUnitModel baseUnitModel;
		if (_grid != null)
		{
			if (!_grid.hasUnit)
			{
				return PerformData.NextPerform[0];
			}
			baseUnitModel = _grid.curUnit;
			if (baseUnitModel.isBigUnit)
			{
				List<GridVector> curOccupyGrids = baseUnitModel.curOccupyGrids;
				for (int i = 0; i < curOccupyGrids.Count; i++)
				{
					MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(curOccupyGrids.get_Item(i));
					if (byPos != null && !byPos.BuffContainer.CheckHadBuff(_buffId))
					{
						return PerformData.NextPerform[0];
					}
				}
			}
			if (_effectType == "0")
			{
				BaseBuffDriver baseBuffDriver = _grid.BuffContainer.GetStatus(_buffId) as BaseBuffDriver;
				UnitForces attackerForce = baseBuffDriver.AttackerForce;
				if (baseUnitModel.IsEnemyForce(attackerForce))
				{
					return PerformData.NextPerform[0];
				}
			}
		}
		else
		{
			baseUnitModel = _unit.model;
		}
		if (!CheckIgnoreType(beforeSearchPararm.Attacker, baseUnitModel))
		{
			return PerformData.NextPerform[0];
		}
		if (beforeSearchPararm.IgnoreTarget.ContainsKey(baseUnitModel.dynamicId))
		{
			return PerformData.NextPerform[0];
		}
		beforeSearchPararm.IgnoreTarget.Add(baseUnitModel.dynamicId, 1);
		return PerformData.NextPerform[0];
	}

	private bool CheckIgnoreType(BaseUnitModel attacker, BaseUnitModel target)
	{
		if (_ignoreType == "0")
		{
			return !attacker.IsEnemyForce(target);
		}
		if (_ignoreType == "1")
		{
			return attacker.IsEnemyForce(target);
		}
		return true;
	}

	public override void Clear()
	{
		base.Clear();
	}
}
