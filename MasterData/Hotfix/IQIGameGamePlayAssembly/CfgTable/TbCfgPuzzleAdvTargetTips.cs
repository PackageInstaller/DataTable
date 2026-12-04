using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgPuzzleAdvTargetTips
{
	private readonly Dictionary<int, CfgPuzzleAdvTargetTips> _dataMap;

	private readonly List<CfgPuzzleAdvTargetTips> _dataList;

	public IReadOnlyDictionary<int, CfgPuzzleAdvTargetTips> DataMap => _dataMap;

	public IReadOnlyList<CfgPuzzleAdvTargetTips> DataList => _dataList;

	public static string TableFileName { get; } = "puzzleadvtargettips";

	public TbCfgPuzzleAdvTargetTips(ByteBuf _buf)
	{
		_TbCommonPuzzleAdvTargetTips commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonPuzzleAdvTargetTips(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgPuzzleAdvTargetTips>(num * 3 / 2);
		_dataList = new List<CfgPuzzleAdvTargetTips>(num);
		for (int i = 0; i < num; i++)
		{
			CfgPuzzleAdvTargetTips cfgPuzzleAdvTargetTips = CfgPuzzleAdvTargetTips.DeserializeCfgPuzzleAdvTargetTips(_buf, commonData);
			_dataList.Add(cfgPuzzleAdvTargetTips);
			_dataMap.Add(cfgPuzzleAdvTargetTips.Id, cfgPuzzleAdvTargetTips);
		}
	}

	public CfgPuzzleAdvTargetTips Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgPuzzleAdvTargetTips] config not found,id:" + key);
		return null;
	}

	public CfgPuzzleAdvTargetTips GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgPuzzleAdvTargetTips LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgPuzzleAdvTargetTips(loadFunc(TableFileName));
	}
}
