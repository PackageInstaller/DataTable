using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgGlobalBuff
{
	private readonly Dictionary<int, CfgGlobalBuff> _dataMap;

	private readonly List<CfgGlobalBuff> _dataList;

	public IReadOnlyDictionary<int, CfgGlobalBuff> DataMap => _dataMap;

	public IReadOnlyList<CfgGlobalBuff> DataList => _dataList;

	public static string TableFileName { get; } = "globalbuff";

	public TbCfgGlobalBuff(ByteBuf _buf)
	{
		_TbCommonGlobalBuff commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonGlobalBuff(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgGlobalBuff>(num * 3 / 2);
		_dataList = new List<CfgGlobalBuff>(num);
		for (int i = 0; i < num; i++)
		{
			CfgGlobalBuff cfgGlobalBuff = CfgGlobalBuff.DeserializeCfgGlobalBuff(_buf, commonData);
			_dataList.Add(cfgGlobalBuff);
			_dataMap.Add(cfgGlobalBuff.Id, cfgGlobalBuff);
		}
	}

	public CfgGlobalBuff Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgGlobalBuff] config not found,id:" + key);
		return null;
	}

	public CfgGlobalBuff GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgGlobalBuff LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgGlobalBuff(loadFunc(TableFileName));
	}
}
