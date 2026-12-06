using System.Collections.Generic;
using UnityEngine;

public class Skill10056 : ActiveSkillCtrl
{
	private int _addForce;

	private int _addMotor;

	private int _addMoveValue;

	private int _probability = 50;

	private VirtualMoveComponent _virtualMoveComponent;

	private SkillCounter _changeAttrCounter;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_virtualMoveComponent = new VirtualMoveComponent();
		_virtualMoveComponent.Init(_unit, skill.ID, () =>
		{
			if (_unit.model.unitForcesData.CanOperate && RoundManager.inst.CurCorpsTurn.forces == _unit.model.unitForcesData.forces)
			{
				InActive();
				BattleUI.inst.SelectUnitUIAnim.UpdateSelfActiveSkillState(_unit, SkillInfo);
			}
		}, () =>
		{
			if (_unit.model.unitForcesData.CanOperate && RoundManager.inst.CurCorpsTurn.forces == _unit.model.unitForcesData.forces)
			{
				Active();
				BattleUI.inst.SelectUnitUIAnim.UpdateSelfActiveSkillState(_unit, SkillInfo);
			}
		});
		int num = int.Parse(skill.skBase.SkillParameter[0]);
		_addForce = Mathf.FloorToInt((float)(_unit.model.GetOrigin(AttributeType.WeaponForce) * num) * 0.01f);
		_addMotor = Mathf.FloorToInt((float)(_unit.model.GetOrigin(AttributeType.MotorValue) * num) * 0.01f);
		_addMoveValue = int.Parse(skill.skBase.SkillParameter[1]);
		_probability = int.Parse(skill.skBase.SkillParameter[2]);
		_changeAttrCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		BattleEventSystem.Inst.AddEventListener(21, OnRoundEnd, this);
		BattleEventSystem.Inst.AddEventListener(43, OnBeforeDamage, this);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		base.GetSkillPerform(data, targets, dynamicParam, hitPos);
		RawChangeAttributeCommand.CreateAndExcute(data, _unit.model.dynamicId, _unit, AttributeType.WeaponForce, _addForce);
		RawChangeAttributeCommand.CreateAndExcute(data, _unit.model.dynamicId, _unit, AttributeType.MotorValue, _addMotor);
		RawChangeAttributeCommand.CreateAndExcute(data, _unit.model.dynamicId, _unit, AttributeType.MoveValue, _addMoveValue);
		_changeAttrCounter.RawChangeCount(data, isSet: true, 1);
		EnterExtraActionParam enterExtraActionParam = new EnterExtraActionParam();
		enterExtraActionParam.Attacker = _unit;
		data.AddExtraAction(BattleStateType.ExtraActionPerformState, enterExtraActionParam);
	}

	private void OnRoundEnd(int id, IParam param)
	{
		if (_changeAttrCounter.GetCounterTimes() != 0)
		{
			RoundEndParam roundEndParam = param as RoundEndParam;
			_changeAttrCounter.RawChangeCount(roundEndParam.PerformData, isSet: false, -1);
			if (_changeAttrCounter.GetCounterTimes() <= 0)
			{
				RawRevertAttributeCommand.CreateAndExcute(roundEndParam.PerformData, _unit.model.dynamicId, _unit, AttributeType.WeaponForce, _addForce);
				RawRevertAttributeCommand.CreateAndExcute(roundEndParam.PerformData, _unit.model.dynamicId, _unit, AttributeType.MotorValue, _addMotor);
				RawRevertAttributeCommand.CreateAndExcute(roundEndParam.PerformData, _unit.model.dynamicId, _unit, AttributeType.MoveValue, _addMoveValue);
			}
		}
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		if (_changeAttrCounter.GetCounterTimes() == 0)
		{
			return;
		}
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if ((beforeDamageParam.Type == DamageType.AttackDamage || beforeDamageParam.Type == DamageType.SkillDamage || beforeDamageParam.Type == DamageType.AttackBackDamage) && beforeDamageParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(beforeDamageParam.PerformData);
			if (probabilityTriggerData.GetIsTriggerByProbability(_probability))
			{
				PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
				previewUnit.IsDodge = true;
			}
		}
	}

	public override void Clear()
	{
		base.Clear();
		_virtualMoveComponent.End();
		BattleEventSystem.Inst.RemoveEventListener(21, OnRoundEnd, this);
		BattleEventSystem.Inst.RemoveEventListener(43, OnBeforeDamage, this);
	}
}
