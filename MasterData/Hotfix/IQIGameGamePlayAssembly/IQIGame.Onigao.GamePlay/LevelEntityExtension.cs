using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class LevelEntityExtension
{
	public static LevelMoveComponent GetMoveComponent(this LevelPlayBaseEntity entity)
	{
		return entity.GetComponent<LevelMoveComponent>(ETComponentType.EntityMove);
	}

	public static EntityUIViewComponent GetViewComponent(this LevelPlayBaseEntity entity)
	{
		return entity.GetComponent<EntityUIViewComponent>(ETComponentType.EntityUIView);
	}

	public static LevelAnimationComponent GetAnimationComponent(this LevelPlayBaseEntity entity)
	{
		return entity.GetComponent<LevelAnimationComponent>(ETComponentType.EntityAnimation);
	}

	public static LevelElevatorComponent GetLevelElevatorComponent(this LevelPlayBaseEntity entity)
	{
		return entity.GetComponent<LevelElevatorComponent>(ETComponentType.LevelElevator);
	}

	public static LevelSimpleStateComponent GetLevelSimpleStateComponent(this LevelPlayBaseEntity entity)
	{
		return entity.GetComponent<LevelSimpleStateComponent>(ETComponentType.LevelSimpleState);
	}

	public static LevelElevatorComponent GetElevatorComponent(this LevelPlayBaseEntity entity)
	{
		return entity.GetComponent<LevelElevatorComponent>(ETComponentType.LevelElevator);
	}

	public static LevelEntityAudioComponent GetAudioComponent(this LevelPlayBaseEntity entity)
	{
		return entity.GetComponent<LevelEntityAudioComponent>(ETComponentType.EntityAudio);
	}

	public static BVHBounds2D GetBVHBounds(this LevelPlayBaseEntity entity, IQIGame.Onigao.Game.RectInt rect, bool isRotated = false)
	{
		Vector2 pos = entity.GetUnityVec2Pos() + GameMathUtil.GetRectOffsetV2(rect);
		Vector2 size = GameMathUtil.Rect2OBBSizeV2(rect);
		if (isRotated)
		{
			int rotationYFromInt = GameMathUtil.GetRotationYFromInt(entity.dirEuler);
			return BVHBounds2D.FromPosSizeRotationY(pos, size, rotationYFromInt);
		}
		return BVHBounds2D.FromPosSize(pos, size);
	}

	public static bool CheckMeetShowCondition(this LevelEntityConfig entityConfig)
	{
		if (entityConfig.paramMap.TryGetValue(EntityDynamicParamType.ShowCondition, out var value))
		{
			bool result = true;
			IReadOnlyList<EntityShowConditionData> showConditions = (value as EntityParamShowCondition).showConditions;
			if (showConditions != null && showConditions.Count > 0)
			{
				result = GameScenePlayUtil.CheckEntityShow(showConditions);
			}
			return result;
		}
		return true;
	}
}
