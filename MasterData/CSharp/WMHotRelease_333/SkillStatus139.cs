using UnityEngine;

public class SkillStatus139 : BaseSkillStatus
{
	private float _recoverRattio;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_recoverRattio = float.Parse(_statusInfo.ParamArr[0]);
		InitEventListenerInfo(39, OnBeforeDead, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 39);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 39);
	}

	private void OnBeforeDead(int id, IParam param)
	{
		BeforeUnitDeadEvtParam beforeUnitDeadEvtParam = param as BeforeUnitDeadEvtParam;
		if (beforeUnitDeadEvtParam.dynamicId == Target.model.dynamicId)
		{
			int value = Mathf.RoundToInt((float)(int)Target.model.MaxHp * _recoverRattio);
			RawPassiveRepairCommand.CreateAndExcute(beforeUnitDeadEvtParam.PerformData, Target, Target, value, onlyArmor: false);
			RawRemoveBuffCommand.CreateAndExcute(beforeUnitDeadEvtParam.PerformData, Target, GridTarget, StatusId);
		}
	}
}
