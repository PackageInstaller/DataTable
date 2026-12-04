using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class HomelandConstant
{
	public const int InstancedDefinitionFurniture = 1;

	public const int InstancedDefinitionWallFurniture = 2;

	public const int InstancedDefinitionDoor = 3;

	public const int InstancedDefinitionPillar = 4;

	public const int InstancedDefinitionFloorOriginal = 5;

	public const int InstancedDefinitionFloorRed = 6;

	public const int InstancedDefinitionPillarCorner = 7;

	public const int InstancedDefinitionPillarTJunction = 8;

	public const int InstancedDefinitionPillarCross = 9;

	public static readonly float Width = 30f;

	public static readonly float Length = 30f;

	public static readonly float UnitSize = 0.4f;

	public const int GroundOccupancyLayerCount = 5;

	public const int WallOccupancyLayerCount = 3;

	public const int WallTopologyUnitsPerGridUnit = 2;

	public static readonly float WallTopologyUnitSize = UnitSize / 2f;

	public static readonly float HalfUnitSize = UnitSize / 2f;

	public static readonly Vector2Int NpcSize = new Vector2Int(1, 1);

	public static readonly int RowCount = Mathf.CeilToInt(Width / UnitSize);

	public static readonly int ColumnCount = Mathf.CeilToInt(Length / UnitSize);

	public const int StateMachineUpdateFrameInterval = 3;

	public const byte FrameRate = 30;

	public static readonly float deltaTime = 1f / 30f;

	public static readonly Vector2Int CantTriggerPos = new Vector2Int(-1, -1);

	public static readonly Vector2Int MapCenterPos = new Vector2Int(RowCount / 2, ColumnCount / 2);

	public static readonly Vector3 DialogWorldOffset = new Vector3(0f, 0.8f, 0f);

	public static readonly Vector2 DialogSceneOffset = new Vector2(150f, 0f);
}
