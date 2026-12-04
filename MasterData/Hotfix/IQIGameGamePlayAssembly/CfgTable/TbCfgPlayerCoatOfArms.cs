using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgPlayerCoatOfArms
{
	private readonly Dictionary<int, CfgPlayerCoatOfArms> _dataMap;

	private readonly List<CfgPlayerCoatOfArms> _dataList;

	public IReadOnlyDictionary<int, CfgPlayerCoatOfArms> DataMap => _dataMap;

	public IReadOnlyList<CfgPlayerCoatOfArms> DataList => _dataList;

	public static string TableFileName { get; } = "playercoatofarms";

	public TbCfgPlayerCoatOfArms(ByteBuf _buf)
	{
		_TbCommonPlayerCoatOfArms commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonPlayerCoatOfArms(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgPlayerCoatOfArms>(num * 3 / 2);
		_dataList = new List<CfgPlayerCoatOfArms>(num);
		for (int i = 0; i < num; i++)
		{
			CfgPlayerCoatOfArms cfgPlayerCoatOfArms = CfgPlayerCoatOfArms.DeserializeCfgPlayerCoatOfArms(_buf, commonData);
			_dataList.Add(cfgPlayerCoatOfArms);
			_dataMap.Add(cfgPlayerCoatOfArms.Id, cfgPlayerCoatOfArms);
		}
	}

	public CfgPlayerCoatOfArms Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgPlayerCoatOfArms] config not found,id:" + key);
		return null;
	}

	public CfgPlayerCoatOfArms GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgPlayerCoatOfArms LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgPlayerCoatOfArms(loadFunc(TableFileName));
	}
}
