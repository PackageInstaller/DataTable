#define LOG_PUBLISH
using CSnap.Core;

namespace CustomGamePlay;

public class CGameFace_Server : BaseGameFace
{
	public CGameFace_Server(World world, GameFaceParams faceParams)
		: base(world, GameFaceType.GameFace_Server, faceParams)
	{
		Log.Publish($"[Launch]CGameFace_Server ctor : {this}");
	}

	public CGameFace_Server(World world, GameFaceType gameFaceType, GameFaceParams faceParams)
		: base(world, gameFaceType, faceParams)
	{
		Log.Publish($"[Launch]CGameFace_Server ctor : {this}");
	}
}
