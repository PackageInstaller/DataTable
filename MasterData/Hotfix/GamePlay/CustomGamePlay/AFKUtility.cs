using CSnap.Core;

namespace CustomGamePlay;

public static class AFKUtility
{
	public const int ENABLE_AFK_VALUE = 0;

	public const int DISABLE_AFK_VALUE = 99;

	public const float AFK_CHECK_ANGLE = 1f;

	public static void SendAfkInputMsg(World world, uint playerEntity)
	{
		if (ReliableMsgManager.Alloc(ReliableEventIndex<C2SAFKInputReliableMsg>.Index) is C2SAFKInputReliableMsg eventObj)
		{
			ReliableEventUtil.ClientSendReliableEvent(world, eventObj);
		}
	}
}
