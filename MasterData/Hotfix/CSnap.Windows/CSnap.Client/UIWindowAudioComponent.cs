namespace CSnap.Client;

public class UIWindowAudioComponent : UIComponentBase
{
	public UIWindowAudioType enterType;

	public string enterAudioKey;

	public bool idleAudio;

	public string idleAudioKey;

	public bool windowAudio;

	public string windowBgmKey;

	public UIWindowAudioType exitType;

	public string exitAudioKey;

	public string stopKey = "stop_";

	public override void OnOpen()
	{
		if (!string.IsNullOrEmpty(enterAudioKey))
		{
			AudioManager.Instance.PostVFXEvent(enterAudioKey);
		}
		if (windowAudio)
		{
			BgmManager.Instance.PlayBGM(windowBgmKey);
		}
		if (idleAudio)
		{
			AudioManager.Instance.PostVFXEvent(idleAudioKey, StopEnter);
		}
	}

	public void StopEnter()
	{
		AudioManager.Instance.PostVFXEvent(idleAudioKey);
	}

	private void StopAudio()
	{
		if (idleAudio)
		{
			string eventName = string.Format(stopKey + idleAudioKey);
			AudioManager.Instance.PostVFXEvent(eventName);
		}
	}

	public override void DoClose()
	{
		StopAudio();
		if (!string.IsNullOrEmpty(exitAudioKey))
		{
			AudioManager.Instance.PostVFXEvent(exitAudioKey);
		}
	}
}
