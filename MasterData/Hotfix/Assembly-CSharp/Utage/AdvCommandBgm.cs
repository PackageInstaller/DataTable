using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

public class AdvCommandBgm : AdvCommandWithDelayBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public AdvCommandBgm _003C_003E4__this;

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

	protected string label;

	protected AssetFile file;

	protected float volume;

	protected float fadeInTime;

	protected float fadeOutTime;

	private AdvEngine Engine { get; set; }

	public AdvCommandBgm(StringGridRow row, AdvSettingDataManager dataManager)
		: base(row)
	{
		label = ParseCell<string>(AdvColumnName.Arg1);
		if (!dataManager.SoundSetting.Contains(label, SoundType.Bgm))
		{
			Debug.LogError(ToErrorString(label + " is not contained in file setting"));
		}
		file = AddLoadFile(dataManager.SoundSetting.LabelToFilePath(label, SoundType.Bgm), dataManager.SoundSetting.FindData(label));
		volume = ParseCellOptional(AdvColumnName.Arg3, 1f);
		fadeOutTime = ParseCellOptional(AdvColumnName.Arg5, 0.2f);
		fadeInTime = ParseCellOptional(AdvColumnName.Arg6, 0f);
	}

	protected override void OnStart(AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass5_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass5_0();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.thread = thread;
		engine.SoundManager.PlayBgm(file, label, volume, fadeInTime, fadeOutTime, () =>
		{
			CS_0024_003C_003E8__locals4._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals4.thread);
		});
		Engine = engine;
	}

	protected override void OnSkip(AdvEngine engine)
	{
		engine.SoundManager.ClearWaitingTime("Bgm", label);
	}
}
