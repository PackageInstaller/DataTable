using System;
using System.Collections.Generic;
using UnityEngine;

public class NPCMoveToTargetAISearchState : AISearchState
{
	private List<BaseUnitCtrl> _canAttackMeTarget = new List<BaseUnitCtrl>();

	private IGetNPCTargetPoint _battleModelCtrl;

	public override void Begin(AIStateParam param)
	{
		base.Begin(param);
		if (_battleModelCtrl == null)
		{
			_battleModelCtrl = BaseBattleScene.inst.BattleModeCtrl as IGetNPCTargetPoint;
		}
		_unit.model.RefreshAllWalkAndAttackPos();
		GridVector nPCTargetPoint = _battleModelCtrl.GetNPCTargetPoint(_unit.model.dynamicId);
		GridVector gridVector = _unit.AutoFindWalkablePosToTarget(nPCTargetPoint);
		List<BaseUnitCtrl> list = SearchUnits(_unit.model, gridVector);
		if (list.Count > 0)
		{
			AIEventParam.SetMoveToGridAndAttackPerformProcessParam(_unit, list.get_Item(0), gridVector);
		}
		else
		{
			AIEventParam.SetMoveToGridPerformProcessParam(_unit, gridVector);
		}
	}

	private List<BaseUnitCtrl> SearchUnits(BaseUnitModel attacker, GridVector attackPos)
	{
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		try
		{
			List<GridVector> mainWeaponAttackPosOffset = attacker.mainWeaponAttackPosOffset;
			for (int i = 0; i < mainWeaponAttackPosOffset.Count; i++)
			{
				GridVector gridVector = mainWeaponAttackPosOffset.get_Item(i) + attackPos;
				MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(gridVector);
				if (byPos != null && byPos.hasUnit)
				{
					int dynamicId = byPos.curUnit.dynamicId;
					if (WeaponSelectAndAttackHelper.IsCanAttackEnemy(attacker, byPos.curUnit, attackBack: false) && UnitManager.Inst.DicUnits.ContainsKey(dynamicId) && UnitManager.Inst.DicUnitModels.ContainsKey(dynamicId) && !UnitManager.Inst.DicUnitModels.get_Item(dynamicId).IsDead && !FindTargetHelper.IsAttackBlock(attacker, attackPos, gridVector, useMainWeapon: true))
					{
						list.Add(UnitManager.Inst.DicUnits.get_Item(dynamicId));
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("搜索目标出错,错误信息:" + ex.ToString());
		}
		return list;
	}
}
