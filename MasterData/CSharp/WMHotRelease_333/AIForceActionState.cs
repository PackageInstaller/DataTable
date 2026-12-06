public class AIForceActionState : AIBaseState
{
	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		_unit.model.RefreshAllWalkAndAttackPos();
		GameCamera.inst.LookAtSmooth(_unit.model.pos);
		ForceActionCheckParam forceActionCheckParam = param.TargetStateParam as ForceActionCheckParam;
		if (forceActionCheckParam.Type == PerformProcessType.Attack)
		{
			AIEventParam.SetAttackPerformProcessParam(_unit, forceActionCheckParam.Targets.get_Item(0));
			return;
		}
		if (forceActionCheckParam.Type == PerformProcessType.Skill)
		{
			if (forceActionCheckParam.Skill.skBase.IsGrids)
			{
				AIEventParam.SetIssuePerformProcessParam(_unit, forceActionCheckParam.GridTargets, forceActionCheckParam.Skill);
			}
			else
			{
				AIEventParam.SetIssuePerformProcessParam(_unit, forceActionCheckParam.Targets, forceActionCheckParam.Skill);
			}
			return;
		}
		PerformData performData = new PerformData();
		performData.TryAddPreviewUnit(_unit);
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = new BattleUnitActEndAddBuff();
		battleUnitActEndAddBuff.Type = PerformProcessType.Idle;
		battleUnitActEndAddBuff.ProcessAttacker = _unit;
		battleUnitActEndAddBuff.Attacker = _unit;
		battleUnitActEndAddBuff.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(91, battleUnitActEndAddBuff);
		if (DamageCheck.CheckTargetDefeat(performData, _unit))
		{
			AIEventParam.SetPerformProcessParam(_unit, performData, PerformProcessType.Idle);
			return;
		}
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = new BattleUnitActEndEvtParam();
		battleUnitActEndEvtParam.dynamicId = _unit.model.dynamicId;
		battleUnitActEndEvtParam.Type = PerformProcessType.Idle;
		battleUnitActEndEvtParam.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(15, battleUnitActEndEvtParam);
		BattleUnitActEndAddBuff battleUnitActEndAddBuff2 = new BattleUnitActEndAddBuff();
		battleUnitActEndAddBuff2.Type = PerformProcessType.Idle;
		battleUnitActEndAddBuff2.PerformData = performData;
		battleUnitActEndAddBuff2.ProcessAttacker = _unit;
		battleUnitActEndAddBuff2.Attacker = _unit;
		BattleEventSystem.Inst.DispatchEvent(85, battleUnitActEndAddBuff2);
		if (performData.GetPerformList().Count == 0)
		{
			AIEventParam.SetIdlePerformProcessParam(_unit);
		}
		else
		{
			AIEventParam.SetPerformProcessParam(_unit, performData, PerformProcessType.Idle);
		}
	}

	public override void End()
	{
		RunType = StateRunType.End;
	}
}
