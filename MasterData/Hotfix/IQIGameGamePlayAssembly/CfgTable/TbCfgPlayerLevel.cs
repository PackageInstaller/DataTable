using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgPlayerLevel
{
	private readonly Dictionary<int, CfgPlayerLevel> _dataMap;

	private readonly List<CfgPlayerLevel> _dataList;

	public IReadOnlyDictionary<int, int> levelMap { get; private set; }

	public IReadOnlyDictionary<int, CfgPlayerLevel> DataMap => _dataMap;

	public IReadOnlyList<CfgPlayerLevel> DataList => _dataList;

	public static string TableFileName { get; } = "playerlevel";

	public TbCfgPlayerLevel(ByteBuf _buf)
	{
		_TbCommonPlayerLevel commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonPlayerLevel(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgPlayerLevel>(num * 3 / 2);
		_dataList = new List<CfgPlayerLevel>(num);
		for (int i = 0; i < num; i++)
		{
			CfgPlayerLevel cfgPlayerLevel = CfgPlayerLevel.DeserializeCfgPlayerLevel(_buf, commonData);
			_dataList.Add(cfgPlayerLevel);
			_dataMap.Add(cfgPlayerLevel.Id, cfgPlayerLevel);
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, int> dictionary = (Dictionary<int, int>)(levelMap = new Dictionary<int, int>(num2 * 3 / 2));
		for (int j = 0; j < num2; j++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			dictionary.Add(key, value);
		}
	}

	public CfgPlayerLevel Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgPlayerLevel] config not found,id:" + key);
		return null;
	}

	public CfgPlayerLevel GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgPlayerLevel LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgPlayerLevel(loadFunc(TableFileName));
	}
}
