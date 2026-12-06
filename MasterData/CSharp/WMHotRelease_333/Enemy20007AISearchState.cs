using System.Collections.Generic;

public class Enemy20007AISearchState : EnemyBaseAISearchState
{
	private List<SkillInfo> _skillInfo = new List<SkillInfo>();

	public override void Begin(AIStateParam param)
	{
		_skillInfo.Clear();
		_skillInfo.Add(_unit.model.ActiveSkill.get_Item(1));
		_skillInfo.Add(_unit.model.ActiveSkill.get_Item(0));
		base.Begin(param);
		if (TryEscape() || TryIssueSkill(_skillInfo))
		{
			return;
		}
		Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchWillAttackTargets(_unit.model);
		if (dictionary.Count > 0)
		{
			BaseUnitCtrl minArmorAndMinHPAndMinDisTarget = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, dictionary);
			GridVector walkablePosByMainWeapon = _unit.GetWalkablePosByMainWeapon(minArmorAndMinHPAndMinDisTarget);
			if (walkablePosByMainWeapon != null && !walkablePosByMainWeapon.IsInvalid)
			{
				AIEventParam.SetMoveAndAttackPerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget, isMainWeapon: true);
				return;
			}
		}
		if (((EnemyBaseAI)_ai).attackTendency == EnemyBaseAI.AttackTendency.Attack)
		{
			List<BaseUnitCtrl> list = FindTargetHelper.SearchCanAttackTargetsInMap(_unit.model);
			if (list.Count > 0)
			{
				BaseUnitCtrl minArmorAndMinHPAndMinDisTarget2 = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, list);
				AIEventParam.SetMovePerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget2);
				return;
			}
		}
		AIEventParam.SetAIToActedAndOptinEnd(_unit);
	}
}
