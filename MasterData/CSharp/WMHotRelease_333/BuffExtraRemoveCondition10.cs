using UnityEngine;

public class BuffExtraRemoveCondition10 : BuffExtraRemoveCondition
{
	public override void Init(int buffCasterId, int statusId, int targetDynamicId, MapGridItemCtrl gridTarget, string param)
	{
		base.Init(buffCasterId, statusId, targetDynamicId, gridTarget, param);
		InitEventListenerInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Active(PerformData data)
	{
		AddEventListener(data, 85);
	}

	public override void InActive(PerformData data)
	{
		RemoveEventListener(data, 85);
	}

	public override void Clear()
	{
		base.Clear();
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.Attacker.model.dynamicId != _targetDynamicId || battleUnitActEndAddBuff.Type == PerformProcessType.AttackBack || battleUnitActEndAddBuff.Type == PerformProcessType.SkillBack || battleUnitActEndAddBuff.Type == PerformProcessType.Attack)
		{
			return;
		}
		if (battleUnitActEndAddBuff.Type == PerformProcessType.Skill)
		{
			SkillCheckParam skillCheckParam = battleUnitActEndAddBuff.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillInfo.skBase.SkillType == SkillType.Attack)
			{
				return;
			}
		}
		Debug.Log("行动结束时,未发动攻击解除状态");
		RemoveBuff(battleUnitActEndAddBuff.PerformData);
	}
}
