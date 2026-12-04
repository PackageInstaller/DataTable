using CustomGamePlay;

namespace CSnap.Client;

public class TPSGameEditor3C_Client : TPSGame_Client
{
	protected override string GameModeTag => "Editor3C";

	protected override void CreateGameFace(GameFaceParams faceParams)
	{
		CGameFaceEditor3C_Client cGameFaceEditor3C_Client = new CGameFaceEditor3C_Client(world, GameFaceType.GameFaceEditor3C_Client, faceParams)
		{
			mBaseGame = this
		};
		mGameFace = cGameFaceEditor3C_Client;
	}
}
