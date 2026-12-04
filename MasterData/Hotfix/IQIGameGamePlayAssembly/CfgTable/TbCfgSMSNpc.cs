using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgSMSNpc
{
	private readonly Dictionary<int, CfgSMSNpc> _dataMap;

	private readonly List<CfgSMSNpc> _dataList;

	public IReadOnlyDictionary<int, CfgSMSNpc> DataMap => _dataMap;

	public IReadOnlyList<CfgSMSNpc> DataList => _dataList;

	public static string TableFileName { get; } = "smsnpc";

	public TbCfgSMSNpc(ByteBuf _buf)
	{
		_TbCommonSMSNpc commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonSMSNpc(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgSMSNpc>(num * 3 / 2);
		_dataList = new List<CfgSMSNpc>(num);
		for (int i = 0; i < num; i++)
		{
			CfgSMSNpc cfgSMSNpc = CfgSMSNpc.DeserializeCfgSMSNpc(_buf, commonData);
			_dataList.Add(cfgSMSNpc);
			_dataMap.Add(cfgSMSNpc.Id, cfgSMSNpc);
		}
	}

	public CfgSMSNpc Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgSMSNpc] config not found,id:" + key);
		return null;
	}

	public CfgSMSNpc GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgSMSNpc LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgSMSNpc(loadFunc(TableFileName));
	}
}
