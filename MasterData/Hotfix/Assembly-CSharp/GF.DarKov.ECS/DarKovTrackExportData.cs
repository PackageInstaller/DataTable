using System;
using System.Collections.Generic;

namespace GF.DarKov.ECS;

[Serializable]
public class DarKovTrackExportData
{
	public int ExportVersion = 1;

	public string TrackName;

	public string TrackType;

	public int TrackOrder;

	public float Duration;

	public List<DarKovPlayableAssetExportData> ClipDatas = new List<DarKovPlayableAssetExportData>();
}
