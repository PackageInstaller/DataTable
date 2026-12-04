using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgGmBatchCmd
{
	private readonly Dictionary<int, CfgGmBatchCmd> _dataMap;

	private readonly List<CfgGmBatchCmd> _dataList;

	public IReadOnlyDictionary<int, CfgGmBatchCmd> DataMap => _dataMap;

	public IReadOnlyList<CfgGmBatchCmd> DataList => _dataList;

	public static string TableFileName { get; } = "gmbatchcmd";

	public TbCfgGmBatchCmd(ByteBuf _buf)
	{
		_TbCommonGmBatchCmd commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonGmBatchCmd(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgGmBatchCmd>(num * 3 / 2);
		_dataList = new List<CfgGmBatchCmd>(num);
		for (int i = 0; i < num; i++)
		{
			CfgGmBatchCmd cfgGmBatchCmd = CfgGmBatchCmd.DeserializeCfgGmBatchCmd(_buf, commonData);
			_dataList.Add(cfgGmBatchCmd);
			_dataMap.Add(cfgGmBatchCmd.Id, cfgGmBatchCmd);
		}
	}

	public CfgGmBatchCmd Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgGmBatchCmd] config not found,id:" + key);
		return null;
	}

	public CfgGmBatchCmd GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgGmBatchCmd LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgGmBatchCmd(loadFunc(TableFileName));
	}
}
