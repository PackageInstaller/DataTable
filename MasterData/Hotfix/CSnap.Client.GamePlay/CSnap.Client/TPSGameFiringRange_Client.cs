using CustomGamePlay;

namespace CSnap.Client;

public class TPSGameFiringRange_Client : TPSGame_Client
{
	protected override string GameModeTag => "FiringRange";

	protected override void CreateGameFace(GameFaceParams faceParams)
	{
		CGameFaceFiringRange_Client cGameFaceFiringRange_Client = new CGameFaceFiringRange_Client(world, GameFaceType.GameFaceFiringRange_Client, faceParams)
		{
			mBaseGame = this
		};
		mGameFace = cGameFaceFiringRange_Client;
	}
}
