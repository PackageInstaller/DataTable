using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;

namespace CustomGamePlay;

public static class TeamUtils
{
	public static uint GetTeamGroupId(World world, uint entityId)
	{
		Entity entity = world.GetEntity(entityId);
		return GetTeamGroupId(world, entity);
	}

	public static uint GetTeamGroupId(World world, Entity entity)
	{
		if (entity == null)
		{
			return 0u;
		}
		if (PawnUtil.GetCombatActor(entity) is ITeamAgentGetter teamAgentGetter)
		{
			return teamAgentGetter.GetTeamGroupID();
		}
		return 0u;
	}

	public static ECamp GetTeamCamp(World world, Entity entity)
	{
		if (entity == null)
		{
			return ECamp.kNone;
		}
		if (PawnUtil.GetCombatActor(entity) is ITeamAgentGetter teamAgentGetter)
		{
			return teamAgentGetter.GetCampEnum();
		}
		return ECamp.kNone;
	}

	public static ECamp GetTeamCamp(World world, uint entityID)
	{
		Entity entity = world.GetEntity(entityID);
		return GetTeamCamp(world, entity);
	}

	public static bool CheckFactionTeam(World _world, uint _team_1, uint _team_2)
	{
		return _team_1 == _team_2;
	}

	public static bool CheckFactionTeam(World world, Entity entity1, Entity entity2)
	{
		return CheckFactionTeam(world, GetTeamGroupId(world, entity1), GetTeamGroupId(world, entity2));
	}

	public static bool CheckFactionCamp(World world, uint entityID, ECamp camp)
	{
		return GetTeamCamp(world, entityID) == camp;
	}

	public static bool CheckFactionCamp(World world, Entity entity, ECamp camp)
	{
		return GetTeamCamp(world, entity) == camp;
	}

	public static bool IsHostile(World world, uint entityId1, uint entityId2)
	{
		Entity entity = world.GetEntity(entityId1);
		Entity entity2 = world.GetEntity(entityId2);
		return IsHostile(world, entity, entity2);
	}

	public static bool IsHostile(World world, Entity one, Entity two)
	{
		if (one == null || two == null)
		{
			return false;
		}
		EGameHostileMode hostileMode = GameConfigManager.GetCurModeConfigData(world).HostileMode;
		return IsHostile(world, PawnUtil.GetCombatActor(one), PawnUtil.GetCombatActor(two), hostileMode);
	}

	public static TeamAttitude GetTeamAttitude(World world, CombatActor one, CombatActor two, EGameHostileMode hostileMode)
	{
		if (one == null || two == null)
		{
			return TeamAttitude.Neutral;
		}
		bool flag = true;
		bool flag2 = true;
		if (one is ITeamAgentGetter teamAgentGetter && two is ITeamAgentGetter teamAgentGetter2)
		{
			if (teamAgentGetter.GetCampEnum() == ECamp.kObserver || teamAgentGetter2.GetCampEnum() == ECamp.kObserver)
			{
				return TeamAttitude.Neutral;
			}
			flag = (hostileMode & EGameHostileMode.Camp) != 0 && teamAgentGetter.GetCampEnum() != teamAgentGetter2.GetCampEnum();
			flag2 = (hostileMode & EGameHostileMode.Group) != 0 && !IsTeamMate(teamAgentGetter, teamAgentGetter2);
		}
		if (!((hostileMode == EGameHostileMode.All) ? (flag & flag2) : (flag | flag2)))
		{
			return TeamAttitude.Friendly;
		}
		return TeamAttitude.Hostile;
	}

	public static TeamAttitude GetTeamAttitude(World _world, GenericTeamId one, GenericTeamId two)
	{
		EGameHostileMode hostileMode = GameConfigManager.GetCurModeConfigData(_world).HostileMode;
		bool flag = (hostileMode & EGameHostileMode.Camp) != 0 && one.Camp != two.Camp;
		bool flag2 = (hostileMode & EGameHostileMode.Group) != 0 && one.TeamId != two.TeamId;
		if (!((hostileMode == EGameHostileMode.All) ? (flag & flag2) : (flag | flag2)))
		{
			return TeamAttitude.Friendly;
		}
		return TeamAttitude.Hostile;
	}

	public static bool IsHostile(World world, CombatActor one, CombatActor two, EGameHostileMode hostileMode)
	{
		return GetTeamAttitude(world, one, two, hostileMode) == TeamAttitude.Hostile;
	}

	public static bool IsTeamMate(Entity one, Entity two)
	{
		if (one == null || two == null)
		{
			return false;
		}
		return IsTeamMate(PawnUtil.GetCombatActor(one), PawnUtil.GetCombatActor(two));
	}

	public static bool IsLocalTeamMate(World world, Entity one)
	{
		if (one == null)
		{
			return false;
		}
		CombatActor combatActor = PawnUtil.GetCombatActor(one);
		uint localRoleEntityId = world.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId;
		if (localRoleEntityId != 0)
		{
			Entity entity = world.GetEntity(localRoleEntityId);
			return IsTeamMate(combatActor, PawnUtil.GetCombatActor(entity));
		}
		uint num = 0u;
		foreach (PlayerInfo playerInfo in world.GetSingletonComponent<GameStateComponent>().PlayerInfos)
		{
			if (playerInfo.PlayerID == GlobalDatastore.LocalPlayerId)
			{
				num = playerInfo.GroupId;
				break;
			}
		}
		if (combatActor is ITeamAgentGetter teamAgentGetter)
		{
			return teamAgentGetter.GetTeamGroupID() == num;
		}
		return false;
	}

	public static bool IsLocalTeamMate(World world, uint teamId)
	{
		uint localPlayerEntityId = world.GetSingletonComponent<FastToolComponent>().LocalPlayerEntityId;
		if (localPlayerEntityId != 0 && PawnUtil.GetCombatActor(world.GetEntity(localPlayerEntityId)) is ITeamAgentGetter teamAgentGetter)
		{
			return teamAgentGetter.GetTeamGroupID() == teamId;
		}
		return false;
	}

	private static bool IsTeamMate(CombatActor actorA, CombatActor actorB)
	{
		if (actorA == null || actorB == null)
		{
			return false;
		}
		if (actorA is ITeamAgentGetter agentGetterA && actorB is ITeamAgentGetter agentGetterB)
		{
			return IsTeamMate(agentGetterA, agentGetterB);
		}
		return false;
	}

	private static bool IsTeamMate(ITeamAgentGetter agentGetterA, ITeamAgentGetter agentGetterB)
	{
		uint teamGroupID = agentGetterA.GetTeamGroupID();
		if (teamGroupID != 0)
		{
			return teamGroupID == agentGetterB.GetTeamGroupID();
		}
		return false;
	}

	public static GenericTeamId GetGenericTeamId(World world, uint entityId)
	{
		if (world == null)
		{
			return GenericTeamId.NoTeam;
		}
		return GetGenericTeamId(world, world.GetEntity(entityId));
	}

	public static GenericTeamId GetGenericTeamId(World world, Entity entity)
	{
		if (!(PawnUtil.GetCombatActor(entity) is ITeamAgentGetter teamAgentGetter))
		{
			return GenericTeamId.NoTeam;
		}
		return new GenericTeamId(teamAgentGetter.GetTeamGroupID(), teamAgentGetter.GetCampEnum());
	}

	public static (uint, uint) GetTeamGroupPlayerAliveOrDeadCount(World world, uint entityId)
	{
		uint num = 0u;
		uint num2 = 0u;
		uint teamGroupId = GetTeamGroupId(world, entityId);
		List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
		IMatcher allPawnNotOBMatcher = CommonMatcher.AllPawnNotOBMatcher;
		list.AddRange(world.GetContexts().GetContext<Game>().GetGroup(allPawnNotOBMatcher)
			.GetEntities());
		foreach (Entity item in list)
		{
			if (item == null)
			{
				continue;
			}
			PlayerCurrentRoleComponent component = item.GetComponent<PlayerCurrentRoleComponent>();
			if (component != null && teamGroupId == GetTeamGroupId(world, component.CurrentRoleEntityId))
			{
				Entity entity = world.GetEntity(component.CurrentRoleEntityId);
				if (entity != null && !entity.HasTag(17))
				{
					num++;
				}
				else
				{
					num2++;
				}
			}
		}
		list.Clear();
		CollectionPool<List<Entity>, Entity>.Release(list);
		return (num, num2);
	}

	public static void CheckTeamAliveOrDeadCount(World world, uint newEntityId)
	{
		(uint, uint) teamGroupPlayerAliveOrDeadCount = GetTeamGroupPlayerAliveOrDeadCount(world, newEntityId);
		uint teamGroupId = GetTeamGroupId(world, newEntityId);
		world.GetService<IMessageSystem>("MessageService")?.DoBroadCast(3007u, teamGroupId, PawnUtil.IsAlive(world.GetEntity(newEntityId)), teamGroupPlayerAliveOrDeadCount);
	}

	public static void OnTeamScoreChange(World world, uint groupId, int score)
	{
		world.GetService<IMessageSystem>("MessageService")?.DoBroadCast(3019u, groupId, score, false);
	}

	public static List<Entity> GetAllTeammatePlayers(World world)
	{
		List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
		IMatcher allPawnNotOBMatcher = CommonMatcher.AllPawnNotOBMatcher;
		Entity localPlayerEntity = PawnUtil.GetLocalPlayerEntity(world);
		Entity[] entities = world.GetContexts().GetContext<Game>().GetGroup(allPawnNotOBMatcher)
			.GetEntities();
		foreach (Entity entity in entities)
		{
			if (IsTeamMate(localPlayerEntity, entity))
			{
				list.Add(entity);
			}
		}
		return list;
	}

	public static List<Entity> GetAllTeammatePlayers(World world, uint teamGroupId)
	{
		List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
		IMatcher allPawnNotOBMatcher = CommonMatcher.AllPawnNotOBMatcher;
		Entity[] entities = world.GetContexts().GetContext<Game>().GetGroup(allPawnNotOBMatcher)
			.GetEntities();
		foreach (Entity entity in entities)
		{
			if (GetTeamGroupId(world, entity) == teamGroupId)
			{
				list.Add(entity);
			}
		}
		return list;
	}

	public static void GetAllAliveRolePlayers(World world, uint teamGroupId, out List<Entity> teammates, out List<Entity> enemies)
	{
		teammates = CollectionPool<List<Entity>, Entity>.Get();
		enemies = CollectionPool<List<Entity>, Entity>.Get();
		Entity[] entities = world.GetContexts().GetContext<Game>().GetGroup(CommonMatcher.AllAliveRolePawnMatcher)
			.GetEntities();
		foreach (Entity entity in entities)
		{
			if (GetTeamGroupId(world, entity) == teamGroupId)
			{
				teammates.Add(entity);
			}
			else
			{
				enemies.Add(entity);
			}
		}
	}

	public static List<Entity> GetAllTeammatePlayersWithoutLocalPlayer(World world)
	{
		List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
		IMatcher allPawnNotOBMatcher = CommonMatcher.AllPawnNotOBMatcher;
		Entity localPlayerEntity = PawnUtil.GetLocalPlayerEntity(world);
		Entity[] entities = world.GetContexts().GetContext<Game>().GetGroup(allPawnNotOBMatcher)
			.GetEntities();
		foreach (Entity entity in entities)
		{
			if (entity.ID != localPlayerEntity.ID && IsTeamMate(localPlayerEntity, entity))
			{
				list.Add(entity);
			}
		}
		return list;
	}
}
