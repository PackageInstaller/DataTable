using CSnap.Client;
using CSnap.Core;
using CustomGamePlay.MessageService;

namespace CustomGamePlay;

public class ClientProcessPOISwitchReliableSystem : ClientProcessReliableMsgBaseSystem<SwitchPOIReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(SwitchPOIReliableMsg requestMsg)
	{
		if (requestMsg != null)
		{
			if (GetWorld().GetSingletonComponent<GameComponent>().Game is IGameLogicLifeSpan gameLogicLifeSpan)
			{
				if (gameLogicLifeSpan is TPSGamePVE_Client tPSGamePVE_Client)
				{
					tPSGamePVE_Client.OnBattleMapIDOrExtendModeChange(requestMsg.POIId, requestMsg.ExtendModeId, requestMsg.OldPOIId, requestMsg.OldExtendModeId);
				}
				else
				{
					gameLogicLifeSpan.OnBattleMapIDOrExtendModeChange(requestMsg.POIId, requestMsg.ExtendModeId, requestMsg.OldPOIId, requestMsg.OldExtendModeId);
				}
				GetWorld().GetService<IMessageSystem>("MessageService").DoBroadCast(5503u);
			}
			return true;
		}
		return false;
	}
}
