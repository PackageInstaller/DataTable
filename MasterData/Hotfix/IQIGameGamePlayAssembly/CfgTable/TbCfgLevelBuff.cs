using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgLevelBuff
{
	private readonly Dictionary<int, CfgLevelBuff> _dataMap;

	private readonly List<CfgLevelBuff> _dataList;

	public IReadOnlyDictionary<int, CfgLevelBuff> DataMap => _dataMap;

	public IReadOnlyList<CfgLevelBuff> DataList => _dataList;

	public static string TableFileName { get; } = "levelbuff";

	public TbCfgLevelBuff(ByteBuf _buf)
	{
		_TbCommonLevelBuff commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonLevelBuff(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgLevelBuff>(num * 3 / 2);
		_dataList = new List<CfgLevelBuff>(num);
		for (int i = 0; i < num; i++)
		{
			CfgLevelBuff cfgLevelBuff = CfgLevelBuff.DeserializeCfgLevelBuff(_buf, commonData);
			_dataList.Add(cfgLevelBuff);
			_dataMap.Add(cfgLevelBuff.Id, cfgLevelBuff);
		}
	}

	public CfgLevelBuff Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgLevelBuff] config not found,id:" + key);
		return null;
	}

	public CfgLevelBuff GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgLevelBuff LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgLevelBuff(loadFunc(TableFileName));
	}
}
