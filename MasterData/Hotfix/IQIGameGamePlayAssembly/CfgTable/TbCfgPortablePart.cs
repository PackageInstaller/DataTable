using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgPortablePart
{
	private readonly Dictionary<int, CfgPortablePart> _dataMap;

	private readonly List<CfgPortablePart> _dataList;

	public IReadOnlyDictionary<int, IReadOnlyDictionary<int, int>> portablItemPartMap { get; private set; }

	public IReadOnlyDictionary<int, CfgPortablePart> DataMap => _dataMap;

	public IReadOnlyList<CfgPortablePart> DataList => _dataList;

	public static string TableFileName { get; } = "portablepart";

	public TbCfgPortablePart(ByteBuf _buf)
	{
		_TbCommonPortablePart commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonPortablePart(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgPortablePart>(num * 3 / 2);
		_dataList = new List<CfgPortablePart>(num);
		for (int i = 0; i < num; i++)
		{
			CfgPortablePart cfgPortablePart = CfgPortablePart.DeserializeCfgPortablePart(_buf, commonData);
			_dataList.Add(cfgPortablePart);
			_dataMap.Add(cfgPortablePart.Id, cfgPortablePart);
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, IReadOnlyDictionary<int, int>> dictionary = (Dictionary<int, IReadOnlyDictionary<int, int>>)(portablItemPartMap = new Dictionary<int, IReadOnlyDictionary<int, int>>(num2 * 3 / 2));
		for (int j = 0; j < num2; j++)
		{
			int key = _buf.ReadInt();
			int num3 = _buf.ReadSize();
			Dictionary<int, int> dictionary2 = new Dictionary<int, int>(num3 * 3 / 2);
			IReadOnlyDictionary<int, int> value = dictionary2;
			for (int k = 0; k < num3; k++)
			{
				int key2 = _buf.ReadInt();
				int value2 = _buf.ReadInt();
				dictionary2.Add(key2, value2);
			}
			dictionary.Add(key, value);
		}
	}

	public CfgPortablePart Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgPortablePart] config not found,id:" + key);
		return null;
	}

	public CfgPortablePart GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgPortablePart LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgPortablePart(loadFunc(TableFileName));
	}
}
