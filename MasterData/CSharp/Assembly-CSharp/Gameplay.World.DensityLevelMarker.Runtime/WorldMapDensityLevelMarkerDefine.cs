namespace Gameplay.World.DensityLevelMarker.Runtime;

public class WorldMapDensityLevelMarkerDefine
{
	public const int DensityCheckLength = 40;

	public const int LengthDivideFactor = 10;

	public const string DataPrePath = "Assets/ResourcesAssets/";

	public const string DataPath = "World/DensityMarker/ast_worldmap_density_level_marker_data.asset";

	public static readonly int[] LevelCosts = new int[4] { 12, 15, 21, 25 };
}
