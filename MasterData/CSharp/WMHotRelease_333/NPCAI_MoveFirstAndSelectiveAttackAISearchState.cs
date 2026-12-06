using System.Collections.Generic;

public class NPCAI_MoveFirstAndSelectiveAttackAISearchState : AISearchState
{
	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		_unit.model.RefreshAllWalkAndAttackPos();
		GridVector nPCTargetPoint = BaseBattleScene.inst.BattleModeCtrl.retreatCtrl.GetNPCTargetPoint(_unit.model.dynamicId);
		if (nPCTargetPoint == null)
		{
			TryAttackWithoutMove();
			return;
		}
		GridVector gridVector = _unit.AutoFindWalkablePosToTarget(nPCTargetPoint);
		BaseUnitCtrl baseUnitCtrl = FindAttackTarget(gridVector);
		if (baseUnitCtrl != null)
		{
			AIEventParam.SetMoveToGridAndAttackPerformProcessParam(_unit, baseUnitCtrl, gridVector);
		}
		else
		{
			AIEventParam.SetMoveToCertainGridParam(_unit, gridVector);
		}
	}

	private void TryAttackWithoutMove()
	{
		BaseUnitCtrl baseUnitCtrl = FindAttackTarget(_unit.model.pos);
		if (baseUnitCtrl != null)
		{
			AIEventParam.SetAttackPerformProcessParam(_unit, baseUnitCtrl);
		}
		else
		{
			AIEventParam.SetAIToActedAndOptinEnd(_unit);
		}
	}

	private BaseUnitCtrl FindAttackTarget(GridVector center)
	{
		Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchAttackTargets(_unit.model, center);
		if (dictionary.Count > 0)
		{
			foreach (KeyValuePair<int, BaseUnitCtrl> item in dictionary)
			{
				BaseUnitCtrl value = item.Value;
				if (!WeaponSelectAndAttackHelper.IsCanAttackEnemy(value.model, _unit.model, attackBack: true))
				{
					return value;
				}
			}
			return null;
		}
		return null;
	}
}
