using System.Collections.Generic;

public class Skill40189Buff : PassiveSkillCtrl
{
	private int _layer1 = 2;

	private int _layer2 = 5;

	private int _statusId1 = 38;

	private int _statusId2 = 370;

	private int _statusId3 = 88;

	private int _addRange = 1;

	private int _addCount = 1;

	private int _addDamagePercent = 20;

	private bool _interruptRemove;

	private SkillEventListener _skillEventListener;

	private SkillFlag _flag;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_addDamagePercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_flag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(59, OnAfterDamage, this);
		_skillEventListener.AddEventInfo(67, OnStatusAdd, this);
		_skillEventListener.AddEventInfo(68, OnStatusEnd, this);
		_skillEventListener.AddEventInfo(122, OnBeforeRemoveStatus, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 59);
		_skillEventListener.RawAddListener(performData, 67);
		_skillEventListener.RawAddListener(performData, 68);
		_skillEventListener.RawAddListener(performData, 122);
	}

	private void OnBeforeDamage(int eventId, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == _unit.model.dynamicId && DamageHelper.CheckIsActiveDamage(beforeDamageParam.Type))
		{
			BaseSkillStatus status = _unit.BuffContainer.GetStatus(_statusId2);
			if (status != null && status.GetLayer() == _layer2)
			{
				PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
				previewUnit.IgnoreDodge = true;
				previewUnit.DamageChangePercent += _addDamagePercent;
			}
		}
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (!(onAfterDamageEventParam.attacker == null) && onAfterDamageEventParam.attacker.model.dynamicId == _unit.model.dynamicId && onAfterDamageEventParam.damageType == DamageType.TargetCombo)
		{
			_interruptRemove = true;
			RawAddBuffCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		}
	}

	private void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (onStatusAddParam.StatusId == _statusId3 && _flag.GetFlag() && _unit.BuffContainer.CheckHadBuff(_statusId3))
		{
			RawCounterCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit, 1, TriggerFrom.Buff, _statusId3, finishOnCount0: false);
		}
		if (onStatusAddParam.StatusId != _statusId2 || onStatusAddParam.Target == null || onStatusAddParam.Target.model.dynamicId != _unit.model.dynamicId || _flag.GetFlag())
		{
			return;
		}
		BaseSkillStatus status = _unit.BuffContainer.GetStatus(_statusId2);
		if (status.GetLayer() >= _layer1)
		{
			ChangeShootRange(onStatusAddParam.PerformData, _addRange);
			if (_unit.BuffContainer.CheckHadBuff(_statusId3))
			{
				RawCounterCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit, 1, TriggerFrom.Buff, _statusId3, finishOnCount0: false);
			}
			_flag.RawSetFlag(onStatusAddParam.PerformData, value: true);
		}
	}

	private void OnStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (onStatusEndParam.StatusId != _statusId2 || onStatusEndParam.Target == null || onStatusEndParam.Target.model.dynamicId != _unit.model.dynamicId || !_flag.GetFlag())
		{
			return;
		}
		ChangeShootRange(onStatusEndParam.PerformData, -_addRange);
		BaseSkillStatus status = _unit.BuffContainer.GetStatus(_statusId3);
		if (status != null)
		{
			ICounter counter = status as ICounter;
			if (counter.CurrentCount() > 0)
			{
				RawCounterCommand.CreateAndExcute(onStatusEndParam.PerformData, _unit, -1, TriggerFrom.Buff, _statusId3, finishOnCount0: false);
			}
		}
		_flag.RawSetFlag(onStatusEndParam.PerformData, value: false);
	}

	private void OnBeforeRemoveStatus(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (onStatusEndParam.StatusId == _statusId1 && onStatusEndParam.Target.model.dynamicId == _unit.model.dynamicId && _interruptRemove)
		{
			_interruptRemove = false;
			onStatusEndParam.InterruptRemove = true;
		}
	}

	private void ChangeShootRange(PerformData performData, int range)
	{
		ChangeShotRangeData.RawChangeShootRange(performData, _unit, range, -1);
		List<SkillInfo> activeSkill = _unit.model.ActiveSkill;
		for (int i = 0; i < activeSkill.Count; i++)
		{
			ChangeShotRangeData.RawChangeShootRange(performData, _unit, range, activeSkill.get_Item(i).ID);
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		if (!_flag.GetFlag())
		{
			return;
		}
		ChangeShootRange(performData, -_addRange);
		BaseSkillStatus status = _unit.BuffContainer.GetStatus(_statusId3);
		if (status != null)
		{
			ICounter counter = status as ICounter;
			if (counter.CurrentCount() > 0)
			{
				RawCounterCommand.CreateAndExcute(performData, _unit, -1, TriggerFrom.Buff, _statusId3, finishOnCount0: false);
			}
		}
		_flag.RawSetFlag(performData, value: false);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		BaseSkillStatus status = _unit.BuffContainer.GetStatus(_statusId2);
		if (status.GetLayer() >= _layer1)
		{
			ChangeShootRange(performData, _addRange);
			if (_unit.BuffContainer.CheckHadBuff(_statusId3))
			{
				RawCounterCommand.CreateAndExcute(performData, _unit, 1, TriggerFrom.Buff, _statusId3, finishOnCount0: false);
			}
			_flag.RawSetFlag(performData, value: true);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 43);
		_skillEventListener.RawRemoveListener(performData, 59);
		_skillEventListener.RawRemoveListener(performData, 67);
		_skillEventListener.RawRemoveListener(performData, 68);
		_skillEventListener.RawRemoveListener(performData, 122);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_flag.Clear();
	}
}
