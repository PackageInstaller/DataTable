using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDDomain
{
	public int rowOffset;

	public int domainId => TDBaseTable<TDDomainTable, TDDomain, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString domainName => Singleton<TableMgr>.Instance.GetLangStr("domain", TDBaseTable<TDDomainTable, TDDomain, int>.GetInstance().GetVString(rowOffset, 1));

	public int areaId => TDBaseTable<TDDomainTable, TDDomain, int>.GetInstance().GetInt(rowOffset, 2);

	public int worldAreaId => TDBaseTable<TDDomainTable, TDDomain, int>.GetInstance().GetInt(rowOffset, 3);

	public List<int> focusPoint => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDomainTable, TDDomain, int>.GetInstance().GetVString(rowOffset, 4));

	public int sceneId => TDBaseTable<TDDomainTable, TDDomain, int>.GetInstance().GetInt(rowOffset, 5);

	public string unlockCondition => TDBaseTable<TDDomainTable, TDDomain, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString unlockConditionVStr => TDBaseTable<TDDomainTable, TDDomain, int>.GetInstance().GetVString(rowOffset, 6);

	public List<float> coordinate => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDDomainTable, TDDomain, int>.GetInstance().GetVString(rowOffset, 7));

	public List<int> teleportation => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDomainTable, TDDomain, int>.GetInstance().GetVString(rowOffset, 8));

	public LangString domainDesc => Singleton<TableMgr>.Instance.GetLangStr("domain", TDBaseTable<TDDomainTable, TDDomain, int>.GetInstance().GetVString(rowOffset, 9));

	public string[] domainIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDomainTable, TDDomain, int>.GetInstance().GetVString(rowOffset, 10));

	public string[] domainMap => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDDomainTable, TDDomain, int>.GetInstance().GetVString(rowOffset, 11));

	public string domainMapPoint => TDBaseTable<TDDomainTable, TDDomain, int>.GetInstance().GetVString(rowOffset, 12).value;

	public VString domainMapPointVStr => TDBaseTable<TDDomainTable, TDDomain, int>.GetInstance().GetVString(rowOffset, 12);

	public static bool operator ==(TDDomain left, TDDomain right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDomain left, TDDomain right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDomain? left, TDDomain? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDDomain? left, TDDomain? right)
	{
		return !(left == right);
	}
}
