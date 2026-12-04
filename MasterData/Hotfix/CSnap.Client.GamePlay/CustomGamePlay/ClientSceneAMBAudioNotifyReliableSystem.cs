using CSnap.Client;
using CSnap.Core;

namespace CustomGamePlay;

public class ClientSceneAMBAudioNotifyReliableSystem : ClientProcessReliableMsgBaseSystem<SceneAMBAudioNotifyReliable>
{
	protected override bool ProcessSingleReliableMsg(SceneAMBAudioNotifyReliable msg)
	{
		MonoSingleton<AudioControlManager>.Instance.SetSceneBGMNewStates(msg.AMBName);
		return true;
	}
}
