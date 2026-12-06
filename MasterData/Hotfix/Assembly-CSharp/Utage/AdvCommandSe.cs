using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

internal class AdvCommandSe : AdvCommandWithDelayBase, IAdvCommandUpdateWait
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public AdvCommandSe _003C_003E4__this;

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

	private string label;

	private AssetFile file;

	private float volume;

	private bool isLoop;

	protected float fadeOutTime;

	protected float fadeInTime;

	private AdvEngine Engine { get; set; }

	public AdvCommandSe(StringGridRow row, AdvSettingDataManager dataManager)
		: base(row)
	{
		label = ParseCell<string>(AdvColumnName.Arg1);
		if (!dataManager.SoundSetting.Contains(label, SoundType.Se))
		{
			Debug.LogError(ToErrorString(label + " is not contained in file setting"));
		}
		isLoop = ParseCellOptional(AdvColumnName.Arg2, defaultVal: false);
		volume = ParseCellOptional(AdvColumnName.Arg3, 1f);
		fadeOutTime = ParseCellOptional(AdvColumnName.Arg5, 0f);
		fadeInTime = ParseCellOptional(AdvColumnName.Arg6, 0f);
		file = AddLoadFile(dataManager.SoundSetting.LabelToFilePath(label, SoundType.Se), dataManager.SoundSetting.FindData(label));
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
			engine.SoundManager.PlaySe(file, volume, label, SoundPlayMode.Add, isLoop, fadeInTime, fadeOutTime, () =>
			{
				CS_0024_003C_003E8__locals4._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals4.thread);
			});
		}
		Engine = engine;
	}

	protected override void OnSkip(AdvEngine engine)
	{
		if (!isLoop && engine.SoundManager.IsWaitingDelay("Se", label))
		{
			engine.SoundManager.StopSe(label, 0f, 0f);
		}
	}

	public bool UpdateCheckWait()
	{
		return Engine.SoundManager.IsPlayingSe(label);
	}
}
