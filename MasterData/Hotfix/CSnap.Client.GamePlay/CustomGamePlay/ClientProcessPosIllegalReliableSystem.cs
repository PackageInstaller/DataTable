using CSnap.Client;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class ClientProcessPosIllegalReliableSystem : ClientProcessReliableMsgBaseSystem<S2CPosIllegalReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(S2CPosIllegalReliableMsg _msg)
	{
		World world = GetWorld();
		if (!LevelUtils.ChecKWorldValid(world))
		{
			return true;
		}
		Entity entity = PawnUtil.LocalPlayerEntity(world);
		if (entity == null)
		{
			return true;
		}
		if (entity.ID != _msg.PlayerEntityId)
		{
			return true;
		}
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("CommonConfirmBoxPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("CommonConfirmBoxPanelController");
		}
		Signals.Get<PosIllegalInfoSignal>().Dispatch();
		return true;
	}
}
