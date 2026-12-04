using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class ClientProcessBotTagReliableSystem : ClientProcessReliableMsgBaseSystem<S2CBotTagReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(S2CBotTagReliableMsg msg)
	{
		Entity entity = GetWorld().GetEntity(msg.EntityId);
		if (entity != null)
		{
			if (msg.IsBot)
			{
				entity.AddTag(35);
			}
			else
			{
				entity.RemoveTag(35);
			}
		}
		return true;
	}
}
