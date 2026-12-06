using System.Collections.Generic;

public class Skill45161 : PassiveSkillCtrl
{
	private int _transferPercent;

	private SkillEventListener _skillEventListener;

	private SkillFlag _skillFlag;

	private int _realTransferDamage;

	private BaseUnitCtrl _maxHpQiShi;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_unit.BuffContainer.AddPassiveTag(BuffTag.PreventControlTag);
		_transferPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(124, OnGetRealDamage, this);
		_skillEventListener.AddEventInfo(59, OnAfterDamage, this);
		_skillEventListener.AddEventInfo(4, OnUnitDead, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 124);
		_skillEventListener.RawAddListener(performData, 59);
		_skillEventListener.RawAddListener(performData, 4);
	}

	private void OnBeforeDamage(int eventId, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.Target.model.dynamicId != _dynamicId || (beforeDamageParam.Type != DamageType.SkillDamage && beforeDamageParam.Type != DamageType.AttackDamage))
		{
			return;
		}
		List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(_unit.model, _skill.skBase, _unit.model.pos);
		bool flag = false;
		foreach (BaseUnitCtrl item in skillTargets)
		{
			if (item.model.BattleGroup == BattleGroup.Qishi)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		_skillFlag.RawSetFlag(beforeDamageParam.PerformData, value: true);
		_maxHpQiShi = null;
		foreach (BaseUnitCtrl item2 in skillTargets)
		{
			if (item2.model.BattleGroup == BattleGroup.Qishi && (_maxHpQiShi == null || (int)item2.model.Hp > (int)_maxHpQiShi.model.Hp))
			{
				_maxHpQiShi = item2;
			}
		}
		beforeDamageParam.PerformData.TryAddPreviewUnit(_maxHpQiShi);
		PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
		previewUnit.TransferPercent = _transferPercent;
		previewUnit.TransferTarget = _maxHpQiShi;
		previewUnit.ShowTransferTimeline = false;
	}

	private void OnGetRealDamage(int id, IParam param)
	{
		if (_skillFlag.GetFlag())
		{
			AfterCalculateDamageParam afterCalculateDamageParam = param as AfterCalculateDamageParam;
			if (_maxHpQiShi.model.dynamicId == _dynamicId && afterCalculateDamageParam.DamageType == DamageType.TransferDamage)
			{
				_realTransferDamage = afterCalculateDamageParam.DamageValue;
			}
		}
	}

	private void OnAfterDamage(int id, IParam param)
	{
		if (_skillFlag.GetFlag())
		{
			OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
			if (onAfterDamageEventParam.target.model.dynamicId == _dynamicId && (onAfterDamageEventParam.damageType == DamageType.SkillDamage || onAfterDamageEventParam.damageType == DamageType.AttackDamage))
			{
				RawPassiveRepairCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, _unit, _unit, _realTransferDamage, onlyArmor: false);
				_skillFlag.RawSetFlag(onAfterDamageEventParam.PerformData, value: false);
			}
		}
	}

	private void OnUnitDead(int eventId, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
		if (!unitCtrl.model.IsEnemyForce(_unit.model) && unitCtrl.model.BattleGroup == BattleGroup.Qishi)
		{
			RawAddBuffCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		_unit.BuffContainer.RemovePassiveTag(BuffTag.PreventControlTag);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		_unit.BuffContainer.AddPassiveTag(BuffTag.PreventControlTag);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 43);
		_skillEventListener.RawRemoveListener(performData, 124);
		_skillEventListener.RawRemoveListener(performData, 59);
		_skillEventListener.RawRemoveListener(performData, 4);
	}

	public override void Clear()
	{
		base.Clear();
		_skillFlag.Clear();
		_skillEventListener.Clear();
	}
}
