using System.Collections.Generic;

public class Skill40113Buff : PassiveSkillCtrl
{
	private int _addPercent;

	private int _rate = 1;

	private AttributeType[] attributes = new AttributeType[2]
	{
		AttributeType.WeaponForce,
		AttributeType.MotorValue
	};

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_addPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		if (GameCtrl.inst.MapInfo.battleTime == BattleTime.NighttimeWithSkill || GameCtrl.inst.MapInfo.battleTime == BattleTime.Nighttime)
		{
			_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
			_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
			_rate = 2;
		}
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		if (GameCtrl.inst.MapInfo.battleTime == BattleTime.NighttimeWithSkill || GameCtrl.inst.MapInfo.battleTime == BattleTime.Nighttime)
		{
			_skillEventListener.RawAddListener(performData, 85);
		}
		SetUnitAttribute.ChangeAllAttribute(performData, _unit, _addPercent * _rate, _unit.model.dynamicId, attributes);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
	}

	public void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId != _unit.model.dynamicId)
		{
			return;
		}
		List<BaseUnitCtrl> list;
		if (_skill.Lv != 0)
		{
			list = ((_skill.Lv != 1) ? FindTargetHelper.GetSurroundingUnits(_unit, 1, GridRangeType.Sudoku) : FindTargetHelper.GetSurroundingUnits(_unit, 2));
		}
		else
		{
			list = FindTargetHelper.GetSurroundingUnits(_unit, 2, GridRangeType.Sudoku);
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (_unit.model.IsEnemyForce(list.get_Item(i).model))
			{
				return;
			}
		}
		RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(1));
	}

	public override void OnPause(PerformData performData)
	{
		if (GameCtrl.inst.MapInfo.battleTime == BattleTime.NighttimeWithSkill || GameCtrl.inst.MapInfo.battleTime == BattleTime.Nighttime)
		{
			_skillEventListener.Pause(performData);
		}
		SetUnitAttribute.RevertAllAttributeChange(performData, _unit, _addPercent * _rate, _unit.model.dynamicId, attributes);
		RawRemoveBuffCommand.CreateAndExcute(performData, _unit, null, _skill.skBase.BuffData.get_Item(0).Id);
	}

	public override void OnContinue(PerformData performData)
	{
		if (GameCtrl.inst.MapInfo.battleTime == BattleTime.NighttimeWithSkill || GameCtrl.inst.MapInfo.battleTime == BattleTime.Nighttime)
		{
			_skillEventListener.Continue(performData);
		}
		SetUnitAttribute.ChangeAllAttribute(performData, _unit, _addPercent * _rate, _unit.model.dynamicId, attributes);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		if (GameCtrl.inst.MapInfo.battleTime == BattleTime.NighttimeWithSkill || GameCtrl.inst.MapInfo.battleTime == BattleTime.Nighttime)
		{
			_skillEventListener.RawRemoveListener(performData, 85);
		}
	}

	public override void Clear()
	{
		base.Clear();
		if (GameCtrl.inst.MapInfo.battleTime == BattleTime.NighttimeWithSkill || GameCtrl.inst.MapInfo.battleTime == BattleTime.Nighttime)
		{
			_skillEventListener.Clear();
		}
	}
}
