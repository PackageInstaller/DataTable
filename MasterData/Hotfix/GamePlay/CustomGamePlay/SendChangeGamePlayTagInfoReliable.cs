using CSnap.Core;

namespace CustomGamePlay;

public class SendChangeGamePlayTagInfoReliable : BaseReliableMsg
{
	public uint targetEntityId;

	public int tagID;

	public int controlType;

	public override void OnReset()
	{
		targetEntityId = 0u;
		tagID = 0;
		controlType = 0;
	}
}
