using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;

namespace IQIGame.Onigao.Logic;

public static class LgLevelEntityExtension
{
	public static bool HasTriggerRect(this LevelEntity entity)
	{
		if (entity.triggerRect.Width > 0)
		{
			return entity.triggerRect.Height > 0;
		}
		return false;
	}

	public static Vector2Logic GetPosition2D(this LevelEntity entity)
	{
		return new Vector2Logic(entity.position.x, entity.position.z);
	}

	public static FixedBVHBounds2D GetBvhBounds(this LevelEntity entity)
	{
		if (!entity.HasTriggerRect())
		{
			LogicLog.LogError("该实体没有TriggerRect");
			return default;
		}
		RectInt triggerRect = entity.triggerRect;
		Vector2Logic pos = new Vector2Logic(entity.position.x + (float)triggerRect.X, entity.position.z + (float)triggerRect.Y);
		Vector2Logic size = new Vector2Logic(triggerRect.Width, triggerRect.Height);
		if (entity.isTriggerRectRotated)
		{
			return FixedBVHBounds2D.FromPosSizeRotationY(pos, size, Vector3Logic.DirectionToEulerXy(entity.dir).y);
		}
		return FixedBVHBounds2D.FromPosSize(pos, size);
	}

	public static void SetRotationY(this LevelHeroEntity entity, int rotationY, bool isInstantly)
	{
		Vector3Logic euler = Vector3Logic.DirectionToEulerXy(entity.dir);
		euler.y = rotationY;
		entity.dirUnnormalized = Vector3Logic.EulerXyToDirection(euler, requireNormalized: false);
		entity.region.UpdateEntityRotationY(null, entity, LevelEntityType.Hero, (int)euler.y, isInstantly);
	}

	public static void SetRotationY(this LevelEntity entity, int rotationY, bool syncToClient)
	{
		Vector3Logic euler = Vector3Logic.DirectionToEulerXy(entity.dir);
		euler.y = rotationY;
		entity.UpdateRotation(euler, syncToClient);
	}

	public static void SetRotationY(this LevelEntity entity, int rotationY, bool isIncrement, bool syncToClient)
	{
		Vector3Logic euler = Vector3Logic.DirectionToEulerXy(entity.dir);
		if (isIncrement)
		{
			euler.y = (euler.y + (float)rotationY + 360f) % 360f;
		}
		else
		{
			euler.y = rotationY;
		}
		entity.UpdateRotation(euler, syncToClient);
	}

	public static bool IsContains(this LevelEntity entity, Vector3Logic position)
	{
		return entity.GetEntityOBBRect().Contains(new Vector2Logic(position.x, position.z));
	}

	public static FixedOBBRect GetEntityOBBRect(this LevelEntity entity)
	{
		Vector3Logic vector3Logic = new Vector3Logic(entity.triggerRect.X, 0f, entity.triggerRect.Y);
		float yRotation = 0f;
		if (entity.isTriggerRectRotated)
		{
			Vector3Logic euler = Vector3Logic.DirectionToEulerXy(entity.dir);
			yRotation = euler.y;
			vector3Logic = QuaternionLogic.Euler(euler) * vector3Logic;
		}
		return new FixedOBBRect(entity.position + vector3Logic, entity.triggerRectBoxSize, yRotation);
	}

	public static bool IsInTriggerRectHeightRange(this LevelEntity entity, Vector3Logic position)
	{
		if (entity.triggerRectHalfHeight != 0)
		{
			return Math.Abs(position.y - entity.position.y) <= (float)entity.triggerRectHalfHeight;
		}
		return true;
	}

	public static bool[] GetElevatorFloorActivation(this LevelEntity entity)
	{
		if (!(entity.GetDynamicProperty(EntityDynamicPropertyType.Elevator) is EntityPropElevator entityPropElevator))
		{
			return null;
		}
		return entityPropElevator.floorActiveList;
	}

	public static int CalcElevatorFloor(this LevelEntity entity)
	{
		if (!(entity.GetDynamicParam(EntityDynamicParamType.Elevator) is EntityParamElevator entityParamElevator))
		{
			LogicLog.LogError($"实体[{entity.entityConfig?.id}]不是电梯。");
			return -1;
		}
		if (entity.region.IsRunningElevator(entity.id))
		{
			LogicLog.LogError($"电梯(entity id: {entity.entityConfig?.id})正在运行，无法计算停靠楼层。");
			return -1;
		}
		int num = int.MaxValue;
		int result = 0;
		for (int i = 0; i < entityParamElevator.floors.Count; i++)
		{
			Vector3Int vector3Int = entity.position;
			int sqrMagnitude = (entityParamElevator.floors.get_Item(i).position - vector3Int).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				num = sqrMagnitude;
				result = i;
			}
		}
		return result;
	}

	public static int GetInteractMinDistance(this LevelEntity entity)
	{
		ObstacleInfo obstacle = entity.entityConfig.obstacle;
		if (obstacle != null && !obstacle.invalid)
		{
			return obstacle.maxDisToCenter + 30 + 10;
		}
		return 101;
	}
}
