using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine.Timeline;

namespace GF.DarKov.Cutscene;

[Serializable]
[DisplayName("演出总设置轨")]
[MenuCategory("新暗区演出系统")]
[TrackColor(218f / 255f, 165f / 255f, 32f / 255f)]
public sealed class DarKovCutsceneSettingsTrack : DarKovCutsceneTrackBase
{
	public uint cutsceneId;

	public string cutsceneName = string.Empty;

	public new float duration;

	public HMJGEFEIIEA hideOthersMode;

	public uint levelId;

	public bool freezeWorld;

	public bool showMouseCursor;

	public string nativePrefabPath = string.Empty;

	public List<DarKovCutsceneCastEntry> cast = new List<DarKovCutsceneCastEntry>();

	public override string TrackKey => "Track.Settings";

	public DarKovCutsceneCastEntry AMOKONOICCK(int PPOBNPLCMNF)
	{
		if (cast == null)
		{
			return null;
		}
		for (int i = 0; i < cast.Count; i++)
		{
			DarKovCutsceneCastEntry darKovCutsceneCastEntry = cast.get_Item(i);
			if (darKovCutsceneCastEntry != null && darKovCutsceneCastEntry.castId == PPOBNPLCMNF)
			{
				return darKovCutsceneCastEntry;
			}
		}
		return null;
	}

	public float MGPFLJBKMOI(float EPGAACHBBJH)
	{
		if (!(duration > 0f))
		{
			return EPGAACHBBJH;
		}
		return duration;
	}
}
