#define LOG_PUBLISH
using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;

namespace CustomGamePlay;

public class ClientProcessServerOutReliableSystem : ClientProcessReliableMsgBaseSystem<ServerPlayerQuitReliable>
{
	protected override bool ProcessSingleReliableMsg(ServerPlayerQuitReliable _msg)
	{
		Log.Publish($"[LevelProcess][Network]ClientProcessServerOutReliableSystem PlayerId : {_msg.PlayerId}");
		World world = GetWorld();
		if (world == null)
		{
			return true;
		}
		Entity entity = PawnUtil.LocalPlayerEntity(world);
		if (entity == null)
		{
			return true;
		}
		if (entity.ID != _msg.PlayerId)
		{
			return true;
		}
		world.GetService<IMessageSystem>("MessageService").DoBroadCast(3004u);
		return true;
	}
}
