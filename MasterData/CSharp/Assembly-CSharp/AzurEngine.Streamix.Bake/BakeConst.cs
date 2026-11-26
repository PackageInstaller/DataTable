using System;

namespace AzurEngine.Streamix.Bake;

public static class BakeConst
{
	public const string RESOURCE_ROOT = "Assets/ResourcesAssets";

	public const string STREAMIX_ROOT = "World/Streamix";

	public const string STREAMIX_CL = "[Streamix] Bake Assets";

	public static string GetPlatformDir(Platform platform)
	{
		return platform switch
		{
			Platform.Common => "Common", 
			Platform.Standalone => "Standalone", 
			Platform.Mobile => "Mobile", 
			_ => "Common", 
		};
	}

	public static string GetPlatformPrefix(Platform platform)
	{
		return platform switch
		{
			Platform.Common => "C_", 
			Platform.Standalone => "S_", 
			Platform.Mobile => "M_", 
			_ => "C_", 
		};
	}

	public static string GetBasePath(Platform platform, string sceneName)
	{
		string platformDir = GetPlatformDir(platform);
		if (platform == Platform.Common || string.IsNullOrEmpty(sceneName))
		{
			return "World/Streamix/" + platformDir;
		}
		return "World/Streamix/" + platformDir + "/" + sceneName;
	}

	public static string GetDataPath(Platform platform)
	{
		return "Assets/ResourcesAssets/World/Streamix/" + GetPlatformDir(platform) + "/ast_streamix_datas.asset";
	}

	public static string GetShaderOverridePreloadPath(Platform platform)
	{
		return "Assets/ResourcesAssets/World/Streamix/" + GetPlatformDir(platform) + "/ast_streamix_shaders.asset";
	}

	public static string GetPrefabPath(Platform platform, string sceneName, string prefabName)
	{
		return "Assets/ResourcesAssets/" + GetBasePath(platform, sceneName) + "/" + prefabName;
	}

	public static string GetMeshPath(Platform platform, string sceneName, string prefabName, string assetName)
	{
		return "Assets/ResourcesAssets/" + GetBasePath(platform, sceneName) + "/" + prefabName + "/Meshes/" + assetName + ".asset";
	}

	public static string GetMaterialPath(Platform platform, string sceneName, string prefabName, string assetName)
	{
		return "Assets/ResourcesAssets/" + GetBasePath(platform, sceneName) + "/" + prefabName + "/Materials/" + assetName + ".asset";
	}

	public static string SanitizePathName(string name)
	{
		return name.Replace(' ', '_');
	}

	public static string BuildAssetName(string prefix, string originalName)
	{
		string text = originalName.ToLower().Replace(' ', '_');
		if (text.StartsWith(prefix))
		{
			return text;
		}
		return prefix + text;
	}

	public static bool TryParsePlatform(string name, out Platform platform)
	{
		if (!string.IsNullOrEmpty(name))
		{
			if (name.Equals("Common", StringComparison.OrdinalIgnoreCase))
			{
				platform = Platform.Common;
				return true;
			}
			if (name.Equals("Standalone", StringComparison.OrdinalIgnoreCase))
			{
				platform = Platform.Standalone;
				return true;
			}
			if (name.Equals("Mobile", StringComparison.OrdinalIgnoreCase))
			{
				platform = Platform.Mobile;
				return true;
			}
		}
		platform = Platform.Common;
		return false;
	}
}
