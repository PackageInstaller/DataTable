using System;
using LogEngine;
using UnityEngine;

public class AnimatorWatcher : MonoBehaviour
{
	private Animator IOLNINABNNA;

	private int MOOIAKONNFG;

	private Action KOPNFIJPAFO;

	public void KDDFGHGBFJK(Action HACNIEJPKGJ, int MOOIAKONNFG = 0)
	{
		KOPNFIJPAFO = HACNIEJPKGJ;
		this.MOOIAKONNFG = MOOIAKONNFG;
	}

	private bool EIOHPHCDDEN(int MOOIAKONNFG = 0)
	{
		if (IOLNINABNNA == null)
		{
			return true;
		}
		AnimatorStateInfo currentAnimatorStateInfo = IOLNINABNNA.GetCurrentAnimatorStateInfo(MOOIAKONNFG);
		if (currentAnimatorStateInfo.loop)
		{
			return true;
		}
		if (currentAnimatorStateInfo.normalizedTime >= 1f)
		{
			return true;
		}
		return false;
	}

	public static void KDDFGHGBFJK(Animator JODIKCJCEIP, Action HACNIEJPKGJ, int MOOIAKONNFG = 0)
	{
		if (JODIKCJCEIP == null)
		{
			LoggerHelper.Error("Animator为空，无法监测动画播放状态");
			return;
		}
		AnimatorWatcher animatorWatcher = JODIKCJCEIP.gameObject.GGIKAPJFCNL<AnimatorWatcher>();
		animatorWatcher.IOLNINABNNA = JODIKCJCEIP;
		animatorWatcher.KDDFGHGBFJK(HACNIEJPKGJ, MOOIAKONNFG);
	}

	public AnimatorWatcher()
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

	private void LateUpdate()
	{
		if (KOPNFIJPAFO != null && EIOHPHCDDEN(MOOIAKONNFG))
		{
			KOPNFIJPAFO?.Invoke();
			KOPNFIJPAFO = null;
		}
	}
}
