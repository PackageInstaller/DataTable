using CustomGamePlay;

namespace CSnap.Client;

public class TPSGamePayload_Client : TPSGamePVP_Client
{
	protected override string GameModeTag => "Payload";

	protected override void CreateGameFace(GameFaceParams faceParams)
	{
		ReplayModeInit(ref faceParams);
		CGameFacePayload_Client cGameFacePayload_Client = new CGameFacePayload_Client(world, faceParams.battleMapID)
		{
			mBaseGame = this
		};
		mGameFace = cGameFacePayload_Client;
	}
}
