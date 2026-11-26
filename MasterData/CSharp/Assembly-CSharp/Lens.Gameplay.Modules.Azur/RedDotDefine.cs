namespace Lens.Gameplay.Modules.Azur;

public static class RedDotDefine
{
	public const string PATH_NORMAL = "UI/CommonPrefabs/reddotNormal.prefab";

	public const string PATH_SMALL = "UI/CommonPrefabs/reddotSmall.prefab";

	public const string PATH_NEW = "UI/CommonPrefabs/reddotNew.prefab";

	public static string GetPrefabPath(ERedDotRenderType type)
	{
		return type switch
		{
			ERedDotRenderType.Small => "UI/CommonPrefabs/reddotSmall.prefab", 
			ERedDotRenderType.New => "UI/CommonPrefabs/reddotNew.prefab", 
			_ => "UI/CommonPrefabs/reddotNormal.prefab", 
		};
	}
}
