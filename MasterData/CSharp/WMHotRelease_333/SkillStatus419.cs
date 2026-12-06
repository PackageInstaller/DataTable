public class SkillStatus419 : BaseSkillStatus
{
	private int _changeCDRound = -1;

	private int _changePowerCount = 1;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_changeCDRound = int.Parse(_statusInfo.ParamArr[0]);
		_changePowerCount = int.Parse(_statusInfo.ParamArr[1]);
		InitEventListenerInfo(4, OnUnitDead, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 4);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 4);
	}

	public void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.casterDynamicId != Target.model.dynamicId || battleUnitDeadEvtParam.damageType != DamageType.SkillDamage)
		{
			return;
		}
		ActiveSkillCtrl activeSkill = Target.skillCtrl.GetActiveSkill(battleUnitDeadEvtParam.skillId);
		if (activeSkill.SkillInfo.skBase.SkillTagList.Contains(SkillTag.AssaultSkill))
		{
			if (activeSkill.SkillInfo.skBase.CDType == SkillCDType.CD)
			{
				ChangeActiveSkillCDData.RawChangeActiveSkillCD(battleUnitDeadEvtParam.PerformData, Target, battleUnitDeadEvtParam.skillId, _changeCDRound);
			}
			else
			{
				ChargePowerData.RawChargePower(battleUnitDeadEvtParam.PerformData, Target, battleUnitDeadEvtParam.skillId, _changePowerCount);
			}
		}
	}
}
