using System;
using System.Collections.Generic;
using System.Net;
using Framework.Helper;
using Framework.Network;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

namespace GameLogic.GameStates;

public static class LoginProcess
{
	public abstract class LoginAsset
	{
		public abstract string LoginText { get; }

		public abstract void Process();

		public abstract void Dispose();
	}

	public class StartLoginAsset : LoginAsset
	{
		private AccountInfo _info;

		private int _serverId;

		public override string LoginText => "StartLoginAsset";

		public StartLoginAsset(AccountInfo info, int serverId)
		{
			_info = info;
			_serverId = serverId;
		}

		public override void Process()
		{
			if (_info == null)
			{
				return;
			}
			if (!string.IsNullOrEmpty(MonoSingleton<VGMain>.Get().UIDOverride))
			{
				_info.extraParams = MonoSingleton<VGMain>.Get().UIDOverride;
			}
			Singleton<TaskManager>.Get().ListTaskNotOkComplete.Clear();
			string text = "android";
			string pushToken = MonoSingleton<VGMain>.Get().PushToken;
			string url = Proto_login.GetUrl(_info.channelId, _info.subChannelId, _info.platformUid, _info.language, _info.market, _info.deviceOS, _info.udid, pushToken, _serverId, RecoverFlag);
			Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_login proto, string errorOrText) =>
			{
				if (proto != null && proto.RESULT == 1)
				{
					UI_SpecialSupply.NeedShow = true;
					GLMisc.LoginInfo_save(_info.channelId, proto.PLATFORMUID, proto.TOKEN);
					VGMain.FromServerAccountInfoGlobal.FromServerPlatformUid = proto.PLATFORMUID;
					VGMain.FromServerAccountInfoGlobal.FromServerToken = proto.TOKEN;
					VGMain.FromServerAccountInfoGlobal.FromServerChannelList = proto.CHANNEL_LIST;
					SSReport.Login(proto.REPORT_ID);
					SSReport.SetUserOnceData();
					string sESSION_ID = proto.SESSION_ID;
					SessionVarify.SetSession(sESSION_ID);
					Singleton<PlayerManager>.Get().Master.SessionID = sESSION_ID;
					Singleton<PlayerManager>.Get().Master.UserID = proto.USER_ID;
					Singleton<PlayerManager>.Get().Master.ReportId = proto.REPORT_ID;
					GlobalConfig.SetStr(GlobalConfigKey.GLOBAL_CONFIG_WEB_URL, proto.WEB_URL);
					GlobalConfig.SetStr(GlobalConfigKey.GLOBAL_CONFIG_GACHA_BANNER_URL, proto.GACHA_BANNER_URL);
					string aCCESS_TOKEN_REGEN = proto.ACCESS_TOKEN_REGEN;
					SessionVarify.SetToken(aCCESS_TOKEN_REGEN);
					Singleton<PlayerManager>.Get().Master.NetToken = aCCESS_TOKEN_REGEN;
					if (MonoSingleton<ChannelSDKBridge>.Valid())
					{
						ChannelSDKBridge channelSDKBridge = MonoSingleton<ChannelSDKBridge>.Get();
						channelSDKBridge.SetCrashUserID(proto.USER_ID.ToString());
						channelSDKBridge._channelData = proto.PLATFORM_DATA;
						channelSDKBridge.onLoginSuccessCheck(proto.TOKEN);
						Dictionary<string, object> dic = new Dictionary<string, object>
						{
							{
								"distinctId",
								channelSDKBridge.CUData_GetDistinctId()
							},
							{ "channelData", proto.PLATFORM_DATA }
						};
						if (proto.STATUS != 0)
						{
							channelSDKBridge.Singular_SetUserID(proto.REPORT_ID, dic);
						}
						channelSDKBridge.Tp2UserLogin(1, proto.USER_ID.ToString(), proto.USER_ID.ToString());
						channelSDKBridge.Tp2GetReportData2();
					}
					_playerNewbieStatus = proto.STATUS;
					if (proto.STATUS == 0)
					{
						Singleton<PlayerDataCacheManager>.Get().Init();
					}
					LUSI localSI = MonoSingleton<VGMain>.Get().LocalSI;
					Singleton<PlayerDataCacheManager>.Get().Save(localSI);
					MonoSingleton<UIComponentPoolMgr>.Get().Init();
					GLMisc.Init();
					DataMisc.Init();
					Promote();
				}
				else
				{
					GLMisc.LoginInfo_clear();
					Singleton<SignalManager>.Get().Find<Signal_Login__Fail>()?.Invoke(proto.RESULT, errorOrText);
				}
				RecoverFlag = 0;
			}, _info.extraParams, Application.version, MonoSingleton<ChannelSDKBridge>.Get().CUData_GetId(), DeviceInfoUtils.GetDeviceInfo().ToString(), MonoSingleton<ChannelSDKBridge>.Get().CUData_GetDeviceId(), MonoSingleton<ChannelSDKBridge>.Get().GetGYId(), MonoSingleton<ChannelSDKBridge>.Get().GetChannelType(), MonoSingleton<ChannelSDKBridge>.Get().GetParentChannelType(), text, SSReport.ServerName);
		}

		public override void Dispose()
		{
			_info = null;
			_serverId = 0;
		}
	}

	public class CsvFromServerAsset : LoginAsset
	{
		public override string LoginText => "CsvFromServerAsset";

		public override void Process()
		{
			ClientCsvCacheSystem.Proto_RefreshServerCsv(() =>
			{
				Promote();
			}, fromLogin: true);
		}

		public override void Dispose()
		{
		}
	}

	public class GetAccountLoginAsset : LoginAsset
	{
		public override string LoginText => "GetAccountLoginAsset";

		public override void Process()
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
					try
					{
						master.CreateTimeStr = Misc.Timestamp2FormattedString(proto.DATA.created_at / 1000);
					}
					catch (Exception)
					{
					}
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
					MonoSingleton<ChannelSDKBridge>.Get().updateUserInfo_login((master.Sex == 1) ? "男" : "女", master.UserID.ToString(), master.Name, master.Level.ToString(), master.CreateTime, proto.CURRENT_TIME.ToString());
					Promote();
				}
				else
				{
					Singleton<SignalManager>.Get().Find<Signal_Login__Fail>()?.Invoke(proto.RESULT, errorOrText);
				}
			});
		}

		public override void Dispose()
		{
		}
	}

	public class MonthlyCardLoginAsset : LoginAsset
	{
		public override string LoginText => "MonthlyCardLoginAsset";

		public override void Process()
		{
			Singleton<SignRewardManager>.Get().Proto_GetMonthlyCardInfo(() =>
			{
				Promote();
			});
		}

		public override void Dispose()
		{
		}
	}

	public class SetDailySignLoginAsset : LoginAsset
	{
		public override string LoginText => "DailySignLoginAsset";

		public override void Process()
		{
			if (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.DailySign))
			{
				Singleton<SignRewardManager>.Get().Proto_RequestDailySign(() =>
				{
					Promote();
				});
			}
			else
			{
				Promote();
			}
		}

		public override void Dispose()
		{
		}
	}

	public class GetDailySignLoginAsset : LoginAsset
	{
		public override string LoginText => "DailySignLoginAsset";

		public override void Process()
		{
			Singleton<SignRewardManager>.Get().Proto_GetDailySignInfo(() =>
			{
				Promote();
			});
		}

		public override void Dispose()
		{
		}
	}

	public class RogueInfoAsset : LoginAsset
	{
		public override string LoginText => "RogueInfoAsset";

		public override void Process()
		{
			Singleton<RogueManager>.Get().InitRogue((bool success) =>
			{
				Promote();
			});
		}

		public override void Dispose()
		{
		}
	}

	public class AllPackageLoginAsset : LoginAsset
	{
		public override string LoginText => "AllPackageLoginAsset";

		public override void Process()
		{
			string url = Proto_Package_getAll.GetUrl();
			Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Package_getAll proto, string errorOrText) =>
			{
				if (proto != null && proto.RESULT == 1)
				{
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.ProtoPhrase_itemList(proto._ITEM_LIST);
					Promote();
				}
				else
				{
					Singleton<SignalManager>.Get().Find<Signal_Login__Fail>()?.Invoke(proto.RESULT, errorOrText);
				}
			});
		}

		public override void Dispose()
		{
		}
	}

	public class BuddyInfoLoginAsset : LoginAsset
	{
		public override string LoginText => "BuddyInfoLoginAsset";

		public override void Process()
		{
			string url = Proto_characterInfo.GetUrl();
			Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_characterInfo proto, string errorOrText) =>
			{
				if (proto != null && proto.RESULT == 1 && proto.DATA != null)
				{
					Singleton<PlayerManager>.Get().Master.BuddySubSystem.Refresh(proto.DATA._charaList, proto.DATA.curCharaId);
					Promote();
				}
				else
				{
					Singleton<SignalManager>.Get().Find<Signal_Login__Fail>()?.Invoke(proto.RESULT, errorOrText);
				}
			});
		}

		public override void Dispose()
		{
		}
	}

	public class TutorialLoginAsset : LoginAsset
	{
		public override string LoginText => "TutorialLoginAsset";

		public override void Process()
		{
			string url = Proto_Tutorial__getList.GetUrl();
			Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Tutorial__getList proto, string errorOrText) =>
			{
				if (proto != null && proto.RESULT == 1)
				{
					Singleton<TutorialManager>.Get().ProtoParse_tutorialList(proto._TUTORIAL_LIST);
					Promote();
				}
				else
				{
					Singleton<SignalManager>.Get().Find<Signal_Login__Fail>()?.Invoke(proto.RESULT, errorOrText);
				}
			});
		}

		public override void Dispose()
		{
		}
	}

	public class DungeonHistoryLoginAsset : LoginAsset
	{
		public override string LoginText => "DungeonHistoryLoginAsset";

		public override void Process()
		{
			string url = Proto_Dungeon_getDungeonHistory.GetUrl();
			Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Dungeon_getDungeonHistory proto, string errorOrText) =>
			{
				if (proto != null && proto.RESULT == 1)
				{
					if (proto.DATA != null)
					{
						Singleton<DungeonDataManager>.Get().ProtoPhrase_dungeonHistory(proto.DATA.list, proto.DATA.eclipse_level);
					}
					Promote();
				}
				else
				{
					Singleton<SignalManager>.Get().Find<Signal_Login__Fail>()?.Invoke(proto.RESULT, errorOrText);
				}
			});
		}

		public override void Dispose()
		{
		}
	}

	public class ChapterRewardLoginAsset : LoginAsset
	{
		public override string LoginText => "ChapterRewardLoginAsset";

		public override void Process()
		{
			string url = Proto_Dungeon_StageRewardInfo.GetUrl();
			Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Dungeon_StageRewardInfo proto, string errorOrText) =>
			{
				if (proto != null && proto.RESULT == 1)
				{
					Singleton<DungeonDataManager>.Get().ProtoPhrase_ChapterReward(proto.DATA.chapterList);
					Singleton<DungeonDataManager>.Get().ProtoPhrase_DailyBossLimit(proto.DATA.daily_limit_i);
					Promote();
				}
				else
				{
					Singleton<SignalManager>.Get().Find<Signal_Login__Fail>()?.Invoke(proto.RESULT, errorOrText);
				}
			});
		}

		public override void Dispose()
		{
		}
	}

	public class PayInfoLoginAsset : LoginAsset
	{
		public override string LoginText => "PayInfoLoginAsset";

		public override void Process()
		{
			string url = Proto_PayInfo.GetUrl();
			Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_PayInfo proto, string errorOrText) =>
			{
				if (proto != null && proto.RESULT == 1)
				{
					if (proto.DATA != null)
					{
						MasterPlayer master = Singleton<PlayerManager>.Get().Master;
						if (master != null)
						{
							master.FirstCharge = proto.DATA.first_reward == 1;
						}
					}
					Promote();
				}
				else
				{
					Singleton<SignalManager>.Get().Find<Signal_Login__Fail>()?.Invoke(proto.RESULT, errorOrText);
				}
			});
		}

		public override void Dispose()
		{
		}
	}

	public class TeamInfoLoginAsset : LoginAsset
	{
		public override string LoginText => "TeamInfoLoginAsset";

		public override void Process()
		{
			string url = Proto_Team_getAll.GetUrl();
			Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Team_getAll proto, string errorOrText) =>
			{
				if (proto != null && proto.RESULT == 1)
				{
					Singleton<PlayerManager>.Get().Master.TeamSubSystem.Init(proto.DATA.curTeamId, proto.DATA._list);
					Promote();
				}
				else
				{
					Singleton<SignalManager>.Get().Find<Signal_Login__Fail>()?.Invoke(proto.RESULT, errorOrText);
				}
			});
		}

		public override void Dispose()
		{
		}
	}

	public class FriendLoginAsset : LoginAsset
	{
		public override string LoginText => "FriendLoginAsset";

		public override void Process()
		{
			Singleton<FriendManager>.Get().Proto_Friend_getFriendList(in_fromLogin: true, () =>
			{
				Singleton<FriendManager>.Get().Proto_Friend_getBlackList(in_fromLogin: true, () =>
				{
					Singleton<FriendManager>.Get().Proto_Friend_getApplyList();
					Promote();
				});
			});
		}

		public override void Dispose()
		{
		}
	}

	public class SkinLoginAsset : LoginAsset
	{
		public override string LoginText => "SkinLoginAsset";

		public override void Process()
		{
			string url = Proto_Skin__getPool.GetUrl();
			Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Skin__getPool proto, string errorOrText) =>
			{
				if (proto != null && proto.RESULT == 1)
				{
					Promote();
				}
				else
				{
					Singleton<SignalManager>.Get().Find<Signal_Login__Fail>()?.Invoke(proto.RESULT, errorOrText);
				}
			});
		}

		public override void Dispose()
		{
		}
	}

	public class ShopItemLoginAsset : LoginAsset
	{
		public override string LoginText => "ShopItemLoginAsset";

		public override void Process()
		{
			string url = Proto_Shop_getAll.GetUrl();
			Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Shop_getAll proto, string errorOrText) =>
			{
				if (proto != null && proto.RESULT == 1)
				{
					MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Shop>().InitShopItemList(proto.DATA._historyList, proto.DATA.payInfo);
					MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityCharacterShop>().InitShopItemList(proto.DATA._historyList);
					MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityCharacterShopSup>().InitShopItemList(proto.DATA._historyList);
					Promote();
				}
				else
				{
					Singleton<SignalManager>.Get().Find<Signal_Login__Fail>()?.Invoke(proto.RESULT, errorOrText);
				}
			});
		}

		public override void Dispose()
		{
		}
	}

	public class FirstRechargeLoginAsset : LoginAsset
	{
		public override string LoginText => "FirstRechargeLoginAsset";

		public override void Process()
		{
			int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_SHOP_FIRST_RECHARGE_ID);
			string url = Proto_Shop_Recharge_getInfo.GetUrl();
			Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Shop_Recharge_getInfo proto, string errorOrText) =>
			{
				if (proto != null && proto.RESULT == 1)
				{
					MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Shop>().InitFirstRechargeRewardRecord(proto.DATA.days, proto.DATA.curRewardDay);
					Promote();
				}
				else
				{
					Singleton<SignalManager>.Get().Find<Signal_Login__Fail>()?.Invoke(proto.RESULT, errorOrText);
				}
			}, num);
		}

		public override void Dispose()
		{
		}
	}

	public class TaskLoginAsset : LoginAsset
	{
		public override string LoginText => "TaskLoginAsset";

		public override void Process()
		{
			string url = Proto_Task_getList.GetUrl();
			Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Task_getList proto, string errorOrText) =>
			{
				if (proto != null && proto.RESULT == 1 && proto.DATA._task != null)
				{
					Singleton<TaskManager>.Get().ProtoPhrase_TaskList(proto.DATA._task, proto.DATA.history);
					Promote();
				}
				else
				{
					Singleton<SignalManager>.Get().Find<Signal_Login__Fail>()?.Invoke(proto.RESULT, errorOrText);
				}
			});
		}

		public override void Dispose()
		{
		}
	}

	public class LoginDaysLoginAsset : LoginAsset
	{
		public override string LoginText => "LoginDaysLoginAsset";

		public override void Process()
		{
			Singleton<EveryDayTaskManager>.Get().Proto_getLoginDays(in_fromLogin: true, () =>
			{
				Promote();
			});
		}

		public override void Dispose()
		{
		}
	}

	public class BTLoginAsset : LoginAsset
	{
		public override string LoginText => "BTLoginAsset";

		public override void Process()
		{
			string url = Proto_Param_getAll.GetUrl();
			Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Param_getAll proto, string errorOrText) =>
			{
				if (proto != null && proto.RESULT == 1)
				{
					DataMisc.ProtoPhrase_ParamStr(proto.DATA);
					Singleton<SystemOpenManager>.Get().Init();
					Singleton<PlayerManager>.Get().Master.ShowGirlSystem.CheckAndAddShowGirl();
					Singleton<PlayerManager>.Get().Master.ShowGirlSystem.SetGirlShowScene();
					Singleton<ActivityCharacterManager>.Get().Init();
					Promote();
				}
				else
				{
					Singleton<SignalManager>.Get().Find<Signal_Login__Fail>()?.Invoke(proto.RESULT, errorOrText);
				}
			});
		}

		public override void Dispose()
		{
		}
	}

	public class GeneralCallLoginAsset : LoginAsset
	{
		public override string LoginText => "GeneralCallLoginAsset";

		public override void Process()
		{
			string url = Proto__GeneralCallServerAfterLoginAndCrossDay.GetUrl();
			Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto__GeneralCallServerAfterLoginAndCrossDay proto, string errorOrText) =>
			{
				if (proto != null && proto.RESULT == 1)
				{
					Promote();
				}
				else
				{
					Singleton<SignalManager>.Get().Find<Signal_Login__Fail>()?.Invoke(proto.RESULT, errorOrText);
				}
			});
		}

		public override void Dispose()
		{
		}
	}

	public class DispatchLoginAsset : LoginAsset
	{
		public override string LoginText => "GeneralCallLoginAsset";

		public override void Process()
		{
			if (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Dispatch))
			{
				Singleton<DispatchManager>.Get().Proto_RefreshAllDispatchEntrys(() =>
				{
					Promote();
				}, (Proto_Dispatch_getEntrys proto, string errorOrText) =>
				{
					Singleton<SignalManager>.Get().Find<Signal_Login__Fail>()?.Invoke(proto.RESULT, errorOrText);
				});
			}
			else
			{
				Promote();
			}
		}

		public override void Dispose()
		{
		}
	}

	public class MessageHistoryLoginAsset : LoginAsset
	{
		public override string LoginText => "GeneralCallLoginAsset";

		public override void Process()
		{
			if (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Message))
			{
				Singleton<ShortMessageManager>.Get().Proto_GetMessageHistory(() =>
				{
					Promote();
				}, (Proto_Message_historyList proto, string errorOrText) =>
				{
					Singleton<SignalManager>.Get().Find<Signal_Login__Fail>()?.Invoke(proto.RESULT, errorOrText);
				});
			}
			else
			{
				Promote();
			}
		}

		public override void Dispose()
		{
		}
	}

	public class MessageUnfinishLoginAsset : LoginAsset
	{
		public override string LoginText => "GeneralCallLoginAsset";

		public override void Process()
		{
			if (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Message))
			{
				Singleton<ShortMessageManager>.Get().Proto_GetUnfinishMessage(() =>
				{
					Promote();
				}, (Proto_Message_unfinishList proto, string errorOrText) =>
				{
					Singleton<SignalManager>.Get().Find<Signal_Login__Fail>()?.Invoke(proto.RESULT, errorOrText);
				});
			}
			else
			{
				Promote();
			}
		}

		public override void Dispose()
		{
		}
	}

	public class PayLoginAsset : LoginAsset
	{
		public override string LoginText => "PayLoginAsset";

		public override void Process()
		{
			Singleton<PayManager>.Get().InitPay();
			Singleton<PayManager>.Get().ReqProductInfo();
			Promote();
		}

		public override void Dispose()
		{
		}
	}

	public class ActivityLoginAsset : LoginAsset
	{
		public override string LoginText => "ActivityLoginAsset";

		public override void Process()
		{
			Singleton<ActivityManager>.Get().UpdateServerActivityInfo(() =>
			{
				Singleton<ActivityManager>.Get().UpdateCombinationActitity();
				Promote();
			}, (Proto_ActivityInfo proto, string errorOrText) =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Login__Fail>()?.Invoke(proto.RESULT, errorOrText);
			});
		}

		public override void Dispose()
		{
		}
	}

	public class PayResultFix : LoginAsset
	{
		public override string LoginText => "PayResultFix";

		public override void Process()
		{
			Singleton<PayManager>.Get().RequesetFixPayResult(null, null);
			Promote();
		}

		public override void Dispose()
		{
		}
	}

	public class FateLoginAsset : LoginAsset
	{
		public override string LoginText => "FateLoginAsset";

		public override void Process()
		{
			Singleton<PlayerManager>.Get().Master.FateSystem.Proto_GetFateInfo();
			Promote();
		}

		public override void Dispose()
		{
		}
	}

	public class ServerRedUpdateFix : LoginAsset
	{
		public override string LoginText => "ServerRedUpdateFix";

		public override void Process()
		{
			Singleton<RedManager>.Get().UpdateServerRed(() =>
			{
				Promote();
			});
		}

		public override void Dispose()
		{
		}
	}

	public static int RecoverFlag = 0;

	private static List<LoginAsset> _listAssets = new List<LoginAsset>();

	private static int _prog = -1;

	private static bool _started;

	private static bool _login;

	private static int _playerNewbieStatus = 2;

	public static int PlayerStatus => _playerNewbieStatus;

	public static void Reset()
	{
		_started = false;
		_login = false;
		_prog = -1;
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Login__Success>(Callback_LoginSuccess);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Login__Fail>(Callback_LoginFail);
	}

	public static void Start(AccountInfo info, int serverId)
	{
		if (!_started)
		{
			Singleton<SignalManager>.Get().Subscribe<Signal_Login__Success>(Callback_LoginSuccess);
			Singleton<SignalManager>.Get().Subscribe<Signal_Login__Fail>(Callback_LoginFail);
			Singleton<SignRewardManager>.Get().Init();
			_started = true;
			_listAssets.Clear();
			_listAssets.Add(new StartLoginAsset(info, serverId));
			_listAssets.Add(new CsvFromServerAsset());
			_listAssets.Add(new PayLoginAsset());
			_listAssets.Add(new GeneralCallLoginAsset());
			_listAssets.Add(new GetAccountLoginAsset());
			_listAssets.Add(new DungeonHistoryLoginAsset());
			_listAssets.Add(new ChapterRewardLoginAsset());
			_listAssets.Add(new MonthlyCardLoginAsset());
			_listAssets.Add(new AllPackageLoginAsset());
			_listAssets.Add(new BuddyInfoLoginAsset());
			_listAssets.Add(new TutorialLoginAsset());
			_listAssets.Add(new TeamInfoLoginAsset());
			_listAssets.Add(new FriendLoginAsset());
			_listAssets.Add(new SkinLoginAsset());
			_listAssets.Add(new ShopItemLoginAsset());
			_listAssets.Add(new FirstRechargeLoginAsset());
			_listAssets.Add(new TaskLoginAsset());
			_listAssets.Add(new LoginDaysLoginAsset());
			_listAssets.Add(new BTLoginAsset());
			_listAssets.Add(new SetDailySignLoginAsset());
			_listAssets.Add(new GetDailySignLoginAsset());
			_listAssets.Add(new RogueInfoAsset());
			_listAssets.Add(new DispatchLoginAsset());
			_listAssets.Add(new MessageHistoryLoginAsset());
			_listAssets.Add(new MessageUnfinishLoginAsset());
			_listAssets.Add(new ActivityLoginAsset());
			_listAssets.Add(new ServerRedUpdateFix());
			_listAssets.Add(new FateLoginAsset());
			_listAssets.Add(new PayResultFix());
			Singleton<SignalManager>.Get().Find<Signal_Login__LoadDataStart>()?.Invoke(_listAssets.Count);
			Promote();
		}
	}

	public static void TryCreateGateConnect(float delay)
	{
		GameTimer.Clear(GameTimer.TIMER_GATE, ignoreAction: true);
		GameTimer.Create(GameTimer.TIMER_GATE, delay, null, Proto_LoginGateServer);
	}

	private static void Proto_LoginGateServer()
	{
		if (TitleMainMgr.longConnectIp.IsNullOrEmpty())
		{
			Debug.LogError("no gate address");
			return;
		}
		string ipAddr = TitleMainMgr.longConnectIp;
		int port = TitleMainMgr.longConnectPort;
		int lineNo = 0;
		IPAddress[] hostAddresses = Dns.GetHostAddresses(ipAddr);
		if (hostAddresses.Length != 0)
		{
			ipAddr = hostAddresses[0].ToString();
		}
		Player master = Singleton<PlayerManager>.Get().Master;
		if (master != null)
		{
			master.LineNumber = lineNo;
		}
		Singleton<GameOnlineManager>.Get().ConnectSocket(SocketType.Gate, ipAddr, port, (NetworkConnectResult result) =>
		{
			if (result == NetworkConnectResult.Failed)
			{
				Debug.LogError("Connect gate server failed: " + ipAddr + "|" + port + "|" + lineNo);
			}
			else
			{
				Singleton<MessageManager>.Get().Init();
			}
		});
	}

	private static void Callback_LoginSuccess()
	{
	}

	private static void Callback_LoginFail(int result, string reason)
	{
		Debug.LogError("Login Error :" + reason);
		Singleton<GameOnlineManager>.Get().Reset();
		Reset();
		if (result != -1002 && result != -1006 && result != -1007 && result != -15900 && result != -15920 && result != -15930 && result != -15940 && result != 10401 && result != 10402)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Name_FloatText.LoginError4,
				string.Empty
			});
		}
	}

	private static void Promote()
	{
		if (_listAssets != null && _listAssets.Count > 0)
		{
			_prog++;
			int prog = _prog;
			if (prog < _listAssets.Count && _listAssets.get_Item(prog) != null)
			{
				string loginText = _listAssets.get_Item(prog).LoginText;
				Singleton<SignalManager>.Get().Find<Signal_Login__LoadDataUpdate>()?.Invoke(prog, _listAssets.Count, loginText);
				_listAssets.get_Item(prog).Process();
				SSReport.New_login(prog + 1);
				return;
			}
			Singleton<SignalManager>.Get().Find<Signal_Login__LoadDataComplete>()?.Invoke();
			_login = true;
			Singleton<SignalManager>.Get().Find<Signal_Login__LoginEnd>()?.Invoke();
			Singleton<SignalManager>.Get().Find<Signal_Login__Success>()?.Invoke();
			Release();
			TryCreateGateConnect(0f);
			Singleton<ExploreManager>.Get().Init();
			SSReport.MarkFirstAfterInstall();
		}
		else if (!_login)
		{
			Singleton<SignalManager>.Get().Find<Signal_Login__Fail>()?.Invoke(-1, string.Empty);
		}
	}

	private static void Release()
	{
		_prog = -1;
		if (_listAssets == null)
		{
			return;
		}
		for (int i = 0; i < _listAssets.Count; i++)
		{
			if (_listAssets.get_Item(i) != null)
			{
				_listAssets.get_Item(i).Dispose();
			}
		}
		_listAssets.Clear();
	}
}
