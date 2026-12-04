using CSnap.Client;
using CSnap.Core;

namespace CustomGamePlay;

public class ClientAtmosphereReliableSystem : ClientProcessReliableMsgBaseSystem<GameAtmosphereReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(GameAtmosphereReliableMsg msg)
	{
		MonoSingleton<GameAtmosphereManager>.Instance.SetLevelAtmosphereId(GetWorld(), msg.LevelAtmosphereId, isChange: true);
		return true;
	}
}
