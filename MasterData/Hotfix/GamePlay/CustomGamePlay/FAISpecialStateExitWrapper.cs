using CSnap.Core;

namespace CustomGamePlay;

public struct FAISpecialStateExitWrapper
{
	public AISpecialStateChecker Checker;

	public uint RequestEntityId;

	public uint Sender;

	public uint Receiver;

	public object[] Args;

	public bool Check(World world)
	{
		return Checker(world, RequestEntityId, Sender, Receiver, Args);
	}
}
