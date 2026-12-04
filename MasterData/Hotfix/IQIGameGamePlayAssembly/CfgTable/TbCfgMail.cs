using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgMail
{
	private readonly Dictionary<int, CfgMail> _dataMap;

	private readonly List<CfgMail> _dataList;

	public IReadOnlyDictionary<int, CfgMail> DataMap => _dataMap;

	public IReadOnlyList<CfgMail> DataList => _dataList;

	public static string TableFileName { get; } = "mail";

	public TbCfgMail(ByteBuf _buf)
	{
		_TbCommonMail commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonMail(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgMail>(num * 3 / 2);
		_dataList = new List<CfgMail>(num);
		for (int i = 0; i < num; i++)
		{
			CfgMail cfgMail = CfgMail.DeserializeCfgMail(_buf, commonData);
			_dataList.Add(cfgMail);
			_dataMap.Add(cfgMail.Id, cfgMail);
		}
	}

	public CfgMail Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgMail] config not found,id:" + key);
		return null;
	}

	public CfgMail GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgMail LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgMail(loadFunc(TableFileName));
	}
}
