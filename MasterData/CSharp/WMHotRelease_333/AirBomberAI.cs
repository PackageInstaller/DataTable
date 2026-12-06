using System.Collections.Generic;

public class AirBomberAI : BaseAI
{
	protected override void AddSpecialState()
	{
		AIAddState(AIState.AIIdleState);
		AIAddState(AIState.AIStaticSelectState);
		AIAddState(AIState.AITeleportState, typeof(AirBomberTeleportState));
		AIAddState(AIState.AIVirtualMoveState, typeof(AirBomberVirtualMoveState));
		AIAddState(AIState.AIExtraActionTeleportState, typeof(AirBomberExtraActionTeleportState));
	}

	public override void ShowSelectGrid()
	{
		_unit.ShowWalkableGrids();
		Dictionary<int, GridVector> dictionary = new Dictionary<int, GridVector>();
		List<GridVector> curWalkablePos = _unit.model.curWalkablePos;
		List<GridVector> secondWeaponAttackPosOffset = _unit.model.secondWeaponAttackPosOffset;
		for (int i = 0; i < curWalkablePos.Count; i++)
		{
			for (int j = 0; j < secondWeaponAttackPosOffset.Count; j++)
			{
				GridVector gridVector = curWalkablePos.get_Item(i) + secondWeaponAttackPosOffset.get_Item(j);
				dictionary.set_Item(gridVector.ToInt(), gridVector);
			}
		}
		foreach (KeyValuePair<int, GridVector> item in dictionary)
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(item.Value);
			if (byPos != null && byPos.hasUnit)
			{
				BaseUnitModel curUnit = byPos.curUnit;
				if (_unit.model.IsEnemyForce(curUnit) && curUnit.ArmyTypes.Contains(ArmyType.Air))
				{
					UnitManager.Inst.GetUnitCtrl(curUnit.dynamicId).CannotBeAttacked();
				}
			}
		}
	}

	public override WeaponShootWay GetWeaponShootWay(bool isAttackBack)
	{
		if (isAttackBack)
		{
			return _unit.model.SecondWeaponShootWay;
		}
		return _unit.model.MainWeaponShootWay;
	}

	public override void FindVirtualTargets()
	{
		UnitSignCtrl.inst.ResetCanBeAttakedRightNowState();
	}
}
