using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgSkillDesc
{
	private readonly Dictionary<int, CfgSkillDesc> _dataMap;

	private readonly List<CfgSkillDesc> _dataList;

	public IReadOnlyDictionary<int, IReadOnlyDictionary<int, int>> SkillIdMap { get; private set; }

	public IReadOnlyDictionary<int, CfgSkillDesc> DataMap => _dataMap;

	public IReadOnlyList<CfgSkillDesc> DataList => _dataList;

	public static string TableFileName { get; } = "skilldesc";

	public TbCfgSkillDesc(ByteBuf _buf)
	{
		_TbCommonSkillDesc commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonSkillDesc(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgSkillDesc>(num * 3 / 2);
		_dataList = new List<CfgSkillDesc>(num);
		for (int i = 0; i < num; i++)
		{
			CfgSkillDesc cfgSkillDesc = CfgSkillDesc.DeserializeCfgSkillDesc(_buf, commonData);
			_dataList.Add(cfgSkillDesc);
			_dataMap.Add(cfgSkillDesc.Id, cfgSkillDesc);
		}
		int num2 = _buf.ReadSize();
		Dictionary<int, IReadOnlyDictionary<int, int>> dictionary = (Dictionary<int, IReadOnlyDictionary<int, int>>)(SkillIdMap = new Dictionary<int, IReadOnlyDictionary<int, int>>(num2 * 3 / 2));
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

	public CfgSkillDesc Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgSkillDesc] config not found,id:" + key);
		return null;
	}

	public CfgSkillDesc GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgSkillDesc LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgSkillDesc(loadFunc(TableFileName));
	}
}
