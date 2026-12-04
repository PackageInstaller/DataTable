using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class CGameFaceStandLone_Client : CGameFace_Client
{
	public GameObject GameFaceGORoot { get; set; }

	public override void OnInitialize_GameData(World world)
	{
		world.GetSingletonComponent<GameStateComponent>().InitTeam(world, (List<int>)GameConfigManager.GetCurModeConfigData(_world).GroupIDs);
	}

	public CGameFaceStandLone_Client(World world, GameFaceType gameFaceType, GameFaceParams faceParams)
		: base(world, gameFaceType, faceParams)
	{
	}

	protected override void OnRegisterClientShareSystemsCommon(EGameMode gameMode)
	{
		base.OnRegisterClientShareSystemsCommon(gameMode);
		AddMatchPhaseSystem(new ClientAfterPOISwitchSystem());
		AddMatchPhaseSystem(new ClientAiControllerSystem(), EGameMatchPhase.kInvaidMathPhase);
	}
}
