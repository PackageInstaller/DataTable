using System;
using System.Collections.Generic;
using Azur.Gameplay.CommonAction;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class AreaCheckInfo
{
	public IAreaCheck areaCheck;

	public List<IAreaUint> inAreaUnits;

	public List<uint> tmpAreaUnitUids;

	public List<IAreaUint> tmpAreaUnits;

	public int checkFrameCounter = -1;

	public WorldAreaUnitField collisionField;

	public bool isPendingRemove;

	private CommonActionExecutor actionExecutorIn;

	private CommonActionExecutor actionExecutorOut;

	private CommonActionExecutor actionExecutorStay;

	private CommonActionExecutor actionExecutorHeroChangeUse;

	private ICommonBlackBoard m_PersistentBlackBoard;

	private List<IAreaUint> tmpInAllUnit;

	private List<IAreaUint> tmpOutAllUnit;

	public bool IsAreaUnitCanCheck_thread(uint uid_AreaUint)
	{
		return areaCheck.IsAreaUnitCanCheck_thread(uid_AreaUint);
	}

	public void UpdateCheckIn_thread(Vector3 checkPos, uint uid_AreaUint)
	{
		if (areaCheck.UpdateCheckIn_thread(checkPos))
		{
			tmpAreaUnitUids.Add(uid_AreaUint);
		}
	}

	private bool IsTargetHeroEntity(IAreaUint unit, int targetEntityId)
	{
		if (unit == null)
		{
			return false;
		}
		if (unit is HeroEntity { data: not null } heroEntity && heroEntity.data.entityId == targetEntityId)
		{
			return true;
		}
		return false;
	}

	public void UpdateDiffDeferred(Dictionary<IAreaUint, bool> diff, uint uid, int2 changeEntityIds, bool canCheckPlayChange, List<IAreaUint> commonPlayerChange, List<AreaCallbackCmd> outQueue, List<AreaCallbackCmd> inQueue, List<AreaCallbackCmd> stayQueue)
	{
		int x = changeEntityIds.x;
		bool flag = (x != -1) & canCheckPlayChange;
		IAreaUint areaUint = null;
		IAreaUint areaUint2 = null;
		int count = tmpAreaUnitUids.Count;
		tmpAreaUnits.Clear();
		for (int num = count - 1; num >= 0; num--)
		{
			uint unitUid = tmpAreaUnitUids.get_Item(num);
			if (AzurWorld.areaManager.CheckUnitIsVaildByUid(unitUid, out var iAreaUnit))
			{
				tmpAreaUnits.Add(iAreaUnit);
				if (flag && IsTargetHeroEntity(iAreaUnit, x))
				{
					areaUint = iAreaUnit;
				}
			}
		}
		tmpAreaUnitUids.Clear();
		count = tmpAreaUnits.Count;
		int count2 = inAreaUnits.Count;
		bool flag2 = AzurWorld.areaManager.TryGetAreaCb(uid, out var cb);
		Action<IAreaUint, bool> action = (flag2 ? cb.inCall : null);
		Action<IAreaUint, bool> action2 = (flag2 ? cb.outCall : null);
		bool areaUnitActionCfgId = areaCheck.GetAreaUnitActionCfgId(out var cgfId);
		int callbackPriority = areaCheck.GetCallbackPriority();
		if (areaUnitActionCfgId)
		{
			if (tmpInAllUnit == null)
			{
				tmpInAllUnit = AzurCollectionPool<List<IAreaUint>, IAreaUint>.Get();
			}
			else
			{
				tmpInAllUnit.Clear();
			}
			if (tmpOutAllUnit == null)
			{
				tmpOutAllUnit = AzurCollectionPool<List<IAreaUint>, IAreaUint>.Get();
			}
			else
			{
				tmpOutAllUnit.Clear();
			}
		}
		if (count == 0 || count2 == 0)
		{
			if (count == 0)
			{
				for (int num2 = count2 - 1; num2 >= 0; num2--)
				{
					IAreaUint areaUint3 = inAreaUnits.get_Item(num2);
					action2?.Invoke(areaUint3, arg2: false);
					if (areaUnitActionCfgId)
					{
						tmpOutAllUnit.Add(areaUint3);
					}
				}
			}
			else
			{
				for (int num3 = count - 1; num3 >= 0; num3--)
				{
					IAreaUint areaUint4 = tmpAreaUnits.get_Item(num3);
					action?.Invoke(areaUint4, arg2: false);
					if (areaUnitActionCfgId)
					{
						tmpInAllUnit.Add(areaUint4);
					}
				}
			}
		}
		else
		{
			diff.Clear();
			for (int num4 = count2 - 1; num4 >= 0; num4--)
			{
				IAreaUint key = inAreaUnits.get_Item(num4);
				diff.TryAdd(key, value: true);
			}
			bool flag3 = false;
			for (int num5 = count - 1; num5 >= 0; num5--)
			{
				IAreaUint areaUint5 = tmpAreaUnits.get_Item(num5);
				if (diff.TryGetValue(areaUint5, out var _))
				{
					diff.Remove(areaUint5);
				}
				else
				{
					if (!flag3 && areaUint5 == areaUint)
					{
						flag3 = true;
					}
					if (action != null && !flag3)
					{
						action(areaUint5, arg2: false);
					}
					if (areaUnitActionCfgId)
					{
						tmpInAllUnit.Add(areaUint5);
					}
				}
			}
			foreach (KeyValuePair<IAreaUint, bool> item in diff)
			{
				IAreaUint key2 = item.Key;
				bool flag4 = areaUint != null && areaUint2 == null && IsTargetHeroEntity(key2, changeEntityIds.y);
				if (flag4)
				{
					areaUint2 = key2;
				}
				action2?.Invoke(key2, flag4);
				if (areaUnitActionCfgId && !flag4)
				{
					tmpOutAllUnit.Add(key2);
				}
			}
			if (flag3)
			{
				action?.Invoke(areaUint, arg2: true);
			}
		}
		if (areaUnitActionCfgId)
		{
			if (areaUint2 != null && areaUint != null)
			{
				int num6 = tmpInAllUnit.IndexOf(areaUint);
				if (num6 >= 0 && num6 < tmpInAllUnit.Count)
				{
					tmpInAllUnit.RemoveAtSwapBack(num6);
				}
				List<IAreaUint> list = AzurCollectionPool<List<IAreaUint>, IAreaUint>.Get();
				list.Add(areaUint2);
				outQueue.Add(new AreaCallbackCmd
				{
					areaInfo = this,
					unitList = list,
					state = AreaUnitDiffState.Out,
					worldAreaTriggerCfgId = cgfId,
					isMainPlayerChangeFire = true,
					priority = callbackPriority
				});
				List<IAreaUint> list2 = AzurCollectionPool<List<IAreaUint>, IAreaUint>.Get();
				list2.Add(areaUint);
				inQueue.Add(new AreaCallbackCmd
				{
					areaInfo = this,
					unitList = list2,
					state = AreaUnitDiffState.In,
					worldAreaTriggerCfgId = cgfId,
					isMainPlayerChangeFire = true,
					priority = callbackPriority
				});
			}
			if (tmpInAllUnit.Count > 0)
			{
				List<IAreaUint> list3 = AzurCollectionPool<List<IAreaUint>, IAreaUint>.Get();
				list3.AddRange(tmpInAllUnit);
				inQueue.Add(new AreaCallbackCmd
				{
					areaInfo = this,
					unitList = list3,
					state = AreaUnitDiffState.In,
					worldAreaTriggerCfgId = cgfId,
					isMainPlayerChangeFire = false,
					priority = callbackPriority
				});
				tmpInAllUnit.Clear();
			}
			if (tmpOutAllUnit.Count > 0)
			{
				List<IAreaUint> list4 = AzurCollectionPool<List<IAreaUint>, IAreaUint>.Get();
				list4.AddRange(tmpOutAllUnit);
				outQueue.Add(new AreaCallbackCmd
				{
					areaInfo = this,
					unitList = list4,
					state = AreaUnitDiffState.Out,
					worldAreaTriggerCfgId = cgfId,
					isMainPlayerChangeFire = false,
					priority = callbackPriority
				});
				tmpOutAllUnit.Clear();
			}
		}
		inAreaUnits.Clear();
		if (count > 0)
		{
			inAreaUnits.AddRange(tmpAreaUnits);
			if (flag2 && cb.allEntityCall != null)
			{
				cb.allEntityCall(tmpAreaUnits);
			}
			if (areaUnitActionCfgId && tmpAreaUnits.Count > 0)
			{
				AreaUnitDiffPlayAction(tmpAreaUnits, AreaUnitDiffState.Stay, cgfId, isMainPlayerChangeFire: false);
			}
		}
		tmpAreaUnits.Clear();
	}

	public void AreaUnitDiffPlayAction(List<IAreaUint> unitList, AreaUnitDiffState state, int worldAreaTriggerCfgId, bool isMainPlayerChangeFire)
	{
		List<CommonActionDataBase> actionList = AzurWorld.AreaTriggerActionMgr.GetActionList(worldAreaTriggerCfgId, state, isMainPlayerChangeFire);
		if (actionList == null || actionList.Count <= 0)
		{
			return;
		}
		CommonActionExecutor commonActionExecutor = null;
		if (isMainPlayerChangeFire)
		{
			if (actionExecutorHeroChangeUse == null)
			{
				actionExecutorHeroChangeUse = PoolManager.Instance.FastGet<CommonActionExecutor>();
			}
			else
			{
				actionExecutorHeroChangeUse.Stop();
			}
			commonActionExecutor = actionExecutorHeroChangeUse;
		}
		else
		{
			switch (state)
			{
			case AreaUnitDiffState.In:
				if (actionExecutorIn == null)
				{
					actionExecutorIn = PoolManager.Instance.FastGet<CommonActionExecutor>();
				}
				else
				{
					actionExecutorIn.Stop();
				}
				commonActionExecutor = actionExecutorIn;
				break;
			case AreaUnitDiffState.Out:
				if (actionExecutorOut == null)
				{
					actionExecutorOut = PoolManager.Instance.FastGet<CommonActionExecutor>();
				}
				else
				{
					actionExecutorOut.Stop();
				}
				commonActionExecutor = actionExecutorOut;
				break;
			case AreaUnitDiffState.Stay:
				if (actionExecutorStay == null)
				{
					actionExecutorStay = PoolManager.Instance.FastGet<CommonActionExecutor>();
				}
				else
				{
					actionExecutorStay.Stop();
				}
				commonActionExecutor = actionExecutorStay;
				break;
			}
		}
		if (commonActionExecutor == null)
		{
			MJLog.LogError("AreaUnitDiffPlayAction 未找到对应的 executor state:{0}", state);
			return;
		}
		if (m_PersistentBlackBoard == null)
		{
			m_PersistentBlackBoard = ClassManager.Get<CommonBlackBoard>();
		}
		foreach (CommonActionDataBase item in actionList)
		{
			commonActionExecutor.Init(item, m_PersistentBlackBoard);
		}
		commonActionExecutor.SetBlackBoard("listIAreaUnit", unitList);
		commonActionExecutor.SetBlackBoard("worldMapId", 0);
		commonActionExecutor.Start();
	}

	public void OnReset()
	{
		areaCheck = null;
		collisionField = null;
		checkFrameCounter = -1;
		isPendingRemove = false;
		inAreaUnits.Clear();
		AzurCollectionPool<List<IAreaUint>, IAreaUint>.Release(inAreaUnits);
		inAreaUnits = null;
		tmpAreaUnitUids.Clear();
		AzurCollectionPool<List<uint>, uint>.Release(tmpAreaUnitUids);
		tmpAreaUnitUids = null;
		tmpAreaUnits.Clear();
		AzurCollectionPool<List<IAreaUint>, IAreaUint>.Release(tmpAreaUnits);
		tmpAreaUnits = null;
		if (tmpInAllUnit != null)
		{
			AzurCollectionPool<List<IAreaUint>, IAreaUint>.Release(tmpInAllUnit);
			tmpInAllUnit = null;
		}
		if (tmpOutAllUnit != null)
		{
			AzurCollectionPool<List<IAreaUint>, IAreaUint>.Release(tmpOutAllUnit);
			tmpOutAllUnit = null;
		}
		if (actionExecutorIn != null)
		{
			actionExecutorIn.Dispose();
			PoolManager.Instance.FastRecycle(actionExecutorIn);
			actionExecutorIn = null;
		}
		if (actionExecutorOut != null)
		{
			actionExecutorOut.Dispose();
			PoolManager.Instance.FastRecycle(actionExecutorOut);
			actionExecutorOut = null;
		}
		if (actionExecutorStay != null)
		{
			actionExecutorStay.Dispose();
			PoolManager.Instance.FastRecycle(actionExecutorStay);
			actionExecutorStay = null;
		}
		if (actionExecutorHeroChangeUse != null)
		{
			actionExecutorHeroChangeUse.Dispose();
			PoolManager.Instance.FastRecycle(actionExecutorHeroChangeUse);
			actionExecutorHeroChangeUse = null;
		}
		if (m_PersistentBlackBoard != null)
		{
			ClassManager.Free(m_PersistentBlackBoard);
			m_PersistentBlackBoard = null;
		}
	}

	public void UpdateActionStep(float dt)
	{
		if (actionExecutorIn != null && actionExecutorIn.IsRunning())
		{
			actionExecutorIn.Update(dt);
		}
		if (actionExecutorOut != null && actionExecutorOut.IsRunning())
		{
			actionExecutorOut.Update(dt);
		}
		if (actionExecutorStay != null && actionExecutorStay.IsRunning())
		{
			actionExecutorStay.Update(dt);
		}
		if (actionExecutorHeroChangeUse != null && actionExecutorHeroChangeUse.IsRunning())
		{
			actionExecutorHeroChangeUse.Update(dt);
		}
	}
}
