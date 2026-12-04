using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgMonsterAttrCorrect
{
	private readonly Dictionary<int, CfgMonsterAttrCorrect> _dataMap;

	private readonly List<CfgMonsterAttrCorrect> _dataList;

	public IReadOnlyDictionary<int, CfgMonsterAttrCorrect> DataMap => _dataMap;

	public IReadOnlyList<CfgMonsterAttrCorrect> DataList => _dataList;

	public static string TableFileName { get; } = "monsterattrcorrect";

	public TbCfgMonsterAttrCorrect(ByteBuf _buf)
	{
		_TbCommonMonsterAttrCorrect commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonMonsterAttrCorrect(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgMonsterAttrCorrect>(num * 3 / 2);
		_dataList = new List<CfgMonsterAttrCorrect>(num);
		for (int i = 0; i < num; i++)
		{
			CfgMonsterAttrCorrect cfgMonsterAttrCorrect = CfgMonsterAttrCorrect.DeserializeCfgMonsterAttrCorrect(_buf, commonData);
			_dataList.Add(cfgMonsterAttrCorrect);
			_dataMap.Add(cfgMonsterAttrCorrect.Id, cfgMonsterAttrCorrect);
		}
	}

	public CfgMonsterAttrCorrect Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgMonsterAttrCorrect] config not found,id:" + key);
		return null;
	}

	public CfgMonsterAttrCorrect GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgMonsterAttrCorrect LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgMonsterAttrCorrect(loadFunc(TableFileName));
	}
}
