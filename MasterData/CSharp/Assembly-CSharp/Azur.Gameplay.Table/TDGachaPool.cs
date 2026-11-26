using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDGachaPool
{
	public int rowOffset;

	public int gachaId => TDBaseTable<TDGachaPoolTable, TDGachaPool, int>.GetInstance().GetInt(rowOffset, 0);

	public List<List<int>> uP_hero_SSR => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDGachaPoolTable, TDGachaPool, int>.GetInstance().GetVString(rowOffset, 1));

	public List<List<int>> uP_soulessence_SSR => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDGachaPoolTable, TDGachaPool, int>.GetInstance().GetVString(rowOffset, 2));

	public List<List<int>> hero_SSR => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDGachaPoolTable, TDGachaPool, int>.GetInstance().GetVString(rowOffset, 3));

	public List<List<int>> soulessence_SSR => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDGachaPoolTable, TDGachaPool, int>.GetInstance().GetVString(rowOffset, 4));

	public List<List<int>> uP_hero_SR => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDGachaPoolTable, TDGachaPool, int>.GetInstance().GetVString(rowOffset, 5));

	public List<List<int>> uP_soulessence_SR => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDGachaPoolTable, TDGachaPool, int>.GetInstance().GetVString(rowOffset, 6));

	public List<List<int>> hero_SR => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDGachaPoolTable, TDGachaPool, int>.GetInstance().GetVString(rowOffset, 7));

	public List<List<int>> soulessence_SR => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDGachaPoolTable, TDGachaPool, int>.GetInstance().GetVString(rowOffset, 8));

	public List<List<int>> soulessence_R => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDGachaPoolTable, TDGachaPool, int>.GetInstance().GetVString(rowOffset, 9));

	public List<List<int>> aim => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDGachaPoolTable, TDGachaPool, int>.GetInstance().GetVString(rowOffset, 10));

	public List<List<int>> sR => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDGachaPoolTable, TDGachaPool, int>.GetInstance().GetVString(rowOffset, 11));

	public static bool operator ==(TDGachaPool left, TDGachaPool right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGachaPool left, TDGachaPool right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGachaPool? left, TDGachaPool? right)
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

	public static bool operator !=(TDGachaPool? left, TDGachaPool? right)
	{
		return !(left == right);
	}
}
