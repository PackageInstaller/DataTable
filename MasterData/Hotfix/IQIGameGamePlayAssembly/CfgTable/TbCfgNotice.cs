using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgNotice
{
	private readonly Dictionary<int, CfgNotice> _dataMap;

	private readonly List<CfgNotice> _dataList;

	public IReadOnlyDictionary<int, CfgNotice> DataMap => _dataMap;

	public IReadOnlyList<CfgNotice> DataList => _dataList;

	public static string TableFileName { get; } = "notice";

	public TbCfgNotice(ByteBuf _buf)
	{
		_TbCommonNotice commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonNotice(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgNotice>(num * 3 / 2);
		_dataList = new List<CfgNotice>(num);
		for (int i = 0; i < num; i++)
		{
			CfgNotice cfgNotice = CfgNotice.DeserializeCfgNotice(_buf, commonData);
			_dataList.Add(cfgNotice);
			_dataMap.Add(cfgNotice.Id, cfgNotice);
		}
	}

	public CfgNotice Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgNotice] config not found,id:" + key);
		return null;
	}

	public CfgNotice GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgNotice LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgNotice(loadFunc(TableFileName));
	}
}
