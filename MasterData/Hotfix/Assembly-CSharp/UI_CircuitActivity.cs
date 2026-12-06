using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_CircuitActivity : UIBase
{
	public UILabel label_endTime;

	public UINode_CircuitChapter[] uINode_CircuitChapters;

	public GameObject uiObj_noReward;

	public GameObject uiObj_hasReward;

	public Transform trans_rewardAnim;

	private Ctrl_CircuitActivity ctrl_CircuitActivity;

	public override void Init()
	{
		base.Init();
		ctrl_CircuitActivity = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_CircuitActivity>();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CircuitActivity_RefreshEndTime>(CallBack_RefreshEndTime);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CircuitActivity_RefreshChapter>(CallBack_RefreshCircuitChapter);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CircuitActivity_RefreshRotateReward>(CallBack_RefreshCircuitReward);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CircuitActivity_RefreshEndTime>(CallBack_RefreshEndTime);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CircuitActivity_RefreshChapter>(CallBack_RefreshCircuitChapter);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CircuitActivity_RefreshRotateReward>(CallBack_RefreshCircuitReward);
	}

	public override void RequestData()
	{
		base.RequestData();
		ctrl_CircuitActivity.RequestData();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CircuitActivityTitle", PrefabName);
	}

	private void CallBack_RefreshEndTime(DateTime endDate)
	{
		DateTime serverTime_dt = Misc.GetServerTime_dt();
		TimeSpan endTime = endDate - serverTime_dt;
		float num = (float)endTime.TotalSeconds;
		if (num > 0f)
		{
			GLMisc.SetText(label_endTime, GLMisc.ParseTimeStrDHM(endTime));
			DelayInvokeOnce(Math.Max(1f, num), (float pass, float delta) =>
			{
				TimeSpan timeSpan = TimeSpan.FromSeconds(pass);
				TimeSpan timeSpan2 = endTime - timeSpan;
				GLMisc.SetText(label_endTime, GLMisc.ParseTimeStrDHM(timeSpan2));
			}, () =>
			{
				GLMisc.SetText(label_endTime, "---");
			});
		}
		else
		{
			GLMisc.SetText(label_endTime, "---");
		}
	}

	private void CallBack_RefreshCircuitChapter(List<GameData_Circuit> dataList, List<int> states)
	{
		if (dataList == null || states == null)
		{
			return;
		}
		for (int i = 0; i < uINode_CircuitChapters.Length; i++)
		{
			if (i < dataList.Count && i < states.Count)
			{
				GLMisc.SetActive(uINode_CircuitChapters[i], in_enable: true);
				GameData_Circuit data = dataList.get_Item(i);
				uINode_CircuitChapters[i].RefreshData(dataList.get_Item(i), () =>
				{
					ctrl_CircuitActivity.RP_EnterCircuitChapter(data);
				});
				uINode_CircuitChapters[i].RefreshLock(states.get_Item(i));
			}
			else
			{
				GLMisc.SetActive(uINode_CircuitChapters[i], in_enable: false);
			}
		}
	}

	private void CallBack_RefreshCircuitReward(bool hasReward)
	{
		GLMisc.SetActive(uiObj_hasReward, hasReward);
		GLMisc.SetActive(uiObj_noReward, !hasReward);
		if (hasReward)
		{
			GLMisc.PlayAnimation(trans_rewardAnim, "UI_DungeonEntrance_AnchorBR_Sustain");
		}
	}

	public void CB_ClickRewardBtn()
	{
		ctrl_CircuitActivity.RP_OpenCircuitReward();
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_dex)
	{
	}

	protected override void callBack_Release_B(int in_dex)
	{
	}
}
