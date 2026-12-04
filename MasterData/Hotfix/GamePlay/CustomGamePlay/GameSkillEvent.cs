using CSnap.Core;

namespace CustomGamePlay;

public class GameSkillEvent : GameEvent
{
	public uint EntityId { get; set; }

	public int SourceId { get; set; }

	public bool isUltraSkill { get; set; }

	public bool isAbilitySkill { get; set; }

	public bool isPassiveSkill { get; set; }

	public EAbilitySlotType abilitySlotType { get; set; }

	public override void Initialize()
	{
		EventType = GAME_EVENT_TYPE.Skill;
	}

	public override void Reset()
	{
		EntityId = 0u;
		isUltraSkill = false;
		isAbilitySkill = false;
		isPassiveSkill = false;
		abilitySlotType = EAbilitySlotType.None;
	}

	public override void ProcessEvent(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		RoleStatisDetail roleStatisDetail = gameStaticsDetailComp.TryGetRoleStatisDetail(EntityId);
		if (isUltraSkill)
		{
			roleStatisDetail.StatisList[8]++;
		}
		if (isAbilitySkill)
		{
			roleStatisDetail.StatisList[24]++;
			uint playerEntityIdByRoleId = GamePlayStaticUtils.GetPlayerEntityIdByRoleId(world, EntityId);
			if (playerEntityIdByRoleId != 0)
			{
				(world.GetSingletonComponent<GameStaticsDetailComponent>()?.TryGetPlayerStatisDetail(playerEntityIdByRoleId))?.AddAbilityUsaCount(world, SourceId);
			}
		}
		if (isPassiveSkill)
		{
			roleStatisDetail.StatisList[26]++;
			uint playerEntityIdByRoleId2 = GamePlayStaticUtils.GetPlayerEntityIdByRoleId(world, EntityId);
			if (playerEntityIdByRoleId2 != 0)
			{
				(world.GetSingletonComponent<GameStaticsDetailComponent>()?.TryGetPlayerStatisDetail(playerEntityIdByRoleId2))?.AddBDUsaCount(world, SourceId);
			}
		}
		if (abilitySlotType == EAbilitySlotType.Dash)
		{
			roleStatisDetail.StatisList[50]++;
		}
	}
}
