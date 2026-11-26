using System;
using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct AzurConfigTitleItem(Type configType, int dicPointer, Hash128Key fingerprint)
{
	public VType configType = new VType(configType);

	public int dicPointer = dicPointer;

	public Hash128Key fingerprint = fingerprint;
}
