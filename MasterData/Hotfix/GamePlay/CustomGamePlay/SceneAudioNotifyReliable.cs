using CSnap.Core;

namespace CustomGamePlay;

public class SceneAudioNotifyReliable : BaseReliableMsg
{
	public string EventName;

	public string CurrentStateName;

	public string PlayAudioName;

	public string StopAudioName;

	public bool Force;

	public override void OnReset()
	{
		EventName = "";
		CurrentStateName = "";
		PlayAudioName = "";
		StopAudioName = "";
		Force = false;
	}
}
