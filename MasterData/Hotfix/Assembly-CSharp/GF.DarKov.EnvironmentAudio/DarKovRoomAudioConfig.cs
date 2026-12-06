using System;
using System.Collections.Generic;

namespace GF.DarKov.EnvironmentAudio;

[Serializable]
public sealed class DarKovRoomAudioConfig
{
	public string id = string.Empty;

	public string regionId = string.Empty;

	public int audioId;

	public int priority;

	public List<DarKovRoomVoiceAisacConfig> roomVoiceAisacs = new List<DarKovRoomVoiceAisacConfig>();

	public List<DarKovCategoryAisacConfig> categoryAisacs = new List<DarKovCategoryAisacConfig>();

	public List<DarKovAudioBoxConfig> boxes = new List<DarKovAudioBoxConfig>();

	public List<DarKovRoomEntranceConfig> entrances = new List<DarKovRoomEntranceConfig>();

	public void EnsureDefaults()
	{
		if (regionId == null)
		{
			regionId = string.Empty;
		}
		if (id == null)
		{
			id = string.Empty;
		}
		if (roomVoiceAisacs == null)
		{
			roomVoiceAisacs = new List<DarKovRoomVoiceAisacConfig>();
		}
		if (categoryAisacs == null)
		{
			categoryAisacs = new List<DarKovCategoryAisacConfig>();
		}
		for (int i = 0; i < roomVoiceAisacs.Count; i++)
		{
			roomVoiceAisacs.get_Item(i)?.EnsureDefaults();
		}
		for (int j = 0; j < categoryAisacs.Count; j++)
		{
			categoryAisacs.get_Item(j)?.EnsureDefaults();
		}
		if (boxes == null)
		{
			boxes = new List<DarKovAudioBoxConfig>();
		}
		if (entrances == null)
		{
			entrances = new List<DarKovRoomEntranceConfig>();
		}
		for (int k = 0; k < boxes.Count; k++)
		{
			boxes.get_Item(k)?.EnsureDefaults();
		}
		for (int l = 0; l < entrances.Count; l++)
		{
			entrances.get_Item(l)?.EnsureDefaults();
		}
	}
}
