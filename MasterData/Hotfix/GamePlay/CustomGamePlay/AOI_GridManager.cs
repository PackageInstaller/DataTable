#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class AOI_GridManager
{
	private List<GridSpatialization2D> _gridList;

	private Dictionary<uint, Dictionary<uint, AssistSightInfo>> _playerAssistSightEntity = new Dictionary<uint, Dictionary<uint, AssistSightInfo>>();

	private Dictionary<uint, uint> _entityAssistPlayerDict = new Dictionary<uint, uint>();

	public void InitGridList(int count)
	{
		_gridList = new List<GridSpatialization2D>(count);
		for (int i = 0; i < count; i++)
		{
			_gridList.Add(new GridSpatialization2D());
		}
	}

	private bool CheckGridLevel(int gridLevel)
	{
		if (_gridList == null)
		{
			Log.Error("[ReplicationGraph]CheckGridLevel _gridList == null");
			return false;
		}
		if (gridLevel < 0 || gridLevel >= _gridList.Count)
		{
			Log.Error($"[ReplicationGraph]CheckGridLevel gridLevel {gridLevel} error _gridList.Count {_gridList.Count}");
			return false;
		}
		return true;
	}

	public bool InitGridSpatialization2D(int gridLevel, int cellSize, float3 sceneBoundMin, float3 sceneBoundMax, int _visionRangeLimit = -1)
	{
		if (!CheckGridLevel(gridLevel))
		{
			return false;
		}
		if (_gridList[gridLevel].Inited)
		{
			Log.Error($"[ReplicationGraph]BR_GridManager.InitGridSpatialization2D gridLevel {gridLevel} repeated add");
			return false;
		}
		_gridList[gridLevel].Init(gridLevel, cellSize, sceneBoundMin, sceneBoundMax, _visionRangeLimit);
		return true;
	}

	public void AddEntity(uint entityId, float3 pos, int gridLevel)
	{
		if (CheckGridLevel(gridLevel))
		{
			_gridList[gridLevel].AddEntity(entityId, pos);
		}
	}

	public void RemoveEntity(uint entityId, int gridLevel)
	{
		if (CheckGridLevel(gridLevel))
		{
			_gridList[gridLevel].RemoveEntity(entityId);
			if (_entityAssistPlayerDict.TryGetValue(entityId, out var value) && _playerAssistSightEntity.TryGetValue(value, out Dictionary<uint, AssistSightInfo> value2))
			{
				value2.Remove(entityId);
			}
		}
	}

	public void MoveEntity(uint entityId, float3 pos, int gridLevel)
	{
		if (CheckGridLevel(gridLevel))
		{
			_gridList[gridLevel].MoveEntity(entityId, pos);
			if (_entityAssistPlayerDict.TryGetValue(entityId, out var value) && _playerAssistSightEntity.TryGetValue(value, out Dictionary<uint, AssistSightInfo> value2) && value2.TryGetValue(entityId, out var value3))
			{
				value3.Position = pos;
				value2[entityId] = value3;
			}
		}
	}

	public void UpdateVisionRange(uint entityId, int visionRange, int gridLevel)
	{
		if (CheckGridLevel(gridLevel))
		{
			_gridList[gridLevel].UpdateVisionRange(entityId, visionRange);
		}
	}

	public void SetVisibleState(uint entityId, bool visible, int gridLevel)
	{
		if (CheckGridLevel(gridLevel))
		{
			_gridList[gridLevel].SetVisibleState(entityId, visible);
		}
	}

	public void AddAssistSightEntity(uint entityId, uint playerEntityId, float3 pos, uint visionTypeFlag)
	{
		if (!_playerAssistSightEntity.TryGetValue(playerEntityId, out Dictionary<uint, AssistSightInfo> value))
		{
			value = new Dictionary<uint, AssistSightInfo>();
			_playerAssistSightEntity[playerEntityId] = value;
		}
		if (!value.ContainsKey(entityId))
		{
			AssistSightInfo value2 = new AssistSightInfo
			{
				Position = pos,
				VisionTypeFlag = visionTypeFlag
			};
			value[entityId] = value2;
			_entityAssistPlayerDict[entityId] = playerEntityId;
		}
		else
		{
			Log.Error($"[ReplicationGraph]AssistSightEntity {entityId} repeat add to playerEntityId {playerEntityId}");
		}
	}

	public void RemoveAssistSightEntity(uint entityId, uint playerEntityId)
	{
		if (_playerAssistSightEntity.TryGetValue(playerEntityId, out Dictionary<uint, AssistSightInfo> value))
		{
			value.Remove(entityId);
			_entityAssistPlayerDict.Remove(entityId);
		}
	}

	public void GatherAllEntities(uint getEntityFlag, ref Dictionary<uint, byte> resultDict)
	{
		for (int i = 0; i < _gridList.Count; i++)
		{
			if ((getEntityFlag & (1 << i)) != 0L)
			{
				_gridList[i].GatherAllEntities(ref resultDict);
			}
		}
	}

	public void GatherRelevantEntities(uint playerEntityId, float3 pos, int viewRange, uint getEntityFlag, ref Dictionary<uint, byte> resultDict)
	{
		for (int i = 0; i < _gridList.Count; i++)
		{
			if ((getEntityFlag & (1 << i)) != 0L)
			{
				_gridList[i].GatherRelevantEntities(playerEntityId, pos, viewRange, ref resultDict);
			}
		}
		if (!_playerAssistSightEntity.TryGetValue(playerEntityId, out Dictionary<uint, AssistSightInfo> value))
		{
			return;
		}
		foreach (KeyValuePair<uint, AssistSightInfo> item in value)
		{
			for (int j = 0; j < _gridList.Count; j++)
			{
				if ((item.Value.VisionTypeFlag & (1 << j)) != 0L)
				{
					_gridList[j].GatherRelevantEntities(0u, item.Value.Position, 1, ref resultDict);
				}
			}
		}
	}
}
