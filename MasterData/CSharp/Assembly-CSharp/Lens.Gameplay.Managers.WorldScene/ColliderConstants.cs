namespace Lens.Gameplay.Managers.WorldScene;

public static class ColliderConstants
{
	public enum AttribMask : uint
	{
		None = 0u,
		Terrain = 1u,
		Convex = 2u,
		Trigger = 4u
	}

	public const string bakeFileName = "ast_collider_";

	public const string assetPath = "Assets/ResourcesAssets/";

	public const string dataFilePath = "Scene";

	public const string computeShaderPath = "Assets/Scripts/Gameplay/Manager/WorldScene/Collider/Editor/ColliderPointCompute.compute";

	public static readonly int sampleBatchCount = 2048;

	public static readonly int maxCollider = 200;

	public static readonly float maxRayLength = 20f;

	public static readonly int bakeLodDecrease = 0;

	public static readonly int BOUNDS_SIZE_TO_WARN = 1024;

	public static string GetSceneColliderPrefabFolder(string sceneName, string platformName)
	{
		return "Assets/ResourcesAssets/Scene/" + platformName + "/StreamingScene/" + sceneName + "/ColliderPrefab";
	}

	public static string GetWPSceneColliderPrefabFolder(string sceneName, string platformName)
	{
		return "Assets/ResourcesAssets/Scene/" + platformName + "/StreamingScene/" + sceneName + "/ColliderPrefab_WP";
	}

	public static string GetColliderPrefabPath(string sceneName, string platformName, string prefabName)
	{
		return "Assets/ResourcesAssets/Scene/" + platformName + "/StreamingScene/" + sceneName + "/ColliderPrefab/" + prefabName + ".prefab";
	}

	public static string GetWPColliderPrefabPath(string sceneName, string platformName, string prefabName)
	{
		return "Assets/ResourcesAssets/Scene/" + platformName + "/StreamingScene/" + sceneName + "/ColliderPrefab_WP/" + prefabName + ".prefab";
	}

	public static string GetColliderInfoBytePath(string sceneName, string platformName)
	{
		return "Assets/ResourcesAssets/Scene/" + platformName + "/StreamingScene/" + sceneName + "/Collider/Binary/colliderInfo.bytes";
	}

	public static string GetColliderBlockBytePath(string sceneName, string platformName)
	{
		return "Assets/ResourcesAssets/Scene/" + platformName + "/StreamingScene/" + sceneName + "/Collider/Binary/colliderBlock.bytes";
	}

	public static string GetCommonColliderMeshPath(string platformName, string meshName)
	{
		return "Scene/" + platformName + "/CommonResource/Mesh/" + meshName;
	}

	public static string GetTerrainColliderMeshPath(string sceneName, string platformName, string meshName)
	{
		return "Scene/" + platformName + "/StreamingScene/" + sceneName + "/Visible/TerrainRenderer/" + meshName;
	}

	public static string GetSceneConfigPath(string sceneName, string platformName)
	{
		return GetSceneBlockFolder(sceneName, platformName) + "ast_" + sceneName + "_config.asset";
	}

	public static string GetSceneColliderConfigPath(string sceneName, string platformName)
	{
		return GetSceneBlockFolder(sceneName, platformName) + "ast_" + sceneName + "_collider_config.asset";
	}

	public static string GetSceneColliderConfigNewPath(string sceneName, string platformName)
	{
		return GetSceneBlockNewFolder(sceneName, platformName) + "sceneColliderData.asset";
	}

	public static string GetWPSceneColliderConfigPath(string sceneName, string platformName)
	{
		return GetSceneBlockNewFolder(sceneName, platformName) + "sceneColliderData_wp.asset";
	}

	public static string GetWPSceneColliderConfigBytesPath(string sceneName, string platformName)
	{
		return GetSceneBlockNewFolder(sceneName, platformName) + "sceneColliderData_wp.bytes";
	}

	public static string GetSceneColliderConfigNewBytesPath(string sceneName, string platformName)
	{
		return GetSceneBlockNewFolder(sceneName, platformName) + "sceneColliderData.bytes";
	}

	public static string GetSceneBlockFolder(string sceneName, string platformName)
	{
		return "Assets/ResourcesAssets/Scene/" + platformName + "/StreamingScene/" + sceneName + "/Collider/";
	}

	public static string GetSceneBlockNewFolder(string sceneName, string platformName)
	{
		return "Assets/ResourcesAssets/Scene/" + platformName + "/StreamingScene/" + sceneName + "/ColliderConfig/";
	}

	public static string GetSceneBlockFullFolder(string sceneName, string platformName)
	{
		return "Assets/ResourcesAssets/Scene/" + platformName + "/StreamingScene/" + sceneName + "/Collider/";
	}

	public static string GetColliderPrefabFolder(string platformName)
	{
		return "Assets/ResourcesAssets/Scene/" + platformName + "/ColliderPrefab/";
	}
}
