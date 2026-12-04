using CSnap.Client;
using CSnap.Core;

namespace CustomGamePlay;

public class ClientProcessBroadcastNotifyReliableSystem : ClientProcessReliableMsgBaseSystem<BroadcastNotifyReliable>
{
	protected override bool ProcessSingleReliableMsg(BroadcastNotifyReliable msg)
	{
		if (msg.TeamId != ETeam.NoTeam)
		{
			World world = GetWorld();
			uint localRoleEntityId = world.GetSingletonComponent<FastToolComponent>().LocalRoleEntityId;
			if (msg.TeamId != (ETeam)TeamUtils.GetTeamGroupId(world, localRoleEntityId))
			{
				return true;
			}
		}
		if (!msg.BreakState)
		{
			MonoSingleton<UIViewManager>.Instance.ShowBroadCast(msg.TipsID, msg.TipsParam);
			return true;
		}
		MonoSingleton<UIViewManager>.Instance.CloseBroadCast(msg.TipsID);
		return true;
	}
}
