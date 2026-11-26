using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDAssetLoadPriority
{
	public int rowOffset;

	public int id => TDBaseTable<TDAssetLoadPriorityTable, TDAssetLoadPriority, int>.GetInstance().GetInt(rowOffset, 0);

	public string key => TDBaseTable<TDAssetLoadPriorityTable, TDAssetLoadPriority, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString keyVStr => TDBaseTable<TDAssetLoadPriorityTable, TDAssetLoadPriority, int>.GetInstance().GetVString(rowOffset, 1);

	public int priority => TDBaseTable<TDAssetLoadPriorityTable, TDAssetLoadPriority, int>.GetInstance().GetInt(rowOffset, 2);

	public static bool operator ==(TDAssetLoadPriority left, TDAssetLoadPriority right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAssetLoadPriority left, TDAssetLoadPriority right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAssetLoadPriority? left, TDAssetLoadPriority? right)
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

	public static bool operator !=(TDAssetLoadPriority? left, TDAssetLoadPriority? right)
	{
		return !(left == right);
	}
}
