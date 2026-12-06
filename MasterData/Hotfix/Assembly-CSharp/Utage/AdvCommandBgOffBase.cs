using System.Runtime.CompilerServices;

namespace Utage;

internal abstract class AdvCommandBgOffBase : AdvCommandWithDelayBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass4_0
	{
		public AdvScenarioThread thread;

		public AdvEngine engine;

		public AdvCommandBgOffBase _003C_003E4__this;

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

		internal void _003COnStart_003Eb__0()
		{
			thread.WaitManager.SkipEffectPageEnd(engine, typeof(AdvCommandBgBase));
		}

		internal void _003COnStart_003Eb__1()
		{
			_003C_003E4__this.OnComplete(thread);
		}
	}

	protected float fadeTime;

	protected float delay;

	protected EaseType easeType;

	protected AdvCommandBgOffBase(StringGridRow row)
		: base(row)
	{
		fadeTime = ParseCellOptional(AdvColumnName.Arg6, 0.2f);
		delay = ParseCellOptional(AdvColumnName.Arg7, 0f);
		easeType = ParseCellOptional(AdvColumnName.Arg8, EaseType.Linear);
	}

	protected override void OnStart(AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass4_0 CS_0024_003C_003E8__locals9 = new _003C_003Ec__DisplayClass4_0();
		CS_0024_003C_003E8__locals9.thread = thread;
		CS_0024_003C_003E8__locals9.engine = engine;
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.engine.GraphicManager.BgManager.FadeOutAll(CS_0024_003C_003E8__locals9.engine.Page.ToSkippedTime(fadeTime), delay, () =>
		{
			CS_0024_003C_003E8__locals9.thread.WaitManager.SkipEffectPageEnd(CS_0024_003C_003E8__locals9.engine, typeof(AdvCommandBgBase));
		}, () =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals9.thread);
		}, easeType);
	}

	protected override void OnSkip(AdvEngine engine)
	{
		engine.GraphicManager.BgManager.SkipAllFade();
	}
}
