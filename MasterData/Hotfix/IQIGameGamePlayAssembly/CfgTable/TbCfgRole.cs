using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class TbCfgRole
{
	private readonly Dictionary<int, CfgRole> _dataMap;

	private readonly List<CfgRole> _dataList;

	public int MaleRoleCid { get; private set; }

	public int FemaleRoleCid { get; private set; }

	public IReadOnlyDictionary<int, CfgRole> DataMap => _dataMap;

	public IReadOnlyList<CfgRole> DataList => _dataList;

	public static string TableFileName { get; } = "role";

	public TbCfgRole(ByteBuf _buf)
	{
		_TbCommonRole commonData = null;
		if (_buf.ReadSize() > 0)
		{
			commonData = new _TbCommonRole(_buf);
		}
		int num = _buf.ReadSize();
		_dataMap = new Dictionary<int, CfgRole>(num * 3 / 2);
		_dataList = new List<CfgRole>(num);
		for (int i = 0; i < num; i++)
		{
			CfgRole cfgRole = CfgRole.DeserializeCfgRole(_buf, commonData);
			_dataList.Add(cfgRole);
			_dataMap.Add(cfgRole.Id, cfgRole);
		}
		MaleRoleCid = _buf.ReadInt();
		FemaleRoleCid = _buf.ReadInt();
	}

	public CfgRole Get(int key)
	{
		if (_dataMap.TryGetValue(key, out var value))
		{
			return value;
		}
		LogGame.LogError("[TbCfgRole] config not found,id:" + key);
		return null;
	}

	public CfgRole GetWithoutError(int key)
	{
		if (!_dataMap.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static TbCfgRole LoadFromFunc(Func<string, ByteBuf> loadFunc)
	{
		return new TbCfgRole(loadFunc(TableFileName));
	}
}
