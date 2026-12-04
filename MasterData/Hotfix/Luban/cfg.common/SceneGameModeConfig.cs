using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class SceneGameModeConfig : BeanBase
{
	public readonly int IdMS;

	public readonly int IdScene;

	public readonly int IdGameMode;

	public readonly int IdPOI;

	public readonly int RoleConfig;

	public readonly List<int> DisplayPlaymode;

	public readonly int IsMatch;

	public readonly List<int> DisplayEnvirment;

	public readonly List<int> DisplayEnemy;

	public readonly Dictionary<int, int> DisplayDrops;

	public readonly int KPOIResultCheck;

	public readonly int SuccessType;

	public readonly long SuccessParam;

	public readonly int AutoSuccessTime;

	public readonly int AutoFailTime;

	public readonly float PrePlotTime;

	public readonly string FlowMain;

	public readonly string ClientFlowStage;

	public readonly string FlowStage;

	public readonly string ExportAICfg;

	public readonly string ExportAICfgClient;

	public readonly string ExportPlayerCfg;

	public readonly string ExportPlayerCfgClient;

	public readonly string ExportTriggerCfg;

	public readonly string ExportTriggerCfgClient;

	public readonly string ExportVehicleCfg;

	public readonly string ExportDriftPlatformCfgServer;

	public readonly string ExportAirBoxrCfg;

	public readonly string ExportAirBoxrCfgClient;

	public readonly string ExportCompositeOrganServer;

	public readonly string ExportNavMeshLink;

	public readonly string ExportTurretCfgServer;

	public readonly string ExportTurretCfgClient;

	public readonly string ExportSoundCfgClient;

	public readonly int AppearingTimeLineId;

	public readonly int? AppearingPannelMapName;

	public readonly int? AppearingPannelDesc;

	public readonly int? AppearingPannelWeather;

	public readonly int? AppearingPannelWeatherDesc;

	public readonly int? AppearingPannelEff;

	public readonly int? AppearingPannelEffDesc;

	public readonly bool BossFlag;

	public readonly int BossSupplyBDNum;

	public readonly int BossSupplyBDModeID;

	public readonly int BDModeID;

	public readonly string LevelAmbConfig;

	public readonly string LevelBgmConfig;

	public readonly int SceneIcon;

	public readonly int LoadingIcon;

	public readonly int LoadingScene;

	public readonly int? SceneName;

	public readonly int? SceneDescription;

	public const int __ID__ = -424519840;

	public SceneGameModeConfig(ByteBuf _buf)
	{
		IdMS = _buf.ReadInt();
		IdScene = _buf.ReadInt();
		IdGameMode = _buf.ReadInt();
		IdPOI = _buf.ReadInt();
		RoleConfig = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		DisplayPlaymode = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			DisplayPlaymode.Add(item);
		}
		IsMatch = _buf.ReadInt();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		DisplayEnvirment = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			DisplayEnvirment.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		DisplayEnemy = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			DisplayEnemy.Add(item3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		DisplayDrops = new Dictionary<int, int>(num4 * 3 / 2);
		for (int l = 0; l < num4; l++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			DisplayDrops.Add(key, value);
		}
		KPOIResultCheck = _buf.ReadInt();
		SuccessType = _buf.ReadInt();
		SuccessParam = _buf.ReadLong();
		AutoSuccessTime = _buf.ReadInt();
		AutoFailTime = _buf.ReadInt();
		PrePlotTime = _buf.ReadFloat();
		FlowMain = _buf.ReadString();
		ClientFlowStage = _buf.ReadString();
		FlowStage = _buf.ReadString();
		ExportAICfg = _buf.ReadString();
		ExportAICfgClient = _buf.ReadString();
		ExportPlayerCfg = _buf.ReadString();
		ExportPlayerCfgClient = _buf.ReadString();
		ExportTriggerCfg = _buf.ReadString();
		ExportTriggerCfgClient = _buf.ReadString();
		ExportVehicleCfg = _buf.ReadString();
		ExportDriftPlatformCfgServer = _buf.ReadString();
		ExportAirBoxrCfg = _buf.ReadString();
		ExportAirBoxrCfgClient = _buf.ReadString();
		ExportCompositeOrganServer = _buf.ReadString();
		ExportNavMeshLink = _buf.ReadString();
		ExportTurretCfgServer = _buf.ReadString();
		ExportTurretCfgClient = _buf.ReadString();
		ExportSoundCfgClient = _buf.ReadString();
		AppearingTimeLineId = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			AppearingPannelMapName = _buf.ReadInt();
		}
		else
		{
			AppearingPannelMapName = null;
		}
		if (_buf.ReadBool())
		{
			AppearingPannelDesc = _buf.ReadInt();
		}
		else
		{
			AppearingPannelDesc = null;
		}
		if (_buf.ReadBool())
		{
			AppearingPannelWeather = _buf.ReadInt();
		}
		else
		{
			AppearingPannelWeather = null;
		}
		if (_buf.ReadBool())
		{
			AppearingPannelWeatherDesc = _buf.ReadInt();
		}
		else
		{
			AppearingPannelWeatherDesc = null;
		}
		if (_buf.ReadBool())
		{
			AppearingPannelEff = _buf.ReadInt();
		}
		else
		{
			AppearingPannelEff = null;
		}
		if (_buf.ReadBool())
		{
			AppearingPannelEffDesc = _buf.ReadInt();
		}
		else
		{
			AppearingPannelEffDesc = null;
		}
		BossFlag = _buf.ReadBool();
		BossSupplyBDNum = _buf.ReadInt();
		BossSupplyBDModeID = _buf.ReadInt();
		BDModeID = _buf.ReadInt();
		LevelAmbConfig = _buf.ReadString();
		LevelBgmConfig = _buf.ReadString();
		SceneIcon = _buf.ReadInt();
		LoadingIcon = _buf.ReadInt();
		LoadingScene = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			SceneName = _buf.ReadInt();
		}
		else
		{
			SceneName = null;
		}
		if (_buf.ReadBool())
		{
			SceneDescription = _buf.ReadInt();
		}
		else
		{
			SceneDescription = null;
		}
	}

	public static SceneGameModeConfig DeserializeSceneGameModeConfig(ByteBuf _buf)
	{
		return new SceneGameModeConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -424519840;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ idMS:" + IdMS + ",idScene:" + IdScene + ",idGameMode:" + IdGameMode + ",idPOI:" + IdPOI + ",roleConfig:" + RoleConfig + ",displayPlaymode:" + StringUtil.CollectionToString(DisplayPlaymode) + ",IsMatch:" + IsMatch + ",displayEnvirment:" + StringUtil.CollectionToString(DisplayEnvirment) + ",displayEnemy:" + StringUtil.CollectionToString(DisplayEnemy) + ",displayDrops:" + StringUtil.CollectionToString(DisplayDrops) + ",kPOIResultCheck:" + KPOIResultCheck + ",successType:" + SuccessType + ",successParam:" + SuccessParam + ",autoSuccessTime:" + AutoSuccessTime + ",autoFailTime:" + AutoFailTime + ",prePlotTime:" + PrePlotTime + ",flowMain:" + FlowMain + ",clientFlowStage:" + ClientFlowStage + ",flowStage:" + FlowStage + ",exportAICfg:" + ExportAICfg + ",exportAICfgClient:" + ExportAICfgClient + ",exportPlayerCfg:" + ExportPlayerCfg + ",exportPlayerCfgClient:" + ExportPlayerCfgClient + ",exportTriggerCfg:" + ExportTriggerCfg + ",exportTriggerCfgClient:" + ExportTriggerCfgClient + ",exportVehicleCfg:" + ExportVehicleCfg + ",exportDriftPlatformCfgServer:" + ExportDriftPlatformCfgServer + ",exportAirBoxrCfg:" + ExportAirBoxrCfg + ",exportAirBoxrCfgClient:" + ExportAirBoxrCfgClient + ",exportCompositeOrganServer:" + ExportCompositeOrganServer + ",exportNavMeshLink:" + ExportNavMeshLink + ",exportTurretCfgServer:" + ExportTurretCfgServer + ",exportTurretCfgClient:" + ExportTurretCfgClient + ",exportSoundCfgClient:" + ExportSoundCfgClient + ",AppearingTimeLineId:" + AppearingTimeLineId + ",AppearingPannelMapName:" + AppearingPannelMapName + ",AppearingPannelDesc:" + AppearingPannelDesc + ",AppearingPannelWeather:" + AppearingPannelWeather + ",AppearingPannelWeatherDesc:" + AppearingPannelWeatherDesc + ",AppearingPannelEff:" + AppearingPannelEff + ",AppearingPannelEffDesc:" + AppearingPannelEffDesc + ",BossFlag:" + BossFlag + ",BossSupplyBDNum:" + BossSupplyBDNum + ",BossSupplyBDModeID:" + BossSupplyBDModeID + ",BDModeID:" + BDModeID + ",levelAmbConfig:" + LevelAmbConfig + ",levelBgmConfig:" + LevelBgmConfig + ",SceneIcon:" + SceneIcon + ",LoadingIcon:" + LoadingIcon + ",LoadingScene:" + LoadingScene + ",SceneName:" + SceneName + ",SceneDescription:" + SceneDescription + ",}";
	}
}
