using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Tick;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class DelayProcessClip : ProcessClip
{
	public float delayTime;

	public bool exceptZero;

	public bool ignoreTimeScale;

	public static DelayProcessClip Create(float _1, bool _1 = false, bool _1 = false)
	{
		DelayProcessClip delayProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<DelayProcessClip>();
		delayProcessClip.delayTime = _1;
		delayProcessClip.exceptZero = _1;
		delayProcessClip.ignoreTimeScale = _1;
		return delayProcessClip;
	}

	protected override void OnStartClip()
	{
		if (ignoreTimeScale)
		{
			delayTime *= Time.timeScale;
		}
		if (isInstant || ((double)delayTime < 1E-06 && exceptZero))
		{
			End();
		}
		else
		{
			Singleton<TimerManager>.Instance.Start(delayTime, End);
		}
	}
}
