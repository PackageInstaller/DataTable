using Azur.Core.Collection;

namespace Azur.Core.MMap;

public static class AzurConfigGenericExtensions
{
	public static ConfigObject AsConfigObject<T>(this T config) where T : unmanaged, IAzurConfig
	{
		return new ConfigObject(config.pointerOffset, typeof(T));
	}

	public static ConfigObject AsConfigObject(this IAzurConfig config)
	{
		return new ConfigObject(config.pointerOffset, config.GetType());
	}

	public static UObjectArray<T> AsRealConfigArray<T>(this ConfigArray<UObjectId> uidArray) where T : unmanaged, IAzurConfig
	{
		return new UObjectArray<T>(uidArray);
	}

	public static ConfigInterfaceArray<T> AsInterfaceArray<T>(this ConfigArray<UObjectId> uidArray) where T : IAzurConfig
	{
		return new ConfigInterfaceArray<T>(uidArray);
	}

	public static TSource FirstOrDefault<TSource>(this ConfigArray<TSource> source) where TSource : unmanaged, IAzurConfig
	{
		if (source.Length <= 0)
		{
			return default;
		}
		return source[0];
	}
}
