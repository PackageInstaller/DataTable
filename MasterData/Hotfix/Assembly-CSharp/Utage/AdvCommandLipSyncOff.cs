using System.Runtime.CompilerServices;
using CustomLive2d;
using UnityEngine;

namespace Utage;

internal class AdvCommandLipSyncOff : AdvCommandWithDelayBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass4_0
	{
		public CustomLive2dGraphicObject live2D;

		public AdvCommandLipSyncOff _003C_003E4__this;

		public AdvScenarioThread thread;

		public _003C_003Ec__DisplayClass4_0()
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

		internal void _003COnStart_003Eb__0(Timer x)
		{
			live2D.HBACIJEGGBH.Cancel();
			_003C_003E4__this.OnComplete(thread);
		}
	}

	private readonly string targetName;

	protected float delay;

	public AdvCommandLipSyncOff(StringGridRow row, AdvSettingDataManager dataManager)
		: base(row)
	{
		targetName = ParseCell<string>(AdvColumnName.Arg1);
		delay = ParseCellOptional(AdvColumnName.Arg2, 0f);
	}

	protected override void OnSkip(AdvEngine engine)
	{
		if (Timer != null)
		{
			Timer.SkipToEnd();
		}
	}

	protected override void OnStart(AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass4_0 CS_0024_003C_003E8__locals9 = new _003C_003Ec__DisplayClass4_0();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.thread = thread;
		AdvGraphicObject advGraphicObject = engine.GraphicManager.FindObject(targetName);
		if (advGraphicObject == null)
		{
			Debug.LogError(targetName + " is not found");
			return;
		}
		CS_0024_003C_003E8__locals9.live2D = advGraphicObject.TargetObject.GetComponentInChildren<CustomLive2dGraphicObject>();
		if (CS_0024_003C_003E8__locals9.live2D == null)
		{
			Debug.LogError("Live2D component is not found in  " + targetName + "'s children");
			return;
		}
		if (delay == 0f)
		{
			CS_0024_003C_003E8__locals9.live2D.HBACIJEGGBH.Cancel();
			OnComplete(CS_0024_003C_003E8__locals9.thread);
			return;
		}
		Timer = advGraphicObject.gameObject.AddComponent<Timer>();
		Timer.AutoDestroy = true;
		Timer.StartTimer(0f, Timer.Unscaled, null, null, (Timer x) =>
		{
			CS_0024_003C_003E8__locals9.live2D.HBACIJEGGBH.Cancel();
			CS_0024_003C_003E8__locals9._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals9.thread);
		}, delay);
	}
}
