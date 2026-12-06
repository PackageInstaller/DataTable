using System.Runtime.CompilerServices;

namespace Utage;

internal class AdvCommandVoice : AdvCommandWithDelayBase, IAdvCommandUpdateWait
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public AdvCommandVoice _003C_003E4__this;

		public AdvScenarioThread thread;

		public _003C_003Ec__DisplayClass5_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void _003COnStart_003Eb__0()
		{
			_003C_003E4__this.OnComplete(thread);
		}
	}

	protected string characterLabel;

	protected AssetFile voiceFile;

	protected float fadeOutTime;

	private float volume;

	private bool isLoop;

	private AdvEngine Engine { get; set; }

	public AdvCommandVoice(StringGridRow row, AdvSettingDataManager dataManager)
		: base(row)
	{
		characterLabel = ParseCell<string>(AdvColumnName.Arg1);
		InitVoiceFile(dataManager);
		isLoop = ParseCellOptional(AdvColumnName.Arg2, defaultVal: false);
		volume = ParseCellOptional(AdvColumnName.Arg3, 1f);
		fadeOutTime = ParseCellOptional(AdvColumnName.Arg5, 0.5f);
	}

	protected override void OnStart(AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass5_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass5_0();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.thread = thread;
		bool flag = false;
		if (engine.Page.CheckSkip() && engine.Config.SkipVoiceAndSe)
		{
			flag = ((!isLoop || !engine.Config.DontSkipLoopVoiceAndSe) ? true : false);
		}
		if (!flag)
		{
			engine.SoundManager.PlayVoice(characterLabel, voiceFile, volume, isLoop, 0f, fadeOutTime, () =>
			{
				CS_0024_003C_003E8__locals4._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals4.thread);
			});
		}
		Engine = engine;
	}

	public override void OnChangeLanguage(AdvEngine engine)
	{
		if (!LanguageManagerBase.Instance.IgnoreLocalizeVoice)
		{
			InitVoiceFile(engine.DataManager.SettingDataManager);
		}
	}

	protected virtual void InitVoiceFile(AdvSettingDataManager dataManager)
	{
		string voiceName = ParseCell<string>(AdvColumnName.Voice);
		voiceFile = ParseVoiceSub(dataManager, voiceName);
	}

	protected override void OnSkip(AdvEngine engine)
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public bool UpdateCheckWait()
	{
		if (Engine.SoundManager.IsWaitingDelay("Voice", characterLabel))
		{
			return true;
		}
		return Engine.SoundManager.IsPlayingVoice();
	}
}
