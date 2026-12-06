using System.Collections.Generic;

public class EnemyEscapeHadSkillAISearchState : EnemyBaseAISearchState
{
	private List<BaseUnitCtrl> _canAttackMeTarget = new List<BaseUnitCtrl>();

	private List<EnemyBaseAI.EscapeNode> _sortNode = new List<EnemyBaseAI.EscapeNode>();

	private GridVector _escapeTarget;

	public override void Begin(AIStateParam param)
	{
		_sortNode.Clear();
		base.Begin(param);
		List<BaseUnitCtrl> allAliveEnemy = UnitManager.Inst.GetAllAliveEnemy(_unit.model.unitForce);
		if (_escapeTarget != null && _unit.model.pos != _escapeTarget)
		{
			for (int i = 0; i < _unit.model.curWalkablePos.Count; i++)
			{
				int count = GridPathHelper.FindPath(_unit, _unit.model.curWalkablePos.get_Item(i), _escapeTarget, 0).Count;
				count = ((count != 0) ? count : int.MaxValue);
				EnemyBaseAI.EscapeNode item = new EnemyBaseAI.EscapeNode(i, count);
				_sortNode.Add(item);
			}
			_sortNode.Sort((EnemyBaseAI.EscapeNode left, EnemyBaseAI.EscapeNode right) =>
			{
				if (left.dis > right.dis)
				{
					return 1;
				}
				return (left.dis != right.dis) ? (-1) : 0;
			});
			for (int num = 0; num < _sortNode.Count; num++)
			{
				_canAttackMeTarget.Clear();
				GridVector gridVector = _unit.model.curWalkablePos.get_Item(_sortNode.get_Item(num).idx);
				for (int num2 = 0; num2 < allAliveEnemy.Count; num2++)
				{
					if (allAliveEnemy.get_Item(num2).IsTargetPosInAttack(gridVector))
					{
						_canAttackMeTarget.Add(allAliveEnemy.get_Item(num2));
					}
				}
				if (_canAttackMeTarget.Count == 0)
				{
					AIEventParam.SetMoveToGridPerformProcessParam(_unit, gridVector);
					return;
				}
				if (_canAttackMeTarget.Count == 1)
				{
					AIEventParam.SetMoveAndAttackPerformProcessParam(_unit, _canAttackMeTarget.get_Item(0), isMainWeapon: true);
					return;
				}
			}
		}
		Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchAttackTargets(_unit.model);
		if (dictionary.Count > 0)
		{
			BaseUnitCtrl minArmorAndMinHPAndMinDisTarget = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, dictionary);
			AIEventParam.SetAttackPerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget);
		}
		else
		{
			AIEventParam.SetAIToActedAndOptinEnd(_unit);
		}
	}

	public void SetEscapeTarget(GridVector escapeTarget)
	{
		_escapeTarget = escapeTarget;
	}
}
