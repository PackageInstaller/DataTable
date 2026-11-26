using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDReasonItemnumChange
{
	public int rowOffset;

	public int id => TDBaseTable<TDReasonItemnumChangeTable, TDReasonItemnumChange, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> itemType => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDReasonItemnumChangeTable, TDReasonItemnumChange, int>.GetInstance().GetVString(rowOffset, 1));

	public List<List<int>> itemSubtype => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDReasonItemnumChangeTable, TDReasonItemnumChange, int>.GetInstance().GetVString(rowOffset, 2));

	public int form => TDBaseTable<TDReasonItemnumChangeTable, TDReasonItemnumChange, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDReasonItemnumChange left, TDReasonItemnumChange right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDReasonItemnumChange left, TDReasonItemnumChange right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDReasonItemnumChange? left, TDReasonItemnumChange? right)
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

	public static bool operator !=(TDReasonItemnumChange? left, TDReasonItemnumChange? right)
	{
		return !(left == right);
	}
}
