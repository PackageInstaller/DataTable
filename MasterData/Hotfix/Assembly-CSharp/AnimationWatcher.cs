using System;
using LogEngine;
using UnityEngine;

public class AnimationWatcher : MonoBehaviour
{
	private Animation DCOAFBPONNO;

	private Action KOPNFIJPAFO;

	private bool EIOHPHCDDEN()
	{
		if (DCOAFBPONNO == null)
		{
			return true;
		}
		if (DCOAFBPONNO.clip.isLooping)
		{
			return true;
		}
		if (!DCOAFBPONNO.isPlaying)
		{
			return true;
		}
		return false;
	}

	public void KDDFGHGBFJK(Action HACNIEJPKGJ)
	{
		KOPNFIJPAFO = HACNIEJPKGJ;
	}

	public static void KDDFGHGBFJK(Animation NGGAGLCLPCC, Action HACNIEJPKGJ)
	{
		if (NGGAGLCLPCC == null)
		{
			LoggerHelper.Error("Animation为空，无法监测动画播放状态");
			return;
		}
		AnimationWatcher animationWatcher = NGGAGLCLPCC.gameObject.GGIKAPJFCNL<AnimationWatcher>();
		animationWatcher.DCOAFBPONNO = NGGAGLCLPCC;
		animationWatcher.KDDFGHGBFJK(HACNIEJPKGJ);
	}

	public AnimationWatcher()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void Update()
	{
		if (KOPNFIJPAFO != null && EIOHPHCDDEN())
		{
			KOPNFIJPAFO?.Invoke();
			KOPNFIJPAFO = null;
		}
	}
}
