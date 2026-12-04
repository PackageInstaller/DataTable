using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgHeroAwaken
{
	private readonly Dictionary<int, CfgHeroAwaken> _dataMap;

	private readonly List<CfgHeroAwaken> _dataList;

	public IReadOnlyDictionary<int, IReadOnlyDictionary<int, int>> heroIdAwakenLvMap { get; private set; }

	public IReadOnlyDictionary<int, CfgHeroAwaken> DataMap => _dataMap;

	public IReadOnlyList<CfgHeroAwaken> DataList => _dataList;

	public static string TableFileName { get; } = "heroawaken";

	public TbCfgHeroAwaken(ByteBuf _buf)
	{
		_TbCommonHeroAwaken commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonHeroAwaken(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgHeroAwaken>(num * 3 / 2);
		_dataList = new List<CfgHeroAwaken>(num);
		for (int i = 0; i < num; i++)
		{
			CfgHeroAwaken cfgHeroAwaken = CfgHeroAwaken.DeserializeCfgHeroAwaken(_buf, commonData);
			_dataList.Add(cfgHeroAwaken);
			_dataMap.Add(cfgHeroAwaken.Id, cfgHeroAwaken);
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, IReadOnlyDictionary<int, int>> dictionary = (Dictionary<int, IReadOnlyDictionary<int, int>>)(heroIdAwakenLvMap = new Dictionary<int, IReadOnlyDictionary<int, int>>(num2 * 3 / 2));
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

	public CfgHeroAwaken Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgHeroAwaken] config not found,id:" + key);
		return null;
	}

	public CfgHeroAwaken GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgHeroAwaken LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgHeroAwaken(loadFunc(TableFileName));
	}
}
