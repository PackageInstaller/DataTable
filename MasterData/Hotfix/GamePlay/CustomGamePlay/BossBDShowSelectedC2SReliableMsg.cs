using CSnap.Core;

namespace CustomGamePlay;

public class BossBDShowSelectedC2SReliableMsg : BaseReliableMsg
{
	public uint playerEntityId;

	public uint roleEntityId;

	public int SkillID;

	public int BdIndex;

	public override void OnReset()
	{
		roleEntityId = 0u;
		playerEntityId = 0u;
		SkillID = 0;
		BdIndex = 0;
	}
}
