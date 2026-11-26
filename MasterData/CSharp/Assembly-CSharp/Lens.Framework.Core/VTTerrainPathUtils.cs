namespace Lens.Framework.Core;

public static class VTTerrainPathUtils
{
	public const string AssetFolder = "Assets/ResourcesAssets/";

	public const string VTFolder = "Scene/VT/";

	public const string FullFolder = "Assets/ResourcesAssets/Scene/VT/";

	public const string BasePath = "Scene/VT/ast_terrain_vt_config.asset";

	public const string MobileOverride = "Scene/VT/ast_terrain_vt_config_Mobile.asset";

	private const string ResTemplate = "vt_{0}_{1}.asset";

	public static string GetAssetName(string scene, string platform)
	{
		return $"vt_{scene}_{platform}.asset";
	}

	public static string GetAssetPath(string scene, string platform)
	{
		return "Assets/ResourcesAssets/Scene/VT/" + GetAssetName(scene, platform);
	}

	public static string GetResPath(string scene, string platform)
	{
		return "Scene/VT/" + GetAssetName(scene, platform);
	}
}
