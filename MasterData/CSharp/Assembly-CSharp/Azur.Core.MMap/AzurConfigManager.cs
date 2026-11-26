using System;

namespace Azur.Core.MMap;

public class AzurConfigManager : IDisposable
{
	private static AzurConfigManager _instance;

	private AzurConfigManagerInRuntime _azurConfigManagerInRuntime;

	public static AzurConfigManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new AzurConfigManager();
				_instance.Init();
			}
			return _instance;
		}
	}

	public ConfigConvertPool configConvertPool { get; private set; }

	private void Init()
	{
		_azurConfigManagerInRuntime = new AzurConfigManagerInRuntime();
		configConvertPool = new ConfigConvertPool(1000);
	}

	public void Refresh()
	{
		Dispose();
		Init();
	}

	public TConfig GetConfig<TConfig, TKey>(TKey key) where TConfig : unmanaged, IAzurConfig where TKey : unmanaged
	{
		return new TConfig
		{
			pointerOffset = GetConfigPointer(key, typeof(TConfig)).pointerOffset
		};
	}

	public ConfigObject GetConfigPointer<TKey>(TKey key, Type configType) where TKey : unmanaged
	{
		return _azurConfigManagerInRuntime.GetConfigPointer(key, configType);
	}

	public ConfigObject UpdateConfig<TKey>(TKey key, Type configType)
	{
		throw new Exception("Dont use in runtime.");
	}

	public ConfigObject WriteTempConfig(object source)
	{
		throw new Exception("Dont use in runtime.");
	}

	public void Dispose()
	{
		_azurConfigManagerInRuntime?.Dispose();
		_azurConfigManagerInRuntime = null;
		configConvertPool.Clear();
	}
}
