using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class GameShootEvent : GameEvent
{
	public uint EntityId { get; set; }

	public override void Initialize()
	{
		EventType = GAME_EVENT_TYPE.Shot;
	}

	public override void Reset()
	{
		EntityId = 0u;
	}

	public override void ProcessEvent(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		RoleStatisDetail roleStatisDetail = gameStaticsDetailComp.TryGetRoleStatisDetail(EntityId);
		roleStatisDetail.StatisList[45]++;
		Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(world.GetEntity(EntityId), world);
		if (currentWeaponEntity != null)
		{
			if (WeaponStateUtil.GetWeaponIsHipFireState(currentWeaponEntity))
			{
				roleStatisDetail.hipFireDic.TryGetValue(EntityId, out var value);
				roleStatisDetail.hipFireDic[EntityId] = value + 1;
			}
			else if (WeaponStateUtil.GetWeaponIsInGeneralAdsState(currentWeaponEntity))
			{
				roleStatisDetail.InGeneralAdsDic.TryGetValue(EntityId, out var value2);
				roleStatisDetail.InGeneralAdsDic[EntityId] = value2 + 1;
			}
			else if (WeaponStateUtil.GetWeaponIsInGeneralAdsOrAimState(currentWeaponEntity))
			{
				roleStatisDetail.inGeneralAdsOrAimDic.TryGetValue(EntityId, out var value3);
				roleStatisDetail.inGeneralAdsOrAimDic[EntityId] = value3 + 1;
			}
		}
	}
}
