using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgSkillLevel
{
	private readonly Dictionary<int, CfgSkillLevel> _dataMap;

	private readonly List<CfgSkillLevel> _dataList;

	public IReadOnlyDictionary<int, IReadOnlyDictionary<int, int>> skillIdLvMap { get; private set; }

	public IReadOnlyDictionary<int, CfgSkillLevel> DataMap => _dataMap;

	public IReadOnlyList<CfgSkillLevel> DataList => _dataList;

	public static string TableFileName { get; } = "skilllevel";

	public TbCfgSkillLevel(ByteBuf _buf)
	{
		_TbCommonSkillLevel commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonSkillLevel(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgSkillLevel>(num * 3 / 2);
		_dataList = new List<CfgSkillLevel>(num);
		for (int i = 0; i < num; i++)
		{
			CfgSkillLevel cfgSkillLevel = CfgSkillLevel.DeserializeCfgSkillLevel(_buf, commonData);
			_dataList.Add(cfgSkillLevel);
			_dataMap.Add(cfgSkillLevel.Id, cfgSkillLevel);
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, IReadOnlyDictionary<int, int>> dictionary = (Dictionary<int, IReadOnlyDictionary<int, int>>)(skillIdLvMap = new Dictionary<int, IReadOnlyDictionary<int, int>>(num2 * 3 / 2));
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

	public CfgSkillLevel Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgSkillLevel] config not found,id:" + key);
		return null;
	}

	public CfgSkillLevel GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgSkillLevel LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgSkillLevel(loadFunc(TableFileName));
	}
}
