namespace IQIGame.Onigao.Framework;

public static class FramePathConsts
{
	public const string SpriteAtlasExtension = ".spriteatlas";

	public const string ResPathPrefix = "Res/";

	public const string MediaPath = "Media/";

	public const string PrefabExtension = ".prefab";

	public const string AssetBundleExtension = ".ab";

	public const ulong AssetBundleEncryptOffset = 16uL;

	public const string AssetbundleLoadPath = "bundles/";

	public const string ResManifestFilePath = "resmainfest.ab";

	public const string ResManifestBinaryConfigName = "resmanifest.bytes";

	public const string BytesExtension = ".bytes";

	public static string PersistentDataPath => Singleton<FilePathHelper>.Instance.PersistentDataPath;
}
