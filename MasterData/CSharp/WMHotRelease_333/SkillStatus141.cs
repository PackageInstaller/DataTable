using UnityEngine;

public class SkillStatus141 : BaseSkillStatus
{
	private float _recoverRattio;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_recoverRattio = float.Parse(_statusInfo.ParamArr[0]);
		InitEventListenerInfo(47, OnProcessEnd, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 47);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 47);
	}

	private void OnProcessEnd(int id, IParam param)
	{
		BattleProcessEndParam battleProcessEndParam = param as BattleProcessEndParam;
		if (battleProcessEndParam.Actor.model.dynamicId != Target.model.dynamicId || (battleProcessEndParam.Type != PerformProcessType.Attack && battleProcessEndParam.Type != PerformProcessType.Skill))
		{
			return;
		}
		if (battleProcessEndParam.Type == PerformProcessType.Skill)
		{
			ActiveSkillCtrl activeSkill = Target.skillCtrl.GetActiveSkill(battleProcessEndParam.SkillId);
			if (activeSkill.SkillInfo.skBase.SkillType != SkillType.Attack)
			{
				return;
			}
		}
		int value = Mathf.FloorToInt((float)(int)Target.model.MaxArmor * _recoverRattio);
		RawPassiveRepairCommand.CreateAndExcute(battleProcessEndParam.PerformData, Target, Target, value, onlyArmor: true);
	}
}
