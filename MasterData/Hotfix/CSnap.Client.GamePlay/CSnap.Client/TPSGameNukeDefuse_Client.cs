using CustomGamePlay;

namespace CSnap.Client;

public class TPSGameNukeDefuse_Client : TPSGamePVP_Client
{
	protected override string GameModeTag => "NukeDefuse";

	protected override void CreateGameFace(GameFaceParams faceParams)
	{
		CGameFaceNukeDefuse_Client cGameFaceNukeDefuse_Client = new CGameFaceNukeDefuse_Client(world, faceParams.battleMapID)
		{
			mBaseGame = this
		};
		mGameFace = cGameFaceNukeDefuse_Client;
	}
}
