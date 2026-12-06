public class Skill40091Buff : PassiveSkillCtrl
{
	private int _addRange;

	private int _layer;

	private int _targetSkillId = 10071;

	private int _targetSkillId2 = 10070;

	private SkillFlag _isAddSkillRangeFlag;

	private SkillFlag _isAddAttackRangeFlag;

	private int _statusId;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_statusId = int.Parse(_skill.skBase.SkillParameter[0]);
		_layer = int.Parse(_skill.skBase.SkillParameter[1]);
		_addRange = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
		_skillEventListener.AddEventInfo(138, OnSetUnitNotActed, this);
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(3, OnUnitReachGrid, this);
		_skillEventListener.AddEventInfo(37, OnVirtualMoveStateEnd, this);
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
		_isAddSkillRangeFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_isAddSkillRangeFlag.SetFlag(flag: false);
		_isAddAttackRangeFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_isAddAttackRangeFlag.SetFlag(flag: false);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 0);
		_skillEventListener.RawAddListener(performData, 138);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 3);
		_skillEventListener.RawAddListener(performData, 37);
		_skillEventListener.RawAddListener(performData, 85);
	}

	private void OnBattleRound(int id, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		RawAddBuffCommand.CreateAndExcute(battleRoundEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		int curBuffLayer = GetCurBuffLayer();
		_unit.view.ChangeSkin("skin" + curBuffLayer);
		if (curBuffLayer >= _layer && !_isAddSkillRangeFlag.GetFlag())
		{
			AddSkillRange(battleRoundEvtParam.PerformData);
		}
		if (_isAddAttackRangeFlag.GetFlag())
		{
			RevertAttackRange(battleRoundEvtParam.PerformData);
		}
	}

	private void OnSetUnitNotActed(int id, IParam param)
	{
		OnlyUnitIdEvtParam onlyUnitIdEvtParam = param as OnlyUnitIdEvtParam;
		if (onlyUnitIdEvtParam.dynamicId == _dynamicId && _isAddAttackRangeFlag.GetFlag())
		{
			RevertAttackRange(onlyUnitIdEvtParam.PerformData);
		}
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == _unit.model.dynamicId)
		{
			BaseSkillStatus status = _unit.BuffContainer.GetStatus(_statusId);
			if (status != null && status.GetLayer() >= 2)
			{
				PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
				previewUnit.IgnoreDodge = true;
			}
		}
	}

	private int GetCurBuffLayer()
	{
		return _unit.BuffContainer.GetStatus(_statusId)?.GetLayer() ?? 0;
	}

	private void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (battleReachGridEvtParam.dynamicId != _dynamicId || battleReachGridEvtParam.isForceChangePos)
		{
			return;
		}
		int curBuffLayer = GetCurBuffLayer();
		if (!battleReachGridEvtParam.isChangePos)
		{
			string skin = ((curBuffLayer != 0) ? ("skin" + curBuffLayer) : "default");
			_unit.view.ChangeSkinForPreview(skin);
		}
		else
		{
			if (curBuffLayer == 0)
			{
				return;
			}
			int num = battleReachGridEvtParam.toPos.ManhattanDistanceTo(battleReachGridEvtParam.leavePos);
			int num2 = 0;
			if (num > curBuffLayer)
			{
				num2 = 0;
				RawReduceBuffLayerCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, _unit, _statusId, curBuffLayer);
				RawSkinChangeCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, _unit, "default");
			}
			else
			{
				num2 = curBuffLayer - num;
				RawReduceBuffLayerCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, _unit, _statusId, num);
				string skinName = ((num2 != 0) ? ("skin" + num2) : "default");
				RawSkinChangeCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, _unit, skinName);
			}
			RawTriggerCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 5, null, finishOnTrigger: false);
			if (num2 < _layer)
			{
				if (_isAddSkillRangeFlag.GetFlag())
				{
					RevertSkillRange(battleReachGridEvtParam.PerformData);
				}
				if (_isAddAttackRangeFlag.GetFlag())
				{
					RevertAttackRange(battleReachGridEvtParam.PerformData);
				}
			}
		}
	}

	public virtual void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId == _dynamicId && battleUnitActEndAddBuff.Type != PerformProcessType.AttackBack && battleUnitActEndAddBuff.Type != PerformProcessType.SkillBack)
		{
			if (_skill.skBase.BuffData.Count > 1)
			{
				RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(1));
			}
			int curBuffLayer = GetCurBuffLayer();
			if (curBuffLayer >= _layer && !_isAddAttackRangeFlag.GetFlag())
			{
				AddAttackRange(battleUnitActEndAddBuff.PerformData);
			}
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		if (_isAddSkillRangeFlag.GetFlag())
		{
			RevertSkillRange(performData);
		}
		if (_isAddAttackRangeFlag.GetFlag())
		{
			RevertAttackRange(performData);
		}
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		int curBuffLayer = GetCurBuffLayer();
		if (curBuffLayer >= _layer)
		{
			if (!_isAddSkillRangeFlag.GetFlag())
			{
				AddSkillRange(performData);
			}
			if (!_isAddAttackRangeFlag.GetFlag())
			{
				AddAttackRange(performData);
			}
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 0);
		_skillEventListener.RawRemoveListener(performData, 138);
		_skillEventListener.RawRemoveListener(performData, 43);
		_skillEventListener.RawRemoveListener(performData, 3);
		_skillEventListener.RawRemoveListener(performData, 37);
		_skillEventListener.RawRemoveListener(performData, 85);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_isAddAttackRangeFlag.Clear();
		_isAddSkillRangeFlag.Clear();
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 5)
		{
			BattleUI.inst.SelectUnitUIAnim.self.RefreshBuffLayer();
		}
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
	}

	private void AddSkillRange(PerformData performData)
	{
		if (!_isAddSkillRangeFlag.GetFlag())
		{
			ChangeShotRangeData.RawChangeShootRange(performData, _unit, _addRange, _targetSkillId2);
			ChangeShotRangeData.RawChangeShootRange(performData, _unit, _addRange, _targetSkillId);
			_isAddSkillRangeFlag.RawSetFlag(performData, value: true);
		}
	}

	private void RevertSkillRange(PerformData performData)
	{
		if (_isAddSkillRangeFlag.GetFlag())
		{
			ChangeShotRangeData.RawChangeShootRange(performData, _unit, -_addRange, _targetSkillId2);
			ChangeShotRangeData.RawChangeShootRange(performData, _unit, -_addRange, _targetSkillId);
			_isAddSkillRangeFlag.RawSetFlag(performData, value: false);
		}
	}

	private void AddAttackRange(PerformData performData)
	{
		if (!_isAddAttackRangeFlag.GetFlag())
		{
			ChangeShotRangeData.RawChangeShootRange(performData, _unit, _addRange, -1);
			_isAddAttackRangeFlag.RawSetFlag(performData, value: true);
		}
	}

	private void RevertAttackRange(PerformData performData)
	{
		if (_isAddAttackRangeFlag.GetFlag())
		{
			ChangeShotRangeData.RawChangeShootRange(performData, _unit, -_addRange, -1);
			_isAddAttackRangeFlag.RawSetFlag(performData, value: false);
		}
	}

	private void OnVirtualMoveStateEnd(int id, IParam param)
	{
		int dynamicId = (param as BattleVirtualMoveStateEndEvtParam).DynamicId;
		if (dynamicId == _unit.model.dynamicId)
		{
			_unit.view.RevertSkin();
		}
	}
}
