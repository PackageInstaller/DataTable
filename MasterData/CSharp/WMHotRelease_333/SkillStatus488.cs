using UnityEngine;

public class SkillStatus488 : BaseSkillStatus
{
	private int _subCurHpPercent = 25;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_subCurHpPercent = int.Parse(_statusInfo.ParamArr[0]);
		InitEventListenerInfo(84, OnAfterCalculateDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 84);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 84);
	}

	public void OnAfterCalculateDamage(int id, IParam param)
	{
		AfterCalculateDamageParam afterCalculateDamageParam = param as AfterCalculateDamageParam;
		if (afterCalculateDamageParam.Target.model.dynamicId == Target.model.dynamicId)
		{
			int num = Mathf.FloorToInt((float)((int)Target.model.Hp * _subCurHpPercent) * 0.01f);
			if (afterCalculateDamageParam.DamageValue <= num)
			{
				afterCalculateDamageParam.PerformData.PreviewUnits.get_Item(afterCalculateDamageParam.Attacker.model.dynamicId).IsImmune = true;
			}
			else
			{
				afterCalculateDamageParam.DamageValue -= num;
			}
			RawReduceBuffLayerCommand.CreateAndExcute(afterCalculateDamageParam.PerformData, Target, StatusId, 1);
		}
	}
}
