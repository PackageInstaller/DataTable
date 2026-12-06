public class SkillStatus428 : BaseSkillStatus
{
	private int _targetSkillId = 20094;

	private int _changeCDRound = -1;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_targetSkillId = int.Parse(_statusInfo.ParamArr[0]);
		_changeCDRound = int.Parse(_statusInfo.ParamArr[1]);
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
		if (battleUnitDeadEvtParam.casterDynamicId == Target.model.dynamicId)
		{
			ActiveSkillCtrl activeSkill = Target.skillCtrl.GetActiveSkill(_targetSkillId);
			if (activeSkill != null)
			{
				ChangeActiveSkillCDData.RawChangeActiveSkillCD(battleUnitDeadEvtParam.PerformData, Target, _targetSkillId, _changeCDRound);
			}
		}
	}
}
