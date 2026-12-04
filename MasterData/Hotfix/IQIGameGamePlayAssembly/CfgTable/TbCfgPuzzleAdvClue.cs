using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgPuzzleAdvClue
{
	private readonly Dictionary<int, CfgPuzzleAdvClue> _dataMap;

	private readonly List<CfgPuzzleAdvClue> _dataList;

	public IReadOnlyDictionary<int, CfgPuzzleAdvClue> DataMap => _dataMap;

	public IReadOnlyList<CfgPuzzleAdvClue> DataList => _dataList;

	public static string TableFileName { get; } = "puzzleadvclue";

	public TbCfgPuzzleAdvClue(ByteBuf _buf)
	{
		_TbCommonPuzzleAdvClue commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonPuzzleAdvClue(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgPuzzleAdvClue>(num * 3 / 2);
		_dataList = new List<CfgPuzzleAdvClue>(num);
		for (int i = 0; i < num; i++)
		{
			CfgPuzzleAdvClue cfgPuzzleAdvClue = CfgPuzzleAdvClue.DeserializeCfgPuzzleAdvClue(_buf, commonData);
			_dataList.Add(cfgPuzzleAdvClue);
			_dataMap.Add(cfgPuzzleAdvClue.Id, cfgPuzzleAdvClue);
		}
	}

	public CfgPuzzleAdvClue Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgPuzzleAdvClue] config not found,id:" + key);
		return null;
	}

	public CfgPuzzleAdvClue GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgPuzzleAdvClue LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgPuzzleAdvClue(loadFunc(TableFileName));
	}
}
