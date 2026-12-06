using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

public class AdvCommandPlayAnimatin : AdvCommandEffectBase, IAdvCommandEffect
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public AdvCommandPlayAnimatin _003C_003E4__this;

		public AdvScenarioThread thread;

		public _003C_003Ec__DisplayClass10_0()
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

		internal void _003COnStartEffect_003Eb__0()
		{
			_003C_003E4__this.OnComplete(thread);
		}
	}

	private string animationName;

	private AdvAnimationPlayer AnimationPlayer { get; set; }

	private bool EnableSave { get; set; }

	public AdvCommandPlayAnimatin(StringGridRow row, AdvSettingDataManager dataManager)
		: base(row)
	{
		animationName = ParseCell<string>(AdvColumnName.Arg2);
		EnableSave = ParseCellOptional(AdvColumnName.Arg3, defaultVal: true);
	}

	protected override void OnStartEffect(GameObject target, AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass10_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass10_0();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.thread = thread;
		AdvAnimationData advAnimationData = engine.DataManager.SettingDataManager.AnimationSetting.Find(animationName);
		if (advAnimationData == null)
		{
			Debug.LogError(RowData.ToErrorString("Animation " + animationName + " is not found"));
			OnComplete(CS_0024_003C_003E8__locals5.thread);
			return;
		}
		AnimationPlayer = target.AddComponent<AdvAnimationPlayer>();
		AnimationPlayer.AutoDestory = true;
		AnimationPlayer.EnableSave = EnableSave;
		AnimationPlayer.Play(advAnimationData.Clip, engine.Page.SkippedSpeed, () =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals5.thread);
		});
	}

	public void OnEffectSkip(AdvEngine engine, AdvWaitManager waitManager)
	{
		if (AnimationPlayer != null)
		{
			AnimationPlayer.SkipToEnd();
		}
	}

	public void OnEffectFinalize()
	{
		AnimationPlayer = null;
	}
}
