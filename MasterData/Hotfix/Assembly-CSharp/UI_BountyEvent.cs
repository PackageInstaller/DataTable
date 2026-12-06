using System;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;

public class UI_BountyEvent : UIBase
{
	public UILabel label_time;

	public UILabel label_challengeTimes;

	public UILabel label_refreshTimes;

	public UINode_BountyEvent[] uINode_BountyEvents = new UINode_BountyEvent[6];

	public UIInst_TRStamia uIInst_TRStamia;

	private Ctrl_BountyEvent ctrl_BountyEvent;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_BountyEvent_RefreshList>(CallBack_RefreshBountyEventList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_BountyEvent_UpdateRefreshTimes>(CallBack_RefreshRefreshTimes);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_BountyEvent_UpdateChallengeTimes>(CallBack_RefreshChallengeTimes);
		ctrl_BountyEvent = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_BountyEvent>();
		uIInst_TRStamia.Init();
		RefreshTime();
		for (int i = 0; i < uINode_BountyEvents.Length; i++)
		{
			uINode_BountyEvents[i].ShowContent(show: false);
		}
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_BountyEvent_RefreshList>(CallBack_RefreshBountyEventList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_BountyEvent_UpdateRefreshTimes>(CallBack_RefreshRefreshTimes);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_BountyEvent_UpdateChallengeTimes>(CallBack_RefreshChallengeTimes);
	}

	public override void RequestData()
	{
		base.RequestData();
		ctrl_BountyEvent.RequestData();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke(GLMisc.StringText("UI_BountyEvent_Title"), PrefabName);
	}

	public void CallBack_RefreshBountyEventList(ProtoData_BountyEvent[] bountyEvents, int dailyTimes, int suitTimes, int animPos)
	{
		for (int i = 0; i < uINode_BountyEvents.Length; i++)
		{
			uINode_BountyEvents[i].ShowContent(show: false);
		}
		for (int j = 0; j < uINode_BountyEvents.Length; j++)
		{
			int pos = j;
			ProtoData_BountyEvent data = GetBountyEvent(pos, bountyEvents);
			if (data == null)
			{
				continue;
			}
			UINode_BountyEvent item = uINode_BountyEvents[j];
			GameData_WantedDungeon data2 = Singleton<DataHub>.Get().GetData<GameData_WantedDungeon>(data.wantedId);
			if (data2 == null)
			{
				break;
			}
			bool flag = false;
			flag = ((data2.OutputType != 5) ? (dailyTimes <= 0) : (suitTimes <= 0));
			item.Init(data, () =>
			{
				ctrl_BountyEvent.RP_ChallengeBountyEvent(data);
			}, () =>
			{
				ctrl_BountyEvent.RP_RollBountyEvent(pos);
			});
			item.RefreshLock(flag);
			if (animPos == -1)
			{
				float num = 0.05f * (float)j;
				DelayInvoke(num, () =>
				{
					item.PlayAnim();
					item.ShowContent(show: true);
				});
				DelayInvoke(num + 0.1f, () =>
				{
					item.PlayLoopAnim();
				});
			}
			else if (animPos == j)
			{
				item.PlayAnim();
				item.ShowContent(show: true);
			}
			else
			{
				item.ShowContent(show: true);
			}
		}
	}

	public void CallBack_RefreshRefreshTimes(int times, int maxTimes)
	{
		GLMisc.SetText(label_refreshTimes, $"{times}/{maxTimes}");
	}

	public void CallBack_RefreshChallengeTimes(int times, int maxTimes)
	{
		if (times <= 0)
		{
			GLMisc.SetText(label_challengeTimes, $"{CommonColor.WRed(times)}/{maxTimes}");
		}
		else
		{
			GLMisc.SetText(label_challengeTimes, $"{times}/{maxTimes}");
		}
	}

	public void RefreshTime()
	{
		TimeSpan refreshTime = Misc.GetNextDayZero() - Misc.GetServerTime_dt();
		DelayInvokeOnce(Math.Max(1f, (float)refreshTime.TotalSeconds), (float pass, float delta) =>
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds(pass);
			string text = (refreshTime - timeSpan).ToString("hh\\：mm\\：ss");
			GLMisc.SetText(label_time, text);
		}, () =>
		{
			RefreshTime();
		});
	}

	public void CB_ClickGotoShop()
	{
		HelperGotoUI.Go(3 + ";2;3");
	}

	private ProtoData_BountyEvent GetBountyEvent(int pos, ProtoData_BountyEvent[] bountyEvents)
	{
		if (bountyEvents != null)
		{
			for (int i = 0; i < bountyEvents.Length; i++)
			{
				if (bountyEvents[i].pos == pos)
				{
					return bountyEvents[i];
				}
			}
		}
		return null;
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}
}
