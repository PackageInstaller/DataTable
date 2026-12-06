using UnityEngine;

public class Skill40095Buff : PassiveSkillCtrl
{
	private int _moveValue;

	private int _statusID;

	private int _skillID;

	private int _addPercent;

	private AttributeType[] _attributes = new AttributeType[2]
	{
		AttributeType.WeaponForce,
		AttributeType.FireCtrl
	};

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_moveValue = int.Parse(_skill.skBase.SkillParameter[0]);
		_statusID = int.Parse(_skill.skBase.SkillParameter[1]);
		_addPercent = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener.AddEventInfo(67, OnStatusAdd, this);
		_skillEventListener.AddEventInfo(68, OnStatusEnd, this);
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 67);
		_skillEventListener.RawAddListener(performData, 68);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 85);
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId != _unit.model.dynamicId)
		{
			return;
		}
		if (battleUnitActEndAddBuff.Type == PerformProcessType.Attack)
		{
			if (!(battleUnitActEndAddBuff.CheckParm is AttackCheckParam attackCheckParam) || attackCheckParam.Attacker.model.dynamicId != _unit.model.dynamicId)
			{
				return;
			}
		}
		else if (battleUnitActEndAddBuff.Type != PerformProcessType.Skill || !(battleUnitActEndAddBuff.CheckParm is SkillCheckParam skillCheckParam) || skillCheckParam.Attacker.model.dynamicId != _unit.model.dynamicId || skillCheckParam.SkillInfo.skBase.SkillType != SkillType.Attack)
		{
			return;
		}
		ExtraMoveEventParam extraMoveEventParam = new ExtraMoveEventParam();
		extraMoveEventParam.SkillId = _skill.ID;
		extraMoveEventParam.Attacker = _unit;
		extraMoveEventParam.MoveValue = _moveValue;
		battleUnitActEndAddBuff.PerformData.AddExtraAction(BattleStateType.ExtraMovePerformState, extraMoveEventParam);
		BaseSkillStatus status = _unit.BuffContainer.GetStatus(430);
		if (status != null)
		{
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, status.statusInfo.AppendStatus.get_Item(0));
		}
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == _unit.model.dynamicId && DamageHelper.CheckIsActiveDamage(beforeDamageParam.Type) && _unit.BuffContainer.CheckHadBuff(_statusID))
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(_unit.model.dynamicId);
			previewUnit.DamageAppendBuff.Add(_skill.skBase.BuffData.get_Item(0));
		}
	}

	private void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (onStatusAddParam.StatusId == _statusID && !(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			for (int i = 0; i < _attributes.Length; i++)
			{
				int changeValue = Mathf.FloorToInt((float)(_unit.model.GetOrigin(_attributes[i]) * _addPercent) * 0.01f);
				RawChangeAttributeCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit.model.dynamicId, _unit, _attributes[i], changeValue);
			}
		}
	}

	private void OnStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (onStatusEndParam.StatusId == _statusID && !(onStatusEndParam.Target == null) && onStatusEndParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			for (int i = 0; i < _attributes.Length; i++)
			{
				int changeValue = Mathf.FloorToInt((float)(_unit.model.GetOrigin(_attributes[i]) * _addPercent) * 0.01f);
				RawRevertAttributeCommand.CreateAndExcute(onStatusEndParam.PerformData, _unit.model.dynamicId, _unit, _attributes[i], changeValue);
			}
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		if (_unit.BuffContainer.CheckHadBuff(_statusID))
		{
			for (int i = 0; i < _attributes.Length; i++)
			{
				int changeValue = Mathf.FloorToInt((float)(_unit.model.GetOrigin(_attributes[i]) * _addPercent) * 0.01f);
				RawRevertAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, _attributes[i], changeValue);
			}
		}
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		if (_unit.BuffContainer.CheckHadBuff(_statusID))
		{
			for (int i = 0; i < _attributes.Length; i++)
			{
				int changeValue = Mathf.FloorToInt((float)(_unit.model.GetOrigin(_attributes[i]) * _addPercent) * 0.01f);
				RawChangeAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, _attributes[i], changeValue);
			}
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 67);
		_skillEventListener.RawRemoveListener(performData, 68);
		_skillEventListener.RawRemoveListener(performData, 43);
		_skillEventListener.RawRemoveListener(performData, 85);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
