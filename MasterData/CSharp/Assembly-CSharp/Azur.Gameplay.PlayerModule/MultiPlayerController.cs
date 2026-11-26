using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.PlayerModule;

public sealed class MultiPlayerController : BasePlayerController
{
	protected override void OnCreate()
	{
		RegisterEvent(EPlayerEvent.EPlayerSwitchHeroFinish, OnPlayerSwitchHeroFinish);
		RegisterEvent(EPlayerEvent.EMultiPlayerNumUpdate, UpdateOtherPlayerCount);
		RegisterEvent(EPlayerEvent.EMultiPlayerForbidChange, OnMultiPlayerForbidChange);
	}

	protected override void OnDestroy()
	{
		UnregisterEvent(EPlayerEvent.EPlayerSwitchHeroFinish, OnPlayerSwitchHeroFinish);
		UnregisterEvent(EPlayerEvent.EMultiPlayerNumUpdate, UpdateOtherPlayerCount);
		UnregisterEvent(EPlayerEvent.EMultiPlayerForbidChange, OnMultiPlayerForbidChange);
	}

	private void OnPlayerSwitchHeroFinish(EPlayerEvent id, VarList args)
	{
		if (!AzurWorld.Instance.IsWorldmapObjectNeedSync && !AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			HeroEntity entity = EntityManager.GetHero(args.GetInt(0)).GetEntity<HeroEntity>();
			if (entity != null)
			{
				AzurWorld.playerMgr.GetPlayerUnit(entity.data.PlayerUUID)?.TriggerEvent(EPlayerInternalEvent.OnSwitchHeroFinish, args);
			}
		}
	}

	private void UpdateOtherPlayerCount(EPlayerEvent id, VarList args)
	{
		if (AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity())
		{
			m_PlayerMgr.OnMultiPlayerVisibleCountChange();
		}
	}

	private void OnMultiPlayerForbidChange(EPlayerEvent id, VarList args)
	{
		if (AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity())
		{
			m_PlayerMgr.OnMultiPlayerVisibleCountChange();
		}
	}
}
