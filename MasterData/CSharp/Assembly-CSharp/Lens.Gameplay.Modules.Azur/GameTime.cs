using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Azur.Gameplay.WorldElapse;
using Gameplay.Utility;
using Lens.Gameplay.Managers.WorldScene;
using Protocal.Cs;
using Protocal.ProtoID;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using XLua;

namespace Lens.Gameplay.Modules.Azur;

public static class GameTime
{
	private static bool s_HaveSyncPlayerTime = false;

	private static float s_TimeScale = 1f;

	private static bool s_IsUseWorldTime;

	private static Stack<WorldTimeAgent> s_TimeAgentStack = new Stack<WorldTimeAgent>();

	private static Dictionary<EWorldTimeType, WorldTimeAgent> s_Type2TimeAgent = new Dictionary<EWorldTimeType, WorldTimeAgent>();

	private static int s_CurSceneID;

	private static int s_DungeonID;

	private static ETimePeriod s_EventTimePeriodCache;

	private static int s_EventNowHourCache;

	private static int s_EventNowDayCache;

	private static ETimePeriod s_ServerSyncTimePeriodCache;

	private static float s_WaitingServerPeriodTime;

	private const float SYNC_SERVER_PERIOD_TIME_MAX_TIME = 3f;

	private static float s_UpdateAudioPassTime;

	private static float s_UpdateAudioInterval = 1f;

	private static float s_SyncWorldTimePassTime;

	private static float s_SyncWorldTimeInterval = 60f;

	public static float DeltaTime => Time.deltaTime * s_TimeScale;

	public static void Start()
	{
		RefreshWorldTime();
		AddListener();
	}

	[BlackList]
	public static void Update()
	{
		LogicUpdate();
	}

	public static void Reset()
	{
		s_HaveSyncPlayerTime = false;
		ClearWorldTimeData();
		RemoveListener();
	}

	public static void AddListener()
	{
	}

	public static void RemoveListener()
	{
	}

	public static RealWeatherController GetSceneRealWeatherController()
	{
		RealWeatherController sceneWeatherController = WorldSceneManager.GetSceneWeatherController();
		if (!sceneWeatherController || !sceneWeatherController.Active)
		{
			return null;
		}
		sceneWeatherController.canUpdate = false;
		return sceneWeatherController;
	}

	public static void OnEnterScene()
	{
		s_ServerSyncTimePeriodCache = ETimePeriod.None;
		TickServerTimePeroidSync();
	}

	public static void OnServerSyncPlayerData()
	{
		if (!s_HaveSyncPlayerTime)
		{
			s_HaveSyncPlayerTime = true;
			RefreshWorldTime();
		}
	}

	public static bool IsInTimeSkip()
	{
		return GetLastTimeAgent()?.TimeSkipFlag ?? false;
	}

	public static void LogicUpdate()
	{
		CheckEventTimePeriod();
	}

	public static void RenderUpdate()
	{
		if (AzurWorld.WorldElapseMgr != null && s_TimeAgentStack.Count > 0)
		{
			float deltaTime = DeltaTime;
			s_TimeAgentStack.Peek().Tick(AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.TimeTick) ? 0f : deltaTime);
			RefreshRealWeatherTime();
			TickServerTimePeroidSync(force: false, deltaTime);
			TickServerTODSync(deltaTime);
			UpdateAudioSystemTime(force: false, deltaTime);
		}
	}

	public static void RefreshSceneTime()
	{
		RefreshSceneTime(AzurWorld.DungeonMgr.DungeonID);
	}

	public static void RefreshSceneTime(int dungeonID)
	{
		if (AzurWorld.Instance == null)
		{
			return;
		}
		int curWorldId = AzurWorld.Instance.CurWorldId;
		if (curWorldId <= 0 || (s_CurSceneID == curWorldId && s_DungeonID == dungeonID))
		{
			return;
		}
		s_CurSceneID = curWorldId;
		s_DungeonID = dungeonID;
		TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(curWorldId);
		if (data == null)
		{
			MJLog.LogError("不存在id为{0}的WorldCity配置", s_CurSceneID, ELogModule.GameTime);
			return;
		}
		float num = data.defaultTime;
		float timeOfDayTickFactor = data.timePassAvailable;
		if (data.WorldType == EWorldType.Dungeon || data.WorldType == EWorldType.Rogue || data.WorldType == EWorldType.Abyss || data.WorldType == EWorldType.CulTrial)
		{
			TDDungeon data2 = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(dungeonID);
			if (data2 != null)
			{
				if (data2.defaultTime >= 0)
				{
					num = data2.defaultTime;
				}
				timeOfDayTickFactor = data2.timePassAvailable;
			}
		}
		if (data.WorldType == EWorldType.MultiDungeon)
		{
			dungeonID = AzurWorld.MultipleDungeonMgr.GetDungeonID();
			TDDungeon data3 = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(dungeonID);
			if (data3 != null)
			{
				if (data3.defaultTime >= 0)
				{
					num = data3.defaultTime;
				}
				timeOfDayTickFactor = data3.timePassAvailable;
			}
		}
		s_IsUseWorldTime = num == 0f;
		WorldTimeAgent orAddTimeAgent = GetOrAddTimeAgent(s_IsUseWorldTime ? EWorldTimeType.World : EWorldTimeType.Scene);
		orAddTimeAgent.SetTimeOfDayTickFactor(timeOfDayTickFactor);
		if (!s_IsUseWorldTime)
		{
			orAddTimeAgent.SetTimeOfDay(num);
		}
		s_TimeAgentStack.Clear();
		s_TimeAgentStack.Push(orAddTimeAgent);
		s_ServerSyncTimePeriodCache = ETimePeriod.None;
	}

	public static void SetTimeOfDay(float timeOfDay)
	{
		WorldTimeAgent lastTimeAgent = GetLastTimeAgent();
		lastTimeAgent?.SetTimeOfDay(timeOfDay);
		RefreshRealWeatherTime();
		if (lastTimeAgent != null && lastTimeAgent.WorldTimeType <= EWorldTimeType.Scene)
		{
			s_SyncWorldTimePassTime = s_SyncWorldTimeInterval - 1f;
		}
	}

	public static void SetTimeOfDayBlend(float start, float end, float normalized)
	{
		WorldTimeAgent lastTimeAgent = GetLastTimeAgent();
		if (lastTimeAgent is PeriodBlendWorldTimeAgent periodBlendWorldTimeAgent)
		{
			periodBlendWorldTimeAgent.SetTimeOfDayBlend(new float3(start, end, normalized));
			RefreshRealWeatherTime();
			if (lastTimeAgent.WorldTimeType <= EWorldTimeType.Scene)
			{
				s_SyncWorldTimePassTime = s_SyncWorldTimeInterval - 1f;
			}
		}
	}

	internal static void SetActiveTimeOfDay(float timeOfDay)
	{
		WorldTimeAgent timeAgent = GetTimeAgent(EWorldTimeType.Active);
		if (timeAgent != null)
		{
			timeAgent.SetTimeOfDay(timeOfDay);
			if (timeAgent == GetLastTimeAgent())
			{
				RefreshRealWeatherTime();
			}
			s_SyncWorldTimePassTime = s_SyncWorldTimeInterval - 1f;
		}
	}

	public static void RefreshHourAndDay()
	{
		GetLastTimeAgent()?.RefreshHourAndDay();
	}

	public static void SetTimeOfDayTickFactor(float tickFactor)
	{
		GetLastTimeAgent()?.SetTimeOfDayTickFactor(tickFactor);
	}

	public static float GetTimeOfDayTickFactor()
	{
		if (AzurWorld.Instance == null)
		{
			return 1f;
		}
		int curWorldId = AzurWorld.Instance.CurWorldId;
		if (curWorldId <= 0)
		{
			return 1f;
		}
		TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(curWorldId);
		if (data == null)
		{
			return 1f;
		}
		float result = data.timePassAvailable;
		int dungeonID = AzurWorld.DungeonMgr.DungeonID;
		if (data.WorldType == EWorldType.Dungeon || data.WorldType == EWorldType.Rogue || data.WorldType == EWorldType.Abyss || data.WorldType == EWorldType.CulTrial)
		{
			TDDungeon data2 = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(dungeonID);
			if (data2 != null)
			{
				result = data2.timePassAvailable;
			}
		}
		if (data.WorldType == EWorldType.MultiDungeon)
		{
			dungeonID = AzurWorld.MultipleDungeonMgr.GetDungeonID();
			TDDungeon data3 = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(dungeonID);
			if (data3 != null)
			{
				result = data3.timePassAvailable;
			}
		}
		return result;
	}

	public static float GetSceneTimeOfDay()
	{
		if (s_TimeAgentStack.Count == 0)
		{
			return -1f;
		}
		return s_TimeAgentStack.Peek().GetDisplayTimeOfDay();
	}

	public static ETimePeriod GetCurPeriod()
	{
		if (s_TimeAgentStack.Count == 0)
		{
			return ETimePeriod.None;
		}
		return s_TimeAgentStack.Peek().GetTimePeriod();
	}

	public static int GetNowHour()
	{
		if (s_TimeAgentStack.Count == 0)
		{
			return 0;
		}
		return s_TimeAgentStack.Peek().GetHour();
	}

	internal static int GetActiveHour()
	{
		return GetTimeAgent(EWorldTimeType.Active)?.GetHour() ?? 0;
	}

	public static int GetNowDay()
	{
		if (s_TimeAgentStack.Count == 0)
		{
			return 0;
		}
		return s_TimeAgentStack.Peek().GetDay();
	}

	public static int GetWorldHour()
	{
		if (s_Type2TimeAgent.TryGetValue(EWorldTimeType.World, out var value))
		{
			return value.GetHour();
		}
		return 0;
	}

	public static int GetWorldDay()
	{
		if (s_Type2TimeAgent.TryGetValue(EWorldTimeType.World, out var value))
		{
			return value.GetDay();
		}
		return 0;
	}

	public static void ActiveTimeAgent(EWorldTimeType worldTimeType = EWorldTimeType.UI, bool defaultSetTime = true)
	{
		if (worldTimeType <= EWorldTimeType.Scene)
		{
			MJLog.LogError("世界时间和场景时间不允许手动激活");
			return;
		}
		WorldTimeAgent orAddTimeAgent = GetOrAddTimeAgent(worldTimeType);
		if (s_TimeAgentStack.Contains(orAddTimeAgent))
		{
			return;
		}
		if (defaultSetTime)
		{
			WorldTimeAgent timeAgent = GetTimeAgent(EWorldTimeType.Active);
			if (timeAgent != null)
			{
				orAddTimeAgent.SetTimeOfDay(timeAgent.TimeOfDay);
			}
		}
		s_TimeAgentStack.Push(orAddTimeAgent);
		RefreshRealWeatherTime();
	}

	public static void InactiveTimeAgent(EWorldTimeType worldTimeType)
	{
		if (worldTimeType <= EWorldTimeType.Scene)
		{
			MJLog.LogError("世界时间和场景时间不允许手动取消激活");
		}
		else if (GetLastTimeAgent().WorldTimeType == worldTimeType)
		{
			s_TimeAgentStack.Pop();
			RefreshRealWeatherTime(forceRefreshTimeOfDay: true);
		}
	}

	public static void ActiveUITimeAgent()
	{
		ActiveTimeAgent();
	}

	public static void InactiveUITimeAgent()
	{
		InactiveTimeAgent(EWorldTimeType.UI);
	}

	public static void ActiveStoryTimeAgent()
	{
		WorldTimeAgent timeAgent = GetTimeAgent(EWorldTimeType.Active);
		if (timeAgent != null && timeAgent.WorldTimeType == EWorldTimeType.World)
		{
			ActiveTimeAgent(EWorldTimeType.Story);
		}
	}

	public static void InactiveStoryTimeAgent()
	{
		InactiveTimeAgent(EWorldTimeType.Story);
	}

	public static void SetVirTimeWithHour(float hour)
	{
		SetVirTimeWithMinute(hour * 60f);
	}

	public static void SetVirTimeWithMinute(float minute)
	{
		SetVirTimeWithSecond(minute * 60f);
	}

	public static void SetVirTimeWithSecond(float second)
	{
		SetTimeOfDay(second * TimeDefine.WEATHER_SECOND_RATE);
	}

	public static void SetVirTime(int hour, int min, int sec)
	{
		SetVirTimeWithSecond((hour * 60 + min) * 60 + sec);
	}

	public static float GetVirMinute()
	{
		return Mathf.Floor(GetVirSecond() / 60f);
	}

	public static float GetVirSecond()
	{
		return Mathf.Floor(GetSceneTimeOfDay() / TimeDefine.WEATHER_SECOND_RATE);
	}

	private static void RefreshRealWeatherTime(bool forceRefreshTimeOfDay = false)
	{
		if (s_TimeAgentStack.Count == 0)
		{
			return;
		}
		WorldTimeAgent worldTimeAgent = s_TimeAgentStack.Peek();
		RealWeatherController sceneRealWeatherController = GetSceneRealWeatherController();
		if (sceneRealWeatherController == null)
		{
			return;
		}
		if (!AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld) && sceneRealWeatherController.TryGetModule<WeatherSkybox>(out var module))
		{
			module.m_setting.UpdateAircraft(worldTimeAgent.GetDisplayTimeOfDay());
		}
		bool weatherTimeOfDay = worldTimeAgent.GetWeatherTimeOfDay(out var _timeOfDay);
		if (!forceRefreshTimeOfDay && !weatherTimeOfDay && !sceneRealWeatherController.HasPendingUpdates && !sceneRealWeatherController.HasTriggerChange)
		{
			if (!AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld) && sceneRealWeatherController.TryGetModule<WeatherSkybox>(out var module2))
			{
				module2.m_setting.UpdateCloudRotation(DeltaTime);
			}
			return;
		}
		using (new ProfilerScopeName("Weather - Tick"))
		{
			sceneRealWeatherController.SetBatchOverride(1);
			if (forceRefreshTimeOfDay | weatherTimeOfDay)
			{
				sceneRealWeatherController.timeOfDay = _timeOfDay;
				sceneRealWeatherController.timeOfDaySec = _timeOfDay * 36f;
			}
			sceneRealWeatherController.WeatherModuleResetTheme(DeltaTime);
			sceneRealWeatherController.TickWeatherTime(0f);
			sceneRealWeatherController.TickWeatherModules(AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld) ? 0f : DeltaTime);
			sceneRealWeatherController.ClearBatchOverride();
		}
	}

	private static void RefreshWorldTime()
	{
		InitDefaultWorldTimeAgent();
		float num = (long)AzurWorld.playerMgr.myPlayerData.baseInfoData.worldTime - 1L;
		if (!(num < 0f))
		{
			GetOrAddTimeAgent(EWorldTimeType.World).SetTimeOfDay(num);
		}
	}

	private static void InitDefaultWorldTimeAgent()
	{
		WorldTimeAgent orAddTimeAgent = GetOrAddTimeAgent(EWorldTimeType.World);
		int num = TDGameTable.QueryInt(ConstType.WORLD_DEFAULT_TIME);
		orAddTimeAgent.SetTimeOfDay(num);
	}

	private static void ClearWorldTimeData()
	{
		foreach (WorldTimeAgent value in s_Type2TimeAgent.Values)
		{
			if (value is PeriodBlendWorldTimeAgent periodBlendWorldTimeAgent)
			{
				periodBlendWorldTimeAgent.OnReset();
				PoolManager.Instance.FastRecycle(periodBlendWorldTimeAgent);
			}
			else
			{
				value.OnReset();
				PoolManager.Instance.FastRecycle(value);
			}
		}
		s_TimeAgentStack.Clear();
		s_Type2TimeAgent.Clear();
		s_WaitingServerPeriodTime = 0f;
		s_ServerSyncTimePeriodCache = ETimePeriod.None;
		s_EventNowHourCache = -1;
		s_EventNowDayCache = 0;
		s_EventTimePeriodCache = ETimePeriod.None;
		s_CurSceneID = 0;
		s_DungeonID = 0;
	}

	private static EWorldTimeType ConvertWorldTimeType(EWorldTimeType worldTimeType)
	{
		if (worldTimeType == EWorldTimeType.Active)
		{
			worldTimeType = (s_IsUseWorldTime ? EWorldTimeType.World : EWorldTimeType.Scene);
		}
		return worldTimeType;
	}

	private static WorldTimeAgent GetLastTimeAgent()
	{
		if (s_TimeAgentStack.Count <= 0)
		{
			return null;
		}
		return s_TimeAgentStack.Peek();
	}

	private static WorldTimeAgent GetTimeAgent(EWorldTimeType worldTimeType)
	{
		worldTimeType = ConvertWorldTimeType(worldTimeType);
		return s_Type2TimeAgent.GetValueOrDefault(worldTimeType);
	}

	private static WorldTimeAgent GetOrAddTimeAgent(EWorldTimeType worldTimeType)
	{
		worldTimeType = ConvertWorldTimeType(worldTimeType);
		if (s_Type2TimeAgent.TryGetValue(worldTimeType, out var value))
		{
			return value;
		}
		value = worldTimeType switch
		{
			EWorldTimeType.World => PoolManager.Instance.FastGet<PeriodBlendWorldTimeAgent>(), 
			EWorldTimeType.Story => PoolManager.Instance.FastGet<StoryTimeAgent>(), 
			_ => PoolManager.Instance.FastGet<WorldTimeAgent>(), 
		};
		value.WorldTimeType = worldTimeType;
		s_Type2TimeAgent.set_Item(worldTimeType, value);
		return value;
	}

	public static void CheckEventTimePeriod()
	{
		WorldTimeAgent lastTimeAgent = GetLastTimeAgent();
		if (AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld) || lastTimeAgent == null || lastTimeAgent.WorldTimeType > EWorldTimeType.Scene)
		{
			return;
		}
		ETimePeriod timePeriod = lastTimeAgent.GetTimePeriod();
		if (timePeriod != s_EventTimePeriodCache)
		{
			s_EventTimePeriodCache = timePeriod;
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnTimePeriodChange);
			if (s_EventTimePeriodCache < ETimePeriod.Evening)
			{
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.EnterDaytime);
			}
			else
			{
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.EnterNight);
			}
		}
		int hour = lastTimeAgent.GetHour();
		int worldDay = GetWorldDay();
		bool flag = s_EventNowDayCache < worldDay;
		if (flag || s_EventNowHourCache != hour)
		{
			s_EventNowHourCache = hour;
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnTimeHourChange, VarList.Get() < lastTimeAgent.TimeSkipFlag);
		}
		if (flag)
		{
			s_EventNowDayCache = worldDay;
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnTimeDayChange, VarList.Get() < lastTimeAgent.TimeSkipFlag);
		}
		lastTimeAgent.ClearTimeSkipFlag();
	}

	public static ETimePeriod GetServerPeriod()
	{
		return s_ServerSyncTimePeriodCache;
	}

	public static void TickServerTimePeroidSync(bool force = false, float _deltaTime = 0f)
	{
		if (s_CurSceneID <= 0)
		{
			return;
		}
		WorldTimeAgent lastTimeAgent = GetLastTimeAgent();
		if (lastTimeAgent == null || lastTimeAgent.WorldTimeType > EWorldTimeType.Scene)
		{
			return;
		}
		ETimePeriod timePeriod = lastTimeAgent.GetTimePeriod();
		if (force || timePeriod != GetServerPeriod())
		{
			s_WaitingServerPeriodTime += _deltaTime;
			if (!(s_WaitingServerPeriodTime < 3f))
			{
				DoSyncTime(_tod: false, _timePeroid: true);
			}
		}
	}

	public static void ServerSyncTimePeriod(ETimePeriod timePeriod)
	{
		s_ServerSyncTimePeriodCache = timePeriod;
		s_WaitingServerPeriodTime = 0f;
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnServerTimePeriodChange);
	}

	public static void TickServerTODSync(float _deltaTime)
	{
		if (s_SyncWorldTimePassTime < s_SyncWorldTimeInterval)
		{
			s_SyncWorldTimePassTime += _deltaTime;
		}
		else
		{
			DoSyncTime(_tod: true, _timePeroid: false);
		}
	}

	private static void DoSyncTime(bool _tod, bool _timePeroid)
	{
		WorldTimeAgent lastTimeAgent = GetLastTimeAgent();
		if (lastTimeAgent != null && lastTimeAgent.WorldTimeType <= EWorldTimeType.Scene)
		{
			if (_tod)
			{
				CSWorldTimeSync cSWorldTimeSync = ProtoFactory.Get<CSWorldTimeSync>();
				cSWorldTimeSync.worldTime = (uint)lastTimeAgent.GetDisplayTimeOfDay() + 1;
				NetManager.SendMessage(CSProtoIDType.CSProtoWorldTimeSync, cSWorldTimeSync, null, isMask: false);
				s_SyncWorldTimePassTime = 0f;
			}
			if (_timePeroid)
			{
				CSDayWeatherSync cSDayWeatherSync = ProtoFactory.Get<CSDayWeatherSync>();
				cSDayWeatherSync.weather = (uint)lastTimeAgent.GetTimePeriod();
				NetManager.SendMessage(CSProtoIDType.CSProtoDayWeatherSync, cSDayWeatherSync, null, isMask: false);
				s_WaitingServerPeriodTime = 0f;
			}
		}
	}

	public static void DoWorldTimeSync()
	{
		DoSyncTime(_tod: true, _timePeroid: true);
	}

	public static void UpdateAudioSystemTime(bool force = false, float _deltaTime = 0f)
	{
		if (s_UpdateAudioPassTime < s_UpdateAudioInterval && !force)
		{
			s_UpdateAudioPassTime += _deltaTime;
			return;
		}
		s_UpdateAudioPassTime = 0f;
		float volume = GetSceneTimeOfDay() % TimeDefine.DAY_TIME_MAX / 100f;
		AudioManager.SetRTPCValue("RTPC_System_Time", volume, 0uL);
	}
}
