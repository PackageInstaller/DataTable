using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgMusic
{
	private readonly Dictionary<int, CfgMusic> _dataMap;

	private readonly List<CfgMusic> _dataList;

	public IReadOnlyDictionary<int, int> sound2Music { get; private set; }

	public IReadOnlyDictionary<int, CfgMusic> DataMap => _dataMap;

	public IReadOnlyList<CfgMusic> DataList => _dataList;

	public static string TableFileName { get; } = "music";

	public TbCfgMusic(ByteBuf _buf)
	{
		_TbCommonMusic commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonMusic(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgMusic>(num * 3 / 2);
		_dataList = new List<CfgMusic>(num);
		for (int i = 0; i < num; i++)
		{
			CfgMusic cfgMusic = CfgMusic.DeserializeCfgMusic(_buf, commonData);
			_dataList.Add(cfgMusic);
			_dataMap.Add(cfgMusic.Id, cfgMusic);
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, int> dictionary = (Dictionary<int, int>)(sound2Music = new Dictionary<int, int>(num2 * 3 / 2));
		for (int j = 0; j < num2; j++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			dictionary.Add(key, value);
		}
	}

	public CfgMusic Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgMusic] config not found,id:" + key);
		return null;
	}

	public CfgMusic GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgMusic LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgMusic(loadFunc(TableFileName));
	}
}
