using System;
using System.Collections.Generic;
using GF.DarKov.IndoorRegion;
using UnityEngine;

namespace GF.DarKov.PlayerLighting;

[Serializable]
public sealed class DarKovPlayerLightingConfig
{
	public const int CurrentSchemaVersion = 2;

	public const int LegacySchemaVersion = 1;

	public int schemaVersion = 2;

	public uint stageId;

	public string sceneName = string.Empty;

	public DarKovPlayerLightingShadowSettings shadowSettings = new DarKovPlayerLightingShadowSettings();

	public List<DarKovPlayerLightingRegionConfig> indoorRegions = new List<DarKovPlayerLightingRegionConfig>();

	public static bool TryDeserializeCurrent(string json, out DarKovPlayerLightingConfig config, out string error)
	{
		config = null;
		error = string.Empty;
		if (string.IsNullOrWhiteSpace(json))
		{
			error = "配置内容为空";
			return false;
		}
		DarKovPlayerLightingConfig darKovPlayerLightingConfig = new DarKovPlayerLightingConfig
		{
			schemaVersion = int.MinValue
		};
		try
		{
			JsonUtility.FromJsonOverwrite(json, darKovPlayerLightingConfig);
		}
		catch (Exception ex)
		{
			error = "JSON 格式无效: " + ex.Message;
			return false;
		}
		if (darKovPlayerLightingConfig.schemaVersion == int.MinValue)
		{
			error = "配置缺少 schemaVersion";
			return false;
		}
		if (!IsSupportedSchemaVersion(darKovPlayerLightingConfig.schemaVersion))
		{
			error = ((darKovPlayerLightingConfig.schemaVersion < 2) ? $"配置版本 {darKovPlayerLightingConfig.schemaVersion} 低于当前支持版本 {2}" : $"配置版本 {darKovPlayerLightingConfig.schemaVersion} 高于当前支持版本 {2}");
			return false;
		}
		darKovPlayerLightingConfig.EnsureDefaults();
		config = darKovPlayerLightingConfig;
		return true;
	}

	public static bool IsSupportedSchemaVersion(int version)
	{
		if (version != 2)
		{
			return version == 1;
		}
		return true;
	}

	public List<string> ResolveIndoorRegions(DarKovIndoorRegionConfig indoorRegionsConfig)
	{
		List<string> list = new List<string>();
		if (schemaVersion != 2)
		{
			return list;
		}
		EnsureDefaults();
		for (int i = 0; i < indoorRegions.Count; i++)
		{
			DarKovPlayerLightingRegionConfig darKovPlayerLightingRegionConfig = indoorRegions.get_Item(i);
			if (darKovPlayerLightingRegionConfig == null)
			{
				continue;
			}
			darKovPlayerLightingRegionConfig.boxes = new List<DarKovPlayerLightingBoxConfig>();
			DarKovIndoorRegionDefinition region = null;
			string error = "Indoor region reference is unavailable: " + darKovPlayerLightingRegionConfig.regionId;
			if (indoorRegionsConfig == null || !string.Equals(indoorRegionsConfig.sceneName, sceneName, StringComparison.Ordinal) || !indoorRegionsConfig.TryGetRegion(darKovPlayerLightingRegionConfig.regionId, out region, out error))
			{
				list.Add("indoorRegions[" + i + "].regionId: " + error);
				continue;
			}
			foreach (DarKovIndoorBoxConfig box in region.boxes)
			{
				darKovPlayerLightingRegionConfig.boxes.Add(new DarKovPlayerLightingBoxConfig
				{
					id = box.id,
					center = new DarKovPlayerLightingFloat3(box.center.x, box.center.y, box.center.z),
					size = new DarKovPlayerLightingFloat3(box.size.x, box.size.y, box.size.z),
					rotationEuler = new DarKovPlayerLightingFloat3(box.rotationEuler.x, box.rotationEuler.y, box.rotationEuler.z)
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
		if (shadowSettings == null)
		{
			shadowSettings = new DarKovPlayerLightingShadowSettings();
		}
		if (indoorRegions == null)
		{
			indoorRegions = new List<DarKovPlayerLightingRegionConfig>();
		}
		for (int i = 0; i < indoorRegions.Count; i++)
		{
			indoorRegions.get_Item(i)?.OIDNMLNFFEI();
		}
	}
}
