using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgLevelPlayTailAfter
{
	private readonly Dictionary<int, CfgLevelPlayTailAfter> _dataMap;

	private readonly List<CfgLevelPlayTailAfter> _dataList;

	public IReadOnlyDictionary<int, CfgLevelPlayTailAfter> DataMap => _dataMap;

	public IReadOnlyList<CfgLevelPlayTailAfter> DataList => _dataList;

	public static string TableFileName { get; } = "levelplaytailafter";

	public TbCfgLevelPlayTailAfter(ByteBuf _buf)
	{
		_TbCommonLevelPlayTailAfter commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonLevelPlayTailAfter(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgLevelPlayTailAfter>(num * 3 / 2);
		_dataList = new List<CfgLevelPlayTailAfter>(num);
		for (int i = 0; i < num; i++)
		{
			CfgLevelPlayTailAfter cfgLevelPlayTailAfter = CfgLevelPlayTailAfter.DeserializeCfgLevelPlayTailAfter(_buf, commonData);
			_dataList.Add(cfgLevelPlayTailAfter);
			_dataMap.Add(cfgLevelPlayTailAfter.Id, cfgLevelPlayTailAfter);
		}
	}

	public CfgLevelPlayTailAfter Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgLevelPlayTailAfter] config not found,id:" + key);
		return null;
	}

	public CfgLevelPlayTailAfter GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgLevelPlayTailAfter LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgLevelPlayTailAfter(loadFunc(TableFileName));
	}
}
