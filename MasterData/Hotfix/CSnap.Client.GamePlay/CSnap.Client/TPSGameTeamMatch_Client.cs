using CustomGamePlay;

namespace CSnap.Client;

public class TPSGameTeamMatch_Client : TPSGamePVP_Client
{
	protected override string GameModeTag => "TeamMatch";

	protected override void CreateGameFace(GameFaceParams faceParams)
	{
		ReplayModeInit(ref faceParams);
		CGameFaceTeamMatch_Client cGameFaceTeamMatch_Client = new CGameFaceTeamMatch_Client(world, faceParams.battleMapID)
		{
			mBaseGame = this
		};
		mGameFace = cGameFaceTeamMatch_Client;
	}
}
