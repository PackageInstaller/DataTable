using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Lens.Framework;

namespace Azur.Gameplay.PlayTimer;

public class PlayTimerData : IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public EPlayTimerMode mode { get; set; }

	public bool ignoreWorldPause { get; set; }

	public long readyTimeMS { get; set; }

	public long totalTimeMS { get; set; }

	public long warnTimeMS { get; set; }

	public bool useServerTimeSync { get; set; }

	public int syncUITimeMS { get; set; } = 1000;

	public string tipLangKey { get; set; }

	public int dispatchIntervalMS { get; set; } = 10;

	public virtual void OnReset()
	{
		mode = EPlayTimerMode.None;
		ignoreWorldPause = false;
		totalTimeMS = 0L;
		warnTimeMS = 0L;
		readyTimeMS = 0L;
		tipLangKey = string.Empty;
		dispatchIntervalMS = 10;
		useServerTimeSync = false;
		syncUITimeMS = 1000;
	}

	public static PlayTimerData Create(VarList args)
	{
		if (args.count < 2)
		{
			MJLog.LogError("计时器初始化失败,参数有误：长度不足。");
			return null;
		}
		EPlayTimerMode ePlayTimerMode = (EPlayTimerMode)args.GetInt(1);
		switch (ePlayTimerMode)
		{
		case EPlayTimerMode.Normal:
		{
			PlayTimerData playTimerData2 = ClassManager.Get<PlayTimerData>();
			playTimerData2.mode = ePlayTimerMode;
			return playTimerData2;
		}
		case EPlayTimerMode.CountDown:
		{
			if (args.count < 3)
			{
				MJLog.LogError("计时器初始化失败,模式为倒计时但未指定倒计时时间。");
				return null;
			}
			PlayTimerData playTimerData = ClassManager.Get<PlayTimerData>();
			playTimerData.mode = ePlayTimerMode;
			playTimerData.totalTimeMS = args.GetLong(2);
			playTimerData.warnTimeMS = args.GetLong(3);
			playTimerData.tipLangKey = args.GetString(4);
			return playTimerData;
		}
		default:
			MJLog.LogError("计时器初始化失败,未指定正确计时器模式，当前模式：{0}", ePlayTimerMode);
			return null;
		}
	}
}
