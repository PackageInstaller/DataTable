using System.Runtime.CompilerServices;
using CommonFrameWork;

namespace Utage;

internal class AdvCommandShowMessageWindow : AdvCommandWithDelayBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass3_0
	{
		public AdvEngine engine;

		public AdvCommandShowMessageWindow _003C_003E4__this;

		public AdvScenarioThread thread;

		public _003C_003Ec__DisplayClass3_0()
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

		internal void _003COnStart_003Eb__0(object a)
		{
			engine.UiManager.ShowMessageWindow();
			_003C_003E4__this.OnComplete(thread);
		}
	}

	private readonly float delay;

	public AdvCommandShowMessageWindow(StringGridRow row)
		: base(row)
	{
		delay = ParseCellOptional(AdvColumnName.Arg7, 0f);
	}

	protected override void OnSkip(AdvEngine engine)
	{
		engine.UiManager.ShowMessageWindow();
	}

	protected override void OnStart(AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass3_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass3_0();
		CS_0024_003C_003E8__locals6.engine = engine;
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.thread = thread;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(delay, (object a) =>
		{
			CS_0024_003C_003E8__locals6.engine.UiManager.ShowMessageWindow();
			CS_0024_003C_003E8__locals6._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals6.thread);
		});
	}
}
