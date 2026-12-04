using CSnap.Core;
using CustomGamePlay;
using Entitas;
using Main.Client;

namespace CSnap.Client;

internal class ClientAFKReliableSystem : ClientProcessReliableMsgBaseSystem<S2CAFKReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(S2CAFKReliableMsg msg)
	{
		World world = GetWorld();
		Entity localPlayerEntity = PawnUtil.GetLocalPlayerEntity(world);
		if (localPlayerEntity != null && msg.playerEntityId == localPlayerEntity.ID)
		{
			if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() != 6)
			{
				if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 5)
				{
					AFKUtility.SendAfkInputMsg(world, localPlayerEntity.ID);
				}
				return true;
			}
			AFKComponent singletonComponent = world.GetSingletonComponent<AFKComponent>();
			if (msg.isWarn)
			{
				if (singletonComponent != null)
				{
					singletonComponent.receiveWarn = true;
				}
			}
			else if (msg.isKick)
			{
				if (singletonComponent != null)
				{
					singletonComponent.receiveWarn = false;
					singletonComponent.receiveKick = true;
				}
				CommonClientEntryBase.ForceLogoutGame();
				Signals.Get<AFKKickSignal>().Dispatch(BaseGame.DisconnectReason.DS_Kicked);
			}
		}
		return true;
	}
}
