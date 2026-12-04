using CSnap.Core;

namespace CustomGamePlay;

public class SelectBDReliableMsg : BaseReliableMsg
{
	public uint playerEntityId;

	public uint roleEntityId;

	public int BdIndex;

	public int SkillID;

	public override void OnReset()
	{
		BdIndex = 0;
		SkillID = 0;
		playerEntityId = 0u;
		roleEntityId = 0u;
	}
}
