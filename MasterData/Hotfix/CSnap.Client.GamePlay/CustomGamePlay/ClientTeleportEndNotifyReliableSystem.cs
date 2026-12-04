using CSnap.Client;
using CSnap.Core;
using Entitas;
using UnityEngine;

namespace CustomGamePlay;

public class ClientTeleportEndNotifyReliableSystem : ClientProcessReliableMsgBaseSystem<TeleportEndNotifyReliable>
{
	protected override bool ProcessSingleReliableMsg(TeleportEndNotifyReliable msg)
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
		if (playerEntityByRole.ID == entity.ID && MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("TeleportFullScreenPanelController"))
		{
			Signals.Get<TeleportEventSignal>().Dispatch(arg1: false, Vector3.zero, Vector3.zero);
		}
		return true;
	}
}
