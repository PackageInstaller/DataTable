using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgSkill
{
	private readonly Dictionary<int, CfgSkill> _dataMap;

	private readonly List<CfgSkill> _dataList;

	public IReadOnlyDictionary<int, CfgSkill> DataMap => _dataMap;

	public IReadOnlyList<CfgSkill> DataList => _dataList;

	public static string TableFileName { get; } = "skill";

	public TbCfgSkill(ByteBuf _buf)
	{
		_TbCommonSkill commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonSkill(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgSkill>(num * 3 / 2);
		_dataList = new List<CfgSkill>(num);
		for (int i = 0; i < num; i++)
		{
			CfgSkill cfgSkill = CfgSkill.DeserializeCfgSkill(_buf, commonData);
			_dataList.Add(cfgSkill);
			_dataMap.Add(cfgSkill.Id, cfgSkill);
		}
	}

	public CfgSkill Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgSkill] config not found,id:" + key);
		return null;
	}

	public CfgSkill GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgSkill LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgSkill(loadFunc(TableFileName));
	}
}
