using System;

namespace GF.DarKov.LevelFlow;

[Serializable]
public sealed class DarKovLevelStopData
{
	public uint mapId;

	public int difficulty;

	public uint openingCutsceneId;

	public uint openingAvgId;

	public bool playOpening = true;

	public bool canSkip = true;

	public bool onlyFirstTime;

	public string comment;
}
