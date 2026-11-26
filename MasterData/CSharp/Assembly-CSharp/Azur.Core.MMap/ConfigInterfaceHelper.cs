using System;

namespace Azur.Core.MMap;

public static class ConfigInterfaceHelper
{
	public static ConfigInterfaceHandle ReadAsInterface(this UObjectId uid)
	{
		return ConfigUObjectTable.GetConfigObject(uid).ReadAsInterface();
	}

	public static ConfigInterfaceHandle ReadAsInterface(this ConfigObject obj)
	{
		if (!obj.isValid)
		{
			return default;
		}
		if (ConfigInterfacePool.Instance.Get(obj.runtimeType) is IAzurConfig azurConfig)
		{
			azurConfig.pointerOffset = obj.pointerOffset;
			return new ConfigInterfaceHandle(azurConfig);
		}
		return default;
	}

	public static ConfigInterfaceHandle ReadAsInterface<T>(this UObjectId uid, out T realConfig)
	{
		return ConfigUObjectTable.GetConfigObject(uid).ReadAsInterface<T>(out realConfig);
	}

	public static ConfigInterfaceHandle ReadAsInterface<T>(this ConfigObject obj, out T realConfig)
	{
		if (!obj.isValid)
		{
			realConfig = default;
			return default;
		}
		if (!typeof(T).IsAssignableFrom(obj.runtimeType))
		{
			realConfig = default;
			return default;
		}
		ConfigInterfaceHandle result = obj.ReadAsInterface();
		realConfig = result.TryAs<T>();
		return result;
	}

	public static IAzurConfig CloneInterfaceObject(this IAzurConfig config)
	{
		if (config == null)
		{
			return null;
		}
		IAzurConfig obj = Activator.CreateInstance(config.GetType()) as IAzurConfig;
		obj.pointerOffset = config.pointerOffset;
		return obj;
	}
}
