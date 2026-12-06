using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_DungeonTip : UIBase
{
	private static readonly string _DUNGEON_TIP_TIMER = "DungeonTipTimer";

	private Ctrl_DungeonTip _ctrl_dungeonTip;

	public GameObject uiObj_middle;

	public GameObject uiObj_start;

	public GameObject uiObj_tip;

	public UILabel uiLabel_tip;

	public Animation anim;

	public Animation animTip;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_StageTip_PlayMiddleShortAnim>(CallBack_PlayMiddleShortAnim);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_StageTip_PlayMiddleShortEffect>(CallBack_PlayMiddleShortEffect);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_StageTip_ShowBattleTip>(CallBack_ShowBattleTip);
		_ctrl_dungeonTip = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_DungeonTip>();
		GLMisc.SetActive(uiObj_start, in_enable: false);
		GLMisc.SetActive(uiObj_middle, in_enable: false);
		GLMisc.SetActive(uiObj_tip, in_enable: false);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_StageTip_PlayMiddleShortAnim>(CallBack_PlayMiddleShortAnim);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_StageTip_PlayMiddleShortEffect>(CallBack_PlayMiddleShortEffect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_StageTip_ShowBattleTip>(CallBack_ShowBattleTip);
	}

	private void CallBack_PlayMiddleShortAnim(string animName, float delay)
	{
		GLMisc.SetActive(uiObj_start, in_enable: true);
		GLMisc.SetActive(uiObj_middle, in_enable: false);
		GLMisc.SetActive(uiObj_tip, in_enable: false);
		if (delay == 0f)
		{
			if (anim != null)
			{
				anim.Play(animName);
			}
			return;
		}
		DelayInvoke(delay, null, () =>
		{
			if (anim != null)
			{
				anim.Play(animName);
			}
		});
	}

	private void CallBack_PlayMiddleShortEffect(string effectName, float delay)
	{
		GLMisc.SetActive(uiObj_start, in_enable: false);
		GLMisc.SetActive(uiObj_middle, in_enable: true);
		GLMisc.SetActive(uiObj_tip, in_enable: false);
		GLMisc.PlayUIEffectDelay(effectName, uiObj_middle.transform, delay);
	}

	private void CallBack_ShowBattleTip(string text, Vector3 position, int fontSize, string animName, float delay)
	{
		GLMisc.SetActive(uiObj_start, in_enable: false);
		GLMisc.SetActive(uiObj_middle, in_enable: false);
		GLMisc.SetActive(uiObj_tip, in_enable: true);
		uiLabel_tip.text = Localization.Get(text);
		uiLabel_tip.fontSize = fontSize;
		Vector3 localPosition = uiObj_tip.transform.localPosition;
		localPosition.x = position.x;
		localPosition.y = position.y;
		uiObj_tip.transform.localPosition = localPosition;
		if (delay == 0f)
		{
			if (animTip != null)
			{
				animTip.Play(animName);
			}
			return;
		}
		DelayInvoke(delay, null, () =>
		{
			if (animTip != null)
			{
				animTip.Play(animName);
			}
		});
	}
}
