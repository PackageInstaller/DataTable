using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.Controller;

public class Ctrl_BountyEvent : UIController<BountyEventModel>
{
	private readonly string BOUNTY_EVENT_TODAY_NOT_TIPS = "BountyEventRollNotTips";

	public ProtoData_BountyEvent CurrentBountyEvent => Model.ProtoData_BountyEvent;

	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public void RequestData()
	{
		Model.Proto_BountyEvent_Info(() =>
		{
			FlushData_RefreshBountyEventList();
			FlushData_UpdateRefreshTimes();
			FlushData_UpdateChallengeTimes();
		});
	}

	public void RP_RollBountyEvent(int pos)
	{
		if (Model.GetBountyRefreshTimes() <= 0)
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_BountyEventText5"));
			return;
		}
		if (GLMisc.CheckTodayNotTip(BOUNTY_EVENT_TODAY_NOT_TIPS))
		{
			Model.Proto_BountyEvent_Roll(pos, () =>
			{
				FlushData_RefreshBountyEventList(pos);
				FlushData_UpdateRefreshTimes();
			});
			return;
		}
		CommonUI.ShowCommonTips(new CommonTips_Data
		{
			_title = GLMisc.StringText("UI_BountyEventText3"),
			_text = GLMisc.StringText("UI_BountyEventText4"),
			_sure = () =>
			{
				Model.Proto_BountyEvent_Roll(pos, () =>
				{
					FlushData_RefreshBountyEventList(pos);
					FlushData_UpdateRefreshTimes();
				});
			},
			isShowTodayNotips = true,
			isTodayNotTips = false,
			_todayNotTipsAction = (bool notTips) =>
			{
				if (notTips)
				{
					GLMisc.SetTodayNotTip(BOUNTY_EVENT_TODAY_NOT_TIPS);
				}
				else
				{
					GLMisc.ResetTodayNotTip(BOUNTY_EVENT_TODAY_NOT_TIPS);
				}
			}
		});
	}

	public void RP_ChallengeBountyEvent(ProtoData_BountyEvent bountyEvent)
	{
		GameData_WantedDungeon data = Singleton<DataHub>.Get().GetData<GameData_WantedDungeon>(bountyEvent.wantedId);
		if (data != null)
		{
			int bountyDailyChallengeTimes = Model.GetBountyDailyChallengeTimes();
			int bountySuitChallengeTimes = Model.GetBountySuitChallengeTimes();
			if (data.OutputType == 5 && bountySuitChallengeTimes <= 0)
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UI_BountyEventText7"));
				return;
			}
			if (data.OutputType != 5 && bountyDailyChallengeTimes <= 0)
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UI_BountyEventText8"));
				return;
			}
			Model.SetCurrentBountyEvent(bountyEvent);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DungeonEntrancePop });
			Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_RefreshBountyEvent>()?.Invoke(bountyEvent);
		}
	}

	private void FlushData_RefreshBountyEventList(int animPos = -1)
	{
		ProtoData_BountyEvent[] bountyEvents = Model.GetBountyEvents();
		int bountyDailyChallengeTimes = Model.GetBountyDailyChallengeTimes();
		int bountySuitChallengeTimes = Model.GetBountySuitChallengeTimes();
		Singleton<SignalManager>.Get()?.Find<Signal_Flush_BountyEvent_RefreshList>()?.Invoke(bountyEvents, bountyDailyChallengeTimes, bountySuitChallengeTimes, animPos);
	}

	private void FlushData_UpdateRefreshTimes()
	{
		int bountyRefreshTimes = Model.GetBountyRefreshTimes();
		int maxTimes = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_WANTED_ROLL_NUM);
		Singleton<SignalManager>.Get()?.Find<Signal_Flush_BountyEvent_UpdateRefreshTimes>()?.Invoke(bountyRefreshTimes, maxTimes);
	}

	private void FlushData_UpdateChallengeTimes()
	{
		int bountyDailyChallengeTimes = Model.GetBountyDailyChallengeTimes();
		int bountySuitChallengeTimes = Model.GetBountySuitChallengeTimes();
		List<int> list = GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_WANTED_POST_NUM).ParseIntFromStr_noCache();
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			num += list.get_Item(i);
		}
		Singleton<SignalManager>.Get()?.Find<Signal_Flush_BountyEvent_UpdateChallengeTimes>()?.Invoke(bountyDailyChallengeTimes + bountySuitChallengeTimes, num);
	}
}
