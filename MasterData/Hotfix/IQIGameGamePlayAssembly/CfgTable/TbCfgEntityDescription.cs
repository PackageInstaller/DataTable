using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgEntityDescription
{
	private readonly Dictionary<int, CfgEntityDescription> _dataMap;

	private readonly List<CfgEntityDescription> _dataList;

	public IReadOnlyDictionary<int, CfgEntityDescription> DataMap => _dataMap;

	public IReadOnlyList<CfgEntityDescription> DataList => _dataList;

	public static string TableFileName { get; } = "entitydescription";

	public TbCfgEntityDescription(ByteBuf _buf)
	{
		_TbCommonEntityDescription commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonEntityDescription(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgEntityDescription>(num * 3 / 2);
		_dataList = new List<CfgEntityDescription>(num);
		for (int i = 0; i < num; i++)
		{
			CfgEntityDescription cfgEntityDescription = CfgEntityDescription.DeserializeCfgEntityDescription(_buf, commonData);
			_dataList.Add(cfgEntityDescription);
			_dataMap.Add(cfgEntityDescription.Id, cfgEntityDescription);
		}
	}

	public CfgEntityDescription Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgEntityDescription] config not found,id:" + key);
		return null;
	}

	public CfgEntityDescription GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgEntityDescription LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgEntityDescription(loadFunc(TableFileName));
	}
}
