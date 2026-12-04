using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgPuzzleAdvTalk
{
	private readonly Dictionary<int, CfgPuzzleAdvTalk> _dataMap;

	private readonly List<CfgPuzzleAdvTalk> _dataList;

	public IReadOnlyDictionary<int, CfgPuzzleAdvTalk> DataMap => _dataMap;

	public IReadOnlyList<CfgPuzzleAdvTalk> DataList => _dataList;

	public static string TableFileName { get; } = "puzzleadvtalk";

	public TbCfgPuzzleAdvTalk(ByteBuf _buf)
	{
		_TbCommonPuzzleAdvTalk commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonPuzzleAdvTalk(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgPuzzleAdvTalk>(num * 3 / 2);
		_dataList = new List<CfgPuzzleAdvTalk>(num);
		for (int i = 0; i < num; i++)
		{
			CfgPuzzleAdvTalk cfgPuzzleAdvTalk = CfgPuzzleAdvTalk.DeserializeCfgPuzzleAdvTalk(_buf, commonData);
			_dataList.Add(cfgPuzzleAdvTalk);
			_dataMap.Add(cfgPuzzleAdvTalk.Id, cfgPuzzleAdvTalk);
		}
	}

	public CfgPuzzleAdvTalk Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgPuzzleAdvTalk] config not found,id:" + key);
		return null;
	}

	public CfgPuzzleAdvTalk GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgPuzzleAdvTalk LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgPuzzleAdvTalk(loadFunc(TableFileName));
	}
}
