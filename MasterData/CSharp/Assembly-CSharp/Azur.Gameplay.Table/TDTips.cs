using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDTips
{
	public int rowOffset;

	public int id => TDBaseTable<TDTipsTable, TDTips, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDTipsTable, TDTips, int>.GetInstance().GetInt(rowOffset, 1);

	public List<int> sceneId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDTipsTable, TDTips, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDTips left, TDTips right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTips left, TDTips right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTips? left, TDTips? right)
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

	public static bool operator !=(TDTips? left, TDTips? right)
	{
		return !(left == right);
	}
}
