#define LOG_PUBLISH
#define LOG_WARNING
using System.Collections.Generic;
using System.IO;
using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class GridSpatialization2D
{
	private List<GridCell> _gridCellList;

	private Dictionary<uint, int> _entityPosDict = new Dictionary<uint, int>();

	private int _gridLimitX;

	private int _gridLimitZ;

	private int _gridLevel;

	private int _cellSize;

	private int _visionRangeLimit;

	private bool _initFlag;

	private float3 _sceneBoundMin;

	public bool Inited => _initFlag;

	public void Init(int gridLevel, int cellSize, float3 sceneBoundMin, float3 sceneBoundMax, int visionRangeLimit = -1)
	{
		_gridLevel = gridLevel;
		_cellSize = cellSize;
		_sceneBoundMin = sceneBoundMin;
		_visionRangeLimit = visionRangeLimit;
		if (_cellSize == 0)
		{
			Log.Error("[ReplicationGraph]GridSpatialization2D cellSize == 0");
			_cellSize = 1;
		}
		float num = sceneBoundMax.x - sceneBoundMin.x + 1f;
		float num2 = sceneBoundMax.z - sceneBoundMin.z + 1f;
		int num3 = (int)math.ceil(num / (float)cellSize);
		int num4 = (int)math.ceil(num2 / (float)cellSize);
		if (num3 < 1)
		{
			num3 = 1;
		}
		if (num4 < 1)
		{
			num4 = 1;
		}
		_gridLimitX = num3;
		_gridLimitZ = num4;
		int num5 = num3 * num4;
		_gridCellList = new List<GridCell>(num5);
		for (int i = 0; i < num5; i++)
		{
			_gridCellList.Add(new GridCell());
		}
		_initFlag = true;
	}

	public void AddEntity(uint entityId, float3 pos)
	{
		if (_initFlag)
		{
			MoveEntity(entityId, pos);
		}
	}

	public void MoveEntity(uint entityId, float3 pos)
	{
		if (!_initFlag)
		{
			return;
		}
		int num = (int)((pos.x - _sceneBoundMin.x) / (float)_cellSize);
		int num2 = (int)((pos.z - _sceneBoundMin.z) / (float)_cellSize);
		if (num < 0 || num >= _gridLimitX || num2 < 0 || num2 >= _gridLimitZ)
		{
			Log.Warning($"[ReplicationGraph] MoveEntity {entityId} out of map pos {pos} x {num} z {num2} _gridLevel {_gridLevel}");
			return;
		}
		int num3 = _gridLimitX * num + num2;
		if (num3 < 0 || num3 >= _gridCellList.Count)
		{
			return;
		}
		if (_entityPosDict.TryGetValue(entityId, out var value))
		{
			if (value != num3)
			{
				CellEntityInfo cellEntityInfo = _gridCellList[value].RemoveEntityOnMove(entityId);
				_gridCellList[num3].AddEntityOnMove(entityId, cellEntityInfo);
				_entityPosDict[entityId] = num3;
			}
		}
		else
		{
			_gridCellList[num3].AddEntity(entityId);
			_entityPosDict[entityId] = num3;
		}
	}

	public void RemoveEntity(uint entityId)
	{
		if (_initFlag)
		{
			if (_entityPosDict.TryGetValue(entityId, out var value))
			{
				_gridCellList[value].RemoveEntity(entityId);
				_entityPosDict.Remove(entityId);
			}
			else
			{
				Log.Error($"[ReplicationGraph] GridSpatialization2D RemoveEntity {entityId} not find in _entityTypeDict");
			}
		}
	}

	public void UpdateVisionRange(uint entityId, int visionRange)
	{
		if (_entityPosDict.TryGetValue(entityId, out var value))
		{
			_gridCellList[value].UpdateVisionRange(entityId, visionRange);
		}
	}

	public void SetVisibleState(uint entityId, bool visible)
	{
		if (_entityPosDict.TryGetValue(entityId, out var value))
		{
			_gridCellList[value].SetVisibleState(entityId, visible);
		}
	}

	public void GatherAllEntities(ref Dictionary<uint, byte> resultDict)
	{
		foreach (KeyValuePair<uint, int> item in _entityPosDict)
		{
			resultDict[item.Key] = 0;
		}
	}

	public void GatherRelevantEntities(uint playerEntityId, float3 pos, int visionRange, ref Dictionary<uint, byte> resultDict)
	{
		if (!_initFlag)
		{
			return;
		}
		int num = (int)((pos.x - _sceneBoundMin.x) / (float)_cellSize);
		int num2 = (int)((pos.z - _sceneBoundMin.z) / (float)_cellSize);
		if (num < 0 || num >= _gridLimitX || num2 < 0 || num2 >= _gridLimitZ)
		{
			Log.Warning($"[ReplicationGraph] GatherRelevantEntities playerEntityId {playerEntityId}  pos {pos} out of map x {num} z {num2} _gridLevel {_gridLevel}");
			return;
		}
		if (_visionRangeLimit > 0 && visionRange > _visionRangeLimit)
		{
			visionRange = _visionRangeLimit;
		}
		for (int i = -visionRange; i <= visionRange; i++)
		{
			for (int j = -visionRange; j <= visionRange; j++)
			{
				int num3 = num + i;
				int num4 = num2 + j;
				if (num3 >= 0 && num3 < _gridLimitX && num4 >= 0 && num4 < _gridLimitZ)
				{
					int num5 = num3 * _gridLimitX + num4;
					if (num5 < _gridCellList.Count)
					{
						_gridCellList[num5].GetCellEntities(ref resultDict);
					}
				}
			}
		}
		if (playerEntityId == 0 || _gridLevel != 0 || visionRange >= _visionRangeLimit)
		{
			return;
		}
		for (int k = -_visionRangeLimit; k <= _visionRangeLimit; k++)
		{
			for (int l = -_visionRangeLimit; l <= _visionRangeLimit; l++)
			{
				int num6 = num + k;
				int num7 = num2 + l;
				if (num6 < 0 || num6 >= _gridLimitX || num7 < 0 || num7 >= _gridLimitZ)
				{
					continue;
				}
				int num8 = num6 * _gridLimitX + num7;
				if (num8 < _gridCellList.Count)
				{
					int num9 = math.max(math.abs(k), math.abs(l));
					if (num9 > visionRange)
					{
						_gridCellList[num8].GetCellEntitiesByVisionRange(num9, ref resultDict);
					}
				}
			}
		}
	}

	public void PrintMap()
	{
		string text = "";
		for (int i = 0; i < _gridLimitX; i++)
		{
			for (int j = 0; j < _gridLimitZ; j++)
			{
				int num = i * _gridLimitX + j;
				if (num < _gridCellList.Count)
				{
					text = ((_gridCellList[num].GetEntityCount() <= 0) ? (text + "*") : (text + $"{_gridCellList[num].GetEntityCount()}"));
					text += "|";
				}
			}
			text += "\n";
		}
		using StreamWriter streamWriter = new StreamWriter($"aoi-{_gridLevel}.txt");
		streamWriter.Write(text);
	}
}
