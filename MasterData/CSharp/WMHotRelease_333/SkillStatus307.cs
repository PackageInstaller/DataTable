public class SkillStatus307 : BaseSkillStatus
{
	private string _attackTimelineName = "Attack_1_erect";

	private int _maxWarningCount = 2;

	private SkillCounter _warningCounter;

	private int _forcePercent;

	private int _warningRange = 2;

	private AnimCtrollerType _revertAnimCtrl = AnimCtrollerType.None;

	private AnimCtrollerType _warningAnimCtrl = AnimCtrollerType.None;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_forcePercent = int.Parse(_statusInfo.ParamArr[0]);
		_maxWarningCount = int.Parse(_statusInfo.ParamArr[1]);
		_warningCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_warningCounter.SetTimes(_maxWarningCount);
		_revertAnimCtrl = AnimCtrollerType.SFG_Attack;
		_warningAnimCtrl = AnimCtrollerType.B4_Warning;
		InitEventListenerInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 85);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 85);
	}

	public override void Destroy()
	{
		base.Destroy();
		if (_revertAnimCtrl != AnimCtrollerType.None)
		{
			_attacker.view.SwitchAnimCtrl(_revertAnimCtrl);
		}
	}

	public override void ShowUnitAddBuffEffect()
	{
		base.ShowUnitAddBuffEffect();
		if (_warningAnimCtrl != AnimCtrollerType.None)
		{
			Target.view.SwitchAnimCtrl(_warningAnimCtrl);
		}
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		if (_warningCounter.GetCounterTimes() <= 0)
		{
			return;
		}
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if ((battleUnitActEndAddBuff.Type != PerformProcessType.Attack && battleUnitActEndAddBuff.Type != PerformProcessType.Skill) || !Target.model.IsEnemyForce(battleUnitActEndAddBuff.ProcessAttacker.model))
		{
			return;
		}
		if (battleUnitActEndAddBuff.Type == PerformProcessType.Attack)
		{
			AttackCheckParam attackCheckParam = battleUnitActEndAddBuff.CheckParm as AttackCheckParam;
			if (!attackCheckParam.Attacker.model.ArmyTypes.Contains(ArmyType.Land))
			{
				return;
			}
			if (CheckFriend(attackCheckParam.Target))
			{
				TriggerAttack(battleUnitActEndAddBuff.PerformData, attackCheckParam.Attacker);
				return;
			}
		}
		if (battleUnitActEndAddBuff.Type != PerformProcessType.Skill)
		{
			return;
		}
		SkillCheckParam skillCheckParam = battleUnitActEndAddBuff.CheckParm as SkillCheckParam;
		if (!skillCheckParam.Attacker.model.ArmyTypes.Contains(ArmyType.Land) || skillCheckParam.SkillInfo.skBase.SkillType != SkillType.Attack)
		{
			return;
		}
		for (int i = 0; i < skillCheckParam.SkillTargets.Count; i++)
		{
			BaseUnitCtrl unit = skillCheckParam.SkillTargets.get_Item(i);
			if (CheckFriend(unit))
			{
				TriggerAttack(battleUnitActEndAddBuff.PerformData, skillCheckParam.Attacker);
				break;
			}
		}
	}

	private bool CheckFriend(BaseUnitCtrl unit)
	{
		if (Target.model.IsEnemyForce(unit.model))
		{
			return false;
		}
		if (!unit.model.ArmyTypes.Contains(ArmyType.Land))
		{
			return false;
		}
		if (unit.model.pos.ManhattanDistanceTo(Target.model.pos) > _warningRange)
		{
			return false;
		}
		return true;
	}

	private void TriggerAttack(PerformData performData, BaseUnitCtrl target)
	{
		if (!target.model.IsDead)
		{
			BaseUnitCtrl target2 = Target;
			_warningCounter.RawChangeCount(performData, isSet: false, -1);
			PreviewUnit previewUnit = performData.TryAddPreviewUnit(target2);
			previewUnit.RefreshAttribute(target2);
			RawPlayTimeLineCommand.CreateAndExcute(performData, target2, target, _attackTimelineName, DamageType.SkillDamage);
			DamageCheck.DamageDataWithoutTimeline(performData, target2, target, DamageType.SkillDamage, _forcePercent, "damage");
			if (!previewUnit.IsDodge)
			{
				RawAddBuffCommand.CreateAndExcute(performData, target2, target, statusInfo.AppendStatus.get_Item(0));
			}
			RawTimeLineFinishCommand.CreateAndExcute(performData, _attacker.model.dynamicId, needWaitFinish: true);
		}
	}
}
