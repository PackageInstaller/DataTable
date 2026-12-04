using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgHeroLevel
{
	private readonly Dictionary<int, CfgHeroLevel> _dataMap;

	private readonly List<CfgHeroLevel> _dataList;

	public IReadOnlyDictionary<int, CfgHeroLevel> DataMap => _dataMap;

	public IReadOnlyList<CfgHeroLevel> DataList => _dataList;

	public static string TableFileName { get; } = "herolevel";

	public TbCfgHeroLevel(ByteBuf _buf)
	{
		_TbCommonHeroLevel commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonHeroLevel(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgHeroLevel>(num * 3 / 2);
		_dataList = new List<CfgHeroLevel>(num);
		for (int i = 0; i < num; i++)
		{
			CfgHeroLevel cfgHeroLevel = CfgHeroLevel.DeserializeCfgHeroLevel(_buf, commonData);
			_dataList.Add(cfgHeroLevel);
			_dataMap.Add(cfgHeroLevel.Id, cfgHeroLevel);
		}
	}

	public CfgHeroLevel Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgHeroLevel] config not found,id:" + key);
		return null;
	}

	public CfgHeroLevel GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgHeroLevel LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgHeroLevel(loadFunc(TableFileName));
	}
}
