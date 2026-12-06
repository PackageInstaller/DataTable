using System;
using System.Collections.Generic;

namespace GF.DarKov.Cutscene;

[Serializable]
public sealed class DarKovCutsceneData
{
	public int exportVersion;

	public uint id;

	public string name;

	public float duration;

	public int hideOthersMode;

	public bool freezeWorld;

	public bool showMouseCursor;

	public string nativePrefabPath;

	public uint levelId;

	public string sourceGuid;

	public string exportTime;

	public List<DarKovCutsceneCastData> cast = new List<DarKovCutsceneCastData>();

	public List<DarKovCutsceneTrackData> tracks = new List<DarKovCutsceneTrackData>();
}
