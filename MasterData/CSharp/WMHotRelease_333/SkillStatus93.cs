public class SkillStatus93 : BaseSkillStatus
{
	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(4, OnUnitDead, this);
		InitEventListenerInfo(58, OnTauntUnitActionCheck, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 4);
		AddEventListener(performData, 58);
	}

	private void OnUnitDead(int eventId, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.victimDynamicId == CasterId)
		{
			RawRemoveBuffCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, Target, null, StatusId);
		}
	}

	private void OnTauntUnitActionCheck(int eventId, IParam param)
	{
		if (RoundManager.inst.CurCorpsTurn.forces == Target.model.unitForce && !Target.UnitAI.AlreadyActed)
		{
			TauntActionCheckPararm tauntActionCheckPararm = param as TauntActionCheckPararm;
			if (tauntActionCheckPararm.Attacker == null)
			{
				tauntActionCheckPararm.Attacker = Target;
				tauntActionCheckPararm.Target = UnitManager.Inst.GetUnitCtrl(CasterId);
			}
		}
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 4);
		RemoveEventListener(performData, 58);
	}
}
