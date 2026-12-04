using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class ClientNavmeshGuideLineSystem : MonoUpdateSystemBase<Game>
{
	public ClientNavmeshGuideLineSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOfTags(62);
	}

	protected override void MonoUpdate(Entity entity, float deltaTime)
	{
		if (PlayerPrefs.GetInt("XGame_GuideMode") != 1)
		{
			Signals.Get<DirectionGuideLineChangeSignal>().Dispatch(arg1: false);
			return;
		}
		World world = GetWorld();
		if (world == null || entity == null)
		{
			return;
		}
		if (entity.GetComponent<PlayerCombatComponent>().PlayerCombatState == EPlayerCombatState.InCombat)
		{
			Signals.Get<DirectionGuideLineChangeSignal>().Dispatch(arg1: false);
			return;
		}
		Entity entity2 = PawnUtil.LocalRoleEntity(world);
		if (entity2 != null)
		{
			RoleEntityActor4Client entityActor = world.GetEntityActor<RoleEntityActor4Client>(entity2);
			if (entityActor == null || !entityActor.GetIsGrounded())
			{
				Signals.Get<DirectionGuideLineChangeSignal>().Dispatch(arg1: false);
			}
			else
			{
				Signals.Get<DirectionGuideLineChangeSignal>().Dispatch(arg1: true);
			}
		}
	}
}
