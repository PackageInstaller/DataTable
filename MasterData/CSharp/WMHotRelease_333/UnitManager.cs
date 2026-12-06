using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class UnitManager
{
	public int maxWZDCount;

	private static int _curUnitDynamicId;

	private Dictionary<int, BaseUnitCtrl> _markIdCache = new Dictionary<int, BaseUnitCtrl>();

	private List<BaseUnitCtrl> _advancedUnits = new List<BaseUnitCtrl>();

	private List<int> _deadUnitId = new List<int>();

	public static UnitManager Inst
	{
		[CompilerGenerated]
		get
		{
			return BaseBattleScene.inst.unitManager;
		}
	}

	public Dictionary<int, BaseUnitModel> DicUnitModels { get; } = new Dictionary<int, BaseUnitModel>();

	public Dictionary<int, BaseUnitCtrl> DicUnits { get; } = new Dictionary<int, BaseUnitCtrl>();

	public Dictionary<int, BaseUnitCtrl> DicTempUnits { get; } = new Dictionary<int, BaseUnitCtrl>();

	public UnitManager()
	{
		_curUnitDynamicId = 0;
	}

	public static int CreateNewDynamicId()
	{
		return ++_curUnitDynamicId;
	}

	public void AddUnitCtrl(BaseUnitCtrl unitCtrl)
	{
		DicUnits.set_Item(unitCtrl.model.dynamicId, unitCtrl);
	}

	public BaseUnitCtrl GetUnitCtrl(int dynamicId, bool onlyAlive = false)
	{
		if (DicUnits.ContainsKey(dynamicId))
		{
			BaseUnitCtrl baseUnitCtrl = DicUnits.get_Item(dynamicId);
			if (onlyAlive && baseUnitCtrl.model.IsDead)
			{
				return null;
			}
			return baseUnitCtrl;
		}
		return null;
	}

	public List<BaseUnitCtrl> GetAllBlocks()
	{
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			BaseUnitCtrl value = dicUnit.Value;
			if (value.model.isBlock)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public BaseUnitCtrl GetUnitCtrlByCardId(int cardId)
	{
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			if (dicUnit.Value.model.cardId == cardId)
			{
				return dicUnit.Value;
			}
		}
		return null;
	}

	public List<BaseUnitCtrl> GetUnitsByCardId(int cardId)
	{
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			if (dicUnit.Value.model.cardId == cardId)
			{
				list.Add(dicUnit.Value);
			}
		}
		return list;
	}

	public BaseUnitCtrl GetUnitByPos(GridVector pos)
	{
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			BaseUnitCtrl value = dicUnit.Value;
			if (value.model.pos == pos)
			{
				return value;
			}
		}
		return null;
	}

	public BaseUnitCtrl GetUnitByMarkId(int markId)
	{
		if (_markIdCache.ContainsKey(markId))
		{
			return _markIdCache.get_Item(markId);
		}
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			BaseUnitCtrl value = dicUnit.Value;
			if (value.model.markId == markId)
			{
				_markIdCache.set_Item(markId, value);
				return value;
			}
		}
		return null;
	}

	public void Remove(int unitDynamicId, bool needDestroy)
	{
		RemoveUnitCtrl(unitDynamicId, needDestroy);
		RemoveUnitModel(unitDynamicId);
	}

	public void RemoveUnitCtrl(int unitDynamicId, bool needDestroy)
	{
		if (DicUnits.ContainsKey(unitDynamicId))
		{
			if (needDestroy)
			{
				DicUnits.get_Item(unitDynamicId).DestroySelf();
			}
			else
			{
				DicUnits.get_Item(unitDynamicId).OnDead();
			}
			DicUnits.Remove(unitDynamicId);
		}
	}

	public void TempRemoveUnitCtrl(int unitDynamicId)
	{
		if (DicUnits.ContainsKey(unitDynamicId))
		{
			DicUnits.Remove(unitDynamicId);
		}
	}

	public bool CheckHadUnitCtrl(int unitDynamicId)
	{
		return DicUnits.ContainsKey(unitDynamicId);
	}

	public void AddUnitModel(BaseUnitModel unitModel)
	{
		DicUnitModels.Add(unitModel.dynamicId, unitModel);
	}

	public void RemoveUnitModel(int unitDynamicId)
	{
		if (DicUnitModels.ContainsKey(unitDynamicId))
		{
			DicUnitModels.get_Item(unitDynamicId).DestroyModel();
			DicUnitModels.Remove(unitDynamicId);
		}
	}

	public void AddTempUnitCtrl(BaseUnitCtrl unitCtrl)
	{
		DicTempUnits.set_Item(unitCtrl.model.dynamicId, unitCtrl);
	}

	public void RemoveTempUnitCtrl(int unitDynamicId)
	{
		if (DicTempUnits.ContainsKey(unitDynamicId))
		{
			DicTempUnits.Remove(unitDynamicId);
		}
	}

	public void InitOnStartBattle(PerformData performData)
	{
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			dicUnit.Value.InitOnStartBattle(performData);
		}
	}

	public void InitOnMapLoadFinished()
	{
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			dicUnit.Value.InitOnMapLoadFinished();
		}
	}

	public bool CheckHadModel(int dynamicId)
	{
		return DicUnitModels.ContainsKey(dynamicId);
	}

	public bool TryGetModel(int dynamicId, out BaseUnitModel model)
	{
		return DicUnitModels.TryGetValue(dynamicId, out model);
	}

	public BaseUnitCtrl SelectUnitCtrl(UnitSelectorDelegate selector)
	{
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			BaseUnitCtrl value = dicUnit.Value;
			if (UnitSelector.IsSelected(value.model, selector))
			{
				return value;
			}
		}
		return null;
	}

	public BaseUnitCtrl GetNextAliveActiveUnitWithOrder(UnitForcesData unitForcesData)
	{
		BaseUnitCtrl baseUnitCtrl = null;
		int num = int.MaxValue;
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			BaseUnitModel model = dicUnit.Value.model;
			if (model.unitForcesData == unitForcesData && dicUnit.Value.UnitAI.enable && !dicUnit.Value.UnitAI.AlreadyActed && !model.IsDead && !model.isBlock && !model.isAttackableDecoration && !model.isCannotBeDestroyBlock && model.isEntryBattle && num > model.moveOrder)
			{
				num = model.moveOrder;
				baseUnitCtrl = dicUnit.Value;
			}
		}
		if (baseUnitCtrl != null)
		{
			baseUnitCtrl.view.SetBottomBarState(show: true);
		}
		return baseUnitCtrl;
	}

	public BaseUnitCtrl GetNextAliveActiveUnit(UnitForcesData unitForcesData, GridVector center)
	{
		BaseUnitCtrl baseUnitCtrl = null;
		BaseUnitCtrl baseUnitCtrl2 = null;
		int num = int.MaxValue;
		int num2 = int.MaxValue;
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			BaseUnitModel model = dicUnit.Value.model;
			if (model.unitForcesData != unitForcesData || !dicUnit.Value.UnitAI.enable || dicUnit.Value.UnitAI.AlreadyActed || model.IsDead || model.isBlock || model.isAttackableDecoration || model.isCannotBeDestroyBlock || !model.isEntryBattle)
			{
				continue;
			}
			int num3 = center.ManhattanDistanceTo(model.pos);
			if (dicUnit.Value.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
			{
				if (num3 < num2)
				{
					baseUnitCtrl2 = dicUnit.Value;
					num2 = num3;
				}
			}
			else if (num3 < num)
			{
				baseUnitCtrl = dicUnit.Value;
				num = num3;
			}
		}
		if (baseUnitCtrl != null)
		{
			baseUnitCtrl.view.SetBottomBarState(show: true);
			return baseUnitCtrl;
		}
		if (baseUnitCtrl2 != null)
		{
			baseUnitCtrl2.view.SetBottomBarState(show: true);
			return baseUnitCtrl2;
		}
		return null;
	}

	public BaseUnitCtrl GetNextAliveActiveUnitInAdvancedWars(GridVector center)
	{
		BaseUnitCtrl baseUnitCtrl = null;
		BaseUnitCtrl baseUnitCtrl2 = null;
		_advancedUnits.Clear();
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			BaseUnitModel model = dicUnit.Value.model;
			if (dicUnit.Value.UnitAI.enable && !dicUnit.Value.UnitAI.AlreadyActed && !model.IsDead && !model.isBlock && !model.isAttackableDecoration && !model.isCannotBeDestroyBlock && model.isEntryBattle)
			{
				_advancedUnits.Add(dicUnit.Value);
			}
		}
		_advancedUnits.Sort((BaseUnitCtrl a, BaseUnitCtrl b) =>
		{
			if ((int)a.model.MotorValue == (int)b.model.MotorValue)
			{
				return 0;
			}
			return ((int)a.model.MotorValue <= (int)b.model.MotorValue) ? 1 : (-1);
		});
		using (List<BaseUnitCtrl>.Enumerator enumerator2 = _advancedUnits.GetEnumerator())
		{
			if (enumerator2.MoveNext())
			{
				BaseUnitCtrl current2 = enumerator2.Current;
				BaseUnitModel model2 = current2.model;
				if (current2.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
				{
					baseUnitCtrl2 = current2;
				}
				else
				{
					baseUnitCtrl = current2;
				}
			}
		}
		if (baseUnitCtrl != null)
		{
			baseUnitCtrl.view.SetBottomBarState(show: true);
			return baseUnitCtrl;
		}
		if (baseUnitCtrl2 != null)
		{
			baseUnitCtrl2.view.SetBottomBarState(show: true);
			return baseUnitCtrl2;
		}
		return null;
	}

	public BaseUnitCtrl GetNextPlayerCanActUnit(UnitForcesData unitForcesData, GridVector center)
	{
		BaseUnitCtrl baseUnitCtrl = null;
		BaseUnitCtrl baseUnitCtrl2 = null;
		int num = int.MaxValue;
		int num2 = int.MaxValue;
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			BaseUnitModel model = dicUnit.Value.model;
			if (model.unitForcesData != unitForcesData || !dicUnit.Value.UnitAI.enable || dicUnit.Value.UnitAI.AlreadyActed || model.IsDead || model.isBlock || model.isAttackableDecoration || model.isCannotBeDestroyBlock || !model.isEntryBattle || model.ArmySoldier == ArmySoldier.Barbette)
			{
				continue;
			}
			int num3 = center.ManhattanDistanceTo(model.pos);
			if (dicUnit.Value.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
			{
				if (num3 < num2)
				{
					baseUnitCtrl2 = dicUnit.Value;
					num2 = num3;
				}
			}
			else if (num3 < num)
			{
				baseUnitCtrl = dicUnit.Value;
				num = num3;
			}
		}
		if (baseUnitCtrl != null)
		{
			baseUnitCtrl.view.SetBottomBarState(show: true);
			return baseUnitCtrl;
		}
		if (baseUnitCtrl2 != null)
		{
			baseUnitCtrl2.view.SetBottomBarState(show: true);
			return baseUnitCtrl2;
		}
		return null;
	}

	public List<BaseUnitCtrl> GetActiveAttackableDecorations(UnitForces force)
	{
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			if (dicUnit.Value.model.unitForce == force && dicUnit.Value.UnitAI.enable && !dicUnit.Value.UnitAI.AlreadyActed && !dicUnit.Value.model.IsDead && dicUnit.Value.model.isAttackableDecoration)
			{
				list.Add(dicUnit.Value);
			}
		}
		return list;
	}

	public List<BaseUnitCtrl> GetAllAliveUnitCtrls(int exceptDynamicId = -1, bool exceptBlock = false, bool exceptTemp = false)
	{
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			BaseUnitModel model = dicUnit.Value.model;
			if ((!exceptBlock || !model.isBlock) && !model.isCannotBeDestroyBlock && model.dynamicId != exceptDynamicId && !model.IsDead && model.isEntryBattle)
			{
				list.Add(dicUnit.Value);
			}
		}
		if (exceptTemp)
		{
			foreach (KeyValuePair<int, BaseUnitCtrl> dicTempUnit in DicTempUnits)
			{
				if (!DicUnits.ContainsKey(dicTempUnit.Key))
				{
					BaseUnitModel model2 = dicTempUnit.Value.model;
					if ((!exceptBlock || !model2.isBlock) && !model2.isCannotBeDestroyBlock && model2.dynamicId != exceptDynamicId && !model2.IsDead && model2.isEntryBattle)
					{
						list.Add(dicTempUnit.Value);
					}
				}
			}
		}
		return list;
	}

	public List<BaseUnitCtrl> GetAllAliveUnitCtrlsIgnoreEntry(int exceptDynamicId = -1)
	{
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			if (dicUnit.Value.model.dynamicId != exceptDynamicId && !dicUnit.Value.model.IsDead)
			{
				list.Add(dicUnit.Value);
			}
		}
		return list;
	}

	public List<BaseUnitCtrl> GetAllUnitByType(UnitForces type, bool exceptBlocks = true)
	{
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			if ((!exceptBlocks || !dicUnit.Value.model.isBlock) && dicUnit.Value.model.unitForce == type)
			{
				list.Add(dicUnit.Value);
			}
		}
		return list;
	}

	public int GetEnterCount()
	{
		return GetEnterUnits().Count;
	}

	public List<BaseUnitCtrl> GetEnterUnits()
	{
		UnitForcesData playerForcesData = UnitForcesManager.Inst.playerForcesData;
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			BaseUnitModel model = dicUnit.Value.model;
			if (model.unitForcesData == playerForcesData && !model.isBlock && !model.IsDead && !model.isFromMap && !model.IsSummoned)
			{
				list.Add(dicUnit.Value);
			}
		}
		return list;
	}

	public List<BaseUnitCtrl> GetNeedFallbackUnits()
	{
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			BaseUnitModel model = dicUnit.Value.model;
			if (!model.IsDead && model.unitForcesData.needFallback)
			{
				list.Add(dicUnit.Value);
			}
		}
		return list;
	}

	public int GetPlayerAliveCount()
	{
		return GetAliveCountInCorps(UnitForcesManager.Inst.playerForcesData);
	}

	public int GetPlayerAliveCountNotFromMapAndSummoned()
	{
		return GetAliveCountInCorpsNotFromMapAndSummoned(UnitForcesManager.Inst.playerForcesData);
	}

	public int GetSelfAliveCount(bool exceptBlock = true)
	{
		return GetAllAliveUnitByType(UnitForcesManager.Inst.playerUnitForces, exceptBlock).Count;
	}

	public int GetAliveCountByUnitForce(UnitForces unitForces)
	{
		return GetAllAliveUnitByType(unitForces).Count;
	}

	public int GetAliveCountInCorps(List<UnitForcesData> unitForcesDatas)
	{
		return GetAllAliveUnitInCorps(unitForcesDatas).Count;
	}

	public int GetAliveCountInCorps(UnitForcesData unitForcesData)
	{
		return GetAllAliveUnitInCorps(unitForcesData).Count;
	}

	public int GetAliveCountInCorpsNotFromMapAndSummoned(UnitForcesData unitForcesData)
	{
		return GetAllAliveUnitInCorpsNotFromMapAndSummoned(unitForcesData).Count;
	}

	public int GetAllAliveTowerCount()
	{
		int num = 0;
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			BaseUnitModel model = dicUnit.Value.model;
			if (!model.IsDead && model.isEntryBattle && UnitForcesManager.Inst.blockForcesDatas.Contains(model.unitForcesData))
			{
				num++;
			}
		}
		return num;
	}

	public List<BaseUnitCtrl> GetAllAliveUnitByType(UnitForces type, bool exceptBlock = false, bool expectSummoned = false)
	{
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			BaseUnitModel model = dicUnit.Value.model;
			if (model.unitForce == type && !model.IsDead && model.isEntryBattle && (!exceptBlock || model.ArmySoldier != ArmySoldier.BlockUnit) && (!expectSummoned || !model.IsSummoned))
			{
				list.Add(dicUnit.Value);
			}
		}
		return list;
	}

	public List<BaseUnitCtrl> GetAllAliveUnitInCorps(List<UnitForcesData> unitForcesDatas)
	{
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			BaseUnitModel model = dicUnit.Value.model;
			if (unitForcesDatas.Contains(model.unitForcesData) && !model.IsDead && model.isEntryBattle)
			{
				list.Add(dicUnit.Value);
			}
		}
		return list;
	}

	public List<BaseUnitCtrl> GetAllAliveUnitInCorps(UnitForcesData unitForcesData)
	{
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			BaseUnitModel model = dicUnit.Value.model;
			if (model.unitForcesData == unitForcesData && !model.IsDead && model.isEntryBattle)
			{
				list.Add(dicUnit.Value);
			}
		}
		return list;
	}

	public List<BaseUnitCtrl> GetAllAliveUnitInCorpsNotFromMapAndSummoned(UnitForcesData unitForcesData)
	{
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			BaseUnitModel model = dicUnit.Value.model;
			if (model.unitForcesData == unitForcesData && !model.IsDead && model.isEntryBattle && !model.isFromMap && !model.IsSummoned)
			{
				list.Add(dicUnit.Value);
			}
		}
		return list;
	}

	public List<BaseUnitCtrl> GetAllAliveUnitByTypeWithoutSelf(UnitForces type, int selfId)
	{
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			BaseUnitModel model = dicUnit.Value.model;
			if (model.dynamicId != selfId && model.unitForce == type && !model.IsDead && model.isEntryBattle)
			{
				list.Add(dicUnit.Value);
			}
		}
		return list;
	}

	public List<BaseUnitCtrl> GetAllAliveEnemy(UnitForces selfType)
	{
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			UnitForces unitForce = dicUnit.Value.model.unitForce;
			if (!dicUnit.Value.model.IsDead && dicUnit.Value.model.isEntryBattle && !dicUnit.Value.model.isCannotBeDestroyBlock && UnitForcesManager.Inst.IsEnemy(selfType, unitForce))
			{
				list.Add(dicUnit.Value);
			}
		}
		return list;
	}

	public List<BaseUnitCtrl> GetAllAliveUnitsWithoutDecoration()
	{
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			if (!dicUnit.Value.model.IsDead && dicUnit.Value.model.isEntryBattle && !dicUnit.Value.model.isCannotBeDestroyBlock)
			{
				list.Add(dicUnit.Value);
			}
		}
		return list;
	}

	public void DisableSkillAndBuff()
	{
		PerformData battleData = BattleDataPool.Inst.GetBattleData<PerformData>();
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			BaseUnitCtrl value = dicUnit.Value;
			value.skillCtrl?.OnDead(battleData);
			value.BuffContainer.OnDead(battleData, value, null);
		}
		IReadOnlyList<BattlePerformData> performList = battleData.GetPerformList();
		for (int i = 0; i < performList.Count; i++)
		{
			BattlePerformData battlePerformData = performList.get_Item(i);
			battlePerformData.OnPerform();
		}
		battleData.Clear();
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	public void ClearUnitSkillAndBuffBeforeDestroy()
	{
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			BaseUnitCtrl value = dicUnit.Value;
			value.BuffContainer.OnDestroy();
			value.skillCtrl?.OnClear();
		}
	}

	public void OnDestroy()
	{
		foreach (KeyValuePair<int, BaseUnitCtrl> dicTempUnit in DicTempUnits)
		{
			if (!DicUnits.ContainsKey(dicTempUnit.Key))
			{
				BaseUnitCtrl value = dicTempUnit.Value;
				value.DestroySelf();
			}
		}
		DicTempUnits.Clear();
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			BaseUnitCtrl value2 = dicUnit.Value;
			value2.DestroySelf();
		}
		DicUnits.Clear();
		foreach (KeyValuePair<int, BaseUnitModel> dicUnitModel in DicUnitModels)
		{
			BaseUnitModel value3 = dicUnitModel.Value;
			value3.DestroyModel();
		}
		DicUnitModels.Clear();
	}

	public void ClearDeadUnit()
	{
		_deadUnitId.Clear();
		foreach (KeyValuePair<int, BaseUnitModel> dicUnitModel in DicUnitModels)
		{
			if (dicUnitModel.Value.IsDead && !dicUnitModel.Value.dontClear)
			{
				_deadUnitId.Add(dicUnitModel.Value.dynamicId);
			}
		}
		for (int i = 0; i < _deadUnitId.Count; i++)
		{
			RemoveUnitCtrl(_deadUnitId.get_Item(i), needDestroy: false);
			RemoveUnitModel(_deadUnitId.get_Item(i));
		}
	}

	public void SetAllUnitsHpBarState(bool show, int exceptId = -1)
	{
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in DicUnits)
		{
			if (dicUnit.Value.model.dynamicId != exceptId && !dicUnit.Value.model.IsDead)
			{
				dicUnit.Value.view.SetBottomBarState(show);
			}
		}
	}
}
