using System.Collections.Generic;

public class Skill10092 : ActiveSkillCtrl
{
	private SkillSearchUnitAroundPos _aroundPos;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		if (SkillInfo.Lv == 4)
		{
			int range = 2;
			_aroundPos = new SkillSearchUnitAroundPos(range, isManhattan: false);
			BattleEventSystem.Inst.AddEventListener(49, OnBeforePerformCheck, this);
		}
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}

	private void OnBeforePerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId != _unit.model.dynamicId || performCheckParam.Type != PerformProcessType.Skill || !(performCheckParam.CheckParm is SkillCheckParam skillCheckParam) || skillCheckParam.SkillInfo.ID != 10092)
		{
			return;
		}
		List<int> list = _aroundPos.OnSearch(_unit.model.pos);
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(list.get_Item(i));
			if (!unitCtrl.model.IsEnemyForce(_unit.model.unitForce) && unitCtrl.model.ArmyTypes.Contains(ArmyType.Land) && !unitCtrl.model.isBlock)
			{
				num++;
			}
		}
		if (num != 0)
		{
			StatusData statusData = new StatusData(SkillInfo.skBase.BuffData.get_Item(0));
			statusData.Layer = num;
			RawAddBuffCommand.CreateAndExcute(performCheckParam.PerformData, _unit, _unit, statusData);
		}
	}

	public override void Clear()
	{
		base.Clear();
		if (SkillInfo.Lv == 4)
		{
			_aroundPos.OnClear();
			_aroundPos = null;
			BattleEventSystem.Inst.RemoveEventListener(49, OnBeforePerformCheck, this);
		}
	}
}
