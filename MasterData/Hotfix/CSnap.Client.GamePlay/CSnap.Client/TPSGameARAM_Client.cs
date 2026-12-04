using CustomGamePlay;

namespace CSnap.Client;

public class TPSGameARAM_Client : TPSGamePVP_Client
{
	protected override string GameModeTag => "ARAM";

	protected override void CreateGameFace(GameFaceParams faceParams)
	{
		ReplayModeInit(ref faceParams);
		CGameFaceARAM_Client cGameFaceARAM_Client = new CGameFaceARAM_Client(world, faceParams.battleMapID)
		{
			mBaseGame = this
		};
		mGameFace = cGameFaceARAM_Client;
	}
}
