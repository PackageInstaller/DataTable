using System;
using System.Collections.Generic;
using UnityEngine;

namespace GF.DarKov.IndoorRegion;

[Serializable]
public sealed class DarKovIndoorRegionConfig
{
	public const int CurrentSchemaVersion = 1;

	public int schemaVersion = 1;

	public string sceneName = string.Empty;

	public List<DarKovIndoorRegionDefinition> regions = new List<DarKovIndoorRegionDefinition>();

	public static bool TryDeserializeCurrent(string json, out DarKovIndoorRegionConfig config, out string error)
	{
		config = null;
		error = string.Empty;
		DarKovIndoorRegionConfig darKovIndoorRegionConfig = new DarKovIndoorRegionConfig
		{
			schemaVersion = int.MinValue
		};
		try
		{
			if (string.IsNullOrWhiteSpace(json))
			{
				throw new ArgumentException("Configuration JSON is empty.");
			}
			JsonUtility.FromJsonOverwrite(json, darKovIndoorRegionConfig);
			if (darKovIndoorRegionConfig.schemaVersion != 1)
			{
				throw new ArgumentException("Unsupported indoor region schema: " + darKovIndoorRegionConfig.schemaVersion);
			}
			if (!ACEIBCFJFLL.BBANAEOCGGG(darKovIndoorRegionConfig.sceneName, out error))
			{
				return false;
			}
			darKovIndoorRegionConfig.EnsureDefaults();
			config = darKovIndoorRegionConfig;
			return true;
		}
		catch (Exception ex)
		{
			error = ex.Message;
			return false;
		}
	}

	public void EnsureDefaults()
	{
		if (sceneName == null)
		{
			sceneName = string.Empty;
		}
		if (regions == null)
		{
			regions = new List<DarKovIndoorRegionDefinition>();
		}
		foreach (DarKovIndoorRegionDefinition region in regions)
		{
			region?.EnsureDefaults();
		}
	}

	public bool TryGetRegion(string id, out DarKovIndoorRegionDefinition region, out string error)
	{
		region = null;
		error = "Indoor region reference is missing: " + id;
		if (string.IsNullOrWhiteSpace(id))
		{
			return false;
		}
		foreach (DarKovIndoorRegionDefinition region2 in regions)
		{
			if (region2 != null && string.Equals(region2.id, id, StringComparison.Ordinal))
			{
				if (region != null)
				{
					region = null;
					error = "Duplicate indoor region ID: " + id;
					return false;
				}
				region = region2;
			}
		}
		if (region == null)
		{
			return false;
		}
		if (!JKNPCEIAHPC.KABPPECBFNI(region, out error))
		{
			region = null;
			return false;
		}
		error = string.Empty;
		return true;
	}
}
