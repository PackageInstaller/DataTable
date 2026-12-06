using System;

namespace GF.DarKov.ECS;

[Serializable]
public class DarKovPlayableAssetExportData
{
	public int ExportVersion = 2;

	public uint ClipId;

	public string ClipName;

	public string AssetType;

	public string TaskType;

	public string AssetJson;

	public int TrackOrder;

	public int ClipOrder;

	public float StartTime;

	public float Duration;

	public float UpdateInterval;

	public EOOBCALLNAF UpdateType;

	public string Parameter;
}
