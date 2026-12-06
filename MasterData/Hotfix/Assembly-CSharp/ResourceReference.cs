using System;
using System.Collections.Generic;

[Serializable]
public struct ResourceReference
{
	public string path;

	public long[] subAssets;

	public Dictionary<long, long> AssetSize;

	public long EKLEGKFHHJK()
	{
		long num = 0L;
		if (subAssets != null && AssetSize != null)
		{
			long[] array = subAssets;
			foreach (long key in array)
			{
				if (AssetSize.TryGetValue(key, out var value))
				{
					num += value;
				}
			}
		}
		return num;
	}
}
