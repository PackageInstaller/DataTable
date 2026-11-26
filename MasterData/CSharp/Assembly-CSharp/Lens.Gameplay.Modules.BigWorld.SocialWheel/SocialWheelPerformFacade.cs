using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.WorldHud;

namespace Lens.Gameplay.Modules.BigWorld.SocialWheel;

public static class SocialWheelPerformFacade
{
	public static bool PlayLocal(int socialWheelId, ulong playerId = 0uL)
	{
		if (socialWheelId <= 0)
		{
			return false;
		}
		EntityHandle owner = ResolveOwner(playerId);
		return PlayOnEntity(socialWheelId, owner);
	}

	public static bool PlayLocalForTeamMembers(int socialWheelId)
	{
		if (socialWheelId <= 0)
		{
			return false;
		}
		ProxyManager proxyCenter = AzurWorld.proxyCenter;
		if (proxyCenter == null || proxyCenter.curProxy?.proxyType != EWorldType.MultiDungeon)
		{
			return PlayLocal(socialWheelId, 0uL);
		}
		List<long> value;
		using (AzurCollectionPool<List<long>, long>.Get(out value))
		{
			if (!PlayerUnitHelper.GetPlayerTeamHero(ref value) || value.Count == 0)
			{
				return PlayLocal(socialWheelId, 0uL);
			}
			bool result = false;
			for (int i = 0; i < value.Count; i++)
			{
				if (PlayLocal(socialWheelId, (ulong)value.get_Item(i)))
				{
					result = true;
				}
			}
			return result;
		}
	}

	public static bool PlayOnEntity(int socialWheelId, EntityHandle owner)
	{
		if (socialWheelId <= 0 || owner?.entity == null)
		{
			return false;
		}
		TDSocialWheel data = TDBaseTable<TDSocialWheelTable, TDSocialWheel, int>.GetData(socialWheelId);
		if (data.rowOffset == 0)
		{
			return false;
		}
		return data.type switch
		{
			1 => PlayEmotionBubble(owner, data), 
			2 => PlaySocialAction(owner, data.id), 
			_ => false, 
		};
	}

	public static bool OnServerNotify(ulong playerId, uint emoticonsId)
	{
		if (emoticonsId == 0)
		{
			return false;
		}
		EntityHandle entityHandle = ResolveOwner(playerId);
		if (entityHandle?.GetEntity<PlayerEntity>() == null)
		{
			return false;
		}
		return PlayOnEntity((int)emoticonsId, entityHandle);
	}

	private static bool PlayEmotionBubble(EntityHandle owner, TDSocialWheel data)
	{
		if (data.social_emotion == null || data.social_emotion.Length == 0 || string.IsNullOrEmpty(data.social_emotion[0]))
		{
			return false;
		}
		Entity hudTransmitEntity = GetHudTransmitEntity(owner);
		if (hudTransmitEntity == null)
		{
			return false;
		}
		using CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("register", value: true);
		commonArgs.SetValue("hudType", WorldHudDefine.EWorldHudType.EmotionBubble);
		commonArgs.SetValue("userToken", (WorldHudDefine.IUserTokenData)new EmotionToken
		{
			owner = owner,
			path = data.social_emotion[0]
		});
		hudTransmitEntity.Transmit(ETransmitType.RefreshHUD, commonArgs);
		return true;
	}

	private static bool PlaySocialAction(EntityHandle owner, int socialWheelId)
	{
		AliveEntity aliveEntity = owner?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return false;
		}
		if (aliveEntity.data.isMainControl)
		{
			FsmUtility.SetControlEntitySocialState(socialWheelId);
			Fsm state = aliveEntity.state;
			if (state == null)
			{
				return false;
			}
			return state.GetCurrentStateType() == EFsmStateType.Social;
		}
		PlayerEntity entity = owner.GetEntity<PlayerEntity>();
		if (entity == null)
		{
			return false;
		}
		EntityHandle aliveEntityByUUIDFast = EntityManager.GetAliveEntityByUUIDFast((AzurWorld.playerMgr.GetOtherPlayerData((uint)entity.data.UUID)?.mainControlFormationHero.heroGuid).GetValueOrDefault());
		if (aliveEntityByUUIDFast == null || !aliveEntityByUUIDFast.IsValid())
		{
			return false;
		}
		AliveEntity entity2 = aliveEntityByUUIDFast.GetEntity<AliveEntity>();
		if (entity2 == null || entity2.state.GetCurrentStateType() != EFsmStateType.Social)
		{
			return false;
		}
		aliveEntityByUUIDFast.GetEntity<AliveEntity>().StartSocialAction(socialWheelId);
		Fsm state2 = aliveEntityByUUIDFast.GetEntity<AliveEntity>().state;
		if (state2 == null)
		{
			return false;
		}
		return state2.GetCurrentStateType() == EFsmStateType.Social;
	}

	private static EntityHandle ResolveOwner(ulong playerId)
	{
		if (playerId == 0L || playerId == AzurWorld.playerMgr.myPlayerId)
		{
			return EntityManager.ControllingHeroEntity;
		}
		return AzurWorld.playerMgr.GetPlayerData((uint)playerId)?.playerEntity;
	}

	private static Entity GetHudTransmitEntity(EntityHandle owner)
	{
		if (owner?.entity == null)
		{
			return null;
		}
		PlayerEntity entity = owner.GetEntity<PlayerEntity>();
		if (entity != null)
		{
			return entity.data.controllingEntity?.entity;
		}
		return owner.entity;
	}
}
