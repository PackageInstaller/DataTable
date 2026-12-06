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

public class UIPop_CircuitReward : UIBase
{
	public UILabel label_endTime;

	public UIGrid grid_rewards;

	public Transform trans_reward;

	private Ctrl_CircuitActivity ctrl_CircuitActivity;

	public override void Init()
	{
		base.Init();
		ctrl_CircuitActivity = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_CircuitActivity>();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CircuitReward_RefreshPanel>(CallBack_RefreshPanel);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CircuitActivity_RefreshEndTime>(CallBack_RefreshEndTime);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CircuitReward_RefreshPanel>(CallBack_RefreshPanel);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CircuitActivity_RefreshEndTime>(CallBack_RefreshEndTime);
	}

	private void CallBack_RefreshPanel(List<GameData_Circuit> circuits)
	{
		GLMisc.HideAllChild(grid_rewards.transform);
		for (int i = 0; i < circuits.Count; i++)
		{
			GameData_Circuit data = circuits.get_Item(i);
			bool flag = Singleton<ActivityManager>.Get().CheckCircuitChapterRewardGot(data.ID);
			bool flag2 = ((data.Type == 0) ? Singleton<ActivityManager>.Get().CheckCircuitChapterFinish(data.ID) : Singleton<ActivityManager>.Get().CheckCircuitChapterAllFinish(data.ActivityId));
			RewardState state = (flag ? RewardState.Got : ((!flag2) ? RewardState.NotReach : RewardState.CanGet));
			Transform transform = GLMisc.Clone(trans_reward, grid_rewards.transform, i.ToString());
			if (!(transform != null))
			{
				continue;
			}
			UINode_CircuitReward component = transform.GetComponent<UINode_CircuitReward>();
			if (component != null)
			{
				component.RefreshData(data, () =>
				{
					ctrl_CircuitActivity.RP_GetChapterReward(data.ID);
				});
				component.RefreshState(state);
			}
		}
		grid_rewards.Reposition();
	}

	private void CallBack_RefreshEndTime(DateTime endDate)
	{
		DateTime serverTime_dt = Misc.GetServerTime_dt();
		TimeSpan endTime = endDate - serverTime_dt;
		float num = (float)endTime.TotalSeconds;
		if (num > 0f)
		{
			GLMisc.SetText(label_endTime, GLMisc.StringText("UI_CircuitActivityText12", GLMisc.ParseTimeStrDHM(endTime)));
			DelayInvokeOnce(Math.Max(1f, num), (float pass, float delta) =>
			{
				TimeSpan timeSpan = TimeSpan.FromSeconds(pass);
				TimeSpan timeSpan2 = endTime - timeSpan;
				GLMisc.SetText(label_endTime, GLMisc.StringText("UI_CircuitActivityText12", GLMisc.ParseTimeStrDHM(timeSpan2)));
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

	public void CB_ClickOneKey()
	{
		ctrl_CircuitActivity.RP_OneKeyGetChapterReward();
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
