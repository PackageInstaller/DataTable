using UnityEngine;

public class SkillStatus33 : BaseSkillStatus
{
	private int _endRound = -1;

	private SkillFlag _needRepairFlag;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_endRound = RoundManager.inst.CurRound + 1;
		InitEventListenerInfo(88, OnBeforeChangeRound, this);
		InitEventListenerInfo(10, OnBattleTurnBegin, this);
		_needRepairFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_needRepairFlag.SetFlag(flag: true);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 88);
		AddEventListener(performData, 10);
	}

	private void OnBeforeChangeRound(int id, IParam param)
	{
		BeforeChangeRoundParam beforeChangeRoundParam = param as BeforeChangeRoundParam;
		if (_needRepairFlag.GetFlag())
		{
			ShowUnitTriggerBuffEffect();
			int value = Mathf.FloorToInt((float)Target.model.GetDynamic(AttributeType.MaxArmor) * float.Parse(_statusInfo.ParamArr[0]));
			RawPassiveRepairCommand.CreateAndExcute(beforeChangeRoundParam.PerformData, Target, Target, value, onlyArmor: true);
			_needRepairFlag.RawSetFlag(beforeChangeRoundParam.PerformData, value: false);
		}
		if (_endRound <= RoundManager.inst.CurRound)
		{
			RawRemoveBuffCommand.CreateAndExcute(beforeChangeRoundParam.PerformData, Target, null, StatusId);
		}
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 88);
		RemoveEventListener(performData, 10);
	}

	private void OnBattleTurnBegin(int id, IParam param)
	{
		BattleTurnEvtParam battleTurnEvtParam = param as BattleTurnEvtParam;
		if (battleTurnEvtParam.turn == Target.model.unitForce)
		{
			Target.UnitAI.SetActedExceptEvent();
			_needRepairFlag.SetFlag(flag: true);
		}
	}

	public override void Destroy()
	{
		base.Destroy();
	}
}
