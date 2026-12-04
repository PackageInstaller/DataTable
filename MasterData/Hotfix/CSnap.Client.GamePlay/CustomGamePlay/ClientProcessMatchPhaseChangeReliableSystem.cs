#define LOG_PUBLISH
using CSnap.Core;
using CustomGamePlay.MessageService;

namespace CustomGamePlay;

public class ClientProcessMatchPhaseChangeReliableSystem : ClientProcessReliableMsgBaseSystem<S2CMatchPhaseChangeReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(S2CMatchPhaseChangeReliableMsg _msg)
	{
		Log.Publish($"[LevelProcess][MatchPhaseProcess]ClientProcessMatchPhaseChangeReliableSystem 【{(EGameMatchPhaseExtend)_msg.OldMatchPhase}】 ==> 【{(EGameMatchPhaseExtend)_msg.NewMatchPhase}】 CurPahse : 【{LevelUtils.GetMatchPhase(GetWorld())}】");
		if (LevelUtils.CheckMatchPhase(GetWorld(), _msg.OldMatchPhase))
		{
			GetWorld().GetService<IMessageSystem>("MessageService").DoBroadCast(3011u, _msg.OldMatchPhase, _msg.NewMatchPhase);
		}
		return true;
	}
}
