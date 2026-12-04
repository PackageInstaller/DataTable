using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class TestHomeLandData
{
	public static Vector2Int FurnitureSize = new Vector2Int(2, 2);

	public static Vector2Int WallFurnitureSize = new Vector2Int(1, 1);

	public static Vector2Int DoorSize = new Vector2Int(1, 1);

	public static Vector2Int PillarSize = new Vector2Int(1, 3);

	public const int FurnitureOccupancyLayer = 0;

	public const int WallFurnitureOccupancyLayer = 0;

	public const int DoorOccupancyLayer = 0;

	public const int PillarOccupancyLayer = 0;

	public static Vector2Int GetSize(HomeLandEntityType homeLandEntityType)
	{
		return homeLandEntityType switch
		{
			HomeLandEntityType.Furniture => FurnitureSize, 
			HomeLandEntityType.WallFurniture => WallFurnitureSize, 
			HomeLandEntityType.Door => DoorSize, 
			HomeLandEntityType.Pillar => PillarSize, 
			_ => Vector2Int.zero, 
		};
	}

	public static int GetOccupancyLayer(HomeLandEntityType homeLandEntityType)
	{
		return homeLandEntityType switch
		{
			HomeLandEntityType.Furniture => 0, 
			HomeLandEntityType.WallFurniture => 0, 
			HomeLandEntityType.Door => 0, 
			HomeLandEntityType.Pillar => 0, 
			_ => 0, 
		};
	}
}
