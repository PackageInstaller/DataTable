using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgPuzzleAdv
{
	private readonly Dictionary<int, CfgPuzzleAdv> _dataMap;

	private readonly List<CfgPuzzleAdv> _dataList;

	public IReadOnlyDictionary<int, CfgPuzzleAdv> DataMap => _dataMap;

	public IReadOnlyList<CfgPuzzleAdv> DataList => _dataList;

	public static string TableFileName { get; } = "puzzleadv";

	public TbCfgPuzzleAdv(ByteBuf _buf)
	{
		_TbCommonPuzzleAdv commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonPuzzleAdv(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgPuzzleAdv>(num * 3 / 2);
		_dataList = new List<CfgPuzzleAdv>(num);
		for (int i = 0; i < num; i++)
		{
			CfgPuzzleAdv cfgPuzzleAdv = CfgPuzzleAdv.DeserializeCfgPuzzleAdv(_buf, commonData);
			_dataList.Add(cfgPuzzleAdv);
			_dataMap.Add(cfgPuzzleAdv.Id, cfgPuzzleAdv);
		}
	}

	public CfgPuzzleAdv Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgPuzzleAdv] config not found,id:" + key);
		return null;
	}

	public CfgPuzzleAdv GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgPuzzleAdv LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgPuzzleAdv(loadFunc(TableFileName));
	}
}
