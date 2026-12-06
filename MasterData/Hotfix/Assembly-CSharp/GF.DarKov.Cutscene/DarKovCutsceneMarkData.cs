using System;

namespace GF.DarKov.Cutscene;

[Serializable]
public sealed class DarKovCutsceneMarkData
{
	public string taskKey;

	public string markName;

	public float startTime;

	public float duration;

	public int updateType;

	public int markOrder;

	public DarKovCutsceneMarkParam param = new DarKovCutsceneMarkParam();
}
