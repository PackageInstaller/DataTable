using System;
using System.Collections.Generic;
using GF.DarKov.IndoorRegion;
using UnityEngine;

namespace GF.DarKov.EnvironmentAudio;

[Serializable]
public sealed class DarKovEnvironmentAudioConfig
{
	public const int CurrentSchemaVersion = 5;

	public const int LegacySchemaVersion = 4;

	public int schemaVersion = 5;

	public uint stageId;

	public string sceneName = string.Empty;

	public List<DarKovWeatherAudioConfig> weatherAudios = new List<DarKovWeatherAudioConfig>();

	public List<DarKovAreaAudioConfig> areas = new List<DarKovAreaAudioConfig>();

	public List<DarKovPointAudioGroupConfig> pointGroups = new List<DarKovPointAudioGroupConfig>();

	public List<DarKovRoomAudioConfig> rooms = new List<DarKovRoomAudioConfig>();

	public static bool TryDeserializeCurrent(string json, out DarKovEnvironmentAudioConfig config, out string error)
	{
		config = null;
		error = string.Empty;
		if (string.IsNullOrWhiteSpace(json))
		{
			error = "配置内容为空";
			return false;
		}
		DarKovEnvironmentAudioConfig darKovEnvironmentAudioConfig = new DarKovEnvironmentAudioConfig
		{
			schemaVersion = int.MinValue
		};
		try
		{
			JsonUtility.FromJsonOverwrite(json, darKovEnvironmentAudioConfig);
		}
		catch (Exception ex)
		{
			error = "JSON 格式无效: " + ex.Message;
			return false;
		}
		if (darKovEnvironmentAudioConfig.schemaVersion == int.MinValue)
		{
			error = "配置缺少 schemaVersion";
			return false;
		}
		if (darKovEnvironmentAudioConfig.schemaVersion < 5 && darKovEnvironmentAudioConfig.schemaVersion != 4)
		{
			error = $"配置版本 {darKovEnvironmentAudioConfig.schemaVersion} 低于当前支持版本 {5}";
			return false;
		}
		if (darKovEnvironmentAudioConfig.schemaVersion > 5)
		{
			error = $"配置版本 {darKovEnvironmentAudioConfig.schemaVersion} 高于当前支持版本 {5}";
			return false;
		}
		darKovEnvironmentAudioConfig.EnsureDefaults();
		config = darKovEnvironmentAudioConfig;
		return true;
	}

	public static bool IsSupportedSchemaVersion(int version)
	{
		if (version != 5)
		{
			return version == 4;
		}
		return true;
	}

	public List<string> ResolveIndoorRegions(DarKovIndoorRegionConfig indoorRegionsConfig)
	{
		List<string> list = new List<string>();
		if (schemaVersion != 5)
		{
			return list;
		}
		EnsureDefaults();
		for (int i = 0; i < rooms.Count; i++)
		{
			DarKovRoomAudioConfig darKovRoomAudioConfig = rooms.get_Item(i);
			if (darKovRoomAudioConfig == null)
			{
				continue;
			}
			darKovRoomAudioConfig.boxes = new List<DarKovAudioBoxConfig>();
			DarKovIndoorRegionDefinition region = null;
			string error = "Indoor region reference is unavailable: " + darKovRoomAudioConfig.regionId;
			if (indoorRegionsConfig == null || !string.Equals(indoorRegionsConfig.sceneName, sceneName, StringComparison.Ordinal) || !indoorRegionsConfig.TryGetRegion(darKovRoomAudioConfig.regionId, out region, out error))
			{
				list.Add("rooms[" + i + "].regionId: " + error);
				continue;
			}
			foreach (DarKovIndoorBoxConfig box in region.boxes)
			{
				darKovRoomAudioConfig.boxes.Add(new DarKovAudioBoxConfig
				{
					id = box.id,
					center = new DarKovAudioFloat3(box.center.x, box.center.y, box.center.z),
					size = new DarKovAudioFloat3(box.size.x, box.size.y, box.size.z),
					rotationEuler = new DarKovAudioFloat3(box.rotationEuler.x, box.rotationEuler.y, box.rotationEuler.z)
				});
			}
		}
		return list;
	}

	public void EnsureDefaults()
	{
		if (sceneName == null)
		{
			sceneName = string.Empty;
		}
		if (weatherAudios == null)
		{
			weatherAudios = new List<DarKovWeatherAudioConfig>();
		}
		if (areas == null)
		{
			areas = new List<DarKovAreaAudioConfig>();
		}
		if (pointGroups == null)
		{
			pointGroups = new List<DarKovPointAudioGroupConfig>();
		}
		if (rooms == null)
		{
			rooms = new List<DarKovRoomAudioConfig>();
		}
		for (int i = 0; i < areas.Count; i++)
		{
			areas.get_Item(i)?.EnsureDefaults();
		}
		for (int j = 0; j < pointGroups.Count; j++)
		{
			pointGroups.get_Item(j)?.EnsureDefaults();
		}
		for (int k = 0; k < rooms.Count; k++)
		{
			rooms.get_Item(k)?.EnsureDefaults();
		}
	}
}
