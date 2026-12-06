using UnityEngine;

public class Skill40208 : PassiveSkillCtrl
{
	private int _statusId1 = 474;

	private int _statusId2 = 475;

	private int _defensePercent = 5;

	private int _armorPercent = 15;

	private SkillFlag _haveStatusFlag;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_statusId1 = int.Parse(_skill.skBase.SkillParameter[0]);
		_defensePercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_statusId2 = int.Parse(_skill.skBase.SkillParameter[2]);
		_armorPercent = int.Parse(_skill.skBase.SkillParameter[3]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(67, OnStatusAdd, this);
		_skillEventListener.AddEventInfo(68, OnStatusEnd, this);
		_haveStatusFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_haveStatusFlag.SetFlag(flag: false);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 67);
		_skillEventListener.RawAddListener(performData, 68);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
	}

	private void OnBeforeDamage(int eventId, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == _unit.model.dynamicId && _unit.BuffContainer.CheckHadBuff(_statusId1) && DamageHelper.CheckIsAttackDamage(beforeDamageParam.Type))
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.IgnoreDefensePercent += _defensePercent;
			previewUnit.IsTraverse = false;
		}
	}

	private void OnStatusAdd(int eventId, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (onStatusAddParam.StatusId == _statusId2 && !(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _dynamicId && !_haveStatusFlag.GetFlag())
		{
			int num = Mathf.FloorToInt((float)(_unit.model.GetOrigin(AttributeType.MaxArmor) * _armorPercent) * 0.01f);
			float num2 = (float)(int)_unit.model.Armor * 1f / (float)(int)_unit.model.MaxArmor;
			int changeValue = Mathf.FloorToInt(num2 * (float)num);
			RawChangeAttributeCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit.model.dynamicId, _unit, AttributeType.MaxArmor, num);
			RawChangeAttributeCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit.model.dynamicId, _unit, AttributeType.Armor, changeValue);
			_haveStatusFlag.RawSetFlag(onStatusAddParam.PerformData, value: true);
		}
	}

	private void OnStatusEnd(int eventId, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (onStatusEndParam.StatusId == _statusId2 && !(onStatusEndParam.Target == null) && onStatusEndParam.Target.model.dynamicId == _dynamicId)
		{
			int changeValue = Mathf.FloorToInt((float)(_unit.model.GetOrigin(AttributeType.MaxArmor) * _armorPercent) * 0.01f);
			RawRevertAttributeCommand.CreateAndExcute(onStatusEndParam.PerformData, _unit.model.dynamicId, _unit, AttributeType.MaxArmor, changeValue);
			if ((int)_unit.model.Armor > (int)_unit.model.MaxArmor)
			{
				RawSetAttributeCommand.CreateAndExcute(onStatusEndParam.PerformData, _unit.model.dynamicId, _unit, AttributeType.Armor, _unit.model.MaxArmor);
			}
			_haveStatusFlag.RawSetFlag(onStatusEndParam.PerformData, value: false);
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 43);
		_skillEventListener.RawRemoveListener(performData, 67);
		_skillEventListener.RawRemoveListener(performData, 68);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_haveStatusFlag.Clear();
	}
}
