using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgQuest
{
	private readonly Dictionary<int, CfgQuest> _dataMap;

	private readonly List<CfgQuest> _dataList;

	public IReadOnlyDictionary<int, int> child2ParentMap { get; private set; }

	public IReadOnlyDictionary<int, CfgQuest> DataMap => _dataMap;

	public IReadOnlyList<CfgQuest> DataList => _dataList;

	public static string TableFileName { get; } = "quest";

	public TbCfgQuest(ByteBuf _buf)
	{
		_TbCommonQuest commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonQuest(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgQuest>(num * 3 / 2);
		_dataList = new List<CfgQuest>(num);
		for (int i = 0; i < num; i++)
		{
			CfgQuest cfgQuest = CfgQuest.DeserializeCfgQuest(_buf, commonData);
			_dataList.Add(cfgQuest);
			_dataMap.Add(cfgQuest.Id, cfgQuest);
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, int> dictionary = (Dictionary<int, int>)(child2ParentMap = new Dictionary<int, int>(num2 * 3 / 2));
		for (int j = 0; j < num2; j++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			dictionary.Add(key, value);
		}
	}

	public CfgQuest Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgQuest] config not found,id:" + key);
		return null;
	}

	public CfgQuest GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgQuest LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgQuest(loadFunc(TableFileName));
	}
}
