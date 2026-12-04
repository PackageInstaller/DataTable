using CSnap.Core;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class CGameFaceEditor3C_Client : CGameFace_Client
{
	public CGameFaceEditor3C_Client(World world, GameFaceParams faceParams)
		: base(world, faceParams)
	{
	}

	public CGameFaceEditor3C_Client(World world, GameFaceType gameFaceType, GameFaceParams faceParams)
		: base(world, gameFaceType, faceParams)
	{
	}

	public override void OnInitialize_GameData(World world)
	{
		InitDynamicData(world);
		GameObject gameObject = GameObject.Find("ping");
		if (gameObject != null)
		{
			gameObject.SetActive(value: false);
		}
	}

	protected override void OnRegisterClientShareSystemsCommon(EGameMode gameMode)
	{
		base.OnRegisterClientShareSystemsCommon(gameMode);
		AddMatchPhaseSystem(new ClientAiControllerSystem(), EGameMatchPhase.kInvaidMathPhase);
	}
}
