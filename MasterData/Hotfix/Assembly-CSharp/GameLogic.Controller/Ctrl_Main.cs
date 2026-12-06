using System;
using System.Collections.Generic;
using System.Text;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.Controller;

public class Ctrl_Main : UIController<MainModel>
{
	private StringBuilder _sb;

	private bool _limit = true;

	private bool _open;

	private int _day;

	private int _hour;

	private int _minute;

	private int _second;

	public void Update()
	{
		MasterPlayer master = Singleton<PlayerManager>.Get().Master;
		Singleton<SignalManager>.Get().Find<Signal_Flush_Main_UpdateStaminaTime>()?.Invoke(master.StaminiaAddTime);
		if (Model.CurrentActivity == null)
		{
			return;
		}
		bool flag = true;
		long serverTime_tsSec = Misc.GetServerTime_tsSec();
		long num = 0L;
		bool flag2 = false;
		if (serverTime_tsSec < Model.CurrentActivity.StartTimestamp)
		{
			flag = false;
			flag2 = true;
			num = Model.CurrentActivity.StartTimestamp - serverTime_tsSec;
		}
		else if (serverTime_tsSec < Model.CurrentActivity.EndTimestamp)
		{
			flag = true;
			flag2 = true;
			num = Model.CurrentActivity.EndTimestamp - serverTime_tsSec;
		}
		TimeSpan timeSpan = TimeSpan.FromSeconds(num);
		int days = timeSpan.Days;
		int hours = timeSpan.Hours;
		int minutes = timeSpan.Minutes;
		int seconds = timeSpan.Seconds;
		if (flag && days > 0)
		{
			if (_open != flag || _day != days)
			{
				_open = flag;
				_day = days;
				Singleton<SignalManager>.Get().Find<Signal_Flush_Main_CharacterActivityTime>()?.Invoke(limit: false, open: true, 0, 0, 0, 0);
			}
		}
		else if (_limit != flag2 || _open != flag || _day != days || _hour != hours || _minute != minutes || _second != seconds)
		{
			_limit = flag2;
			_open = flag;
			_day = days;
			_hour = hours;
			_minute = minutes;
			_second = seconds;
			Singleton<SignalManager>.Get().Find<Signal_Flush_Main_CharacterActivityTime>()?.Invoke(_limit, _open, _day, _hour, _minute, _second);
		}
	}

	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Player__MasterDataChangeStamina>(CalBack_RefreshStamina);
		Singleton<SignalManager>.Get().Subscribe<Signal_Player__MasterDataChangeGold>(CalBack_RefreshGold);
		Singleton<SignalManager>.Get().Subscribe<Signal_Player__MasterDataChangeGem>(CalBack_RefreshGem);
		Singleton<SignalManager>.Get().Subscribe<Signal_Player__MasterDataChangeLevel>(CallBack_RefreshLevel);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI_PlayShowGirl>(CallBack_PlayShowGirl);
		Singleton<SignalManager>.Get().Subscribe<Signal_PlayerInfo_RenameSuccess>(CallBack_RefreshName);
		Singleton<SignalManager>.Get().Subscribe<Signal_Chat__TimFromPublic>(CallBack_ChatFromWorld);
		Singleton<SignalManager>.Get().Subscribe<Signal_Chat__TimFromPrivate>(CallBack_ChatFromFriend);
		Singleton<SignalManager>.Get().Subscribe<Signal_Abysss_RefreshMainOpenTime>(CallBack_RefreshAbyssOpenTime);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_HoldUp_TaskAppear>(CallBack_HoldUpTaskAppear);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Passport_RewardRed>(CallBack_PassportRed);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActivityCharacter_Activate>(CallBack_RefreshActivityCharacter);
		Singleton<SignalManager>.Get().Subscribe<Signal_Shop__RefreshInfoAfterBuy>(CallBack_RefreshFirstRecharge);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_RotationActivity_RewardCanGetRed>(CallBack_RefreshRotationActivity);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_UI_Main_ActivityCharacter>(CallBack_RefreshActivityCharacterRed);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CharacterSign_RefreshStageState>(CallBack_RefreshCharacterSign);
		_sb = new StringBuilder(100);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Player__MasterDataChangeStamina>(CalBack_RefreshStamina);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Player__MasterDataChangeGold>(CalBack_RefreshGold);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Player__MasterDataChangeGem>(CalBack_RefreshGem);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Player__MasterDataChangeLevel>(CallBack_RefreshLevel);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI_PlayShowGirl>(CallBack_PlayShowGirl);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_PlayerInfo_RenameSuccess>(CallBack_RefreshName);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Chat__TimFromPublic>(CallBack_ChatFromWorld);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Chat__TimFromPrivate>(CallBack_ChatFromFriend);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Abysss_RefreshMainOpenTime>(CallBack_RefreshAbyssOpenTime);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_HoldUp_TaskAppear>(CallBack_HoldUpTaskAppear);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Passport_RewardRed>(CallBack_PassportRed);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActivityCharacter_Activate>(CallBack_RefreshActivityCharacter);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Shop__RefreshInfoAfterBuy>(CallBack_RefreshFirstRecharge);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_RotationActivity_RewardCanGetRed>(CallBack_RefreshRotationActivity);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_UI_Main_ActivityCharacter>(CallBack_RefreshActivityCharacterRed);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CharacterSign_RefreshStageState>(CallBack_RefreshCharacterSign);
		_sb.Clear();
		_sb = null;
	}

	public void RP_RefreshUIData()
	{
		Model.InitActivityPool();
		FlushData_SetPlayerInfo();
		FlushData_SetResource();
		FlushData_AbyssOpenTime();
		FlushData_PassportOpen();
		FlushData_HoldUp();
		FlushData_DungeonDrop();
		FlushData_DungeonExtraDrop();
		FlushData_ActiveCharacterActivity();
		FlushData_RefreshFirstRecharge();
		FlushData_RefreshRotationActivity();
		FlushData_RefreshCharacterSign();
		FlushData_RefreshSurveyState();
		FlushData_RefreshSupplyState();
		FlushData_RefreshAbyssRank();
		CallBack_SetToolBarTip(enable: false);
		CallBack_RefreshActivityCharacterRed();
	}

	public void RP_OpenUIChat()
	{
		Singleton<ChatManager>.Get().OpenChatMainPanel();
	}

	public void RP_OpenGM()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_GM });
	}

	public void RP_OpenTeam()
	{
		Singleton<DataModelManager>.Get().GetModel<TeamModel>().InitData(0, EnumDungeonType.Main);
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Team });
	}

	public void RP_GotoCharacterMain()
	{
		Singleton<DataModelManager>.Get().GetModel<GrowupModel>().Current = 0;
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_GrowUp });
	}

	public void RP_OpenMainMenu()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_Menu_CN });
	}

	public void RP_GotoCharacterActivity()
	{
		if (Model.CurrentActivity == null)
		{
			CommonUI.ShowFloatText(Localization.Get("UI_Activity_NotOpen"));
		}
		else if (Model.CurrentActivity.csvData.subType == 1001)
		{
			Singleton<ActivityCharacterManager>.Get().GotoActivityMain(Model.CurrentActivity.csvData.ID);
		}
		else if (Model.CurrentActivity.csvData.subType == 1002)
		{
			Singleton<ActivityCharacterManager>.Get().GotoActivityMainSup(Model.CurrentActivity.csvData.ID);
		}
		else
		{
			CommonUI.ShowFloatText(Localization.Get("UI_Activity_NoExist"));
		}
	}

	public void RP_SwitchNextActivity()
	{
		Model.SwitchNextActivity();
		FlushData_ActiveCharacterActivity();
		CallBack_RefreshActivityCharacterRed();
	}

	private void CallBack_SetToolBarTip(bool enable)
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_MainMenu_SetToolBarTip>()?.Invoke(enable);
	}

	private void CalBack_RefreshStamina(int current, int max)
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Main_UpdateStamina>()?.Invoke(current, max);
	}

	private void CalBack_RefreshGold(int gold)
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Main_UpdateGold>()?.Invoke(gold);
	}

	private void CalBack_RefreshGem(int gem)
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Main_UpdateGem>()?.Invoke(gem);
	}

	private void CallBack_PlayShowGirl(string name, Character character, string context, ShowScene scene)
	{
		if (MonoSingleton<SceneImageMgr>.Valid() && MonoSingleton<SceneImageMgr>.Get().CurrentSchema != null && MonoSingleton<SceneImageMgr>.Get().CurrentSchema.IsContains(scene))
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_MainMenu_SetDialog>()?.Invoke(!string.IsNullOrEmpty(context), name, context, scene);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_MainMenu_SetDialog>()?.Invoke(enable: false, name, context, scene);
		}
	}

	private void CallBack_RefreshName()
	{
		MasterPlayer master = Singleton<PlayerManager>.Get().Master;
		Singleton<SignalManager>.Get().Find<Signal_Flush_MainMenu_SetPlayerName>()?.Invoke(master.Name);
	}

	private void CallBack_RefreshLevel()
	{
		MasterPlayer master = Singleton<PlayerManager>.Get().Master;
		GameData_GamePlayer data = Singleton<DataHub>.Get().GetData<GameData_GamePlayer>(master.Level);
		if (data != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_MainMenu_SetPlayerLevel>()?.Invoke(master.Level, master.Exp, data.needExp);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_MainMenu_SetPlayerLevel>()?.Invoke(master.Level, master.Exp, 0);
		}
	}

	private void CallBack_ChatFromWorld(string userId, string message, ulong messageTime)
	{
		_sb.Append(Localization.Get("UIComponent_chat_world"));
		_sb.Append("：");
		_sb.Append(MonoSingleton<VGMain>.Get().CheckAndReplaceBlackWords(message));
		Singleton<SignalManager>.Get().Find<Signal_Flush_Main_UpdateChat>()?.Invoke(_sb.ToString());
	}

	private void CallBack_ChatFromFriend(string userId, string message, ulong messageTime)
	{
		_sb.Append(Localization.Get("UI_Friend"));
		_sb.Append("：");
		_sb.Append(MonoSingleton<VGMain>.Get().CheckAndReplaceBlackWords(message));
		Singleton<SignalManager>.Get().Find<Signal_Flush_Main_UpdateChat>()?.Invoke(_sb.ToString());
	}

	private void CallBack_RefreshAbyssOpenTime()
	{
		FlushData_AbyssOpenTime();
		Singleton<RedManager>.Get().UpdateAbyssBounsRewardRed();
		Singleton<SignalManager>.Get().Find<RedUpdate_Abyss_RewardRed>()?.Invoke();
		Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Challenge>()?.Invoke();
	}

	private void CallBack_HoldUpTaskAppear()
	{
		FlushData_HoldUp();
	}

	private void CallBack_PassportRed()
	{
		FlushData_PassportOpen();
	}

	private void CallBack_RefreshActivityCharacter(CommonActivityData activity, bool active)
	{
		if (activity != null)
		{
			if (active)
			{
				Model.AddActivity(activity);
			}
			else
			{
				Model.RemoveActivity(activity);
			}
			FlushData_ActiveCharacterActivity();
		}
	}

	private void CallBack_RefreshActivityCharacterRed()
	{
		bool red = false;
		if (Model.CurrentActivity != null && Model.CurrentActivity.IsOpen)
		{
			if (Model.CurrentActivity.csvData.subType == 1001)
			{
				red = Singleton<RedManager>.Get().CheckActivityCharacterCoinRed() || Singleton<RedManager>.Get().CheckActivityCharacterTaskRed() || Singleton<RedManager>.Get().CheckAllActivityDungeonRewardRed(0) || Singleton<RedManager>.Get().CheckAllActivityDungeonRewardRed(1);
			}
			else if (Model.CurrentActivity.csvData.subType == 1002)
			{
				red = Singleton<RedManager>.Get().CheckActivityCharacterSupCoinRed() || Singleton<RedManager>.Get().CheckActivityCharacterDailyTaskRed() || Singleton<RedManager>.Get().CheckActivityCharacterAchievementAllRed() || Singleton<RedManager>.Get().CheckAllActivityDungeonSupRewardRed(0) || Singleton<RedManager>.Get().CheckAllActivityDungeonSupRewardRed(1);
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_Main_CharacterActivity>()?.Invoke(red);
	}

	private void CallBack_RefreshFirstRecharge()
	{
		FlushData_RefreshFirstRecharge();
	}

	private void CallBack_RefreshRotationActivity()
	{
		FlushData_RefreshRotationActivity();
	}

	private void CallBack_RefreshCharacterSign(int totoal, List<int> listGot)
	{
		FlushData_RefreshCharacterSign();
	}

	private void FlushData_SetPlayerInfo()
	{
		MasterPlayer master = Singleton<PlayerManager>.Get().Master;
		GameData_GamePlayer data = Singleton<DataHub>.Get().GetData<GameData_GamePlayer>(master.Level);
		if (data != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_MainMenu_SetPlayerName>()?.Invoke(master.Name);
			Singleton<SignalManager>.Get().Find<Signal_Flush_MainMenu_SetPlayerLevel>()?.Invoke(master.Level, master.Exp, data.needExp);
			Singleton<SignalManager>.Get().Find<Signal_Flush_MainMenu_SetPlayerHead>()?.Invoke(master.Portrait_headId);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_MainMenu_SetPlayerName>()?.Invoke(master.Name);
			Singleton<SignalManager>.Get().Find<Signal_Flush_MainMenu_SetPlayerLevel>()?.Invoke(master.Level, master.Exp, 0);
			Singleton<SignalManager>.Get().Find<Signal_Flush_MainMenu_SetPlayerHead>()?.Invoke(master.Portrait_headId);
		}
		master.CheckPlayerPortraitExpire();
	}

	private void FlushData_SetResource()
	{
		MasterPlayer master = Singleton<PlayerManager>.Get().Master;
		Singleton<SignalManager>.Get().Find<Signal_Flush_MainMenu_SetResource>()?.Invoke(master.Stamina, master.MaxStaminia, master.Gold, master.Gem, master.RmbGem);
	}

	private void FlushData_AbyssOpenTime()
	{
		if (!Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Abyss))
		{
			return;
		}
		Singleton<AbyssManager>.Get().InitAbyssSeasonData();
		if (!Singleton<AbyssManager>.Get().CheckIsInSettleTime() && !Singleton<AbyssManager>.Get().CheckIsFirstSeason())
		{
			GameData_AbyssSeason abyssSeasonData = Singleton<AbyssManager>.Get().AbyssSeasonData;
			if (abyssSeasonData != null)
			{
				DateTime dateTime = GLMisc.ParseTimeFormStr(abyssSeasonData.StartTime);
				DateTime serverTime_dt = Misc.GetServerTime_dt();
				if (serverTime_dt < dateTime)
				{
					Singleton<SignalManager>.Get().Find<Signal_Flush_Main_AbyssOpenTime>()?.Invoke(isOpen: true, dateTime - serverTime_dt);
					return;
				}
				TimeSpan currentSeasonEndTime = Singleton<AbyssManager>.Get().GetCurrentSeasonEndTime();
				Singleton<SignalManager>.Get().Find<Signal_Flush_Main_AbyssOpenTime>()?.Invoke(isOpen: true, currentSeasonEndTime);
			}
		}
		else
		{
			TimeSpan nextSeasonOpenTime = Singleton<AbyssManager>.Get().GetNextSeasonOpenTime();
			Singleton<SignalManager>.Get().Find<Signal_Flush_Main_AbyssOpenTime>()?.Invoke(isOpen: false, nextSeasonOpenTime);
		}
	}

	private void FlushData_PassportOpen()
	{
		PassportModel model = Singleton<DataModelManager>.Get().GetModel<PassportModel>();
		model.InitSeasonData();
		bool isShowRed = Singleton<RedManager>.Get().CheckPassportRewardRed() || Singleton<RedManager>.Get().CheckPassportTaskRed();
		Singleton<SignalManager>.Get().Find<Signal_Flush_Main_Passport>()?.Invoke(model.IsPassportOpen(), isShowRed);
		if (!model.IsPassportOpen())
		{
			Singleton<SignalManager>.Get().Find<Signal_SystemBtnGrid_Reposition>()?.Invoke();
		}
	}

	private void FlushData_HoldUp()
	{
		bool enable = true;
		List<ProtoData_HoldUp_task> holdUpTaskList = Singleton<HoldUpManager>.Get().HoldUpTaskList;
		if (holdUpTaskList == null || holdUpTaskList.Count <= 0)
		{
			enable = false;
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_Main_HoldUpEnable>()?.Invoke(enable);
	}

	private void FlushData_DungeonDrop()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Main_RefreshDungeonDrop>()?.Invoke();
	}

	private void FlushData_DungeonExtraDrop()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Main_RefreshDungeonExtraDrop>()?.Invoke();
	}

	private void FlushData_ActiveCharacterActivity()
	{
		bool more = Model.ActivityList != null && Model.ActivityList.Count > 1;
		Singleton<SignalManager>.Get().Find<Signal_Flush_Main_CharacterActivityInfo>()?.Invoke(Model.CurrentActivity, more);
	}

	private void FlushData_RefreshFirstRecharge()
	{
		if (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.FirstRecharge))
		{
			bool flag = false;
			Ctrl_Shop controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Shop>();
			CSV_shop cSV_shop = ClientCsvCacheSystem.Get_shop(GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_SHOP_LUXURY_GIFT_ID));
			if (cSV_shop != null && !controller.CheckShopItemIsBuy(cSV_shop))
			{
				flag = true;
			}
			if (!flag)
			{
				cSV_shop = ClientCsvCacheSystem.Get_shop(GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_SHOP_FIRST_RECHARGE_ID));
				List<int> firstRechargeRecord = controller.GetFirstRechargeRecord();
				if (cSV_shop != null && (!controller.CheckShopItemIsBuy(cSV_shop) || firstRechargeRecord.Count < 3))
				{
					flag = true;
				}
			}
			Singleton<SignalManager>.Get().Find<Signal_Flush_Main_FirstRecharge>()?.Invoke(flag);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Main_FirstRecharge>()?.Invoke(active: false);
		}
	}

	private void FlushData_RefreshRotationActivity()
	{
		CommonActivityData activatedData = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().GetActivatedData(EnumActivitySubType.Rotation);
		if (activatedData != null && activatedData.csvData != null)
		{
			bool red = Singleton<RedManager>.Get().CheckRotationActivityRed();
			Singleton<SignalManager>.Get().Find<Signal_Flush_Main_RotationActivity>()?.Invoke(active: true, red);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Main_RotationActivity>()?.Invoke(active: false, red: false);
		}
	}

	private void FlushData_RefreshCharacterSign()
	{
		bool active = false;
		bool red = false;
		int rest = 0;
		if (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.DailySign))
		{
			active = true;
			bool flag = false;
			Singleton<DataHub>.Get().GetDataList(out List<GameData_DailySignExtra> dataList);
			for (int i = 0; i < dataList.Count; i++)
			{
				if (dataList.get_Item(i).isExtra == 1)
				{
					int iD = dataList.get_Item(i).ID;
					if (iD <= Singleton<SignRewardManager>.Get().ExtraSignCount && !Singleton<SignRewardManager>.Get().ExtraSignStageReward.Contains(iD))
					{
						flag = true;
						break;
					}
				}
			}
			if (!Singleton<SignRewardManager>.Get().ExtraSigned | flag)
			{
				red = true;
			}
			rest = dataList.Count - Singleton<SignRewardManager>.Get().ExtraSignCount;
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_Main_CharacterSign>()?.Invoke(active, rest, red);
	}

	private void FlushData_RefreshSurveyState()
	{
		bool isSurvey = Singleton<SignRewardManager>.Get().IsSurvey;
		Singleton<SignalManager>.Get().Find<Signal_Flush_Main_SurveyState>()?.Invoke(isSurvey);
	}

	private void FlushData_RefreshSupplyState()
	{
		bool isSupply = Singleton<SignRewardManager>.Get().IsSupply;
		Singleton<SignalManager>.Get().Find<Signal_Flush_Main_SupplyState>()?.Invoke(isSupply);
	}

	private void FlushData_RefreshAbyssRank()
	{
		List<ProtoData_Abyss_groupPlayerInfo> top3 = new List<ProtoData_Abyss_groupPlayerInfo>();
		if (Singleton<AbyssManager>.Get().IsAbyssSeasonPrepare())
		{
			Singleton<AbyssManager>.Get().protoData_Abyss_getLastPhaseInfo((ProtoData_Abyss_phaseInfo rank, ProtoData_Abyss_phaseInfo total) =>
			{
				for (int i = 0; i < total.list.Length && i < 3; i++)
				{
					top3.Add(total.list[i]);
				}
				Singleton<SignalManager>.Get().Find<Signal_Flush_Main_AbyssRank>()?.Invoke(top3);
			});
			return;
		}
		Singleton<AbyssManager>.Get().protoData_Abyss_getPhaseInfo((ProtoData_Abyss_phaseInfo rank, ProtoData_Abyss_phaseInfo total) =>
		{
			for (int i = 0; i < total.list.Length && i < 3; i++)
			{
				top3.Add(total.list[i]);
			}
			Singleton<SignalManager>.Get().Find<Signal_Flush_Main_AbyssRank>()?.Invoke(top3);
		});
	}
}
