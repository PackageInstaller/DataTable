using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Tick;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class DelayProcessClip : ProcessClip
{
	public float delayTime;

	public bool exceptZero;

	public bool ignoreTimeScale;

	public static DelayProcessClip Create(float p1, bool p2 = false, bool p3 = false)
	{
		DelayProcessClip delayProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<DelayProcessClip>();
		delayProcessClip.delayTime = p1;
		delayProcessClip.exceptZero = p2;
		delayProcessClip.ignoreTimeScale = p3;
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
