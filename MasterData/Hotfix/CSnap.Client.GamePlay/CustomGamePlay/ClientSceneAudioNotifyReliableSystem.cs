using CSnap.Client;
using CSnap.Core;

namespace CustomGamePlay;

public class ClientSceneAudioNotifyReliableSystem : ClientProcessReliableMsgBaseSystem<SceneAudioNotifyReliable>
{
	protected override bool ProcessSingleReliableMsg(SceneAudioNotifyReliable msg)
	{
		MonoSingleton<AudioControlManager>.Instance.SetSceneAudioNewStates(msg.EventName, msg.CurrentStateName, msg.PlayAudioName, msg.StopAudioName, msg.Force);
		return true;
	}
}
