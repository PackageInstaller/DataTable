using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgText
{
	private readonly Dictionary<int, CfgText> _dataMap;

	private readonly List<CfgText> _dataList;

	public IReadOnlyDictionary<int, CfgText> DataMap => _dataMap;

	public IReadOnlyList<CfgText> DataList => _dataList;

	public static string TableFileName { get; } = "text";

	public TbCfgText(ByteBuf _buf)
	{
		_TbCommonText commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonText(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgText>(num * 3 / 2);
		_dataList = new List<CfgText>(num);
		for (int i = 0; i < num; i++)
		{
			CfgText cfgText = CfgText.DeserializeCfgText(_buf, commonData);
			_dataList.Add(cfgText);
			_dataMap.Add(cfgText.Id, cfgText);
		}
	}

	public CfgText Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgText] config not found,id:" + key);
		return null;
	}

	public CfgText GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgText LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgText(loadFunc(TableFileName));
	}
}
