using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgMallItem
{
	private readonly Dictionary<int, CfgMallItem> _dataMap;

	private readonly List<CfgMallItem> _dataList;

	public IReadOnlyDictionary<int, IReadOnlyList<int>> MallItemMap { get; private set; }

	public IReadOnlyDictionary<int, CfgMallItem> DataMap => _dataMap;

	public IReadOnlyList<CfgMallItem> DataList => _dataList;

	public static string TableFileName { get; } = "mallitem";

	public TbCfgMallItem(ByteBuf _buf)
	{
		_TbCommonMallItem commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonMallItem(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgMallItem>(num * 3 / 2);
		_dataList = new List<CfgMallItem>(num);
		for (int i = 0; i < num; i++)
		{
			CfgMallItem cfgMallItem = CfgMallItem.DeserializeCfgMallItem(_buf, commonData);
			_dataList.Add(cfgMallItem);
			_dataMap.Add(cfgMallItem.Id, cfgMallItem);
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, IReadOnlyList<int>> dictionary = (Dictionary<int, IReadOnlyList<int>>)(MallItemMap = new Dictionary<int, IReadOnlyList<int>>(num2 * 3 / 2));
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

	public CfgMallItem Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgMallItem] config not found,id:" + key);
		return null;
	}

	public CfgMallItem GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgMallItem LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgMallItem(loadFunc(TableFileName));
	}
}
