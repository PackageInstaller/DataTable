using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgRoleRandomName
{
	private readonly Dictionary<int, CfgRoleRandomName> _dataMap;

	private readonly List<CfgRoleRandomName> _dataList;

	public IReadOnlyDictionary<int, CfgRoleRandomName> DataMap => _dataMap;

	public IReadOnlyList<CfgRoleRandomName> DataList => _dataList;

	public static string TableFileName { get; } = "rolerandomname";

	public TbCfgRoleRandomName(ByteBuf _buf)
	{
		_TbCommonRoleRandomName commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonRoleRandomName(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgRoleRandomName>(num * 3 / 2);
		_dataList = new List<CfgRoleRandomName>(num);
		for (int i = 0; i < num; i++)
		{
			CfgRoleRandomName cfgRoleRandomName = CfgRoleRandomName.DeserializeCfgRoleRandomName(_buf, commonData);
			_dataList.Add(cfgRoleRandomName);
			_dataMap.Add(cfgRoleRandomName.Id, cfgRoleRandomName);
		}
	}

	public CfgRoleRandomName Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgRoleRandomName] config not found,id:" + key);
		return null;
	}

	public CfgRoleRandomName GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgRoleRandomName LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgRoleRandomName(loadFunc(TableFileName));
	}
}
