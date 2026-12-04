using CSnap.Core;

namespace CustomGamePlay;

public class GameAtmosphereReliableMsg : BaseReliableMsg
{
	public int LevelAtmosphereId;

	public override void OnReset()
	{
		LevelAtmosphereId = 0;
	}
}
