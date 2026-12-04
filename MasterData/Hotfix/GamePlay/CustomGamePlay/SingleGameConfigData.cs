#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using Luban.Serialization;
using cfg.AI;
using cfg.common;

namespace CustomGamePlay;

public class SingleGameConfigData
{
	[Obsolete]
	private BeanBase PVETowerStageConfig;

	private BeanBase PVEPOIStageConfig;

	public int MsId;

	public int ExtendId;

	public int PoiSuccessSec = -1;

	public int PoiFailSec = -1;

	public string ServerFlowMain;

	public string ServerFlowStage;

	public string ClientFlowStage;

	public int GroupLevel;

	public int AreaLevel;

	public float PrePlotTime;

	public float AppearingTime;

	public int AppearingTimeLineId;

	public bool isSingletonPVE;

	public EPveSuccessType PveSuccessType;

	public long PveSuccessStep;

	public List<int> DisPlay_PlayMode;

	public List<int> Display_Envirment;

	public List<int> Display_Enemy;

	public Dictionary<int, int> Display_Drops;

	public Dictionary<LevelType, List<int>> DropItemGroupConfig;

	public string Export_PlayerCfgServer;

	public string Export_AiCfgServer;

	public string Export_TriggerCfgServer;

	public string Export_NavMeshLinkServer;

	public string Export_AirBoxCfgServer;

	public string Export_AirBoxCfgClient;

	public string Export_TriggerCfgClient;

	public string Export_AiCfgClient;

	public string Export_DriftPlatformCfgServer;

	public string Export_CompositeOrganServer;

	public string Export_SoundCfgClient;

	public string Export_VehicleServer;

	public string Export_TurretServer;

	public string Export_TurretClient;

	public int? AppearingPannelMapName;

	public int? AppearingPannelDesc;

	public int? AppearingPannelWeather;

	public int? AppearingPannelWeatherDesc;

	public int? AppearingPannelEff;

	public int? AppearingPannelEffDesc;

	public BeanBase GetPVEStageConfig(EGameMode eGameMode)
	{
		if ((eGameMode == EGameMode.GM_PVE_POI || eGameMode == EGameMode.GM_PVE_LITE) ? true : false)
		{
			return PVEPOIStageConfig;
		}
		if (eGameMode == EGameMode.GM_PVE_Tower || eGameMode == EGameMode.GM_PVENewGuide || eGameMode == EGameMode.GM_NewGuide || eGameMode == EGameMode.GM_FiringRange)
		{
			return PVETowerStageConfig;
		}
		return null;
	}

	public void PrintConfigPaths(World _world)
	{
		if (!_world.IsRunningDedicatedServer() && !_world.IsStandalone)
		{
			_world.IsRunningClient();
		}
	}

	public void InitBase(World _world, SceneGameModeConfig _config)
	{
		Log.Publish($"[LevelProcess][DataProcess]SingleGameConfigData InitBase IdMS : {_config.IdMS}");
		MsId = _config.IdMS;
		ExtendId = 0;
		PoiSuccessSec = _config.AutoSuccessTime;
		PoiFailSec = _config.AutoFailTime;
		GroupLevel = 1;
		AreaLevel = 1;
		AppearingTimeLineId = _config.AppearingTimeLineId;
		if (AppearingTimeLineId > 0)
		{
			TimeLineInstance timeLineInstance = _world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbTimeLineInstance.Get(AppearingTimeLineId);
			AppearingTime = ((timeLineInstance != null && timeLineInstance.ServerWaitTime > 0) ? timeLineInstance.ServerWaitTime : 0);
		}
		if (_world.IsRunningClient())
		{
			DisPlay_PlayMode = _config.DisplayPlaymode;
			Display_Envirment = _config.DisplayEnvirment;
			Display_Enemy = _config.DisplayEnemy;
			Display_Drops = _config.DisplayDrops;
			ClientFlowStage = _config.ClientFlowStage;
			Export_AirBoxCfgClient = _config.ExportAirBoxrCfgClient;
			Export_TriggerCfgClient = _config.ExportTriggerCfgClient;
			Export_AiCfgClient = _config.ExportAICfgClient;
			Export_SoundCfgClient = _config.ExportSoundCfgClient;
			Export_TurretClient = _config.ExportTurretCfgClient;
			AppearingPannelMapName = _config.AppearingPannelMapName;
			AppearingPannelDesc = _config.AppearingPannelDesc;
			AppearingPannelWeather = _config.AppearingPannelWeather;
			AppearingPannelWeatherDesc = _config.AppearingPannelWeatherDesc;
			AppearingPannelEff = _config.AppearingPannelEff;
			AppearingPannelEffDesc = _config.AppearingPannelEffDesc;
		}
		if (_world.IsRunningDedicatedServer() || _world.IsStandalone)
		{
			ServerFlowMain = _config.FlowMain;
			ServerFlowStage = _config.FlowStage;
			Export_PlayerCfgServer = _config.ExportPlayerCfg;
			Export_AiCfgServer = _config.ExportAICfg;
			Export_TriggerCfgServer = _config.ExportTriggerCfg;
			Export_NavMeshLinkServer = _config.ExportNavMeshLink;
			Export_AirBoxCfgServer = _config.ExportAirBoxrCfg;
			Export_DriftPlatformCfgServer = _config.ExportDriftPlatformCfgServer;
			Export_CompositeOrganServer = _config.ExportCompositeOrganServer;
			Export_TurretServer = _config.ExportTurretCfgServer;
			PrePlotTime = _config.PrePlotTime;
			Export_VehicleServer = _config.ExportVehicleCfg;
			PveSuccessType = (EPveSuccessType)_config.SuccessType;
			PveSuccessStep = _config.SuccessParam;
		}
	}

	public void InitExtend_Pve(World _world, PVEModeConfig _config)
	{
		if (_config == null)
		{
			Log.Publish("[LevelProcess][DataProcess]SingleGameConfigData InitExtend_PVE config is null, extend Data is null");
			return;
		}
		ExtendId = _config.GroupID;
		GroupLevel = _config.GroupLevel;
		AreaLevel = _config.AreaLevel;
		isSingletonPVE = _config.IsSingletonPVEMode;
		DropItemGroupConfig = _config.DropItemGroupConfig;
		if (_config.AppearingTimeLineId > 0)
		{
			AppearingTimeLineId = _config.AppearingTimeLineId;
			TimeLineInstance timeLineInstance = _world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbTimeLineInstance.Get(AppearingTimeLineId);
			AppearingTime = ((timeLineInstance != null && timeLineInstance.ServerWaitTime > 0) ? timeLineInstance.ServerWaitTime : 0);
		}
		if (_config.AutoSuccessTime != 0)
		{
			PoiSuccessSec = _config.AutoSuccessTime;
		}
		if (_config.AutoFailTime != 0)
		{
			PoiFailSec = _config.AutoFailTime;
		}
		Log.Publish($"[LevelProcess][DataProcess]SingleGameConfigData InitExtend_Pve IdMS : {_config.IdMS} ExtendId : {_config.GroupID} SuccessSec : {PoiSuccessSec} FailSec : {PoiFailSec} isSingletonPVE : {isSingletonPVE} ");
		if (PoiSuccessSec > 0)
		{
			_ = PoiFailSec;
			_ = 0;
		}
		if (_world.IsRunningClient())
		{
			if (_config.AppearingPannelMapName.HasValue)
			{
				AppearingPannelMapName = _config.AppearingPannelMapName;
			}
			if (_config.AppearingPannelDesc.HasValue)
			{
				AppearingPannelDesc = _config.AppearingPannelDesc;
			}
			if (_config.AppearingPannelWeather.HasValue)
			{
				AppearingPannelWeather = _config.AppearingPannelWeather;
			}
			if (_config.AppearingPannelWeatherDesc.HasValue)
			{
				AppearingPannelWeatherDesc = _config.AppearingPannelWeatherDesc;
			}
			if (_config.AppearingPannelEff.HasValue)
			{
				AppearingPannelEff = _config.AppearingPannelEff;
			}
			if (_config.AppearingPannelEffDesc.HasValue)
			{
				AppearingPannelEffDesc = _config.AppearingPannelEffDesc;
			}
			if (!string.IsNullOrEmpty(_config.SubClientFlowStage))
			{
				ClientFlowStage = _config.SubClientFlowStage;
			}
			if (!string.IsNullOrEmpty(_config.ExportAirBoxrCfgClient))
			{
				Export_AirBoxCfgClient = _config.ExportAirBoxrCfgClient;
			}
			if (!string.IsNullOrEmpty(_config.ExportTriggerCfgClient))
			{
				Export_TriggerCfgClient = _config.ExportTriggerCfgClient;
			}
		}
		if (_world.IsRunningDedicatedServer() || _world.IsStandalone)
		{
			if (!string.IsNullOrEmpty(_config.SubServerFlowMain))
			{
				ServerFlowMain = _config.SubServerFlowMain;
			}
			if (!string.IsNullOrEmpty(_config.SubFlowStage))
			{
				ServerFlowStage = _config.SubFlowStage;
			}
			if (!string.IsNullOrEmpty(_config.ExportPlayerCfg))
			{
				Export_PlayerCfgServer = _config.ExportPlayerCfg;
			}
			if (!string.IsNullOrEmpty(_config.ExportAICfg))
			{
				Export_AiCfgServer = _config.ExportAICfg;
			}
			if (!string.IsNullOrEmpty(_config.ExportTriggerCfg))
			{
				Export_TriggerCfgServer = _config.ExportTriggerCfg;
			}
			if (!string.IsNullOrEmpty(_config.ExportNavMeshLink))
			{
				Export_NavMeshLinkServer = _config.ExportNavMeshLink;
			}
			if (!string.IsNullOrEmpty(_config.ExportAirBoxrCfg))
			{
				Export_AirBoxCfgServer = _config.ExportAirBoxrCfg;
			}
			if (!string.IsNullOrEmpty(_config.ExportDriftPlatformCfgServer))
			{
				Export_DriftPlatformCfgServer = _config.ExportDriftPlatformCfgServer;
			}
			if (!string.IsNullOrEmpty(_config.ExportCompositeOrganServer))
			{
				Export_CompositeOrganServer = _config.ExportCompositeOrganServer;
			}
			if (!string.IsNullOrEmpty(_config.ExportSoundCfgClient))
			{
				Export_SoundCfgClient = _config.ExportSoundCfgClient;
			}
			if (_config.PrePlotTime < 0f)
			{
				PrePlotTime = 0f;
			}
			else if (_config.PrePlotTime > 0f)
			{
				PrePlotTime = _config.PrePlotTime;
			}
			if (_config.SuccessType > 0)
			{
				PveSuccessType = (EPveSuccessType)_config.SuccessType;
				PveSuccessStep = _config.SuccessParam;
			}
		}
	}

	public void InitExtend_PVETowerStage(PVETowerStageConfig config)
	{
		PVETowerStageConfig = config;
	}

	public void InitExtend_PVEPOIStage(PVEPOIStageConfig config)
	{
		PVEPOIStageConfig = config;
	}

	public (int, bool) GetPoiTime()
	{
		if (PoiSuccessSec > 0 && PoiFailSec > 0)
		{
			if (PoiSuccessSec < PoiFailSec)
			{
				return (PoiSuccessSec, true);
			}
			return (PoiFailSec, false);
		}
		if (PoiSuccessSec <= 0)
		{
			return (PoiFailSec, false);
		}
		return (PoiSuccessSec, true);
	}

	public void Clear()
	{
		MsId = 0;
		ExtendId = 0;
		PoiSuccessSec = -1;
		PoiFailSec = -1;
		GroupLevel = 0;
		AreaLevel = 0;
		PrePlotTime = 0f;
		PVETowerStageConfig = null;
		PveSuccessType = EPveSuccessType.None;
		PveSuccessStep = long.MaxValue;
		DisPlay_PlayMode = null;
		Display_Envirment = null;
		Display_Enemy = null;
		Display_Drops = null;
		DropItemGroupConfig = null;
		ClientFlowStage = string.Empty;
		Export_AirBoxCfgClient = string.Empty;
		Export_TriggerCfgClient = string.Empty;
		Export_AiCfgClient = string.Empty;
		ServerFlowMain = string.Empty;
		ServerFlowStage = string.Empty;
		Export_PlayerCfgServer = string.Empty;
		Export_AiCfgServer = string.Empty;
		Export_TriggerCfgServer = string.Empty;
		Export_NavMeshLinkServer = string.Empty;
		Export_AirBoxCfgServer = string.Empty;
		Export_DriftPlatformCfgServer = string.Empty;
		Export_CompositeOrganServer = string.Empty;
		Export_SoundCfgClient = string.Empty;
		Export_TurretServer = string.Empty;
		AppearingPannelMapName = null;
		AppearingPannelDesc = null;
		AppearingPannelWeather = null;
		AppearingPannelWeatherDesc = null;
		AppearingPannelEff = null;
		AppearingPannelEffDesc = null;
	}
}
