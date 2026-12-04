using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgGmCmd
{
	private readonly Dictionary<int, CfgGmCmd> _dataMap;

	private readonly List<CfgGmCmd> _dataList;

	public IReadOnlyDictionary<int, CfgGmCmd> DataMap => _dataMap;

	public IReadOnlyList<CfgGmCmd> DataList => _dataList;

	public static string TableFileName { get; } = "gmcmd";

	public TbCfgGmCmd(ByteBuf _buf)
	{
		_TbCommonGmCmd commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonGmCmd(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgGmCmd>(num * 3 / 2);
		_dataList = new List<CfgGmCmd>(num);
		for (int i = 0; i < num; i++)
		{
			CfgGmCmd cfgGmCmd = CfgGmCmd.DeserializeCfgGmCmd(_buf, commonData);
			_dataList.Add(cfgGmCmd);
			_dataMap.Add(cfgGmCmd.Id, cfgGmCmd);
		}
	}

	public CfgGmCmd Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgGmCmd] config not found,id:" + key);
		return null;
	}

	public CfgGmCmd GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgGmCmd LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgGmCmd(loadFunc(TableFileName));
	}
}
