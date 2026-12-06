using System.Runtime.CompilerServices;

namespace Utage;

internal class AdvCommandDisableClick : AdvCommandWithDelayBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		public AdvCommandDisableClick _003C_003E4__this;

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

		internal void _003COnStart_003Eb__0()
		{
			_003C_003E4__this.OnComplete(thread);
		}
	}

	private float time;

	private bool recover;

	public AdvCommandDisableClick(StringGridRow row)
		: base(row)
	{
		recover = ParseCellOptional(AdvColumnName.Arg1, defaultVal: true);
		time = ParseCellOptional(AdvColumnName.Arg6, 0f);
	}

	protected override void OnSkip(AdvEngine engine)
	{
	}

	protected override void OnStart(AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass2_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass2_0();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.thread = thread;
		engine.MessageWindowManager.DisableClick(time, recover, () =>
		{
			CS_0024_003C_003E8__locals4._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals4.thread);
		});
	}
}
