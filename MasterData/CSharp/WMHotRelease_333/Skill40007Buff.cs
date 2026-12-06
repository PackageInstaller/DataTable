using System.Collections.Generic;
using UnityEngine;

public class Skill40007Buff : PassiveSkillCtrl
{
	private int _range;

	private int _count;

	private ModifyAttributeData _attrData;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_range = int.Parse(_skill.skBase.SkillParameter[0]);
		_count = int.Parse(_skill.skBase.SkillParameter[1]);
		_attrData = new ModifyAttributeData(_skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(15, OnUnitActEnd, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 15);
	}

	private void OnUnitActEnd(int id, IParam param)
	{
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
		if (battleUnitActEndEvtParam.dynamicId != _dynamicId)
		{
			return;
		}
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		List<BaseUnitCtrl> allAliveUnitByTypeWithoutSelf = UnitManager.Inst.GetAllAliveUnitByTypeWithoutSelf(_unit.model.unitForce, _dynamicId);
		for (int i = 0; i < allAliveUnitByTypeWithoutSelf.Count; i++)
		{
			if (IsLimitedUnit(allAliveUnitByTypeWithoutSelf.get_Item(i)))
			{
				list.Add(allAliveUnitByTypeWithoutSelf.get_Item(i));
			}
		}
		list.Sort(SortByArmorPercentAscending);
		for (int j = 0; j < Mathf.Min(_count, list.Count); j++)
		{
			float num = _attrData.ModifyValue;
			if (!_attrData.IsValue)
			{
				num = ((!_attrData.UseOrigin) ? ((float)list.get_Item(j).model.GetDynamic(_attrData.BaseType) * (num * 0.01f)) : ((float)list.get_Item(j).model.GetOrigin(_attrData.BaseType) * (num * 0.01f)));
			}
			RawPassiveRepairCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, _unit, list.get_Item(j), Mathf.RoundToInt(num), onlyArmor: true);
		}
	}

	private bool IsLimitedUnit(BaseUnitCtrl unit)
	{
		if ((int)unit.model.MaxArmor == 0)
		{
			return false;
		}
		int num = _unit.model.pos.ManhattanDistanceTo(unit.model.pos);
		return num <= _range && unit.model.ArmyTypes.Contains(ArmyType.Land);
	}

	private int SortByArmorPercentAscending(BaseUnitCtrl a, BaseUnitCtrl b)
	{
		return (a.model.GetDynamic(AttributeType.Armor) / a.model.GetDynamic(AttributeType.MaxArmor) > b.model.GetDynamic(AttributeType.Armor) / b.model.GetDynamic(AttributeType.MaxArmor)) ? 1 : (-1);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 15);
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
