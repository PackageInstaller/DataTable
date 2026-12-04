using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgPuzzleAdvParts
{
	private readonly Dictionary<int, CfgPuzzleAdvParts> _dataMap;

	private readonly List<CfgPuzzleAdvParts> _dataList;

	public IReadOnlyDictionary<int, CfgPuzzleAdvParts> DataMap => _dataMap;

	public IReadOnlyList<CfgPuzzleAdvParts> DataList => _dataList;

	public static string TableFileName { get; } = "puzzleadvparts";

	public TbCfgPuzzleAdvParts(ByteBuf _buf)
	{
		_TbCommonPuzzleAdvParts commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonPuzzleAdvParts(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgPuzzleAdvParts>(num * 3 / 2);
		_dataList = new List<CfgPuzzleAdvParts>(num);
		for (int i = 0; i < num; i++)
		{
			CfgPuzzleAdvParts cfgPuzzleAdvParts = CfgPuzzleAdvParts.DeserializeCfgPuzzleAdvParts(_buf, commonData);
			_dataList.Add(cfgPuzzleAdvParts);
			_dataMap.Add(cfgPuzzleAdvParts.Id, cfgPuzzleAdvParts);
		}
	}

	public CfgPuzzleAdvParts Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgPuzzleAdvParts] config not found,id:" + key);
		return null;
	}

	public CfgPuzzleAdvParts GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgPuzzleAdvParts LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgPuzzleAdvParts(loadFunc(TableFileName));
	}
}
