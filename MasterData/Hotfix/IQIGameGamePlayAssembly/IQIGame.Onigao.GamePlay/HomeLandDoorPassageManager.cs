using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public sealed class HomeLandDoorPassageManager
{
	private readonly struct GroundCell(int floor, int x, int y) : IEquatable<GroundCell>
	{
		public readonly int Floor = floor;

		public readonly int X = x;

		public readonly int Y = y;

		public bool Equals(GroundCell other)
		{
			if (Floor == other.Floor && X == other.X)
			{
				return Y == other.Y;
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj is GroundCell other)
			{
				return Equals(other);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (((Floor * 397) ^ X) * 397) ^ Y;
		}
	}

	private readonly List<int> _pillarIds = new List<int>();

	private readonly Dictionary<int, HashSet<GroundCell>> _cellsByDoor = new Dictionary<int, HashSet<GroundCell>>();

	private readonly Dictionary<GroundCell, int> _doorCountByCell = new Dictionary<GroundCell, int>();

	private readonly Dictionary<GroundCell, HashSet<int>> _suppressedPillarsByCell = new Dictionary<GroundCell, HashSet<int>>();

	private readonly HashSet<GroundCell> _dirtyCells = new HashSet<GroundCell>();

	private readonly HashSet<int> _uniqueDoorIds = new HashSet<int>();

	public void Rebuild(HomeLandEntityCtrl entityCtrl)
	{
		if (entityCtrl == null)
		{
			return;
		}
		RestoreNavigationSuppression();
		_cellsByDoor.Clear();
		_doorCountByCell.Clear();
		_dirtyCells.Clear();
		foreach (BaseHomeLandEntity allEntity in entityCtrl.GetAllEntities())
		{
			if (allEntity is DoorEntity)
			{
				AddDoorCells(entityCtrl, allEntity.id, _dirtyCells);
			}
		}
		RefreshPassageCells(entityCtrl, _dirtyCells);
	}

	public void UpdateDoors(HomeLandEntityCtrl entityCtrl, IEnumerable<int> doorEntityIds)
	{
		if (entityCtrl == null || doorEntityIds == null)
		{
			return;
		}
		_dirtyCells.Clear();
		_uniqueDoorIds.Clear();
		foreach (int doorEntityId in doorEntityIds)
		{
			_uniqueDoorIds.Add(doorEntityId);
		}
		foreach (int uniqueDoorId in _uniqueDoorIds)
		{
			RemoveDoorCells(uniqueDoorId, _dirtyCells);
			AddDoorCells(entityCtrl, uniqueDoorId, _dirtyCells);
		}
		RefreshPassageCells(entityCtrl, _dirtyCells);
	}

	private void RestoreNavigationSuppression()
	{
		HomeLandMapCtrl mapCtrl = Singleton<HomeLandModule>.Instance.mapCtrl;
		foreach (KeyValuePair<GroundCell, HashSet<int>> item in _suppressedPillarsByCell)
		{
			foreach (int item2 in item.Value)
			{
				mapCtrl.SetNavigationEntitySuppressed(item.Key.Floor, item.Key.X, item.Key.Y, item2, suppressed: false);
			}
		}
		_suppressedPillarsByCell.Clear();
	}

	private void AddDoorCells(HomeLandEntityCtrl entityCtrl, int doorEntityId, HashSet<GroundCell> dirtyCells)
	{
		if (!TryCollectDoorCells(entityCtrl, doorEntityId, out var cells))
		{
			return;
		}
		_cellsByDoor.set_Item(doorEntityId, cells);
		foreach (GroundCell item in cells)
		{
			_doorCountByCell.TryGetValue(item, out var value);
			_doorCountByCell.set_Item(item, value + 1);
			dirtyCells.Add(item);
		}
	}

	private static bool TryCollectDoorCells(HomeLandEntityCtrl entityCtrl, int doorEntityId, out HashSet<GroundCell> cells)
	{
		cells = null;
		if (!(entityCtrl.GetEntityById(doorEntityId) is DoorEntity doorEntity) || !Singleton<HomeLandModule>.Instance.HomeData.ContainsEntity(doorEntity.id) || !entityCtrl.PillarWallTopology.TryGetAttachment(doorEntity.id, out var attachment) || !attachment.IsValid || !entityCtrl.PillarWallTopology.TryGetActiveSpan(attachment.Request.SpanId, out var span) || doorEntity.Floor != span.Floor)
		{
			return false;
		}
		cells = new HashSet<GroundCell>();
		for (int i = 0; i < attachment.Request.Size.x; i++)
		{
			Vector2Int vector2Int = HomeLandUtils.WorldToGrid(HomeLandVirtualWallMounting.GetWorldCenter(span, new Vector2Int(attachment.Request.OffsetU + i, 0), Vector2Int.one));
			cells.Add(new GroundCell(span.Floor, vector2Int.x, vector2Int.y));
		}
		return true;
	}

	private void RemoveDoorCells(int doorEntityId, HashSet<GroundCell> dirtyCells)
	{
		if (!_cellsByDoor.TryGetValue(doorEntityId, out var value))
		{
			return;
		}
		foreach (GroundCell item in value)
		{
			int num = _doorCountByCell.get_Item(item) - 1;
			if (num == 0)
			{
				_doorCountByCell.Remove(item);
			}
			else
			{
				_doorCountByCell.set_Item(item, num);
			}
			dirtyCells.Add(item);
		}
		_cellsByDoor.Remove(doorEntityId);
	}

	private void RefreshPassageCells(HomeLandEntityCtrl entityCtrl, HashSet<GroundCell> dirtyCells)
	{
		HomeLandMapCtrl mapCtrl = Singleton<HomeLandModule>.Instance.mapCtrl;
		foreach (GroundCell dirtyCell in dirtyCells)
		{
			_pillarIds.Clear();
			if (_doorCountByCell.ContainsKey(dirtyCell))
			{
				for (int i = 0; i < 5; i++)
				{
					if (!mapCtrl.TryGetCellOccupiedEntityIds(dirtyCell.Floor, i, dirtyCell.X, dirtyCell.Y, out var entityIds))
					{
						continue;
					}
					foreach (int item in entityIds)
					{
						if (entityCtrl.GetEntityById(item) is HomeLandPillarEntity && !_pillarIds.Contains(item))
						{
							_pillarIds.Add(item);
						}
					}
				}
			}
			_suppressedPillarsByCell.TryGetValue(dirtyCell, out var value);
			if (value != null)
			{
				foreach (int item2 in value)
				{
					if (!_pillarIds.Contains(item2))
					{
						mapCtrl.SetNavigationEntitySuppressed(dirtyCell.Floor, dirtyCell.X, dirtyCell.Y, item2, suppressed: false);
					}
				}
			}
			foreach (int pillarId in _pillarIds)
			{
				if (value == null || !value.Contains(pillarId))
				{
					mapCtrl.SetNavigationEntitySuppressed(dirtyCell.Floor, dirtyCell.X, dirtyCell.Y, pillarId, suppressed: true);
				}
			}
			if (_pillarIds.Count == 0)
			{
				_suppressedPillarsByCell.Remove(dirtyCell);
				continue;
			}
			if (value == null)
			{
				value = new HashSet<int>();
				_suppressedPillarsByCell.set_Item(dirtyCell, value);
			}
			else
			{
				value.Clear();
			}
			foreach (int pillarId2 in _pillarIds)
			{
				value.Add(pillarId2);
			}
		}
	}
}
