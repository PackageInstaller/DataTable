using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ErrCode;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.Rendering;

namespace Azur.Gameplay.World.Service.Map;

public class MapObjectDetect
{
	private class CheckRequest : IClass
	{
		public int localCheckMapId;

		public int consumeItemId;

		public Action<EObjectCheckResult, int> resultCallback;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnNetReqReturn(int errCode, object rspData)
		{
			if (consumeItemId == 0 || resultCallback == null)
			{
				return;
			}
			switch ((ErrCodeType)errCode)
			{
			case ErrCodeType.ErrCodeSucc:
				if (rspData is SCFindUnCompletedWorldObj sCFindUnCompletedWorldObj)
				{
					resultCallback(EObjectCheckResult.Success, (int)sCFindUnCompletedWorldObj.objId);
				}
				else
				{
					resultCallback(EObjectCheckResult.Success, localCheckMapId);
				}
				break;
			case ErrCodeType.ErrCodeParamError:
				resultCallback(EObjectCheckResult.Unknown, 0);
				break;
			case ErrCodeType.ErrCodeInvalidItem:
				resultCallback(EObjectCheckResult.InvalidItem, 0);
				break;
			case ErrCodeType.ErrCodeItemTypeCannotUse:
				resultCallback(EObjectCheckResult.ItemUseTypeNotMatch, 0);
				break;
			case ErrCodeType.ErrCodeUseItemLimitInMap:
				resultCallback(EObjectCheckResult.UseItemLimitInMap, 0);
				break;
			case ErrCodeType.ErrCodeItemNotEnough:
				resultCallback(EObjectCheckResult.NotEnoughItem, 0);
				break;
			}
		}

		public void OnReset()
		{
			consumeItemId = 0;
			localCheckMapId = 0;
			resultCallback = null;
		}
	}

	public enum EObjectCheckResult
	{
		Success,
		NotEnoughItem,
		InvalidItem,
		ItemUseTypeNotMatch,
		UseItemLimitInMap,
		NoControlEntity,
		SameFindOnGoing,
		Unknown
	}

	private struct WorldObjectDistanceData
	{
		public int worldMapId;

		public float distance;
	}

	private Dictionary<int, CheckRequest> m_NearestUnCompletedObjReqs;

	internal void Create()
	{
		m_NearestUnCompletedObjReqs = new Dictionary<int, CheckRequest>();
	}

	internal void Dispose()
	{
		ClearCheckRequests();
	}

	public void FindNearestUncompletedWorldObject(int itemId, Action<EObjectCheckResult, int> onCheckFinish, bool includeTaskObjects = false)
	{
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId);
		if (null == data || data.useFunction == null || data.useFunction.Count < 2)
		{
			onCheckFinish?.Invoke(EObjectCheckResult.InvalidItem, 0);
			return;
		}
		if (data.useType != 18)
		{
			onCheckFinish?.Invoke(EObjectCheckResult.ItemUseTypeNotMatch, 0);
			return;
		}
		int num = data.useFunction.get_Item(0);
		if (num != AzurWorld.Instance.CurWorldId)
		{
			onCheckFinish?.Invoke(EObjectCheckResult.UseItemLimitInMap, 0);
			return;
		}
		if (m_NearestUnCompletedObjReqs.ContainsKey(itemId))
		{
			onCheckFinish?.Invoke(EObjectCheckResult.SameFindOnGoing, 0);
			return;
		}
		if (AzurWorld.BagMgr.getItemNumByItemId(itemId) <= 0)
		{
			onCheckFinish?.Invoke(EObjectCheckResult.NotEnoughItem, 0);
			return;
		}
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			onCheckFinish?.Invoke(EObjectCheckResult.NoControlEntity, 0);
			return;
		}
		int num2 = FindNearestWorldObjectWithCompleteState(num, data.useFunction.get_Item(1), isComplete: false, aliveEntity.data.GetPosition(), -1f, includeTaskObjects);
		CheckRequest checkRequest = ClassManager.Get<CheckRequest>();
		checkRequest.consumeItemId = itemId;
		checkRequest.resultCallback = onCheckFinish;
		checkRequest.localCheckMapId = num2;
		m_NearestUnCompletedObjReqs.set_Item(itemId, checkRequest);
		if (num2 > 0)
		{
			AzurWorld.BagMgr.ReqUseItem(itemId, 1u, null, (Rewards rewards) =>
			{
				if (m_NearestUnCompletedObjReqs.TryGetValue(itemId, out var value))
				{
					int errCode = ((rewards == null) ? 12065 : 0);
					value.OnNetReqReturn(errCode, rewards);
					m_NearestUnCompletedObjReqs.Remove(itemId);
					ClassManager.Free(value);
				}
			});
			return;
		}
		CSFindUnCompletedWorldObj cSFindUnCompletedWorldObj = ProtoFactory.Get<CSFindUnCompletedWorldObj>();
		cSFindUnCompletedWorldObj.itemId = (uint)itemId;
		cSFindUnCompletedWorldObj.filter = ((!includeTaskObjects) ? 1u : 0u);
		NetManager.SendMessage(CSProtoIDType.CSProtoFindUnCompletedWorldObj, cSFindUnCompletedWorldObj, (int errorCode, object msgData) =>
		{
			if (m_NearestUnCompletedObjReqs.TryGetValue(itemId, out var value))
			{
				value.OnNetReqReturn(errorCode, msgData);
				m_NearestUnCompletedObjReqs.Remove(itemId);
				ClassManager.Free(value);
			}
		});
	}

	private List<WorldObjectDistanceData> FindWorldObjectsWithCompleteStateInternal(int cityId, int trackType, bool isComplete, Vector3 pos, float maxDistance, bool includeTaskObjects = false)
	{
		IEnumerable<WorldFilterMarkNodeData> enumerable = null;
		List<TDWorldFilterMark> list = null;
		if (TDWorldFilterMarkTable.TryGetMarkTypeByTrackType(cityId, trackType, out var markType) && WorldFilterMarkByTypeMarkTypes.ByTypeSet.Contains(markType))
		{
			List<WorldFilterMarkNodeData> listDataByType = TDWorldFilterMarkTable.GetListDataByType(cityId, markType);
			if (listDataByType == null || listDataByType.Count == 0)
			{
				return null;
			}
			enumerable = listDataByType;
		}
		else
		{
			List<TDWorldFilterMark> resultList = ListPool<TDWorldFilterMark>.Get();
			resultList.Clear();
			if (!TDWorldFilterMarkTable.TryGetListDataByTrackType(cityId, trackType, ref resultList) || resultList.Count == 0)
			{
				ListPool<TDWorldFilterMark>.Release(resultList);
				return null;
			}
			list = resultList;
			List<WorldFilterMarkNodeData> list2 = new List<WorldFilterMarkNodeData>(resultList.Count);
			foreach (TDWorldFilterMark item in resultList)
			{
				list2.Add(new WorldFilterMarkNodeData
				{
					worldmapId = item.worldmapId,
					filterMark = item
				});
			}
			enumerable = list2;
		}
		List<WorldObjectDistanceData> list3 = new List<WorldObjectDistanceData>();
		ServerMap server = AzurWorld.service.map.m_Server;
		PlayableStore store = StoreManager.GetStore<PlayableStore>();
		foreach (WorldFilterMarkNodeData item2 in enumerable)
		{
			int worldmapId = item2.worldmapId;
			TDWorldmap data = TDWorldmapTable.GetData(worldmapId, cityId);
			if (data == null || data.referObject || (!includeTaskObjects && data.isstory > 0) || !AzurWorld.service.map.IsObjectActive(worldmapId))
			{
				continue;
			}
			TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
			if (data2 == null)
			{
				continue;
			}
			if (data2.objectType == 101)
			{
				if (store == null)
				{
					continue;
				}
				int expandId = data.expandId;
				if (expandId != 0 && isComplete == store.CheckIsFinish((uint)expandId))
				{
					float magnitude = (data.Position - pos).magnitude;
					if (!(maxDistance > 0f) || !(magnitude > maxDistance))
					{
						list3.Add(new WorldObjectDistanceData
						{
							worldMapId = worldmapId,
							distance = magnitude
						});
					}
				}
			}
			else if (server.GetServerData(worldmapId) != null && isComplete == AzurWorld.service.map.IsObjectComplete(worldmapId))
			{
				float magnitude2 = (data.Position - pos).magnitude;
				if (!(maxDistance > 0f) || !(magnitude2 > maxDistance))
				{
					list3.Add(new WorldObjectDistanceData
					{
						worldMapId = worldmapId,
						distance = magnitude2
					});
				}
			}
		}
		if (list != null)
		{
			ListPool<TDWorldFilterMark>.Release(list);
		}
		return list3;
	}

	internal int FindNearestWorldObjectWithCompleteState(int cityId, int trackType, bool isComplete, Vector3 pos, float maxDistance = -1f, bool includeTaskObjects = false)
	{
		List<WorldObjectDistanceData> list = FindWorldObjectsWithCompleteStateInternal(cityId, trackType, isComplete, pos, maxDistance, includeTaskObjects);
		if (list == null || list.Count == 0)
		{
			return 0;
		}
		int result = 0;
		float num = -1f;
		for (int i = 0; i < list.Count; i++)
		{
			WorldObjectDistanceData worldObjectDistanceData = list.get_Item(i);
			if (num < 0f || num > worldObjectDistanceData.distance)
			{
				num = worldObjectDistanceData.distance;
				result = worldObjectDistanceData.worldMapId;
			}
		}
		return result;
	}

	public int FindNearestWorldObjectWithCompleteStateInRange(int cityId, int trackType, bool isComplete, Vector3 pos, float maxDistanceMeters, bool includeTaskObjects = false)
	{
		return FindNearestWorldObjectWithCompleteState(cityId, trackType, isComplete, pos, maxDistanceMeters, includeTaskObjects);
	}

	public List<int> FindWorldObjectsWithCompleteStateInRange(int cityId, int trackType, bool isComplete, Vector3 pos, float maxDistanceMeters, bool includeTaskObjects = false)
	{
		List<WorldObjectDistanceData> list = FindWorldObjectsWithCompleteStateInternal(cityId, trackType, isComplete, pos, maxDistanceMeters, includeTaskObjects);
		List<int> list2 = new List<int>();
		if (list == null || list.Count == 0)
		{
			return list2;
		}
		list.Sort((WorldObjectDistanceData a, WorldObjectDistanceData b) => a.distance.CompareTo(b.distance));
		for (int num = 0; num < list.Count; num++)
		{
			list2.Add(list.get_Item(num).worldMapId);
		}
		return list2;
	}

	private void ClearCheckRequests()
	{
		foreach (CheckRequest value in m_NearestUnCompletedObjReqs.Values)
		{
			ClassManager.Free(value);
		}
		m_NearestUnCompletedObjReqs.Clear();
	}
}
