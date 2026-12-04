using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class TPSGamePVP_Client : TPSGame_Client
{
	protected override string GameModeTag => "PVP";

	public override void OnNewSceneLoadCompleted()
	{
		base.OnNewSceneLoadCompleted();
		ChangeRenderersGroupColor(world);
	}

	protected void ReplayModeInit(ref GameFaceParams faceParams)
	{
		if (world.IsReplayRecord)
		{
			GameReplayComponent singletonComponent = world.GetSingletonComponent<GameReplayComponent>();
			DSConnectionBlackBoard.GameMapId = singletonComponent.RecordHeader.MapId;
			DSConnectionBlackBoard.PlayerId = singletonComponent.RecordHeader.PlayerId;
			GlobalDatastore.LocalPlayerId = singletonComponent.RecordHeader.PlayerId;
			faceParams.battleMapID = DSConnectionBlackBoard.GameMapId;
		}
	}

	private void ChangeRenderersGroupColor(World world)
	{
		RenderersGroup[] array = Object.FindObjectsOfType<RenderersGroup>(includeInactive: true);
		if (array == null || array.Length == 0)
		{
			return;
		}
		uint num = 0u;
		foreach (PlayerInfo playerInfo in world.GetSingletonComponent<GameStateComponent>().PlayerInfos)
		{
			if (playerInfo.PlayerID == GlobalDatastore.LocalPlayerId)
			{
				num = playerInfo.GroupId;
				break;
			}
		}
		RenderersGroup[] array2 = array;
		foreach (RenderersGroup renderersGroup in array2)
		{
			if (renderersGroup.team == num)
			{
				renderersGroup.ChangeMaterials(0);
			}
			else
			{
				renderersGroup.ChangeMaterials(1);
			}
		}
	}

	public override void OnClientConnected(uint playerid, bool isFirstConnect = false, bool isObConnection = false)
	{
		base.OnClientConnected(playerid, isFirstConnect, isObConnection);
		mGameFace.RemoveListener_Client();
		mGameFace.InitListener_Client();
	}
}
