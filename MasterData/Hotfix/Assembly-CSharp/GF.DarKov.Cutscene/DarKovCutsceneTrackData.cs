using System;
using System.Collections.Generic;

namespace GF.DarKov.Cutscene;

[Serializable]
public sealed class DarKovCutsceneTrackData
{
	public string trackKey;

	public string trackName;

	public int trackOrder;

	public int castId;

	public string groupPath;

	public List<DarKovCutsceneMarkData> marks = new List<DarKovCutsceneMarkData>();
}
