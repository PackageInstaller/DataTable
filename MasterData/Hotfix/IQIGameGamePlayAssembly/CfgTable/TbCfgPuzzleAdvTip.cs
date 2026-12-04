using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgPuzzleAdvTip
{
	private readonly Dictionary<int, CfgPuzzleAdvTip> _dataMap;

	private readonly List<CfgPuzzleAdvTip> _dataList;

	public IReadOnlyDictionary<int, CfgPuzzleAdvTip> DataMap => _dataMap;

	public IReadOnlyList<CfgPuzzleAdvTip> DataList => _dataList;

	public static string TableFileName { get; } = "puzzleadvtip";

	public TbCfgPuzzleAdvTip(ByteBuf _buf)
	{
		_TbCommonPuzzleAdvTip commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonPuzzleAdvTip(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgPuzzleAdvTip>(num * 3 / 2);
		_dataList = new List<CfgPuzzleAdvTip>(num);
		for (int i = 0; i < num; i++)
		{
			CfgPuzzleAdvTip cfgPuzzleAdvTip = CfgPuzzleAdvTip.DeserializeCfgPuzzleAdvTip(_buf, commonData);
			_dataList.Add(cfgPuzzleAdvTip);
			_dataMap.Add(cfgPuzzleAdvTip.Id, cfgPuzzleAdvTip);
		}
	}

	public CfgPuzzleAdvTip Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgPuzzleAdvTip] config not found,id:" + key);
		return null;
	}

	public CfgPuzzleAdvTip GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgPuzzleAdvTip LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgPuzzleAdvTip(loadFunc(TableFileName));
	}
}
