using System.Collections.Generic;
using UnityEngine;

public class Skill40140Buff : PassiveSkillCtrl, IDefenseAreaSkill
{
	private int _changePercent;

	private SkillCounter _curCounter;

	private int _costCount;

	private int _addRequiarPercent;

	private List<int> _statusIds = new List<int>();

	private SkillEventListener _skillEventListener;

	private SkillFlag _ignoreAreaLimit;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_changePercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_curCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_curCounter.SetTimes(int.Parse(_skill.skBase.SkillParameter[1]));
		_costCount = int.Parse(_skill.skBase.SkillParameter[2]);
		_addRequiarPercent = int.Parse(_skill.skBase.SkillParameter[3]);
		_statusIds.Clear();
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(84, OnAfterCalculateDamage, this);
		_skillEventListener.AddEventInfo(81, OnBeforeAddStatus, this);
		_skillEventListener.AddEventInfo(51, OnBeforeRepair, this);
		_ignoreAreaLimit = SkillComponentManager.Inst.GetComponent<SkillFlag>();
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 84);
		_skillEventListener.RawAddListener(performData, 81);
		_skillEventListener.RawAddListener(performData, 51);
	}

	private void OnAfterCalculateDamage(int id, IParam param)
	{
		AfterCalculateDamageParam afterCalculateDamageParam = param as AfterCalculateDamageParam;
		if (_curCounter.GetCounterTimes() > 0 && afterCalculateDamageParam.Target.model.dynamicId == _unit.model.dynamicId && (afterCalculateDamageParam.DamageType == DamageType.AttackDamage || afterCalculateDamageParam.DamageType == DamageType.SkillDamage || afterCalculateDamageParam.DamageType == DamageType.BeatBackDamage || afterCalculateDamageParam.DamageType == DamageType.AttackBackDamage || afterCalculateDamageParam.DamageType == DamageType.Splash || afterCalculateDamageParam.DamageType == DamageType.Warning || afterCalculateDamageParam.DamageType == DamageType.TargetCombo || afterCalculateDamageParam.DamageType == DamageType.AddDamage) && !(afterCalculateDamageParam.Attacker == null))
		{
			Face virtualFaceTo = FaceHelper.GetVirtualFaceTo(_unit, afterCalculateDamageParam.Attacker);
			if (virtualFaceTo != Face.Behind)
			{
				afterCalculateDamageParam.DamageValue = Mathf.FloorToInt((float)(afterCalculateDamageParam.DamageValue * (100 + _changePercent)) * 0.01f);
				_curCounter.RawChangeCount(afterCalculateDamageParam.PerformData, isSet: false, -1);
			}
		}
	}

	private void OnBeforeAddStatus(int eventId, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (_unit.model.IsEnemyForce(onStatusAddParam.Target.model) || (onStatusAddParam.Target.model.DefenceArea != DefenceArea.PuLuShi && !_ignoreAreaLimit.GetFlag()) || !onStatusAddParam.Target.model.ArmyTypes.Contains(ArmyType.Land))
		{
			return;
		}
		SkillStatusInfo skillStatusInfo = SkillStatusInfoCache.inst.Get(onStatusAddParam.StatusId);
		if (!skillStatusInfo.IsPositive)
		{
			int duration = onStatusAddParam.Duration;
			if (duration >= 2)
			{
				onStatusAddParam.Duration -= _costCount;
			}
		}
	}

	private void OnBeforeRepair(int id, IParam param)
	{
		RepairValueCheckParam repairValueCheckParam = param as RepairValueCheckParam;
		if (repairValueCheckParam.Target.model.dynamicId == _dynamicId)
		{
			PreviewUnit previewUnit = repairValueCheckParam.PerformData.PreviewUnits.get_Item(repairValueCheckParam.Attacker.model.dynamicId);
			previewUnit.RepairChangePercent += _addRequiarPercent;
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
		_skillEventListener.RawRemoveListener(performData, 84);
		_skillEventListener.RawRemoveListener(performData, 81);
		_skillEventListener.RawRemoveListener(performData, 51);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_ignoreAreaLimit.Clear();
		_statusIds.Clear();
		_curCounter.Clear();
	}

	public void UnlockLimit()
	{
		_ignoreAreaLimit.SetFlag(flag: true);
	}

	public void UnlockLimitInBattle(PerformData performData)
	{
		_ignoreAreaLimit.RawSetFlag(performData, value: true);
	}

	public void RevertLimit(PerformData performData)
	{
		_ignoreAreaLimit.RawSetFlag(performData, value: false);
	}
}
