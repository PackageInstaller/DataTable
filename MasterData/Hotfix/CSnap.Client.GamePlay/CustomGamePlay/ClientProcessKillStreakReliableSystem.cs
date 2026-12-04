using CSnap.Client;
using CSnap.Core;
using CustomGamePlay.MessageService;

namespace CustomGamePlay;

public class ClientProcessKillStreakReliableSystem : ClientProcessReliableMsgBaseSystem<PlayerKillStreakReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(PlayerKillStreakReliableMsg notify)
	{
		FPlayerKillNumInfo arg = new FPlayerKillNumInfo
		{
			entityId = notify.PlayerEntityId,
			oldValue = notify.LastAliveKill,
			newValue = notify.AliveKill,
			streakKillValue = notify.KillStreak
		};
		World world = GetWorld();
		if (PawnUtil.LocalPlayerEntity(world)?.ID == notify.PlayerEntityId)
		{
			MonoSingleton<UIViewManager>.Instance.ShowKillFeedBack(notify.PlayerEntityId, notify.KillStreak);
		}
		foreach (EnemyKillInfo killStreak in notify.KillStreaks)
		{
			if (killStreak.AliveKill > 2)
			{
				Signals.Get<PVPShutDownSignal>().Dispatch(killStreak.EnemyId);
			}
		}
		world.GetService<IMessageSystem>("MessageService")?.DoBroadCast(9014u, arg);
		return true;
	}
}
