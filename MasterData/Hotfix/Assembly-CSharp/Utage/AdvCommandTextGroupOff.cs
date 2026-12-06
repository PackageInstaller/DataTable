using System.Runtime.CompilerServices;
using LogEngine;

namespace Utage;

internal class AdvCommandTextGroupOff : AdvCommandWithDelayBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass4_0
	{
		public AdvGraphicObjectTextGroup textGroup;

		public AdvCommandTextGroupOff _003C_003E4__this;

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
			textGroup.Skip(_003C_003E4__this._fadeOutTime);
			_003C_003E4__this.OnComplete(thread);
		}
	}

	private readonly string _textGroupId;

	private readonly float _fadeOutTime;

	private readonly float _delay;

	public AdvCommandTextGroupOff(StringGridRow row)
		: base(row)
	{
		_textGroupId = ParseCellOptional(AdvColumnName.Arg1, string.Empty);
		_fadeOutTime = ParseCellOptional(AdvColumnName.Arg6, 0f);
		_delay = ParseCellOptional(AdvColumnName.Arg7, 0f);
		LoggerHelper.InfoFormat("AdvCommandTextGroupOff: textGroupId={0} fadeOutTime={1} delay={2}", _textGroupId, _fadeOutTime, _delay);
	}

	protected override void OnStart(AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass4_0 CS_0024_003C_003E8__locals11 = new _003C_003Ec__DisplayClass4_0();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.thread = thread;
		AdvGraphicObject advGraphicObject = engine.GraphicManager.FindObject(_textGroupId);
		if (advGraphicObject == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals11.textGroup = advGraphicObject.TargetObject as AdvGraphicObjectTextGroup;
		if (CS_0024_003C_003E8__locals11.textGroup == null)
		{
			return;
		}
		if (_delay > 0f)
		{
			Timer = CS_0024_003C_003E8__locals11.textGroup.gameObject.AddComponent<Timer>();
			Timer.AutoDestroy = true;
			Timer.StartTimer(0f, unscaled: false, null, null, (Timer x) =>
			{
				CS_0024_003C_003E8__locals11.textGroup.Skip(CS_0024_003C_003E8__locals11._003C_003E4__this._fadeOutTime);
				CS_0024_003C_003E8__locals11._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals11.thread);
			}, _delay);
		}
		else
		{
			CS_0024_003C_003E8__locals11.textGroup.Skip(_fadeOutTime);
			OnComplete(CS_0024_003C_003E8__locals11.thread);
		}
	}

	protected override void OnSkip(AdvEngine engine)
	{
		if (Timer != null)
		{
			Timer.SkipToEnd();
		}
	}
}
