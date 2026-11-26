using System;
using System.Collections.Generic;
using System.IO;
using Azur.Core.Collection;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Azur.Core.MMap;

public class AzurConfigManagerInRuntime : IDisposable
{
	private IMemoryReader _readStream;

	private Dictionary<Type, AzurConfigTitleItem> _typeMap = new Dictionary<Type, AzurConfigTitleItem>();

	public AzurConfigManagerInRuntime()
	{
		Init();
	}

	public void ReInit()
	{
		Init();
	}

	private void Init()
	{
		if (_readStream != null)
		{
			_readStream.Dispose();
		}
		_typeMap.Clear();
		_readStream = GetMemoryReader("Assets/ResourcesAssets/Config/VString/AzurConfig/AzurConfig.bytes");
		AzurConfigReadHelper.InitStream(_readStream);
		int num = _readStream.ReadInt32();
		if (num != 6)
		{
			throw new Exception($"AzurConfig Version mismatch {num} != {6}, please recreate AzurConfigBytes!");
		}
		new Hash128Key(_readStream.ReadUInt64(), _readStream.ReadUInt64());
		int arrayPosition = _readStream.ReadInt32();
		foreach (AzurConfigTitleItem item in new ConfigArray<AzurConfigTitleItem>(arrayPosition))
		{
			VType configType = item.configType;
			if (configType.runtimeType != null)
			{
				Dictionary<Type, AzurConfigTitleItem> typeMap = _typeMap;
				configType = item.configType;
				typeMap.Add(configType.runtimeType, item);
				configType = item.configType;
				CheckFingerprint(configType.runtimeType, item.fingerprint);
			}
		}
	}

	public ConfigObject GetConfigPointer<TKey>(TKey key, Type configType) where TKey : unmanaged
	{
		if (_typeMap.TryGetValue(configType, out var value) && new ConfigDictionary<TKey, ConfigObject>(value.dicPointer).TryGetValue(key, out var value2))
		{
			return value2;
		}
		return default;
	}

	private bool CheckFingerprint(Type configType, Hash128Key fingerprintInBytes)
	{
		Hash128Key fingerprint = AzurConfigFingerPrintManager.Instance.GetFingerprint(configType);
		if (fingerprintInBytes != fingerprint)
		{
			Debug.LogError($"[AzurConfig] fingerprint not match: Type {configType}\ncode: {fingerprint}\nbytes: {fingerprintInBytes}");
			return false;
		}
		return true;
	}

	private static IMemoryReader GetMemoryReader(string path)
	{
		path = VStringManager.GetRawFilePath(path);
		if (File.Exists(path))
		{
			IMMapViewStream iMMapViewStream = MemoryMapHelper.CreateViewStream(path);
			iMMapViewStream.BeginRead();
			return iMMapViewStream;
		}
		MJLog.LogError("File not exists: {0}", path, ELogModule.MMap);
		return null;
	}

	public void Dispose()
	{
		_typeMap.Clear();
		_readStream?.Dispose();
	}
}
