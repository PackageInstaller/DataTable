namespace CustomGamePlay;

public struct FAudioParam
{
	public EAudioType AudioType;

	public EAudioAction AudioAction;

	public FAudioParam(EAudioType audioType, EAudioAction audioAction)
	{
		AudioType = EAudioType.Normal;
		AudioAction = EAudioAction.PlayOneShot;
		AudioType = audioType;
		AudioAction = audioAction;
	}
}
