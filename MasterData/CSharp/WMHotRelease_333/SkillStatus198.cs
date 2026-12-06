using UnityEngine;

public class SkillStatus198 : BaseSkillStatus
{
	private int _percent;

	private bool _used;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_percent = int.Parse(_statusInfo.ParamArr[0]);
		InitEventListenerInfo(88, OnBeforeChangeRound, this);
		InitEventListenerInfo(0, OnBattleRound, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 88);
		AddEventListener(performData, 0);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 88);
		RemoveEventListener(performData, 0);
	}

	private void OnBeforeChangeRound(int id, IParam param)
	{
		if (!_used)
		{
			ShowUnitTriggerBuffEffect();
			BeforeChangeRoundParam beforeChangeRoundParam = param as BeforeChangeRoundParam;
			int value = Mathf.FloorToInt((float)((int)Target.model.MaxArmor * _percent) * 0.01f);
			RawPassiveRepairCommand.CreateAndExcute(beforeChangeRoundParam.PerformData, Target, Target, value, onlyArmor: true);
			_used = true;
		}
	}

	private void OnBattleRound(int id, IParam param)
	{
		_used = false;
	}
}
