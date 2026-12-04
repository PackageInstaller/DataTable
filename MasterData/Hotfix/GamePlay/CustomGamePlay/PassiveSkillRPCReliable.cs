using CSnap.Core;

namespace CustomGamePlay;

public class PassiveSkillRPCReliable : BaseReliableMsg
{
	public uint sender;

	public uint receiver;

	public CommandID commandID;

	public override void OnReset()
	{
		sender = 0u;
		receiver = 0u;
		commandID = CommandID.ENone;
	}
}
