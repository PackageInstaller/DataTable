using System;

public class Skill40232 : PassiveSkillCtrl
{
	private SkillFlag _flag;

	private int _leftMoveValue;

	private SkillEventListener _skillEventListener;

	private int _triggerHpArmorPercent = 90;

	private StatusData _storageMoveValueBuffData;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_triggerHpArmorPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_storageMoveValueBuffData = _skill.skBase.BuffData.get_Item(0);
		_flag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(1, OnUnitHPAndArmorChange, this);
		_skillEventListener.AddEventInfo(3, OnUnitReachGrid, this);
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 1);
		_skillEventListener.RawAddListener(performData, 3);
		_skillEventListener.RawAddListener(performData, 85);
		CheckChangeMoveValue(performData, (int)_unit.model.Hp + (int)_unit.model.Armor);
	}

	private void OnUnitHPAndArmorChange(int id, IParam param)
	{
		UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = param as UnitHpAndArmorChangeEvtParam;
		if (unitHpAndArmorChangeEvtParam.DynamicId == _dynamicId)
		{
			CheckChangeMoveValue(unitHpAndArmorChangeEvtParam.PerformData, unitHpAndArmorChangeEvtParam.NewHp + unitHpAndArmorChangeEvtParam.NewArmor);
		}
	}

	private void CheckChangeMoveValue(PerformData performData, int newHpAndArmor)
	{
		int num = (int)_unit.model.MaxHp + (int)_unit.model.MaxArmor;
		if ((float)newHpAndArmor >= Convert.ToSingle((float)(num * _triggerHpArmorPercent) * 0.01f) && !_flag.GetFlag())
		{
			RawChangeAttributeCommand.CreateAndExcute(performData, _dynamicId, _unit, AttributeType.MoveValue, 1);
			_flag.RawSetFlag(performData, value: true);
		}
		else if ((float)newHpAndArmor < Convert.ToSingle((float)(num * _triggerHpArmorPercent) * 0.01f) && _flag.GetFlag())
		{
			RawRevertAttributeCommand.CreateAndExcute(performData, _dynamicId, _unit, AttributeType.MoveValue, 1);
			_flag.RawSetFlag(performData, value: false);
		}
	}

	private void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (battleReachGridEvtParam.dynamicId == _dynamicId)
		{
			int num = battleReachGridEvtParam.toPos.ManhattanDistanceTo(battleReachGridEvtParam.leavePos);
			_leftMoveValue = _unit.model.GetDynamic(AttributeType.MoveValue) - num;
		}
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.Attacker.model.dynamicId == _dynamicId && battleUnitActEndAddBuff.Type != PerformProcessType.AttackBack && battleUnitActEndAddBuff.Type != PerformProcessType.SkillBack && _leftMoveValue > 0)
		{
			_storageMoveValueBuffData.Layer = _leftMoveValue;
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, _storageMoveValueBuffData);
			_leftMoveValue = 0;
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 1);
		_skillEventListener.RawRemoveListener(performData, 3);
		_skillEventListener.RawRemoveListener(performData, 85);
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
		_flag.Clear();
		_skillEventListener.Clear();
	}
}
