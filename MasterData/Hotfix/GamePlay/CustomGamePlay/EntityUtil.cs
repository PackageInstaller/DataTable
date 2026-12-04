#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public static class EntityUtil
{
	public static bool IsLocalRoleEntity(this Entity pawnEntity)
	{
		if (pawnEntity != null && ((EntityIdentity)pawnEntity.ID).ContextID == Game.ContextIdValue)
		{
			return pawnEntity.HasTag(1002);
		}
		return false;
	}

	public static CombatActorPlayer GetCombatActorPlayer(this Entity entity)
	{
		CombatActor combatActor = entity?.GetComponent<BaseCombatActorComponent, Game>()?.BaseCombatActor;
		if (combatActor == null)
		{
			return null;
		}
		return combatActor as CombatActorPlayer;
	}

	public static CombatActorMonster GetCombatActorMonster(this Entity entity)
	{
		CombatActor combatActor = entity?.GetComponent<BaseCombatActorComponent, Game>()?.BaseCombatActor;
		if (combatActor == null)
		{
			return null;
		}
		return combatActor as CombatActorMonster;
	}

	public static void TryAddSingletonTagEnumExtendFlag(World world, SingletonTagEnumExtend singletonTagEnumExtend)
	{
		if (world.GetSingletonEntity().HasTag((int)singletonTagEnumExtend))
		{
			world.GetSingletonEntity().RemoveTag((int)singletonTagEnumExtend);
		}
		world.GetSingletonEntity().AddTag((int)singletonTagEnumExtend);
		Log.Publish($"[LevelProcess][MatchPhaseProcess][POI][SingletonTag]EntityUtil TryAddSingletonTagEnumExtendFlag : 【{singletonTagEnumExtend}】");
	}

	public static void TryRemoveSingletonTagEnumExtendFlag(World world, SingletonTagEnumExtend singletonTagEnumExtend)
	{
		if (world.GetSingletonEntity().HasTag((int)singletonTagEnumExtend))
		{
			world.GetSingletonEntity().RemoveTag((int)singletonTagEnumExtend);
			Log.Publish($"[LevelProcess][MatchPhaseProcess][POI][SingletonTag]EntityUtil TryRemoveSingletonTagEnumExtendFlag : 【{singletonTagEnumExtend}】");
		}
	}

	public static void TryAddSingletonTagEnumFlag(World world, SingletonTagEnum singletonTagEnumExtend)
	{
		TryAddSingletonTagEnumExtendFlag(world, (SingletonTagEnumExtend)singletonTagEnumExtend);
	}

	public static void TryRemoveSingletonTagEnumFlag(World world, SingletonTagEnum singletonTagEnumExtend)
	{
		TryRemoveSingletonTagEnumExtendFlag(world, (SingletonTagEnumExtend)singletonTagEnumExtend);
	}

	public static bool HasAnyTags(this Entity entity, List<int> tags)
	{
		if (tags == null)
		{
			return false;
		}
		foreach (int tag in tags)
		{
			if (entity.HasTag(tag))
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasTags(this Entity entity, List<int> tags)
	{
		if (tags == null)
		{
			return false;
		}
		foreach (int tag in tags)
		{
			if (!entity.HasTag(tag))
			{
				return false;
			}
		}
		return true;
	}

	public static bool CheckTags(this Entity entity, EGamePlayTagMatchType type, List<int> tags)
	{
		return type switch
		{
			EGamePlayTagMatchType.HasAny => entity.HasAnyTags(tags), 
			EGamePlayTagMatchType.HasAll => entity.HasTags(tags), 
			EGamePlayTagMatchType.NoHasAny => !entity.HasAnyTags(tags), 
			EGamePlayTagMatchType.NoHasAll => !entity.HasTags(tags), 
			_ => entity.HasAnyTags(tags), 
		};
	}
}
