namespace Azur.Core.MMap;

public static class AzurConfigConst
{
	public const string ConfigFilePath = "Assets/ResourcesAssets/Config/VString/AzurConfig/AzurConfig.bytes";

	public const int Version = 6;

	public const int ItemHeaderSize = 24;

	public const int PointerSize = 4;

	public const int StartPosition = 20;

	public static bool isBuilding = false;

	public static bool readFromBytes = true;

	public static bool readFromCache = false;

	public static bool readFromTempBytes = false;
}
