using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class HomeLandData
{
	private const string LocalSaveKey = "Game_HomeData";

	private int _lastUpdateTime;

	private readonly Dictionary<int, HomeLandEntityData> _entityDatas = new Dictionary<int, HomeLandEntityData>();

	private readonly Dictionary<int, HomeLandNpcData> _npcDatas = new Dictionary<int, HomeLandNpcData>();

	private readonly Dictionary<int, HomeLandFloorTileData> _floorTileDatas = new Dictionary<int, HomeLandFloorTileData>();

	private readonly HashSet<int> _addedEntityIds = new HashSet<int>();

	private readonly HashSet<int> _updatedEntityIds = new HashSet<int>();

	private readonly HashSet<int> _deletedEntityIds = new HashSet<int>();

	private readonly HashSet<int> _updatedNpcIds = new HashSet<int>();

	private readonly HashSet<int> _dirtyFloorTileKeys = new HashSet<int>();

	private readonly PlayerPreferenceString _localSave = new PlayerPreferenceString("Game_HomeData", string.Empty);

	private HomeLandLocalSaveData _editBaseline;

	public HomeLandDataEditState EditState { get; private set; }

	public bool IsEditing => EditState == HomeLandDataEditState.Editing;

	public bool HasEntityChanges
	{
		get
		{
			if (_addedEntityIds.Count <= 0 && _updatedEntityIds.Count <= 0)
			{
				return _deletedEntityIds.Count > 0;
			}
			return true;
		}
	}

	public bool HasFloorTileChanges => _dirtyFloorTileKeys.Count > 0;

	public int FloorTileCount => _floorTileDatas.Count;

	public void InitHomeData(HomePOD homePOD)
	{
		ClearData();
		if (homePOD == null)
		{
			return;
		}
		_lastUpdateTime = homePOD.lastUpdateTime;
		foreach (HomeEntityPOD value in homePOD.entitys.Values)
		{
			HomeLandEntityData homeLandEntityData = SyncEntityData(value);
			if (!_entityDatas.TryAdd(homeLandEntityData.id, homeLandEntityData))
			{
				LogGame.LogError($"家园实体ID重复: {homeLandEntityData.id}");
			}
		}
		foreach (HomeNPCPOD value2 in homePOD.npcList.Values)
		{
			HomeLandNpcData homeLandNpcData = SyncNpcData(value2);
			if (!_npcDatas.TryAdd(homeLandNpcData.id, homeLandNpcData))
			{
				LogGame.LogError($"家园NPC ID重复: {homeLandNpcData.id}");
			}
		}
		foreach (KeyValuePair<int, int> floor in homePOD.floorList)
		{
			HomeLandFloorTileData homeLandFloorTileData = HomeLandFloorTileData.CreateFromPackedKey(floor.Key, floor.Value);
			if (homeLandFloorTileData != null)
			{
				_floorTileDatas.set_Item(floor.Key, homeLandFloorTileData);
			}
		}
	}

	public void InitFromLocal()
	{
		ClearData();
		if (string.IsNullOrEmpty(_localSave.Value))
		{
			return;
		}
		try
		{
			HomeLandLocalSaveData homeLandLocalSaveData = JsonHelper.DeserializeJson<HomeLandLocalSaveData>(_localSave.Value);
			if (homeLandLocalSaveData != null)
			{
				LoadFromLocalSaveData(homeLandLocalSaveData);
			}
		}
		catch (Exception arg)
		{
			LogGame.LogError($"读取家园本地数据失败: {arg}");
			ClearData();
		}
	}

	public int GetPersistentEntityCount()
	{
		int num = 0;
		foreach (HomeLandEntityData value in _entityDatas.Values)
		{
			if (IsPersistentEntity(value))
			{
				num++;
			}
		}
		return num;
	}

	public List<HomeLandEntityData> CreateEntityRuntimeCopies()
	{
		List<HomeLandEntityData> list = new List<HomeLandEntityData>(_entityDatas.Count);
		foreach (HomeLandEntityData value in _entityDatas.Values)
		{
			if (IsPersistentEntity(value))
			{
				list.Add(value.CreateCopy(usePool: true));
			}
		}
		return list;
	}

	public List<HomeLandNpcData> CreateNpcRuntimeCopies()
	{
		List<HomeLandNpcData> list = new List<HomeLandNpcData>(_npcDatas.Count);
		foreach (HomeLandNpcData value in _npcDatas.Values)
		{
			list.Add(value.CreateCopy(usePool: true));
		}
		return list;
	}

	public bool TryCreateEntityRuntimeCopy(int entityId, out HomeLandEntityData runtimeData)
	{
		if (_entityDatas.TryGetValue(entityId, out var value))
		{
			runtimeData = value.CreateCopy(usePool: true);
			return true;
		}
		runtimeData = null;
		return false;
	}

	public bool TryCreateNpcRuntimeCopy(int npcId, out HomeLandNpcData runtimeData)
	{
		if (_npcDatas.TryGetValue(npcId, out var value))
		{
			runtimeData = value.CreateCopy(usePool: true);
			return true;
		}
		runtimeData = null;
		return false;
	}

	public bool ContainsEntity(int entityId)
	{
		return _entityDatas.ContainsKey(entityId);
	}

	public bool ContainsNpc(int npcId)
	{
		return _npcDatas.ContainsKey(npcId);
	}

	public bool SetFloorTile(int floor, int x, int y, int tileCid)
	{
		if (!IsEditing || !HomeLandFloorTileData.IsValid(floor, x, y, tileCid))
		{
			return false;
		}
		int num = HomeLandFloorTileData.PackKey(floor, x, y);
		if ((_floorTileDatas.TryGetValue(num, out var value) ? value.tileCid : 0) == tileCid)
		{
			return true;
		}
		int num2 = 0;
		if (_editBaseline?.floorTileDatas != null && _editBaseline.floorTileDatas.TryGetValue(num, out var value2))
		{
			num2 = value2.tileCid;
		}
		if (tileCid == 0)
		{
			_floorTileDatas.Remove(num);
		}
		else
		{
			_floorTileDatas.set_Item(num, new HomeLandFloorTileData
			{
				floor = floor,
				x = x,
				y = y,
				tileCid = tileCid
			});
		}
		if (tileCid == num2)
		{
			_dirtyFloorTileKeys.Remove(num);
		}
		else
		{
			_dirtyFloorTileKeys.Add(num);
		}
		return true;
	}

	public int GetFloorTileCid(int floor, int x, int y)
	{
		if (!HomeLandFloorTileData.IsValid(floor, x, y, 0))
		{
			return 0;
		}
		int key = HomeLandFloorTileData.PackKey(floor, x, y);
		if (!_floorTileDatas.TryGetValue(key, out var value))
		{
			return 0;
		}
		return value.tileCid;
	}

	public bool TryGetFloorTile(int floor, int x, int y, out HomeLandFloorTileData data)
	{
		data = null;
		if (!HomeLandFloorTileData.IsValid(floor, x, y, 0))
		{
			return false;
		}
		int key = HomeLandFloorTileData.PackKey(floor, x, y);
		if (!_floorTileDatas.TryGetValue(key, out var value))
		{
			return false;
		}
		data = value.CreateCopy();
		return true;
	}

	public void CollectFloorTiles(int floor, List<HomeLandFloorTileData> results)
	{
		if (results == null)
		{
			throw new ArgumentNullException("results");
		}
		foreach (HomeLandFloorTileData value in _floorTileDatas.Values)
		{
			if (value.floor == floor && value.tileCid > 0)
			{
				results.Add(value);
			}
		}
	}

	public bool BeginEdit()
	{
		if (EditState != HomeLandDataEditState.Idle)
		{
			return false;
		}
		ClearTrackedChanges();
		_editBaseline = CreateLocalSaveData();
		EditState = HomeLandDataEditState.Editing;
		return true;
	}

	public bool BeginSubmit()
	{
		if (EditState != HomeLandDataEditState.Editing)
		{
			return false;
		}
		EditState = HomeLandDataEditState.Submitting;
		return true;
	}

	public void SubmitFailed()
	{
		if (EditState == HomeLandDataEditState.Submitting)
		{
			EditState = HomeLandDataEditState.Editing;
		}
	}

	public void AcceptEdit()
	{
		ClearTrackedChanges();
		_editBaseline = null;
		EditState = HomeLandDataEditState.Idle;
	}

	public bool RestoreEditBaseline()
	{
		if (_editBaseline == null)
		{
			return false;
		}
		LoadFromLocalSaveData(_editBaseline);
		ClearTrackedChanges();
		_editBaseline = null;
		EditState = HomeLandDataEditState.Idle;
		return true;
	}

	public bool AddEntity(HomeLandEntityData runtimeData)
	{
		if (!CanRecord(runtimeData?.id ?? 0) || !IsPersistentEntity(runtimeData))
		{
			return false;
		}
		bool flag = _deletedEntityIds.Remove(runtimeData.id);
		if (_entityDatas.ContainsKey(runtimeData.id) && !flag)
		{
			return false;
		}
		_entityDatas.set_Item(runtimeData.id, runtimeData.CreateCopy(usePool: false));
		_updatedEntityIds.Remove(runtimeData.id);
		if (flag)
		{
			_addedEntityIds.Remove(runtimeData.id);
			_updatedEntityIds.Add(runtimeData.id);
		}
		else
		{
			_addedEntityIds.Add(runtimeData.id);
		}
		return true;
	}

	public bool UpdateEntity(HomeLandEntityData runtimeData)
	{
		if (!CanRecord(runtimeData?.id ?? 0) || !_entityDatas.ContainsKey(runtimeData.id))
		{
			return false;
		}
		_entityDatas.set_Item(runtimeData.id, runtimeData.CreateCopy(usePool: false));
		if (!_addedEntityIds.Contains(runtimeData.id))
		{
			_updatedEntityIds.Add(runtimeData.id);
		}
		return true;
	}

	public bool RemoveEntity(int entityId)
	{
		if (!CanRecord(entityId))
		{
			return false;
		}
		if (!_entityDatas.Remove(entityId))
		{
			return false;
		}
		if (_addedEntityIds.Remove(entityId))
		{
			_updatedEntityIds.Remove(entityId);
		}
		else
		{
			_updatedEntityIds.Remove(entityId);
			_deletedEntityIds.Add(entityId);
		}
		return true;
	}

	public bool UpdateNpc(HomeLandNpcData runtimeData, bool recordChange = true)
	{
		if (runtimeData == null || runtimeData.id <= 0 || !_npcDatas.ContainsKey(runtimeData.id))
		{
			return false;
		}
		if (recordChange && !IsEditing)
		{
			return false;
		}
		_npcDatas.set_Item(runtimeData.id, runtimeData.CreateCopy(usePool: false));
		if (recordChange)
		{
			_updatedNpcIds.Add(runtimeData.id);
		}
		return true;
	}

	public HomeLandEditChangeSet BuildChangeSet()
	{
		HomeLandEditChangeSet homeLandEditChangeSet = new HomeLandEditChangeSet();
		foreach (int addedEntityId in _addedEntityIds)
		{
			if (_entityDatas.TryGetValue(addedEntityId, out var value))
			{
				homeLandEditChangeSet.addEntities.Add(value.GeneratePOD() as HomeEntityPOD);
			}
		}
		foreach (int updatedEntityId in _updatedEntityIds)
		{
			if (_entityDatas.TryGetValue(updatedEntityId, out var value2))
			{
				homeLandEditChangeSet.updateEntities.Add(value2.GeneratePOD() as HomeEntityPOD);
			}
		}
		homeLandEditChangeSet.deleteEntityIds.AddRange(_deletedEntityIds);
		foreach (int updatedNpcId in _updatedNpcIds)
		{
			if (_npcDatas.TryGetValue(updatedNpcId, out var value3))
			{
				homeLandEditChangeSet.updateNpcs.Add(value3.GeneratePOD() as HomeNPCPOD);
			}
		}
		foreach (int dirtyFloorTileKey in _dirtyFloorTileKeys)
		{
			homeLandEditChangeSet.floorTiles.set_Item(dirtyFloorTileKey, _floorTileDatas.TryGetValue(dirtyFloorTileKey, out var value4) ? value4.tileCid : 0);
		}
		return homeLandEditChangeSet;
	}

	public bool SaveLocalSnapshot()
	{
		try
		{
			_localSave.Value = JsonHelper.SerializeObject(CreateLocalSaveData());
			return true;
		}
		catch (Exception arg)
		{
			LogGame.LogError($"保存家园本地数据失败: {arg}");
			return false;
		}
	}

	private bool CanRecord(int id)
	{
		if (IsEditing)
		{
			return id > 0;
		}
		return false;
	}

	private static bool IsPersistentEntity(HomeLandEntityData data)
	{
		if (data == null)
		{
			return false;
		}
		if (data.type != HomeLandEntityType.None)
		{
			return Enum.IsDefined(typeof(HomeLandEntityType), data.type);
		}
		return false;
	}

	private HomeLandLocalSaveData CreateLocalSaveData()
	{
		HomeLandLocalSaveData homeLandLocalSaveData = new HomeLandLocalSaveData
		{
			lastUpdateTime = _lastUpdateTime
		};
		foreach (KeyValuePair<int, HomeLandEntityData> entityData in _entityDatas)
		{
			if (IsPersistentEntity(entityData.Value))
			{
				homeLandLocalSaveData.entityDatas.Add(entityData.Key, entityData.Value.CreateCopy(usePool: false));
			}
		}
		foreach (KeyValuePair<int, HomeLandNpcData> npcData in _npcDatas)
		{
			homeLandLocalSaveData.npcDatas.Add(npcData.Key, npcData.Value.CreateCopy(usePool: false));
		}
		foreach (KeyValuePair<int, HomeLandFloorTileData> floorTileData in _floorTileDatas)
		{
			homeLandLocalSaveData.floorTileDatas.Add(floorTileData.Key, floorTileData.Value.CreateCopy());
		}
		return homeLandLocalSaveData;
	}

	private void LoadFromLocalSaveData(HomeLandLocalSaveData saveData)
	{
		ClearData();
		_lastUpdateTime = saveData.lastUpdateTime;
		if (saveData.entityDatas != null)
		{
			foreach (KeyValuePair<int, HomeLandEntityData> entityData in saveData.entityDatas)
			{
				_entityDatas.set_Item(entityData.Key, entityData.Value.CreateCopy(usePool: false));
			}
		}
		if (saveData.npcDatas != null)
		{
			foreach (KeyValuePair<int, HomeLandNpcData> npcData in saveData.npcDatas)
			{
				_npcDatas.set_Item(npcData.Key, npcData.Value.CreateCopy(usePool: false));
			}
		}
		if (saveData.floorTileDatas == null)
		{
			return;
		}
		foreach (KeyValuePair<int, HomeLandFloorTileData> floorTileData in saveData.floorTileDatas)
		{
			HomeLandFloorTileData value = floorTileData.Value;
			if (value != null && value.tileCid != 0 && HomeLandFloorTileData.IsValid(value.floor, value.x, value.y, value.tileCid))
			{
				_floorTileDatas.set_Item(value.PackedKey, value.CreateCopy());
			}
		}
	}

	private void ClearData()
	{
		_entityDatas.Clear();
		_npcDatas.Clear();
		_floorTileDatas.Clear();
		ClearTrackedChanges();
		_editBaseline = null;
		EditState = HomeLandDataEditState.Idle;
		_lastUpdateTime = 0;
	}

	private void ClearTrackedChanges()
	{
		_addedEntityIds.Clear();
		_updatedEntityIds.Clear();
		_deletedEntityIds.Clear();
		_updatedNpcIds.Clear();
		_dirtyFloorTileKeys.Clear();
	}

	private HomeLandEntityData SyncEntityData(HomeEntityPOD pod)
	{
		HomeLandEntityData homeLandEntityData = new HomeLandEntityData
		{
			cid = pod.cid,
			type = (HomeLandEntityType)pod.cid,
			direction = (HomeLandEntityDirection)pod.direction,
			floor = pod.floor,
			id = pod.id,
			position = new Vector2Int(pod.x, pod.y)
		};
		homeLandEntityData.wallSpanEntityId = (pod.customData.TryGetValue(HomeLandCustomParamType.VirtualWallSpanEntityId, out var value) ? value : 0);
		homeLandEntityData.wallSpanSurfaceIndex = (pod.customData.TryGetValue(HomeLandCustomParamType.VirtualWallSpanSurfaceIndex, out var value2) ? value2 : 0);
		homeLandEntityData.wallSurfaceSide = (pod.customData.TryGetValue(HomeLandCustomParamType.VirtualWallSurfaceSide, out var value3) ? ((HomeLandWallSurfaceSide)value3) : HomeLandWallSurfaceSide.None);
		homeLandEntityData.wallShape = ((pod.customData.TryGetValue(HomeLandCustomParamType.WallShape, out var value4) && Enum.IsDefined(typeof(HomeLandWallShape), value4)) ? ((HomeLandWallShape)value4) : HomeLandWallShape.Straight);
		homeLandEntityData.size = ((homeLandEntityData.type == HomeLandEntityType.Pillar) ? HomeLandPillarEntity.GetSize(homeLandEntityData.wallShape) : TestHomeLandData.GetSize(homeLandEntityData.type));
		return homeLandEntityData;
	}

	private HomeLandNpcData SyncNpcData(HomeNPCPOD pod)
	{
		return new HomeLandNpcData
		{
			cid = pod.cid,
			id = pod.id,
			floor = 1,
			power = pod.mood
		};
	}
}
