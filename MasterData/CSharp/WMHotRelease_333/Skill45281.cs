using System.Collections.Generic;

public class Skill45281 : PassiveSkillCtrl
{
	private int _addForcePercent = 50;

	private int _statusId = 500;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_addForcePercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(10, OnBattleTurnBegin, this);
		_skillEventListener.AddEventInfo(50, OnAfterPerformCheck, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 10);
		_skillEventListener.RawAddListener(performData, 50);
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
		_skillEventListener.RawRemoveListener(performData, 10);
		_skillEventListener.RawRemoveListener(performData, 50);
	}

	private void OnBattleTurnBegin(int id, IParam param)
	{
		BattleTurnEvtParam battleTurnEvtParam = param as BattleTurnEvtParam;
		if (battleTurnEvtParam.turn != _unit.model.unitForce)
		{
			return;
		}
		bool flag = false;
		List<BaseUnitCtrl> allAliveEnemy = UnitManager.Inst.GetAllAliveEnemy(_unit.model.unitForce);
		foreach (BaseUnitCtrl item in allAliveEnemy)
		{
			if (!item.model.ArmyTypes.Contains(ArmyType.Land) || !item.BuffContainer.CheckHadBuff(_statusId))
			{
				continue;
			}
			flag = true;
			break;
		}
		if (flag)
		{
			RawAddBuffCommand.CreateAndExcute(battleTurnEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		}
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId != _unit.model.dynamicId || (performCheckParam.Type != PerformProcessType.Attack && performCheckParam.Type != PerformProcessType.Skill))
		{
			return;
		}
		BaseUnitCtrl baseUnitCtrl = null;
		if (performCheckParam.Type == PerformProcessType.Attack)
		{
			AttackCheckParam attackCheckParam = performCheckParam.CheckParm as AttackCheckParam;
			baseUnitCtrl = attackCheckParam.Target;
		}
		else if (performCheckParam.Type == PerformProcessType.Skill)
		{
			SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillTargets.Count > 0)
			{
				baseUnitCtrl = skillCheckParam.SkillTargets.get_Item(0);
			}
		}
		if (!(baseUnitCtrl == null) && !baseUnitCtrl.model.IsDead && (int)baseUnitCtrl.model.Hp > 0)
		{
			PreviewUnit previewUnit = performCheckParam.PerformData.PreviewUnits.get_Item(performCheckParam.ProcessAttacker.model.dynamicId);
			float num = previewUnit.AttributeDic.get_Item(AttributeType.MotorValue);
			if (num > (float)(int)baseUnitCtrl.model.MotorValue)
			{
				performCheckParam.PerformData.CanAttackBack = false;
			}
			RawAttackCommand.CreateAndExcute(performCheckParam.PerformData, _unit, baseUnitCtrl, _addForcePercent, DamageType.AddDamage, string.Empty, needCheckTargetDead: true);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
