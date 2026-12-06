using System.Runtime.CompilerServices;
using CommonFrameWork;

namespace Utage;

internal class AdvCommandHideMessageWindow : AdvCommandWithDelayBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		public AdvEngine engine;

		public AdvCommandHideMessageWindow _003C_003E4__this;

		public AdvScenarioThread thread;

		public _003C_003Ec__DisplayClass2_0()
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
			engine.UiManager.HideMessageWindow();
			_003C_003E4__this.OnComplete(thread);
		}
	}

	public AdvCommandHideMessageWindow(StringGridRow row)
		: base(row)
	{
	}

	protected override void OnSkip(AdvEngine engine)
	{
		engine.UiManager.HideMessageWindow();
	}

	protected override void OnStart(AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass2_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass2_0();
		CS_0024_003C_003E8__locals6.engine = engine;
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.thread = thread;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.01f, (object a) =>
		{
			CS_0024_003C_003E8__locals6.engine.UiManager.HideMessageWindow();
			CS_0024_003C_003E8__locals6._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals6.thread);
		});
	}
}
