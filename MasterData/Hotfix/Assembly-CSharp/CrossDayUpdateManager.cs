using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;

public class CrossDayUpdateManager : IDisposable
{
	private long _nextUpdateTimeStamp;

	private CrossDayUpdateManager()
	{
	}

	public void Dispose()
	{
	}

	public void UpdateTime(long in_srvTimeStampMs)
	{
		if (in_srvTimeStampMs <= 0 || !GLMisc.InCity())
		{
			return;
		}
		if (_nextUpdateTimeStamp == 0L)
		{
			DateTime dateTime = Misc.Timestamp2DateTime(in_srvTimeStampMs / 1000);
			int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ALL_DAY_REFRESH_TIME);
			int num2 = 1;
			int num3 = 0;
			int num4 = 0;
			if (dateTime.Hour == num)
			{
				num3 = 24;
				num4 = -1 * dateTime.Minute;
			}
			else
			{
				num3 = num - dateTime.Hour;
				if (num3 < 0)
				{
					num3 += 24;
				}
				num4 = -1 * dateTime.Minute;
			}
			num4 += GLMisc.GetUnityRandom(num2, num2 + 2);
			int num5 = (num3 * 60 + num4) * 60;
			_nextUpdateTimeStamp = Misc.GetServerTime_tsMs() + num5 * 1000;
		}
		else if (in_srvTimeStampMs > _nextUpdateTimeStamp)
		{
			_nextUpdateTimeStamp = 0L;
			doRefreshUpdate();
		}
	}

	private void doRefreshUpdate()
	{
		proto__GeneralCallServerAfterLoginAndCrossDay();
		Singleton<SignalManager>.Get().Find<Signal_ActivityCrossDay_RefreskData>()?.Invoke();
	}

	private void proto__GeneralCallServerAfterLoginAndCrossDay()
	{
		string url = Proto__GeneralCallServerAfterLoginAndCrossDay.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto__GeneralCallServerAfterLoginAndCrossDay proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				proto_characterInfo();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	private void proto_characterInfo()
	{
		string url = Proto_characterInfo.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_characterInfo proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				Singleton<PlayerManager>.Get().Master.BuddySubSystem.Refresh(proto.DATA._charaList, proto.DATA.curCharaId);
				proto_ActivityInfo();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	private void proto_ActivityInfo()
	{
		Singleton<ActivityManager>.Get().UpdateServerActivityInfo(proto_Dispatch_getEntrys, (Proto_ActivityInfo proto, string errorOrText) =>
		{
			Debug.LogError("Response error: " + errorOrText);
		});
	}

	private void proto_Dispatch_getEntrys()
	{
		if (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Dispatch))
		{
			Singleton<DispatchManager>.Get().Proto_RefreshAllDispatchEntrys(proto_Player_getDailySign, (Proto_Dispatch_getEntrys proto, string errorOrText) =>
			{
				Debug.LogError("Response error: " + errorOrText);
			});
		}
		else
		{
			proto_Player_getDailySign();
		}
	}

	private void proto_Player_getDailySign()
	{
		Singleton<SignRewardManager>.Get().Proto_GetDailySignInfo(proto_Task_getList);
	}

	private void proto_Task_getList()
	{
		Singleton<TaskManager>.Get().RefreshTaskData(proto_Message_unfinishList);
	}

	private void proto_Message_unfinishList()
	{
		if (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Message))
		{
			Singleton<ShortMessageManager>.Get().Proto_GetUnfinishMessage(() =>
			{
				Singleton<HoldUpManager>.Get().proto_HoldUp_getList(isOpenAppearPanel: false, proto_Shop_getAll);
			}, (Proto_Message_unfinishList proto, string errorOrText) =>
			{
				Debug.LogError("Response error: " + errorOrText);
			});
		}
		else
		{
			Singleton<HoldUpManager>.Get().proto_HoldUp_getList(isOpenAppearPanel: false, proto_Shop_getAll);
		}
	}

	private void proto_Shop_getAll()
	{
		string url = Proto_Shop_getAll.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Shop_getAll proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null && MonoSingleton<UIControllerMgr>.Valid())
			{
				Ctrl_Shop controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Shop>();
				if (controller != null)
				{
					controller.InitShopItemList(proto.DATA._historyList, proto.DATA.payInfo);
				}
				Ctrl_ActivityCharacterShop controller2 = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityCharacterShop>();
				if (controller2 != null)
				{
					controller2.InitShopItemList(proto.DATA._historyList);
				}
				Ctrl_ActivityCharacterShopSup controller3 = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityCharacterShopSup>();
				if (controller3 != null)
				{
					controller3.InitShopItemList(proto.DATA._historyList);
				}
				proto_Shop_getMonthCardInfo();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	private void proto_Shop_getMonthCardInfo()
	{
		Singleton<SignRewardManager>.Get().Proto_GetMonthlyCardInfo(() =>
		{
			proto_Player_getSelfInfo(() =>
			{
				Singleton<ExploreManager>.Get().Init();
				Proto_GetFirstRechargeReward(() =>
				{
					Proto_GetSurveyInfo(() =>
					{
						Proto_GetSupplyInfo();
					});
				});
			});
		});
	}

	private void proto_Player_getSelfInfo(Action finish = null)
	{
		string url = Proto_Player_getSelfInfo.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Player_getSelfInfo proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				MasterPlayer master = Singleton<PlayerManager>.Get().Master;
				master.Name = proto.DATA.name;
				master.Sex = proto.DATA.sex;
				master.CreateTime = proto.DATA.created_at;
				master.Sign = proto.DATA.phrase;
				master.Level = proto.DATA.level;
				master.UpdatePlayerExp(proto.DATA.exp, 0);
				master.Portrait_headId = proto.DATA.portrait_0;
				master.Portrait_boxId = proto.DATA.portrait_1;
				master.Cover = proto.DATA.cover;
				master.Code = proto.DATA.code;
				master.UpdateShowBuddy(proto.DATA.shows);
				master.PackageSubSystem.UpdatePortraitState(proto.DATA.closet);
				master.ShowGirlSystem.Refresh(proto.DATA.showcase);
				master.NameUpdateAt = proto.DATA.name_update_at;
				Singleton<GuideBookManager>.Get().UpdateGuideBookGettedIdList(proto.DATA.guides);
				finish?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	private void Proto_GetFirstRechargeReward(Action finish = null)
	{
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_SHOP_FIRST_RECHARGE_ID);
		string url = Proto_Shop_Recharge_getInfo.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Shop_Recharge_getInfo proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Shop>().InitFirstRechargeRewardRecord(proto.DATA.days, proto.DATA.curRewardDay);
				Singleton<SignalManager>.Get().Find<Signal_Flush_FirstRecharge_RefreshRewardState>()?.Invoke();
				finish?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, num);
	}

	private void Proto_GetSurveyInfo(Action finish = null)
	{
		Singleton<SignRewardManager>.Get().Proto_GetSurveyInfo(() =>
		{
			bool isSurvey = Singleton<SignRewardManager>.Get().IsSurvey;
			Singleton<SignalManager>.Get().Find<Signal_Flush_Main_SurveyState>()?.Invoke(isSurvey);
			finish?.Invoke();
		});
	}

	private void Proto_GetSupplyInfo(Action finish = null)
	{
		Singleton<SignRewardManager>.Get().Proto_GetSupplyInfo(() =>
		{
			bool isSupply = Singleton<SignRewardManager>.Get().IsSupply;
			Singleton<SignalManager>.Get().Find<Signal_Flush_Main_SupplyState>()?.Invoke(isSupply);
			finish?.Invoke();
		});
	}
}
