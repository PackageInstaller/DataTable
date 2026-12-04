using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgQuickBarItem
{
	private readonly Dictionary<int, CfgQuickBarItem> _dataMap;

	private readonly List<CfgQuickBarItem> _dataList;

	public IReadOnlyDictionary<int, int> itemIdMap { get; private set; }

	public IReadOnlyDictionary<int, CfgQuickBarItem> DataMap => _dataMap;

	public IReadOnlyList<CfgQuickBarItem> DataList => _dataList;

	public static string TableFileName { get; } = "quickbaritem";

	public TbCfgQuickBarItem(ByteBuf _buf)
	{
		_TbCommonQuickBarItem commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonQuickBarItem(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgQuickBarItem>(num * 3 / 2);
		_dataList = new List<CfgQuickBarItem>(num);
		for (int i = 0; i < num; i++)
		{
			CfgQuickBarItem cfgQuickBarItem = CfgQuickBarItem.DeserializeCfgQuickBarItem(_buf, commonData);
			_dataList.Add(cfgQuickBarItem);
			_dataMap.Add(cfgQuickBarItem.Id, cfgQuickBarItem);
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

	public CfgQuickBarItem Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgQuickBarItem] config not found,id:" + key);
		return null;
	}

	public CfgQuickBarItem GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgQuickBarItem LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgQuickBarItem(loadFunc(TableFileName));
	}
}
