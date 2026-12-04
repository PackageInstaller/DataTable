using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgGift
{
	private readonly Dictionary<int, CfgGift> _dataMap;

	private readonly List<CfgGift> _dataList;

	public IReadOnlyDictionary<int, int> itemIdMap { get; private set; }

	public IReadOnlyDictionary<int, CfgGift> DataMap => _dataMap;

	public IReadOnlyList<CfgGift> DataList => _dataList;

	public static string TableFileName { get; } = "gift";

	public TbCfgGift(ByteBuf _buf)
	{
		_TbCommonGift commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonGift(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgGift>(num * 3 / 2);
		_dataList = new List<CfgGift>(num);
		for (int i = 0; i < num; i++)
		{
			CfgGift cfgGift = CfgGift.DeserializeCfgGift(_buf, commonData);
			_dataList.Add(cfgGift);
			_dataMap.Add(cfgGift.Id, cfgGift);
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, int> dictionary = (Dictionary<int, int>)(itemIdMap = new Dictionary<int, int>(num2 * 3 / 2));
		for (int j = 0; j < num2; j++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			dictionary.Add(key, value);
		}
	}

	public CfgGift Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgGift] config not found,id:" + key);
		return null;
	}

	public CfgGift GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgGift LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgGift(loadFunc(TableFileName));
	}
}
