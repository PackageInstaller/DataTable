using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MapRealTimeAround : UIN_BaseMapContainer
{
	private Dictionary<int, (int, CfgQuest, int)> _questTargets = new Dictionary<int, (int, CfgQuest, int)>();

	private bool _questTargetsDirty;

	private int _curPlayerRoom;

	private List<MapUIEntityData> _temp2AddList = new List<MapUIEntityData>();

	private List<int> _temp2RemoveList = new List<int>();

	private List<MapUIEntityData> _tempNewFullDataList = new List<MapUIEntityData>();

	protected override MapType type => MapType.RealtimeAround;

	protected override Quaternion mapRotationOffset => Quaternion.identity;

	protected override void OnHide()
	{
		base.OnHide();
		_curPlayerRoom = 0;
	}

	protected override void AddMsgListeners()
	{
		base.AddMsgListeners();
		uiMsgDispatcher.AddListener(MsgEventType.QuestAcceptedSetChanged, OnQuestTargetsChanged);
	}

	private void OnQuestTargetsChanged()
	{
		_questTargetsDirty = true;
	}

	private void GetEntityDataListSync(int regionCid, List<MapUIEntityData> newList, List<MapUIEntityData> toAdd, List<int> toRemove, List<MapUIEntityData> oldList)
	{
		newList.Clear();
		List<TViewEntity> list = ListPool<TViewEntity>.Get();
		Singleton<GameplayAreaManager>.Instance.curSceneArea.GetEntitiesAround(list, 10f);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			TViewEntity tViewEntity = list.get_Item(num);
			if (_questTargets.TryGetValue(tViewEntity.mcid, out var value))
			{
				MapUIEntityData mapUIEntityData = tViewEntity.CreateMapUIEntityData(checkOfferingQuest: false);
				mapUIEntityData.mapUIEntityCid = Singleton<UIMapModule>.Instance.GetMapEntityCidByQuest(value.Item1, value.Item2, out var isMainQuestTarget);
				mapUIEntityData.isMainQuestTarget = isMainQuestTarget;
				mapUIEntityData.trackQuestAreaSize = value.Item3;
				newList.Add(mapUIEntityData);
				list.RemoveAt(num);
			}
		}
		TViewEntity tViewEntity2 = Singleton<GameplayAreaManager>.Instance.curSceneArea?.GetTrackingEntity();
		if (tViewEntity2 != null && list.Contains(tViewEntity2))
		{
			MapUIEntityData mapUIEntityData2 = tViewEntity2.CreateMapUIEntityData();
			if (mapUIEntityData2.mapUIEntityCid == 0)
			{
				ClassPool<MapUIEntityData>.Put(mapUIEntityData2);
				mapUIEntityData2 = null;
			}
			else
			{
				newList.Add(mapUIEntityData2);
				list.Remove(tViewEntity2);
			}
		}
		foreach (TViewEntity item in list)
		{
			MapUIEntityData mapUIEntityData3 = item.CreateMapUIEntityData();
			if (mapUIEntityData3.mapUIEntityCid != 0)
			{
				newList.Add(mapUIEntityData3);
			}
			else
			{
				ClassPool<MapUIEntityData>.Put(mapUIEntityData3);
			}
		}
		ListPool<TViewEntity>.Put(list);
		toAdd.Clear();
		toRemove.Clear();
		for (int i = 0; i < newList.Count; i++)
		{
			MapUIEntityData mapUIEntityData4 = newList.get_Item(i);
			bool flag = false;
			for (int j = 0; j < oldList.Count; j++)
			{
				if (mapUIEntityData4.entityId == oldList.get_Item(j).entityId)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				toAdd.Add(mapUIEntityData4);
			}
		}
		for (int k = 0; k < oldList.Count; k++)
		{
			MapUIEntityData mapUIEntityData5 = oldList.get_Item(k);
			bool flag2 = false;
			for (int l = 0; l < newList.Count; l++)
			{
				if (mapUIEntityData5.entityId == newList.get_Item(l).entityId)
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				toRemove.Add(mapUIEntityData5.entityId);
			}
		}
	}

	protected override UniTask HandleEntityIconsOnShow(int regionCid)
	{
		_questTargetsDirty = true;
		UpdateEntityRealtime(regionCid);
		_curPlayerRoom = -1;
		return UniTask.CompletedTask;
	}

	public void UpdateEntityRealtime(int regionCid)
	{
		IGameplaySceneArea curSceneArea = Singleton<GameplayAreaManager>.Instance.curSceneArea;
		if (curSceneArea == null || !curSceneArea.isSceneReady)
		{
			return;
		}
		if (_questTargetsDirty)
		{
			Singleton<UIMapModule>.Instance.CollectAcceptedQuestTargets(regionCid, _questTargets, includeBackup: true);
			_questTargetsDirty = false;
		}
		GetEntityDataListSync(regionCid, _tempNewFullDataList, _temp2AddList, _temp2RemoveList, entityDataList);
		foreach (int temp2Remove in _temp2RemoveList)
		{
			foreach (UIN_MapEntityIcon allEntityIcon in _allEntityIcons)
			{
				if (allEntityIcon.data.entityId == temp2Remove)
				{
					RemoveIcon(allEntityIcon);
					break;
				}
			}
			for (int num = entityDataList.Count - 1; num >= 0; num--)
			{
				MapUIEntityData mapUIEntityData = entityDataList.get_Item(num);
				if (mapUIEntityData.entityId == temp2Remove)
				{
					ClassPool<MapUIEntityData>.Put(mapUIEntityData);
					entityDataList.RemoveAt(num);
					break;
				}
			}
		}
		int num2 = playerRoomId;
		List<MapUIEntityData> list = ListPool<MapUIEntityData>.Get();
		foreach (UIN_MapEntityIcon allEntityIcon2 in _allEntityIcons)
		{
			MapUIEntityData data = allEntityIcon2.data;
			foreach (MapUIEntityData tempNewFullData in _tempNewFullDataList)
			{
				if (data.entityId != tempNewFullData.entityId)
				{
					continue;
				}
				if (!data.CompareIconDisplayData(tempNewFullData))
				{
					allEntityIcon2.Refresh(tempNewFullData, MapType.RealtimeAround, mapRotationOffset, Singleton<UIMapPublicPool>.Instance.entityIconResLoader, factor, num2).Forget();
					if (data.position != tempNewFullData.position)
					{
						allEntityIcon2.transform.anchoredPosition = WorldPos2MapPos(tempNewFullData.position);
					}
					list.Add(tempNewFullData);
				}
				break;
			}
		}
		foreach (MapUIEntityData item in list)
		{
			for (int num3 = entityDataList.Count - 1; num3 >= 0; num3--)
			{
				MapUIEntityData mapUIEntityData2 = entityDataList.get_Item(num3);
				if (mapUIEntityData2.entityId == item.entityId)
				{
					ClassPool<MapUIEntityData>.Put(mapUIEntityData2);
					entityDataList.set_Item(num3, item);
				}
			}
			_tempNewFullDataList.Remove(item);
		}
		ListPool<MapUIEntityData>.Put(list);
		foreach (MapUIEntityData temp2Add in _temp2AddList)
		{
			CfgMapUiEntity cfgMapUiEntity = TableCenter.mapUiEntity.Get(temp2Add.mapUIEntityCid);
			if (cfgMapUiEntity.MapDisplay != MapDisplayType.OnlyBigMap && !string.IsNullOrEmpty(cfgMapUiEntity.Icon) && !string.IsNullOrEmpty(cfgMapUiEntity.SmallIcon))
			{
				entityDataList.Add(temp2Add);
				_tempNewFullDataList.Remove(temp2Add);
				AddNormalEntity(temp2Add, num2);
			}
		}
		foreach (MapUIEntityData tempNewFullData2 in _tempNewFullDataList)
		{
			ClassPool<MapUIEntityData>.Put(tempNewFullData2);
		}
		_tempNewFullDataList.Clear();
		_temp2AddList.Clear();
		_temp2RemoveList.Clear();
		TViewEntity trackingEntity = curSceneArea.GetTrackingEntity();
		if (trackingEntity != null && !isTrackingEntity)
		{
			RefreshTrackingEntity(regionCid, trackingEntity.id);
		}
	}

	public void UpdateRoom()
	{
		IGameplaySceneArea curSceneArea = Singleton<GameplayAreaManager>.Instance.curSceneArea;
		if (curSceneArea != null && curSceneArea.isSceneReady && _curPlayerRoom != curSceneArea.playerMapRoom)
		{
			_curPlayerRoom = curSceneArea.playerMapRoom;
			HighlightRoom(_curPlayerRoom);
		}
	}

	public void UpdateEntityPos(int entityId, Vector3 curUnityPos)
	{
		foreach (UIN_MapEntityIcon allEntityIcon in _allEntityIcons)
		{
			if (allEntityIcon.data.entityId == entityId)
			{
				allEntityIcon.transform.anchoredPosition = WorldPos2MapPos(curUnityPos);
				break;
			}
		}
	}

	public void Rotate(Quaternion targetRot)
	{
		transform.rotation = targetRot;
		foreach (UIN_MapEntityIcon allEntityIcon in _allEntityIcons)
		{
			if (!allEntityIcon.cfgMapUIEntity.SyncWithEntityRotation)
			{
				allEntityIcon.transform.rotation = Quaternion.identity;
			}
		}
	}

	public override void ReleaseAll()
	{
		base.ReleaseAll();
		foreach (MapUIEntityData entityData in entityDataList)
		{
			ClassPool<MapUIEntityData>.Put(entityData);
		}
		entityDataList.Clear();
		_questTargets.Clear();
		_questTargetsDirty = false;
	}
}
