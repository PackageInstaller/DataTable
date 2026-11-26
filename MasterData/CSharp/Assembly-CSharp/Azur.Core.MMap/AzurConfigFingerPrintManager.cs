using System;
using System.Collections.Generic;
using Azur.Core.Collection;

namespace Azur.Core.MMap;

public class AzurConfigFingerPrintManager
{
	public static readonly AzurConfigFingerPrintManager Instance = new AzurConfigFingerPrintManager();

	private Dictionary<Type, Hash128Key> _fingerprintCache = new Dictionary<Type, Hash128Key>();

	private AzurConfigFingerPrintManager()
	{
	}

	public Hash128Key GetFingerprint(Type configType)
	{
		if (!typeof(IAzurConfig).IsAssignableFrom(configType))
		{
			return default;
		}
		if (!_fingerprintCache.TryGetValue(configType, out var value))
		{
			value = ((IAzurConfig)Activator.CreateInstance(configType)).fingerprint;
			_fingerprintCache.set_Item(configType, value);
		}
		return value;
	}
}
