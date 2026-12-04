using CSnap.Client;
using CSnap.Core;

namespace CustomGamePlay;

public class ClientSceneBGMAudioNotifyReliableSystem : ClientProcessReliableMsgBaseSystem<SceneBGMAudioNotifyReliable>
{
	protected override bool ProcessSingleReliableMsg(SceneBGMAudioNotifyReliable msg)
	{
		MonoSingleton<AudioControlManager>.Instance.SetSceneBGMNewStates(msg.BGMName);
		return true;
	}
}
