public class SkillStatus416 : BaseSkillStatus
{
	private int _targetSkillId = 20109;

	private int _changeCDRound = -1;

	private int _cdRound = 2;

	private SkillCounter _cdCounter;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_targetSkillId = int.Parse(_statusInfo.ParamArr[0]);
		_changeCDRound = int.Parse(_statusInfo.ParamArr[1]);
		_cdRound = int.Parse(_statusInfo.ParamArr[2]);
		_cdCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		InitEventListenerInfo(4, OnUnitDead, this);
		InitEventListenerInfo(0, OnBattleRound, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 4);
		AddEventListener(performData, 0);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 4);
		RemoveEventListener(performData, 0);
	}

	private void OnUnitDead(int id, IParam param)
	{
		ActiveSkillCtrl activeSkill = Target.skillCtrl.GetActiveSkill(_targetSkillId);
		if (activeSkill != null && activeSkill.CDCtrl.GetCD() != 0 && _cdCounter.GetCounterTimes() <= 0)
		{
			BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
			if (battleUnitDeadEvtParam.casterDynamicId == Target.model.dynamicId)
			{
				ChangeActiveSkillCDData.RawChangeActiveSkillCD(battleUnitDeadEvtParam.PerformData, Target, _targetSkillId, _changeCDRound);
				_cdCounter.SetTimes(_cdRound);
			}
		}
	}

	private void OnBattleRound(int id, IParam param)
	{
		if (_cdCounter.GetCounterTimes() != 0)
		{
			BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
			_cdCounter.RawChangeCount(battleRoundEvtParam.PerformData, isSet: false, -1);
		}
	}
}
