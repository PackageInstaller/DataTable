using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;
using cfg.AI;

namespace cfg.common;

public sealed class PVEModeConfig : BeanBase
{
	public readonly int Index;

	public readonly int IdMS;

	public readonly int GroupID;

	public readonly int KPOIResultCheck;

	public readonly int SuccessType;

	public readonly long SuccessParam;

	public readonly int AutoSuccessTime;

	public readonly int AutoFailTime;

	public readonly float PrePlotTime;

	public readonly bool IsSingletonPVEMode;

	public readonly string SubServerFlowMain;

	public readonly string SubClientFlowStage;

	public readonly string SubFlowStage;

	public readonly string ExportAICfg;

	public readonly string ExportPlayerCfg;

	public readonly string ExportTriggerCfg;

	public readonly string ExportTriggerCfgClient;

	public readonly string ExportDriftPlatformCfgServer;

	public readonly string ExportAirBoxrCfg;

	public readonly string ExportAirBoxrCfgClient;

	public readonly string ExportCompositeOrganServer;

	public readonly string ExportNavMeshLink;

	public readonly string ExportSoundCfgClient;

	public readonly int GroupLevel;

	public readonly int AreaLevel;

	public readonly Dictionary<LevelType, List<int>> DropItemGroupConfig;

	public readonly int AppearingTimeLineId;

	public readonly int? AppearingPannelMapName;

	public readonly int? AppearingPannelDesc;

	public readonly int? AppearingPannelWeather;

	public readonly int? AppearingPannelWeatherDesc;

	public readonly int? AppearingPannelEff;

	public readonly int? AppearingPannelEffDesc;

	public const int __ID__ = -1161924511;

	public PVEModeConfig(ByteBuf _buf)
	{
		Index = _buf.ReadInt();
		IdMS = _buf.ReadInt();
		GroupID = _buf.ReadInt();
		KPOIResultCheck = _buf.ReadInt();
		SuccessType = _buf.ReadInt();
		SuccessParam = _buf.ReadLong();
		AutoSuccessTime = _buf.ReadInt();
		AutoFailTime = _buf.ReadInt();
		PrePlotTime = _buf.ReadFloat();
		IsSingletonPVEMode = _buf.ReadBool();
		SubServerFlowMain = _buf.ReadString();
		SubClientFlowStage = _buf.ReadString();
		SubFlowStage = _buf.ReadString();
		ExportAICfg = _buf.ReadString();
		ExportPlayerCfg = _buf.ReadString();
		ExportTriggerCfg = _buf.ReadString();
		ExportTriggerCfgClient = _buf.ReadString();
		ExportDriftPlatformCfgServer = _buf.ReadString();
		ExportAirBoxrCfg = _buf.ReadString();
		ExportAirBoxrCfgClient = _buf.ReadString();
		ExportCompositeOrganServer = _buf.ReadString();
		ExportNavMeshLink = _buf.ReadString();
		ExportSoundCfgClient = _buf.ReadString();
		GroupLevel = _buf.ReadInt();
		AreaLevel = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		DropItemGroupConfig = new Dictionary<LevelType, List<int>>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			LevelType key = (LevelType)_buf.ReadInt();
			int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
			List<int> list = new List<int>(num2);
			for (int j = 0; j < num2; j++)
			{
				int item = _buf.ReadInt();
				list.Add(item);
			}
			DropItemGroupConfig.Add(key, list);
		}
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
	}

	public static PVEModeConfig DeserializePVEModeConfig(ByteBuf _buf)
	{
		return new PVEModeConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -1161924511;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ index:" + Index + ",idMS:" + IdMS + ",groupID:" + GroupID + ",kPOIResultCheck:" + KPOIResultCheck + ",successType:" + SuccessType + ",successParam:" + SuccessParam + ",autoSuccessTime:" + AutoSuccessTime + ",autoFailTime:" + AutoFailTime + ",prePlotTime:" + PrePlotTime + ",isSingletonPVEMode:" + IsSingletonPVEMode + ",subServerFlowMain:" + SubServerFlowMain + ",subClientFlowStage:" + SubClientFlowStage + ",subFlowStage:" + SubFlowStage + ",exportAICfg:" + ExportAICfg + ",exportPlayerCfg:" + ExportPlayerCfg + ",exportTriggerCfg:" + ExportTriggerCfg + ",exportTriggerCfgClient:" + ExportTriggerCfgClient + ",exportDriftPlatformCfgServer:" + ExportDriftPlatformCfgServer + ",exportAirBoxrCfg:" + ExportAirBoxrCfg + ",exportAirBoxrCfgClient:" + ExportAirBoxrCfgClient + ",exportCompositeOrganServer:" + ExportCompositeOrganServer + ",exportNavMeshLink:" + ExportNavMeshLink + ",exportSoundCfgClient:" + ExportSoundCfgClient + ",groupLevel:" + GroupLevel + ",areaLevel:" + AreaLevel + ",dropItemGroupConfig:" + StringUtil.CollectionToString(DropItemGroupConfig) + ",AppearingTimeLineId:" + AppearingTimeLineId + ",AppearingPannelMapName:" + AppearingPannelMapName + ",AppearingPannelDesc:" + AppearingPannelDesc + ",AppearingPannelWeather:" + AppearingPannelWeather + ",AppearingPannelWeatherDesc:" + AppearingPannelWeatherDesc + ",AppearingPannelEff:" + AppearingPannelEff + ",AppearingPannelEffDesc:" + AppearingPannelEffDesc + ",}";
	}
}
