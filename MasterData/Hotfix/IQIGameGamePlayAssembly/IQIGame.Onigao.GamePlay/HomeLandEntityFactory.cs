using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public static class HomeLandEntityFactory
{
	private static int _genId = 1;

	private static readonly object _lock = new object();

	private static readonly SortedSet<int> _recycledIds = new SortedSet<int>();

	public static int genId
	{
		get
		{
			return _genId;
		}
		set
		{
			lock (_lock)
			{
				_genId = value;
				_recycledIds.Clear();
			}
		}
	}

	public static int GenerateNewId()
	{
		lock (_lock)
		{
			if (_recycledIds.Count > 0)
			{
				int min = _recycledIds.Min;
				_recycledIds.Remove(min);
				return min;
			}
			return _genId++;
		}
	}

	public static void RecycleUncommittedId(int id)
	{
		lock (_lock)
		{
			if (id > 0 && id < _genId)
			{
				_recycledIds.Add(id);
			}
		}
	}

	public static int GenerateNewId(int count)
	{
		lock (_lock)
		{
			int result = _genId;
			_genId += count;
			return result;
		}
	}

	public static BaseHomeLandEntity CreateEntity(HomeLandEntityData homeLandEntityData)
	{
		return homeLandEntityData.type switch
		{
			HomeLandEntityType.Furniture => (BaseHomeLandEntity)HomeLandFurnitureEntity.CreateBuilding(homeLandEntityData), 
			HomeLandEntityType.Pillar => HomeLandPillarEntity.CreateBuilding(homeLandEntityData), 
			HomeLandEntityType.WallFurniture => WallFurnitureEntity.CreateBuilding(homeLandEntityData), 
			HomeLandEntityType.Door => DoorEntity.CreateBuilding(homeLandEntityData), 
			_ => null, 
		};
	}
}
