using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgPlayerProfileCard
{
	private readonly Dictionary<int, CfgPlayerProfileCard> _dataMap;

	private readonly List<CfgPlayerProfileCard> _dataList;

	public IReadOnlyDictionary<int, CfgPlayerProfileCard> DataMap => _dataMap;

	public IReadOnlyList<CfgPlayerProfileCard> DataList => _dataList;

	public static string TableFileName { get; } = "playerprofilecard";

	public TbCfgPlayerProfileCard(ByteBuf _buf)
	{
		_TbCommonPlayerProfileCard commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonPlayerProfileCard(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgPlayerProfileCard>(num * 3 / 2);
		_dataList = new List<CfgPlayerProfileCard>(num);
		for (int i = 0; i < num; i++)
		{
			CfgPlayerProfileCard cfgPlayerProfileCard = CfgPlayerProfileCard.DeserializeCfgPlayerProfileCard(_buf, commonData);
			_dataList.Add(cfgPlayerProfileCard);
			_dataMap.Add(cfgPlayerProfileCard.Id, cfgPlayerProfileCard);
		}
	}

	public CfgPlayerProfileCard Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgPlayerProfileCard] config not found,id:" + key);
		return null;
	}

	public CfgPlayerProfileCard GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgPlayerProfileCard LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgPlayerProfileCard(loadFunc(TableFileName));
	}
}
