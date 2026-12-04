using System;
using IQIGame.Onigao.Framework;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class GameDataCenter
{
	public static LoginResponseServerInfo CurrGameServerInfo;

	private static DateTime _clientDisplayTime;

	private static float _changeDisplayTimeUnitySec;

	public static Action onInitComplete;

	public static PlayerData PlayerData { get; private set; }

	public static GameplayAreaType CurrGameArea => Singleton<GameplayAreaManager>.Instance.curAreaType;

	public static int curLevelCid
	{
		get
		{
			if (CurrGameArea != GameplayAreaType.Level)
			{
				return -1;
			}
			return Singleton<LevelPlayModule>.Instance.levelPlay.cfgLevel.Id;
		}
	}

	public static DateTime ClientDisplayTime => _clientDisplayTime.AddSeconds(Time.realtimeSinceStartup - _changeDisplayTimeUnitySec);

	public static void Init(PlayerPOD playerPOD)
	{
		onInitComplete = null;
		PlayerData = new PlayerData();
		SetClientTime(Singleton<GameServerModule>.Instance.ServerTime, isInit: true);
		Singleton<PlayerModule>.Instance.InitModule(playerPOD);
		Singleton<SoulModule>.Instance.InitModule(playerPOD);
		Singleton<ItemModule>.Instance.InitModule(playerPOD);
		Singleton<PetModule>.Instance.InitModule(playerPOD);
		Singleton<HeroModule>.Instance.InitModule(playerPOD);
		Singleton<EquipmentModule>.Instance.InitModule(playerPOD);
		Singleton<FormationModule>.Instance.InitModule(playerPOD);
		Singleton<FormationLastUsedModule>.Instance.InitModule(playerPOD);
		Singleton<QuestModule>.Instance.InitModule(playerPOD);
		Singleton<MailModule>.Instance.InitModule(playerPOD);
		Singleton<MallModule>.Instance.InitModule(playerPOD);
		Singleton<SettingModule>.Instance.InitModule(playerPOD);
		Singleton<MainCityModule>.Instance.InitModule(playerPOD);
		Singleton<FunctionModule>.Instance.InitModule();
		Singleton<GuideModule>.Instance.InitModule(playerPOD);
		Singleton<FriendModule>.Instance.InitModule(playerPOD);
		Singleton<StoryModule>.Instance.InitModule(playerPOD);
		Singleton<SkinModule>.Instance.InitModule(playerPOD);
		Singleton<MusicLibraryModule>.Instance.InitModule(playerPOD);
		Singleton<CustomBackgroundModule>.Instance.InitModule(playerPOD);
		Singleton<ChallengeModule>.Instance.InitModule(playerPOD);
		Singleton<LotteryModule>.Instance.InitModule(playerPOD);
		Singleton<SmallTheatreModule>.Instance.InitModule(playerPOD);
		Singleton<ChatModule>.Instance.InitModule(playerPOD).Forget();
		Singleton<OperationsEventModule>.Instance.InitModule(playerPOD);
		Singleton<ActivityModule>.Instance.InitModule(playerPOD);
		Singleton<ExchangeModule>.Instance.InitModule(playerPOD);
		Singleton<TowerModule>.Instance.InitModule(playerPOD);
		Singleton<PetEggChallengeModule>.Instance.InitModule(playerPOD);
		Singleton<PopUpUIModule>.Instance.InitModule(playerPOD);
		Singleton<TrialResidentActivityModule>.Instance.InitModule(playerPOD);
		Singleton<RankModule>.Instance.InitModule(playerPOD);
		Singleton<SMSModule>.Instance.InitModule(playerPOD);
		Singleton<DatingModule>.Instance.InitModule(playerPOD);
		Singleton<TerminologyArchiveModule>.Instance.InitModule(playerPOD);
		Singleton<PlayerProfileModule>.Instance.InitModule(playerPOD);
		MsgDispatcher.Broadcast(MsgEventType.FunctionStateRefresh);
		onInitComplete?.Invoke();
	}

	public static void Clear()
	{
		if (PlayerData != null)
		{
			Singleton<PlayerModule>.Instance.ClearModule();
			Singleton<SoulModule>.Instance.ClearModule();
			Singleton<ItemModule>.Instance.ClearModule();
			Singleton<EquipmentModule>.Instance.ClearModule();
			Singleton<HeroModule>.Instance.ClearModule();
			Singleton<FormationLastUsedModule>.Instance.ClearModule();
			Singleton<FormationModule>.Instance.ClearModule();
			Singleton<QuestModule>.Instance.ClearModule();
			Singleton<MailModule>.Instance.ClearModule();
			Singleton<MallModule>.Instance.ClearModule();
			Singleton<PetModule>.Instance.ClearModule();
			Singleton<SettingModule>.Instance.ClearModule();
			Singleton<MainCityModule>.Instance.ClearModule();
			Singleton<FunctionModule>.Instance.ClearModule();
			Singleton<GuideModule>.Instance.ClearModule();
			Singleton<FriendModule>.Instance.ClearModule();
			Singleton<StoryModule>.Instance.ClearModule();
			Singleton<SkinModule>.Instance.ClearModule();
			Singleton<MusicLibraryModule>.Instance.ClearModule();
			Singleton<CustomBackgroundModule>.Instance.ClearModule();
			Singleton<ChallengeModule>.Instance.ClearModule();
			Singleton<LotteryModule>.Instance.ClearModule();
			Singleton<SmallTheatreModule>.Instance.ClearModule();
			Singleton<ChatModule>.Instance.ClearModule();
			Singleton<OperationsEventModule>.Instance.ClearModule();
			Singleton<ActivityModule>.Instance.ClearModule();
			Singleton<ExchangeModule>.Instance.ClearModule();
			Singleton<TowerModule>.Instance.ClearModule();
			Singleton<PetEggChallengeModule>.Instance.ClearModule();
			Singleton<PopUpUIModule>.Instance.ClearModule();
			Singleton<TrialResidentActivityModule>.Instance.ClearModule();
			Singleton<RankModule>.Instance.ClearModule();
			Singleton<SMSModule>.Instance.ClearModule();
			Singleton<DatingModule>.Instance.ClearModule();
			Singleton<TerminologyArchiveModule>.Instance.ClearModule();
			Singleton<PlayerProfileModule>.Instance.ClearModule();
			PlayerData = null;
		}
	}

	public static void SetClientTime(DateTime targetTime, bool isInit = false)
	{
		_clientDisplayTime = targetTime;
		_changeDisplayTimeUnitySec = Time.realtimeSinceStartup;
		if (!isInit && Singleton<QuestDisplayModule>.Instance.GetRequiredHourOfClockTime() == -1 && Singleton<QuestDisplayModule>.Instance.recoredHour != -1)
		{
			Singleton<QuestDisplayModule>.Instance.ResetRecordHour();
		}
		MsgDispatcher.Broadcast(MsgEventType.ClockTimeChanged);
	}
}
