using System.Collections.Generic;
using CSnap.UIFramework;

namespace CSnap.Client;

public class ConvertPanelParamData : IParameterData
{
	public Dictionary<uint, long> CacheConvertItemList;

	public Dictionary<uint, long> CacheBeConvertItemList;

	public ConvertPanelParamData(Dictionary<uint, long> cacheConvertItemList, Dictionary<uint, long> cacheBeConvertItemList)
	{
		CacheConvertItemList = cacheConvertItemList;
		CacheBeConvertItemList = cacheBeConvertItemList;
	}
}
