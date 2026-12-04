using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;

namespace CSnap.Client;

public class CGameFaceFiringRange_Client : CGameFacePVE_Client
{
	public CGameFaceFiringRange_Client(World world, GameFaceParams faceParams)
		: base(world, faceParams)
	{
	}

	public CGameFaceFiringRange_Client(World world, GameFaceType gameFaceType, GameFaceParams faceParams)
		: base(world, gameFaceType, faceParams)
	{
	}

	public override void OnInitialize_GameData(World world)
	{
		world.GetSingletonComponent<GameStateComponent>().InitTeam(world, (List<int>)GameConfigManager.GetCurModeConfigData(_world).GroupIDs);
	}

	protected override void OnRegisterClientShareSystemsCommon(EGameMode gameMode)
	{
		base.OnRegisterClientShareSystemsCommon(gameMode);
		AddMatchPhaseSystem(new ClientAiControllerSystem(), EGameMatchPhase.kInvaidMathPhase);
	}
}
