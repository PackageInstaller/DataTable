using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgEntityInteractType
{
	private readonly Dictionary<int, CfgEntityInteractType> _dataMap;

	private readonly List<CfgEntityInteractType> _dataList;

	public IReadOnlyDictionary<int, CfgEntityInteractType> DataMap => _dataMap;

	public IReadOnlyList<CfgEntityInteractType> DataList => _dataList;

	public static string TableFileName { get; } = "entityinteracttype";

	public TbCfgEntityInteractType(ByteBuf _buf)
	{
		_TbCommonEntityInteractType commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonEntityInteractType(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgEntityInteractType>(num * 3 / 2);
		_dataList = new List<CfgEntityInteractType>(num);
		for (int i = 0; i < num; i++)
		{
			CfgEntityInteractType cfgEntityInteractType = CfgEntityInteractType.DeserializeCfgEntityInteractType(_buf, commonData);
			_dataList.Add(cfgEntityInteractType);
			_dataMap.Add(cfgEntityInteractType.Id, cfgEntityInteractType);
		}
	}

	public CfgEntityInteractType Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgEntityInteractType] config not found,id:" + key);
		return null;
	}

	public CfgEntityInteractType GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgEntityInteractType LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgEntityInteractType(loadFunc(TableFileName));
	}
}
