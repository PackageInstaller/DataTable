using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgDropLibControl
{
	private readonly Dictionary<int, CfgDropLibControl> _dataMap;

	private readonly List<CfgDropLibControl> _dataList;

	public IReadOnlyDictionary<int, int> dropLibIdMap { get; private set; }

	public IReadOnlyDictionary<int, CfgDropLibControl> DataMap => _dataMap;

	public IReadOnlyList<CfgDropLibControl> DataList => _dataList;

	public static string TableFileName { get; } = "droplibcontrol";

	public TbCfgDropLibControl(ByteBuf _buf)
	{
		_TbCommonDropLibControl commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonDropLibControl(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgDropLibControl>(num * 3 / 2);
		_dataList = new List<CfgDropLibControl>(num);
		for (int i = 0; i < num; i++)
		{
			CfgDropLibControl cfgDropLibControl = CfgDropLibControl.DeserializeCfgDropLibControl(_buf, commonData);
			_dataList.Add(cfgDropLibControl);
			_dataMap.Add(cfgDropLibControl.Id, cfgDropLibControl);
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, int> dictionary = (Dictionary<int, int>)(dropLibIdMap = new Dictionary<int, int>(num2 * 3 / 2));
		for (int j = 0; j < num2; j++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			dictionary.Add(key, value);
		}
	}

	public CfgDropLibControl Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgDropLibControl] config not found,id:" + key);
		return null;
	}

	public CfgDropLibControl GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgDropLibControl LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgDropLibControl(loadFunc(TableFileName));
	}
}
