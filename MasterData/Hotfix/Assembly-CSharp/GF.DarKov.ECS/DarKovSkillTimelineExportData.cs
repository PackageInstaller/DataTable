using System;
using System.Collections.Generic;

namespace GF.DarKov.ECS;

[Serializable]
public class DarKovSkillTimelineExportData
{
	public int ExportVersion = 2;

	public string TimelineName;

	public float Duration;

	public float MaxTimelineDuration = 999f;

	public List<DarKovTrackExportData> Tracks = new List<DarKovTrackExportData>();

	public bool HasReadyClip;

	public bool HasStiffnessClip;
}
