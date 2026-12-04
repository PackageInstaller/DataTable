using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgSkillTag
{
	private readonly Dictionary<int, CfgSkillTag> _dataMap;

	private readonly List<CfgSkillTag> _dataList;

	public IReadOnlyDictionary<int, CfgSkillTag> DataMap => _dataMap;

	public IReadOnlyList<CfgSkillTag> DataList => _dataList;

	public static string TableFileName { get; } = "skilltag";

	public TbCfgSkillTag(ByteBuf _buf)
	{
		_TbCommonSkillTag commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonSkillTag(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgSkillTag>(num * 3 / 2);
		_dataList = new List<CfgSkillTag>(num);
		for (int i = 0; i < num; i++)
		{
			CfgSkillTag cfgSkillTag = CfgSkillTag.DeserializeCfgSkillTag(_buf, commonData);
			_dataList.Add(cfgSkillTag);
			_dataMap.Add(cfgSkillTag.Id, cfgSkillTag);
		}
	}

	public CfgSkillTag Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgSkillTag] config not found,id:" + key);
		return null;
	}

	public CfgSkillTag GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgSkillTag LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgSkillTag(loadFunc(TableFileName));
	}
}
