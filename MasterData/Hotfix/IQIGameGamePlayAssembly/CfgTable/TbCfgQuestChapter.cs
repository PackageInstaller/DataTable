using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgQuestChapter
{
	private readonly Dictionary<int, CfgQuestChapter> _dataMap;

	private readonly List<CfgQuestChapter> _dataList;

	public IReadOnlyDictionary<int, CfgQuestChapter> DataMap => _dataMap;

	public IReadOnlyList<CfgQuestChapter> DataList => _dataList;

	public static string TableFileName { get; } = "questchapter";

	public TbCfgQuestChapter(ByteBuf _buf)
	{
		_TbCommonQuestChapter commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonQuestChapter(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgQuestChapter>(num * 3 / 2);
		_dataList = new List<CfgQuestChapter>(num);
		for (int i = 0; i < num; i++)
		{
			CfgQuestChapter cfgQuestChapter = CfgQuestChapter.DeserializeCfgQuestChapter(_buf, commonData);
			_dataList.Add(cfgQuestChapter);
			_dataMap.Add(cfgQuestChapter.Id, cfgQuestChapter);
		}
	}

	public CfgQuestChapter Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgQuestChapter] config not found,id:" + key);
		return null;
	}

	public CfgQuestChapter GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgQuestChapter LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgQuestChapter(loadFunc(TableFileName));
	}
}
