using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgSoulMemoryChapter
{
	private readonly Dictionary<int, CfgSoulMemoryChapter> _dataMap;

	private readonly List<CfgSoulMemoryChapter> _dataList;

	public IReadOnlyDictionary<int, IReadOnlyDictionary<int, int>> soulLvMap { get; private set; }

	public IReadOnlyDictionary<int, CfgSoulMemoryChapter> DataMap => _dataMap;

	public IReadOnlyList<CfgSoulMemoryChapter> DataList => _dataList;

	public static string TableFileName { get; } = "soulmemorychapter";

	public TbCfgSoulMemoryChapter(ByteBuf _buf)
	{
		_TbCommonSoulMemoryChapter commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonSoulMemoryChapter(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgSoulMemoryChapter>(num * 3 / 2);
		_dataList = new List<CfgSoulMemoryChapter>(num);
		for (int i = 0; i < num; i++)
		{
			CfgSoulMemoryChapter cfgSoulMemoryChapter = CfgSoulMemoryChapter.DeserializeCfgSoulMemoryChapter(_buf, commonData);
			_dataList.Add(cfgSoulMemoryChapter);
			_dataMap.Add(cfgSoulMemoryChapter.Id, cfgSoulMemoryChapter);
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, IReadOnlyDictionary<int, int>> dictionary = (Dictionary<int, IReadOnlyDictionary<int, int>>)(soulLvMap = new Dictionary<int, IReadOnlyDictionary<int, int>>(num2 * 3 / 2));
		for (int j = 0; j < num2; j++)
		{
			int key = _buf.ReadInt();
			int num3 = _buf.ReadSize();
			Dictionary<int, int> dictionary2 = new Dictionary<int, int>(num3 * 3 / 2);
			IReadOnlyDictionary<int, int> value = dictionary2;
			for (int k = 0; k < num3; k++)
			{
				int key2 = _buf.ReadInt();
				int value2 = _buf.ReadInt();
				dictionary2.Add(key2, value2);
			}
			dictionary.Add(key, value);
		}
	}

	public CfgSoulMemoryChapter Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgSoulMemoryChapter] config not found,id:" + key);
		return null;
	}

	public CfgSoulMemoryChapter GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgSoulMemoryChapter LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgSoulMemoryChapter(loadFunc(TableFileName));
	}
}
