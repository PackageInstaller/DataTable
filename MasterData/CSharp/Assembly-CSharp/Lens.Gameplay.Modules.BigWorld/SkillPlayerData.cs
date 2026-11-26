using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class SkillPlayerData
{
	public int skillId;

	public List<FrameCountData> frameCountDict = new List<FrameCountData>();

	public List<string> skillTrackDataPaths = new List<string>();

	public List<BehaviorlineTrackControlData> skillTrackDatas = new List<BehaviorlineTrackControlData>();

	public TrackGroupHideData TrackGroupHideData;
}
