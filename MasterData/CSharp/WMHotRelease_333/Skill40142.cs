using System;

public class Skill40142 : PassiveSkillCtrl
{
	private int _targetStatusId;

	private int _extraAddLayer = 1;

	private int _perAddAttackBackRangeLayer = 2;

	private int _maxTriggerCountPerRound = 1;

	private SkillCounter _curAddAttackBackRange;

	private SkillCounter _leftReplaceCount;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_targetStatusId = _skill.skBase.BuffData.get_Item(0).Id;
		_extraAddLayer = int.Parse(_skill.skBase.SkillParameter[0]);
		_perAddAttackBackRangeLayer = int.Parse(_skill.skBase.SkillParameter[1]);
		_maxTriggerCountPerRound = int.Parse(_skill.skBase.SkillParameter[2]);
		_curAddAttackBackRange = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_leftReplaceCount = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
		_skillEventListener.AddEventInfo(138, OnSetUnitNotActed, this);
		_skillEventListener.AddEventInfo(109, OnCheckReplaceAttacked, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 85);
		_skillEventListener.RawAddListener(performData, 0);
		_skillEventListener.RawAddListener(performData, 138);
		_skillEventListener.RawAddListener(performData, 109);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 85);
		_skillEventListener.RawRemoveListener(performData, 0);
		_skillEventListener.RawRemoveListener(performData, 138);
		_skillEventListener.RawRemoveListener(performData, 109);
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId != _dynamicId)
		{
			return;
		}
		StatusData statusData = new StatusData(_skill.skBase.BuffData.get_Item(0));
		if (battleUnitActEndAddBuff.Type != PerformProcessType.Attack)
		{
			if (battleUnitActEndAddBuff.Type == PerformProcessType.Skill)
			{
				if (!(battleUnitActEndAddBuff.CheckParm is SkillCheckParam skillCheckParam) || skillCheckParam.SkillInfo.skBase.SkillType != SkillType.Attack)
				{
					statusData.Layer += _extraAddLayer;
				}
			}
			else
			{
				statusData.Layer += _extraAddLayer;
			}
		}
		RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, statusData);
		if (battleUnitActEndAddBuff.Type != PerformProcessType.AttackBack && battleUnitActEndAddBuff.Type != PerformProcessType.SkillBack)
		{
			int curBuffLayer = GetCurBuffLayer();
			int num = curBuffLayer / _perAddAttackBackRangeLayer;
			if (_curAddAttackBackRange.GetCounterTimes() != num)
			{
				int num2 = num - _curAddAttackBackRange.GetCounterTimes();
				ChangeShotRangeData.RawChangeShootRange(battleUnitActEndAddBuff.PerformData, _unit, num2, -1);
				_curAddAttackBackRange.RawChangeCount(battleUnitActEndAddBuff.PerformData, isSet: false, num2);
			}
		}
	}

	private void OnBattleRound(int id, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		_leftReplaceCount.RawChangeCount(battleRoundEvtParam.PerformData, isSet: true, _maxTriggerCountPerRound);
		RawRevertAttackRange(battleRoundEvtParam.PerformData);
	}

	private void OnSetUnitNotActed(int id, IParam param)
	{
		OnlyUnitIdEvtParam onlyUnitIdEvtParam = param as OnlyUnitIdEvtParam;
		if (onlyUnitIdEvtParam.dynamicId == _dynamicId)
		{
			RawRevertAttackRange(onlyUnitIdEvtParam.PerformData);
		}
	}

	private void OnCheckReplaceAttacked(int id, IParam param)
	{
		ReplaceAttackedParam replaceAttackedParam = param as ReplaceAttackedParam;
		if (_leftReplaceCount.GetCounterTimes() == 0 || replaceAttackedParam.ReplaceTarget != null || replaceAttackedParam.OriginTarget.model.isBigUnit || replaceAttackedParam.OriginTarget.model.ArmySoldier == ArmySoldier.Barbette || !SkillTargetsHelper.IsSkillTarget(_unit.model, _skill.skBase, _unit.model.pos, replaceAttackedParam.OriginTarget))
		{
			return;
		}
		BaseSkillStatus status = _unit.BuffContainer.GetStatus(_targetStatusId);
		StatusData statusData = _skill.skBase.BuffData.get_Item(1);
		if (status == null)
		{
			SkillStatusInfo skillStatusInfo = SkillStatusInfoCache.inst.Get(_targetStatusId);
			string scriptName = skillStatusInfo.ScriptName;
			Type type = Type.GetType(scriptName);
			BaseSkillStatus baseSkillStatus = Activator.CreateInstance(type) as BaseSkillStatus;
			_unit.BuffContainer.OnlyAddBuff(baseSkillStatus);
			baseSkillStatus.InitStatus(_unit, _unit, null, statusData, skillStatusInfo);
		}
		else
		{
			int remainLayer = status.GetRemainLayer();
			if (remainLayer > 0)
			{
				int number = ((remainLayer > statusData.Layer) ? statusData.Layer : remainLayer);
				status.AddLayer(number);
			}
			status.SetDuration(statusData.Duration);
		}
		int curBuffLayer = GetCurBuffLayer();
		int num = curBuffLayer / _perAddAttackBackRangeLayer;
		if (_curAddAttackBackRange.GetCounterTimes() != num)
		{
			int changeValue = num - _curAddAttackBackRange.GetCounterTimes();
			_unit.model.AttackRangeChange(changeValue);
			_curAddAttackBackRange.SetTimes(num);
		}
		_leftReplaceCount.SetTimes(_leftReplaceCount.GetCounterTimes() - 1);
		replaceAttackedParam.ReplaceTarget = _unit;
	}

	private int GetCurBuffLayer()
	{
		return _unit.BuffContainer.GetStatus(_targetStatusId)?.GetLayer() ?? 0;
	}

	private void RawRevertAttackRange(PerformData performData)
	{
		if (_curAddAttackBackRange.GetCounterTimes() != 0)
		{
			ChangeShotRangeData.RawChangeShootRange(performData, _unit, -_curAddAttackBackRange.GetCounterTimes(), -1);
			_curAddAttackBackRange.RawChangeCount(performData, isSet: true, 0);
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		RawRevertAttackRange(performData);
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
