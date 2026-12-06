public class BattleSoundSettingCtrl : HotBehaviour
{
	public GameSettingAudioUICtrl MusicSet;

	public GameSettingAudioUICtrl AudioSet;

	public GameSettingAudioUICtrl VoiceSet;

	private static string _musicIDClose;

	public void Init()
	{
		MusicSet.Init(OnMusic, OnMusicVolume, "MusicSet", "MusicVolume");
		AudioSet.Init(OnAudio, OnAudioVolume, "AudioSet", "AudioVolume");
		VoiceSet.Init(OnVoice, OnVoiceVolume, "VoiceSet", "VoiceVolume");
	}

	public void OnMusic(bool selected)
	{
		Cookie.SetPublic("MusicSet", selected.ToString());
		if (selected)
		{
			GameAudioManger.Inst.ResumeMusic();
		}
		else
		{
			GameAudioManger.Inst.ShutDownMusic();
		}
	}

	public void OnMusicVolume(float volume)
	{
		GameAudioManger.Inst.SetBGMVolume(volume);
	}

	public void OnAudio(bool selected)
	{
		Cookie.SetPublic("AudioSet", selected.ToString());
		if (selected)
		{
			GameAudioManger.Inst.OpenBattleSoundEffect();
		}
		else
		{
			GameAudioManger.Inst.CloseBattleSoundEffect();
		}
	}

	private void OnAudioVolume(float volume)
	{
		OnAudioVolumeChange(volume);
	}

	private void OnAudioVolumeChange(float volume, bool isRevert = false)
	{
		GameAudioManger.Inst.SetBattleSoundEffectVolume(volume);
		if (isRevert)
		{
			GameAudioManger.Inst.PlayBattleSoundEffect(BattleSoundEffectType.Click);
		}
	}

	public void OnVoice(bool selected)
	{
		Cookie.SetPublic("VoiceSet", selected.ToString());
		if (selected)
		{
			PlayVoiceManager.IsVoiceClosing = false;
			GameAudioManger.Inst.OpenBattleVoice();
		}
		else
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			PlayVoiceManager.IsVoiceClosing = true;
			GameAudioManger.Inst.CloseBattleVoice();
		}
	}

	public void OnVoiceVolume(float volume)
	{
		GameAudioManger.Inst.SetVoiceVolume(volume);
	}
}
