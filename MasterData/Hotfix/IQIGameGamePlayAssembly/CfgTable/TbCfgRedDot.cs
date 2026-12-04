using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgRedDot
{
	private readonly Dictionary<int, CfgRedDot> _dataMap;

	private readonly List<CfgRedDot> _dataList;

	public IReadOnlyDictionary<int, CfgRedDot> DataMap => _dataMap;

	public IReadOnlyList<CfgRedDot> DataList => _dataList;

	public static string TableFileName { get; } = "reddot";

	public TbCfgRedDot(ByteBuf _buf)
	{
		_TbCommonRedDot commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonRedDot(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgRedDot>(num * 3 / 2);
		_dataList = new List<CfgRedDot>(num);
		for (int i = 0; i < num; i++)
		{
			CfgRedDot cfgRedDot = CfgRedDot.DeserializeCfgRedDot(_buf, commonData);
			_dataList.Add(cfgRedDot);
			_dataMap.Add(cfgRedDot.Id, cfgRedDot);
		}
	}

	public CfgRedDot Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgRedDot] config not found,id:" + key);
		return null;
	}

	public CfgRedDot GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgRedDot LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgRedDot(loadFunc(TableFileName));
	}
}
