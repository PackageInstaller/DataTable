using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableReviveComponent : PlayableUnitComponent
{
	protected override void OnCreate()
	{
		PlayableUnit playableUnit = base.playableUnit;
		if (playableUnit != null && AzurWorld.PlayableUnitMgr.IsPlayableRunning(playableUnit.id))
		{
			RegisterEventCallback();
		}
	}

	protected override void OnDispose()
	{
		UnregisterEventCallback();
	}

	public override void OnPlayableStart()
	{
		RegisterEventCallback();
	}

	public override void OnPlayableStop()
	{
		UnregisterEventCallback();
	}

	private void RegisterEventCallback()
	{
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EFormationAllDying, OnFormationAllDying);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EFormationAllDying, OnFormationAllDying);
	}

	private void UnregisterEventCallback()
	{
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EFormationAllDying, OnFormationAllDying);
	}

	private void OnFormationAllDying(EPlayerEvent eventId, VarList args)
	{
		if (eventId != EPlayerEvent.EFormationAllDying)
		{
			return;
		}
		PlayableUnit playableUnit = base.playableUnit;
		if (playableUnit != null)
		{
			if (AzurWorld.PlayableUnitMgr.IsPlayableRunning(playableUnit.id))
			{
				PlayableUnitHelper.ResetPlayableUnit(playableUnit);
			}
			AudioManager.Play("Play_Motion_Basic_Slide_Long_Moderate");
		}
	}
}
