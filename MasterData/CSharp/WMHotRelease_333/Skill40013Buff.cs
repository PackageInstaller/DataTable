using UnityEngine;

public class Skill40013Buff : PassiveSkillCtrl
{
	private int _percent;

	private int _maxPercent;

	private int _curPercent;

	private AttributeType[] _attributes = new AttributeType[2]
	{
		AttributeType.MotorValue,
		AttributeType.FireCtrl
	};

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_percent = int.Parse(_skill.skBase.SkillParameter[0]);
		_maxPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(67, OnStatusAdd, this);
		_skillEventListener.AddEventInfo(68, OnStatusEnd, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 67);
		_skillEventListener.RawAddListener(performData, 68);
	}

	private void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (!(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _dynamicId && _curPercent < _maxPercent)
		{
			SkillStatusInfo skillStatusInfo = SkillStatusInfoCache.inst.Get(onStatusAddParam.StatusId);
			if (skillStatusInfo.IsPositive)
			{
				ChangeAttribute(onStatusAddParam.PerformData, _curPercent, _curPercent + _percent);
			}
		}
	}

	private void OnStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (!(onStatusEndParam.Target == null) && onStatusEndParam.Target.model.dynamicId == _dynamicId && _curPercent > 0)
		{
			ChangeAttribute(onStatusEndParam.PerformData, _curPercent, _curPercent - _percent);
		}
	}

	private void ChangeAttribute(PerformData performData, int oldPercent, int newPercent)
	{
		for (int i = 0; i < _attributes.Length; i++)
		{
			if (oldPercent > 0)
			{
				int changeValue = Mathf.FloorToInt((float)(_unit.model.GetOrigin(_attributes[i]) * _curPercent) * 0.01f);
				RawRevertAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, _attributes[i], changeValue);
			}
			if (newPercent > 0)
			{
				int changeValue2 = Mathf.FloorToInt((float)(_unit.model.GetOrigin(_attributes[i]) * newPercent) * 0.01f);
				RawChangeAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, _attributes[i], changeValue2);
			}
		}
		TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
		battleData.IntList.Add(oldPercent);
		battleData.IntList.Add(newPercent);
		RawTriggerCommand.CreateAndExcute(performData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, battleData, finishOnTrigger: false);
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		_curPercent = param.IntList.get_Item(1);
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		_curPercent = param.IntList.get_Item(0);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 67);
		_skillEventListener.RawRemoveListener(performData, 68);
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		ChangeAttribute(performData, _curPercent, 0);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		int count = _unit.BuffContainer.GetIsPositiveStatus(isPositive: true).Count;
		int num = Mathf.Min(count * _percent, _maxPercent);
		if (num > 0)
		{
			ChangeAttribute(performData, 0, num);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
