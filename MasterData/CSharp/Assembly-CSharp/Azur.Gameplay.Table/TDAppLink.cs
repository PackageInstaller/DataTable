using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDAppLink
{
	public int rowOffset;

	public int appId => TDBaseTable<TDAppLinkTable, TDAppLink, int>.GetInstance().GetInt(rowOffset, 0);

	public int appSort => TDBaseTable<TDAppLinkTable, TDAppLink, int>.GetInstance().GetInt(rowOffset, 1);

	public int appSortMoive => TDBaseTable<TDAppLinkTable, TDAppLink, int>.GetInstance().GetInt(rowOffset, 2);

	public string[] appIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDAppLinkTable, TDAppLink, int>.GetInstance().GetVString(rowOffset, 3));

	public bool qRCodeEnabled => TDBaseTable<TDAppLinkTable, TDAppLink, int>.GetInstance().GetBool(rowOffset, 4);

	public static bool operator ==(TDAppLink left, TDAppLink right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAppLink left, TDAppLink right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAppLink? left, TDAppLink? right)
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

	public static bool operator !=(TDAppLink? left, TDAppLink? right)
	{
		return !(left == right);
	}
}
