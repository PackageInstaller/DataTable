namespace Gameplay.World.DensityLevelMarker.Runtime;

public class DensityLevelMarkerDefine
{
	public const DensityLevelMarkerData.EDensityLevel HighestPriority = DensityLevelMarkerData.EDensityLevel.XHighPriority;

	public const DensityLevelMarkerData.EDensitySettingLevel HighestSettingLevel = DensityLevelMarkerData.EDensitySettingLevel.XHigh;

	public const string DataPrePath = "Assets/ResourcesAssets/";

	public const string DataPath = "World/DensityMarker/ast_density_level_marker_data.asset";

	public static DensityLevelMarkerData.EDensityLevel GetLowestVisiblePriority(DensityLevelMarkerData.EDensitySettingLevel settingLevel)
	{
		return settingLevel switch
		{
			DensityLevelMarkerData.EDensitySettingLevel.Low => DensityLevelMarkerData.EDensityLevel.XHighPriority, 
			DensityLevelMarkerData.EDensitySettingLevel.Medium => DensityLevelMarkerData.EDensityLevel.HighPriority, 
			DensityLevelMarkerData.EDensitySettingLevel.High => DensityLevelMarkerData.EDensityLevel.MediumPriority, 
			DensityLevelMarkerData.EDensitySettingLevel.XHigh => DensityLevelMarkerData.EDensityLevel.LowPriority, 
			_ => DensityLevelMarkerData.EDensityLevel.Invalid, 
		};
	}

	public static bool IsVisibleAtSetting(DensityLevelMarkerData.EDensityLevel priority, DensityLevelMarkerData.EDensitySettingLevel settingLevel)
	{
		DensityLevelMarkerData.EDensityLevel lowestVisiblePriority = GetLowestVisiblePriority(settingLevel);
		if (lowestVisiblePriority != DensityLevelMarkerData.EDensityLevel.Invalid && priority >= DensityLevelMarkerData.EDensityLevel.XHighPriority)
		{
			return priority <= lowestVisiblePriority;
		}
		return false;
	}

	public static DensityLevelMarkerData.EDensityLevel GetFirstHiddenPriority(DensityLevelMarkerData.EDensitySettingLevel settingLevel)
	{
		return settingLevel switch
		{
			DensityLevelMarkerData.EDensitySettingLevel.Low => DensityLevelMarkerData.EDensityLevel.HighPriority, 
			DensityLevelMarkerData.EDensitySettingLevel.Medium => DensityLevelMarkerData.EDensityLevel.MediumPriority, 
			DensityLevelMarkerData.EDensitySettingLevel.High => DensityLevelMarkerData.EDensityLevel.LowPriority, 
			_ => DensityLevelMarkerData.EDensityLevel.Invalid, 
		};
	}
}
