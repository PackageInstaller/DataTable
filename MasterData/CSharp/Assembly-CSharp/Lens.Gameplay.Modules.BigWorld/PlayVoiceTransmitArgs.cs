namespace Lens.Gameplay.Modules.BigWorld;

public class PlayVoiceTransmitArgs : BaseTransmitArgs
{
	public AliveVoiceManager.VoiceType voiceType;

	public override void OnReset()
	{
		voiceType = AliveVoiceManager.VoiceType.EVoiceNone;
	}
}
