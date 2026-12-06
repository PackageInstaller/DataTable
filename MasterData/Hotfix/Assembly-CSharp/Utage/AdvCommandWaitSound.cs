namespace Utage;

internal class AdvCommandWaitSound : AdvCommandWaitBase, IAdvCommandEffect, IAdvCommandUpdateWait
{
	private SoundType SoundType { get; set; }

	private string SoundName { get; set; }

	private AdvEngine Engine { get; set; }

	internal AdvCommandWaitSound(StringGridRow row, AdvSettingDataManager dataManager)
		: base(row)
	{
		SoundType = ParseCell<SoundType>(AdvColumnName.Arg1);
		SoundName = ParseCellOptional(AdvColumnName.Arg2, "");
		WaitType = ParseCellOptional(AdvColumnName.WaitType, AdvCommandWaitType.Default);
	}

	protected override void OnStart(AdvEngine engine, AdvScenarioThread thread)
	{
		Engine = engine;
	}

	public bool UpdateCheckWait()
	{
		switch (SoundType)
		{
		case SoundType.Bgm:
			return Engine.SoundManager.IsPlayingBgm();
		case SoundType.Ambience:
			return Engine.SoundManager.IsPlayingAmbience(SoundName);
		case SoundType.Se:
			if (MFOJJCADFLK.FNGCCMMKDEK(SoundName))
			{
				return Engine.SoundManager.IsPlayingSe();
			}
			return Engine.SoundManager.IsPlayingSe(SoundName);
		case SoundType.Voice:
			if (MFOJJCADFLK.FNGCCMMKDEK(SoundName))
			{
				return Engine.SoundManager.IsPlayingVoice();
			}
			return Engine.SoundManager.IsPlayingVoice(SoundName);
		default:
			return false;
		}
	}

	public void OnEffectFinalize()
	{
		Engine = null;
	}

	public void OnEffectSkip(AdvEngine engine, AdvWaitManager waitManager)
	{
	}
}
