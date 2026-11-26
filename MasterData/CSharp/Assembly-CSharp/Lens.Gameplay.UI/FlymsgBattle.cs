using System.Runtime.CompilerServices;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class FlymsgBattle : FlymsgModule
{
	private const string txtMsg = "txtMsg";

	private const string ANIM_IN = "anim_battle_msg_in";

	private const string ANIM_IDLE = "anim_battle_msg_idle";

	private const string ANIM_OUT = "anim_battle_msg_out";

	private string msgStr;

	private int duration;

	private Animation curAnimation;

	private AnimationClip clipIn;

	private AnimationClip clipIdle;

	private AnimationClip clipOut;

	private int curTimer_idle;

	private int curTimer_anim;

	private int curTimer_close;

	protected override void SetData(object data)
	{
		if (data is ITuple { Length: 2 } tuple && tuple.get_Item(0) is string text && tuple.get_Item(1) is int num)
		{
			msgStr = text;
			duration = num;
		}
		else if (data is string text2)
		{
			msgStr = text2;
			duration = 1000;
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnExitBattle, OnExitBattle);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnExitBattle, OnExitBattle);
		TimerMgr.instance.Stop(curTimer_idle);
		TimerMgr.instance.Stop(curTimer_anim);
		TimerMgr.instance.Stop(curTimer_close);
		if (string.IsNullOrEmpty(msgStr))
		{
			CloseFlymsg();
			return;
		}
		bind.SetString("txtMsg", msgStr);
		curAnimation = gameObject.GetComponent<Animation>();
		clipIn = ((curAnimation != null) ? curAnimation.GetClip("anim_battle_msg_in") : null);
		clipIdle = ((curAnimation != null) ? curAnimation.GetClip("anim_battle_msg_idle") : null);
		clipOut = ((curAnimation != null) ? curAnimation.GetClip("anim_battle_msg_out") : null);
		if (curAnimation != null && clipIn != null)
		{
			curAnimation.Play("anim_battle_msg_in");
		}
		float num = ((duration > 0) ? ((float)duration * 0.001f) : 1f);
		float interval = ((clipIn != null) ? clipIn.length : 0f);
		float num2 = ((clipOut != null) ? clipOut.length : 0f);
		curTimer_idle = TimerMgr.instance.Once(OnTimerIdle, interval);
		curTimer_anim = TimerMgr.instance.Once(OnTimerAnim, num);
		curTimer_close = TimerMgr.instance.Once(OnTimerClose, num + num2);
	}

	public override void OnHide()
	{
		base.OnHide();
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnExitBattle, OnExitBattle);
		msgStr = null;
		duration = 0;
		clipIn = null;
		clipIdle = null;
		clipOut = null;
		TimerMgr.instance.Stop(curTimer_idle);
		TimerMgr.instance.Stop(curTimer_anim);
		TimerMgr.instance.Stop(curTimer_close);
	}

	private void OnTimerIdle(float t)
	{
		if (curAnimation != null && clipIdle != null)
		{
			curAnimation.Play("anim_battle_msg_idle");
		}
	}

	private void OnTimerAnim(float t)
	{
		TimerMgr.instance.Stop(curTimer_idle);
		if (curAnimation != null && clipOut != null)
		{
			curAnimation.Play("anim_battle_msg_out");
		}
	}

	private void OnTimerClose(float t)
	{
		CloseFlymsg();
	}

	private void OnExitBattle(EWorldEvent tEvent, VarList args)
	{
		CloseFlymsg();
	}
}
