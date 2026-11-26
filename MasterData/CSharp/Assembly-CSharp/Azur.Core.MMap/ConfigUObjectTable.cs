namespace Azur.Core.MMap;

public static class ConfigUObjectTable
{
	public static TConfig GetConfig<TConfig>(string path) where TConfig : unmanaged, IAzurConfig
	{
		UObjectId key = new UObjectId(path, 0L);
		return AzurConfigManager.Instance.GetConfig<TConfig, UObjectId>(key);
	}

	public static TConfig GetConfig<TConfig>(VString path) where TConfig : unmanaged, IAzurConfig
	{
		UObjectId key = new UObjectId(path, 0L);
		return AzurConfigManager.Instance.GetConfig<TConfig, UObjectId>(key);
	}

	public static TConfig GetConfig<TConfig>(UObjectId uid) where TConfig : unmanaged, IAzurConfig
	{
		return AzurConfigManager.Instance.GetConfig<TConfig, UObjectId>(uid);
	}

	public static ConfigObject GetConfigObject(string path)
	{
		return GetConfigObject(new UObjectId(path, 0L));
	}

	public static ConfigObject GetConfigObject(VString path)
	{
		return GetConfigObject(new UObjectId(path, 0L));
	}

	public static ConfigObject GetConfigObject(UObjectId uid)
	{
		if (!uid.isValid)
		{
			return default;
		}
		return AzurConfigManager.Instance.GetConfigPointer(uid, typeof(UObjectId));
	}

	public static ConfigObject UpdateConfig(UObjectId uid)
	{
		return default;
	}
}
