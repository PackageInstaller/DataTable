using CSnap.Core;
using CSnap.Math;

namespace CSnap.Gameplay;

public class CSnapBaseGame : BaseGame
{
	protected override void OnInitialize()
	{
	}

	protected override void OnShutdown()
	{
		base.OnShutdown();
	}

	protected override BasePlayerMetaSpawnParameters AcquireAndFillPlayerMetaSpawnParameters(PlayerSyncInfo userInfo)
	{
		return base.AcquireAndFillPlayerMetaSpawnParameters(userInfo);
	}

	protected override float3 GetPlayerPawnSpawnPosition(PlayerSyncInfo playerinfo)
	{
		return base.GetPlayerPawnSpawnPosition(playerinfo);
	}

	protected override float3 GetPlayerPawnSpawnRotation(PlayerSyncInfo playerinfo)
	{
		return base.GetPlayerPawnSpawnRotation(playerinfo);
	}

	protected override void OnMatchPhaseChanged(EGameMatchPhase oldValue, EGameMatchPhase newValue)
	{
	}
}
