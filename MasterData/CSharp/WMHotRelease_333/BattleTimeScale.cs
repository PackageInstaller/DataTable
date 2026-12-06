using System.Runtime.CompilerServices;

public class BattleTimeScale
{
	public enum TimeScaleX
	{
		One,
		Two
	}

	private const string TIME_SCALE_COOKIE = "TimeScale";

	private TimeScaleX _curTimeScaleX;

	public static BattleTimeScale inst
	{
		[CompilerGenerated]
		get
		{
			return BaseBattleScene.inst.battleTimeScale;
		}
	}

	public TimeScaleX GetTimeScaleFromCookie()
	{
		string text = Cookie.GetPrivate("TimeScale", "One");
		if (text == "Two")
		{
			_curTimeScaleX = TimeScaleX.Two;
		}
		else
		{
			_curTimeScaleX = TimeScaleX.One;
		}
		return _curTimeScaleX;
	}

	public TimeScaleX OnSwitch()
	{
		TimeScaleX timeScaleX = ((_curTimeScaleX == TimeScaleX.One) ? TimeScaleX.Two : TimeScaleX.One);
		if (!AppOptions.ignoreBattleTimeScale)
		{
			WMAntiCheat.timeScale = ((timeScaleX != TimeScaleX.Two) ? 1f : 1.5f);
		}
		Cookie.SetPrivate("TimeScale", timeScaleX.ToString());
		_curTimeScaleX = timeScaleX;
		return timeScaleX;
	}

	public void Pause()
	{
		if (!AppOptions.ignoreBattleTimeScale)
		{
			WMAntiCheat.timeScale = 0f;
		}
	}

	public void Play()
	{
		if (AppOptions.ignoreBattleTimeScale)
		{
			return;
		}
		try
		{
			if (RoundManager.inst.CurCorpsTurn.CanOperate || !GameCtrl.inst.isInFighting)
			{
				WMAntiCheat.timeScale = ((_curTimeScaleX != TimeScaleX.Two) ? 1f : 1.5f);
			}
			else
			{
				WMAntiCheat.timeScale = ((_curTimeScaleX != TimeScaleX.Two) ? 1.5f : 2f);
			}
		}
		catch
		{
		}
	}

	public void BackToOne()
	{
		if (!AppOptions.ignoreBattleTimeScale)
		{
			WMAntiCheat.timeScale = 1f;
		}
	}

	public void Clear()
	{
		if (!AppOptions.ignoreBattleTimeScale)
		{
			WMAntiCheat.timeScale = 1f;
		}
	}
}
