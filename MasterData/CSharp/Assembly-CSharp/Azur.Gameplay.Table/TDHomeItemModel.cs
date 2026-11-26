using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDHomeItemModel
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeItemModelTable, TDHomeItemModel, int>.GetInstance().GetInt(rowOffset, 0);

	public int itemType => TDBaseTable<TDHomeItemModelTable, TDHomeItemModel, int>.GetInstance().GetInt(rowOffset, 1);

	public int itemId => TDBaseTable<TDHomeItemModelTable, TDHomeItemModel, int>.GetInstance().GetInt(rowOffset, 2);

	public string[] dropPath => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeItemModelTable, TDHomeItemModel, int>.GetInstance().GetVString(rowOffset, 3));

	public static bool operator ==(TDHomeItemModel left, TDHomeItemModel right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeItemModel left, TDHomeItemModel right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeItemModel? left, TDHomeItemModel? right)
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

	public static bool operator !=(TDHomeItemModel? left, TDHomeItemModel? right)
	{
		return !(left == right);
	}
}
