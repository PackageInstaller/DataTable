using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgRegionCategory
{
	private readonly Dictionary<int, CfgRegionCategory> _dataMap;

	private readonly List<CfgRegionCategory> _dataList;

	public IReadOnlyDictionary<int, IReadOnlyList<int>> worldGroupMap { get; private set; }

	public IReadOnlyDictionary<int, CfgRegionCategory> DataMap => _dataMap;

	public IReadOnlyList<CfgRegionCategory> DataList => _dataList;

	public static string TableFileName { get; } = "regioncategory";

	public TbCfgRegionCategory(ByteBuf _buf)
	{
		_TbCommonRegionCategory commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonRegionCategory(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgRegionCategory>(num * 3 / 2);
		_dataList = new List<CfgRegionCategory>(num);
		for (int i = 0; i < num; i++)
		{
			CfgRegionCategory cfgRegionCategory = CfgRegionCategory.DeserializeCfgRegionCategory(_buf, commonData);
			_dataList.Add(cfgRegionCategory);
			_dataMap.Add(cfgRegionCategory.Id, cfgRegionCategory);
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, IReadOnlyList<int>> dictionary = (Dictionary<int, IReadOnlyList<int>>)(worldGroupMap = new Dictionary<int, IReadOnlyList<int>>(num2 * 3 / 2));
		for (int j = 0; j < num2; j++)
		{
			int key = _buf.ReadInt();
			int num3 = _buf.ReadSize();
			int[] array = new int[num3];
			IReadOnlyList<int> value = array;
			for (int k = 0; k < num3; k++)
			{
				int num4 = _buf.ReadInt();
				array[k] = num4;
			}
			dictionary.Add(key, value);
		}
	}

	public CfgRegionCategory Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgRegionCategory] config not found,id:" + key);
		return null;
	}

	public CfgRegionCategory GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgRegionCategory LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgRegionCategory(loadFunc(TableFileName));
	}
}
