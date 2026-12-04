using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgAutoTextI18N
{
	private readonly Dictionary<int, CfgAutoTextI18N> _dataMap;

	private readonly List<CfgAutoTextI18N> _dataList;

	public IReadOnlyDictionary<long, int> guidMap { get; private set; }

	public IReadOnlyDictionary<int, CfgAutoTextI18N> DataMap => _dataMap;

	public IReadOnlyList<CfgAutoTextI18N> DataList => _dataList;

	public static string TableFileName { get; } = "autotexti18n";

	public TbCfgAutoTextI18N(ByteBuf _buf)
	{
		_TbCommonAutoTextI18N commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonAutoTextI18N(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgAutoTextI18N>(num * 3 / 2);
		_dataList = new List<CfgAutoTextI18N>(num);
		for (int i = 0; i < num; i++)
		{
			CfgAutoTextI18N cfgAutoTextI18N = CfgAutoTextI18N.DeserializeCfgAutoTextI18N(_buf, commonData);
			_dataList.Add(cfgAutoTextI18N);
			_dataMap.Add(cfgAutoTextI18N.Id, cfgAutoTextI18N);
		}
		int num2 = _buf.ReadSize();
		Dictionary<long, int> dictionary = (Dictionary<long, int>)(guidMap = new Dictionary<long, int>(num2 * 3 / 2));
		for (int j = 0; j < num2; j++)
		{
			long key = _buf.ReadLong();
			int value = _buf.ReadInt();
			dictionary.Add(key, value);
		}
	}

	public CfgAutoTextI18N Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgAutoTextI18N] config not found,id:" + key);
		return null;
	}

	public CfgAutoTextI18N GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgAutoTextI18N LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgAutoTextI18N(loadFunc(TableFileName));
	}
}
