using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgDevelopSetting
{
	private readonly Dictionary<int, CfgDevelopSetting> _dataMap;

	private readonly List<CfgDevelopSetting> _dataList;

	public IReadOnlyDictionary<int, CfgDevelopSetting> DataMap => _dataMap;

	public IReadOnlyList<CfgDevelopSetting> DataList => _dataList;

	public static string TableFileName { get; } = "developsetting";

	public TbCfgDevelopSetting(ByteBuf _buf)
	{
		_TbCommonDevelopSetting commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonDevelopSetting(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgDevelopSetting>(num * 3 / 2);
		_dataList = new List<CfgDevelopSetting>(num);
		for (int i = 0; i < num; i++)
		{
			CfgDevelopSetting cfgDevelopSetting = CfgDevelopSetting.DeserializeCfgDevelopSetting(_buf, commonData);
			_dataList.Add(cfgDevelopSetting);
			_dataMap.Add(cfgDevelopSetting.Id, cfgDevelopSetting);
		}
	}

	public CfgDevelopSetting Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgDevelopSetting] config not found,id:" + key);
		return null;
	}

	public CfgDevelopSetting GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgDevelopSetting LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgDevelopSetting(loadFunc(TableFileName));
	}
}
