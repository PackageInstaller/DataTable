using UnityEngine;

public class SkillStatus459 : BaseSkillStatus
{
	private int _percent = 30;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_percent = int.Parse(_statusInfo.ParamArr[0]);
		InitEventListenerInfo(133, OnCheckBloodDrain, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 133);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 133);
	}

	private void OnCheckBloodDrain(int id, IParam param)
	{
		OnCheckBloodDrainParam onCheckBloodDrainParam = param as OnCheckBloodDrainParam;
		if (!DamageHelper.CheckIsActiveDamage(onCheckBloodDrainParam.DamageType) || onCheckBloodDrainParam.Attacker.model.dynamicId != Target.model.dynamicId)
		{
			return;
		}
		if (onCheckBloodDrainParam.SkillId != -1)
		{
			ActiveSkillCtrl activeSkill = Target.skillCtrl.GetActiveSkill(onCheckBloodDrainParam.SkillId);
			if (activeSkill == null || activeSkill.SkillInfo.skBase.SkillRangeType != SkillRangeType.Single)
			{
				return;
			}
		}
		int value = Mathf.FloorToInt((float)(onCheckBloodDrainParam.DamageValue * _percent) * 0.01f);
		RawPassiveRepairCommand.CreateAndExcute(onCheckBloodDrainParam.PerformData, Target, Target, value, onlyArmor: false);
	}
}
