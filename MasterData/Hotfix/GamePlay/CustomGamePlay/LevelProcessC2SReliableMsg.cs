using CSnap.Core;

namespace CustomGamePlay;

public class LevelProcessC2SReliableMsg : BaseReliableMsg
{
	public uint UserId;

	public override void OnReset()
	{
		UserId = 0u;
	}
}
