using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgBuff
{
	private readonly Dictionary<int, CfgBuff> _dataMap;

	private readonly List<CfgBuff> _dataList;

	public IReadOnlyDictionary<int, CfgBuff> DataMap => _dataMap;

	public IReadOnlyList<CfgBuff> DataList => _dataList;

	public static string TableFileName { get; } = "buff";

	public TbCfgBuff(ByteBuf _buf)
	{
		_TbCommonBuff commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonBuff(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgBuff>(num * 3 / 2);
		_dataList = new List<CfgBuff>(num);
		for (int i = 0; i < num; i++)
		{
			CfgBuff cfgBuff = CfgBuff.DeserializeCfgBuff(_buf, commonData);
			_dataList.Add(cfgBuff);
			_dataMap.Add(cfgBuff.Id, cfgBuff);
		}
	}

	public CfgBuff Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgBuff] config not found,id:" + key);
		return null;
	}

	public CfgBuff GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgBuff LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgBuff(loadFunc(TableFileName));
	}
}
