using UnityEngine;

public class SkillStatus444 : BaseSkillStatus
{
	private int _addForceValue = 50;

	private int _subDefenseValue = 50;

	private int _hpPercent = 10;

	private int _extraActionCount = 2;

	private int _changeAttackRange;

	private SkillCounter _currentExtraAction;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		int num = int.Parse(_statusInfo.ParamArr[0]);
		int num2 = int.Parse(_statusInfo.ParamArr[1]);
		_hpPercent = int.Parse(_statusInfo.ParamArr[2]);
		_addForceValue = Mathf.FloorToInt((float)(Target.model.GetOrigin(AttributeType.WeaponForce) * num) * 0.01f);
		_subDefenseValue = Mathf.FloorToInt((float)(Target.model.GetOrigin(AttributeType.Defense) * num2) * 0.01f);
		Vector2 gridSize = MapCtrl.inst.gridCtrl.gridSize;
		_changeAttackRange = (int)Mathf.Max(gridSize.x, gridSize.y);
		InitEventListenerInfo(59, OnAfterDamage, this);
		InitEventListenerInfo(4, OnUnitDead, this);
		InitEventListenerInfo(0, OnBattleRound, this);
		InitEventListenerInfo(107, OnCheckReplaceTimeline, this);
		_currentExtraAction = SkillComponentManager.Inst.GetComponent<SkillCounter>();
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 59);
		AddEventListener(performData, 4);
		AddEventListener(performData, 0);
		AddEventListener(performData, 107);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.WeaponForce, _addForceValue);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Defense, -_subDefenseValue);
		ChangeShotRangeData.RawChangeShootRange(performData, Target, _changeAttackRange, -1);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 59);
		RemoveEventListener(performData, 4);
		RemoveEventListener(performData, 0);
		RemoveEventListener(performData, 107);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.WeaponForce, _addForceValue);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Defense, -_subDefenseValue);
		ChangeShotRangeData.RawChangeShootRange(performData, Target, -_changeAttackRange, -1);
	}

	public void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (onAfterDamageEventParam.target.model.dynamicId == Target.model.dynamicId)
		{
			int damage = Mathf.FloorToInt((float)((int)Target.model.MaxHp * _hpPercent) * 0.01f);
			DamagePerformData battleData = BattleDataPool.Inst.GetBattleData<DamagePerformData>();
			battleData.DataType = PerformDataType.Damage;
			battleData.TimelineEvent = string.Empty;
			battleData.IsCombo = false;
			onAfterDamageEventParam.PerformData.AppendPerform(battleData);
			battleData.AttackerId = Target.model.dynamicId;
			battleData.Target = Target;
			battleData.SetDamage(onAfterDamageEventParam.PerformData, damage, onlyHp: true, onlyArmor: false);
			battleData.damageShowType = DamageValueAnimType.DotNum;
			battleData.PreExcute();
			if ((int)Target.model.Hp <= 0)
			{
				RawUnitDeadCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, Target, -1, DamageType.None, forceDead: false);
			}
		}
	}

	public void OnUnitDead(int id, IParam param)
	{
		if (_currentExtraAction.GetCounterTimes() >= _extraActionCount)
		{
			return;
		}
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.casterDynamicId == Target.model.dynamicId && battleUnitDeadEvtParam.damageType != DamageType.AttackBackDamage)
		{
			EnterExtraActionParam enterExtraActionParam = new EnterExtraActionParam();
			enterExtraActionParam.Attacker = Target;
			if (battleUnitDeadEvtParam.PerformData.AddExtraAction(BattleStateType.ExtraActionPerformState, enterExtraActionParam))
			{
				_currentExtraAction.RawChangeCount(battleUnitDeadEvtParam.PerformData, isSet: false, 1);
			}
		}
	}

	public void OnBattleRound(int id, IParam param)
	{
		_currentExtraAction.SetTimes(0);
	}

	private void OnCheckReplaceTimeline(int id, IParam param)
	{
		CheckReplaceTimelineParam checkReplaceTimelineParam = param as CheckReplaceTimelineParam;
		if (checkReplaceTimelineParam.Attacker.model.dynamicId == Target.model.dynamicId && checkReplaceTimelineParam.DamageType == DamageType.AttackDamage)
		{
			BigCrabAnimGroup bigCrabAnimGroup = BaseBattleScene.inst.unitAnimGroup as BigCrabAnimGroup;
			if (bigCrabAnimGroup.CheckHadLeg())
			{
				checkReplaceTimelineParam.NewTimelineName = "Attack_1f";
			}
			else
			{
				checkReplaceTimelineParam.NewTimelineName = "Attack_1bf";
			}
		}
	}
}
