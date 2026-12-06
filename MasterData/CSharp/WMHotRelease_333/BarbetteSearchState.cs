using System.Collections.Generic;

public class BarbetteSearchState : AIBaseState
{
	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		_unit.SetPosTeleportEnd();
		BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
		if (_unit.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
		{
			AIEventParam.SetIdlePerformProcessParam(_unit);
			return;
		}
		Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchAttackTargets(_unit.model);
		if (dictionary.Count > 0)
		{
			BaseUnitCtrl minArmorAndMinHPAndMinDisTarget = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, dictionary);
			AIEventParam.SetAttackPerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget);
			return;
		}
		PerformData performData = ReadyCharacterMoveComponent.PrepareMove(_unit, _unit.model.pos, setActed: true);
		if (performData == null || performData.GetPerformList().Count == 0)
		{
			AIEventParam.SetIdlePerformProcessParam(_unit);
		}
		else
		{
			AIEventParam.SetPerformProcessParam(_unit, performData, PerformProcessType.Move);
		}
	}

	public override void End()
	{
		_unit.HideSelectGrids();
		RunType = StateRunType.End;
	}
}
