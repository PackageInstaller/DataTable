using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDNationsGroup
{
	public int rowOffset;

	public int groupID => TDBaseTable<TDNationsGroupTable, TDNationsGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> borhtposID => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDNationsGroupTable, TDNationsGroup, int>.GetInstance().GetVString(rowOffset, 1));

	public string groupName => TDBaseTable<TDNationsGroupTable, TDNationsGroup, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString groupNameVStr => TDBaseTable<TDNationsGroupTable, TDNationsGroup, int>.GetInstance().GetVString(rowOffset, 2);

	public static bool operator ==(TDNationsGroup left, TDNationsGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDNationsGroup left, TDNationsGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDNationsGroup? left, TDNationsGroup? right)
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

	public static bool operator !=(TDNationsGroup? left, TDNationsGroup? right)
	{
		return !(left == right);
	}
}
