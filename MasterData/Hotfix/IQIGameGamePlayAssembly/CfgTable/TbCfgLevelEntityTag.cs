using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgLevelEntityTag
{
	private readonly Dictionary<int, CfgLevelEntityTag> _dataMap;

	private readonly List<CfgLevelEntityTag> _dataList;

	public IReadOnlyDictionary<int, CfgLevelEntityTag> DataMap => _dataMap;

	public IReadOnlyList<CfgLevelEntityTag> DataList => _dataList;

	public static string TableFileName { get; } = "levelentitytag";

	public TbCfgLevelEntityTag(ByteBuf _buf)
	{
		_TbCommonLevelEntityTag commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonLevelEntityTag(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgLevelEntityTag>(num * 3 / 2);
		_dataList = new List<CfgLevelEntityTag>(num);
		for (int i = 0; i < num; i++)
		{
			CfgLevelEntityTag cfgLevelEntityTag = CfgLevelEntityTag.DeserializeCfgLevelEntityTag(_buf, commonData);
			_dataList.Add(cfgLevelEntityTag);
			_dataMap.Add(cfgLevelEntityTag.Id, cfgLevelEntityTag);
		}
	}

	public CfgLevelEntityTag Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgLevelEntityTag] config not found,id:" + key);
		return null;
	}

	public CfgLevelEntityTag GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgLevelEntityTag LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgLevelEntityTag(loadFunc(TableFileName));
	}
}
