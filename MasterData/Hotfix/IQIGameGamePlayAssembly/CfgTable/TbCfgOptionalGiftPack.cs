using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgOptionalGiftPack
{
	private readonly Dictionary<int, CfgOptionalGiftPack> _dataMap;

	private readonly List<CfgOptionalGiftPack> _dataList;

	public IReadOnlyDictionary<int, CfgOptionalGiftPack> DataMap => _dataMap;

	public IReadOnlyList<CfgOptionalGiftPack> DataList => _dataList;

	public static string TableFileName { get; } = "optionalgiftpack";

	public TbCfgOptionalGiftPack(ByteBuf _buf)
	{
		_TbCommonOptionalGiftPack commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonOptionalGiftPack(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgOptionalGiftPack>(num * 3 / 2);
		_dataList = new List<CfgOptionalGiftPack>(num);
		for (int i = 0; i < num; i++)
		{
			CfgOptionalGiftPack cfgOptionalGiftPack = CfgOptionalGiftPack.DeserializeCfgOptionalGiftPack(_buf, commonData);
			_dataList.Add(cfgOptionalGiftPack);
			_dataMap.Add(cfgOptionalGiftPack.Id, cfgOptionalGiftPack);
		}
	}

	public CfgOptionalGiftPack Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgOptionalGiftPack] config not found,id:" + key);
		return null;
	}

	public CfgOptionalGiftPack GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgOptionalGiftPack LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgOptionalGiftPack(loadFunc(TableFileName));
	}
}
