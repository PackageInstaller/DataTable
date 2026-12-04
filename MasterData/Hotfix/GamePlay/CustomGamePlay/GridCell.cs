using System.Collections.Generic;

namespace CustomGamePlay;

public class GridCell
{
	private Dictionary<uint, CellEntityInfo> _entityDict = new Dictionary<uint, CellEntityInfo>();

	public bool AddEntity(uint entityId)
	{
		_entityDict[entityId] = default;
		return true;
	}

	public bool AddEntityOnMove(uint entityId, CellEntityInfo cellEntityInfo)
	{
		_entityDict[entityId] = cellEntityInfo;
		return true;
	}

	public bool RemoveEntity(uint entityId)
	{
		return _entityDict.Remove(entityId);
	}

	public CellEntityInfo RemoveEntityOnMove(uint entityId)
	{
		if (_entityDict.TryGetValue(entityId, out var value))
		{
			_entityDict.Remove(entityId);
			return value;
		}
		return default;
	}

	public void UpdateVisionRange(uint entityId, int visionRange)
	{
		if (_entityDict.TryGetValue(entityId, out var value))
		{
			value.VisionRange = (byte)visionRange;
			_entityDict[entityId] = value;
		}
	}

	public void SetVisibleState(uint entityId, bool visible)
	{
		if (_entityDict.TryGetValue(entityId, out var value))
		{
			value.Invisible = !visible;
			_entityDict[entityId] = value;
		}
	}

	public int GetEntityCount()
	{
		return _entityDict.Count;
	}

	public void GetCellEntities(ref Dictionary<uint, byte> resultDict)
	{
		foreach (KeyValuePair<uint, CellEntityInfo> item in _entityDict)
		{
			if (!item.Value.Invisible)
			{
				resultDict[item.Key] = 0;
			}
		}
	}

	public void GetCellEntitiesByVisionRange(int minVisionRange, ref Dictionary<uint, byte> resultDict)
	{
		foreach (KeyValuePair<uint, CellEntityInfo> item in _entityDict)
		{
			if (!item.Value.Invisible && item.Value.VisionRange >= minVisionRange)
			{
				resultDict[item.Key] = 0;
			}
		}
	}
}
