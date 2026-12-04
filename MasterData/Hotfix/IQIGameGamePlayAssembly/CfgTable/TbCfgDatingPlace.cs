using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgDatingPlace
{
	private readonly Dictionary<int, CfgDatingPlace> _dataMap;

	private readonly List<CfgDatingPlace> _dataList;

	public IReadOnlyDictionary<int, CfgDatingPlace> DataMap => _dataMap;

	public IReadOnlyList<CfgDatingPlace> DataList => _dataList;

	public static string TableFileName { get; } = "datingplace";

	public TbCfgDatingPlace(ByteBuf _buf)
	{
		_TbCommonDatingPlace commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonDatingPlace(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgDatingPlace>(num * 3 / 2);
		_dataList = new List<CfgDatingPlace>(num);
		for (int i = 0; i < num; i++)
		{
			CfgDatingPlace cfgDatingPlace = CfgDatingPlace.DeserializeCfgDatingPlace(_buf, commonData);
			_dataList.Add(cfgDatingPlace);
			_dataMap.Add(cfgDatingPlace.Id, cfgDatingPlace);
		}
	}

	public CfgDatingPlace Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgDatingPlace] config not found,id:" + key);
		return null;
	}

	public CfgDatingPlace GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgDatingPlace LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgDatingPlace(loadFunc(TableFileName));
	}
}
