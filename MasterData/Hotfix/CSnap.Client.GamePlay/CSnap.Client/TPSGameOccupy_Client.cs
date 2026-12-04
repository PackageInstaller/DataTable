using CustomGamePlay;

namespace CSnap.Client;

public class TPSGameOccupy_Client : TPSGamePVP_Client
{
	protected override string GameModeTag => "Occupy";

	protected override void CreateGameFace(GameFaceParams faceParams)
	{
		ReplayModeInit(ref faceParams);
		CGameFaceOccupy_Client cGameFaceOccupy_Client = new CGameFaceOccupy_Client(world, faceParams.battleMapID)
		{
			mBaseGame = this
		};
		mGameFace = cGameFaceOccupy_Client;
	}
}
