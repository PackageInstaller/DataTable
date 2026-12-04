using CSnap.Client;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class ClientTeleportStartProcessReliableSystem : ClientProcessReliableMsgBaseSystem<TeleportStartNotifyReliable>
{
	protected override bool ProcessSingleReliableMsg(TeleportStartNotifyReliable msg)
	{
		World world = GetWorld();
		if (world == null)
		{
			return false;
		}
		Entity entity = PawnUtil.LocalPlayerEntity(world);
		if (entity == null)
		{
			return false;
		}
		Entity entity2 = world.GetEntity(msg.RoleEntityId);
		if (entity2 == null)
		{
			return false;
		}
		Entity playerEntityByRole = GamePlayStaticUtils.GetPlayerEntityByRole(world, entity2);
		if (playerEntityByRole == null)
		{
			return false;
		}
		if (playerEntityByRole.ID == entity.ID && msg.IsNoUIType == 0)
		{
			if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("TeleportFullScreenPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("TeleportFullScreenPanelController");
			}
			Signals.Get<TeleportEventSignal>().Dispatch(arg1: true, msg.Position.ToVector3(), msg.Rotation.ToVector3());
		}
		return true;
	}
}
