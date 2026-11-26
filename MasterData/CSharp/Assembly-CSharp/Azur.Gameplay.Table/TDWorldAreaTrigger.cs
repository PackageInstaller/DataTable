using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDWorldAreaTrigger
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldAreaTriggerTable, TDWorldAreaTrigger, int>.GetInstance().GetInt(rowOffset, 0);

	public string assetPath => TDBaseTable<TDWorldAreaTriggerTable, TDWorldAreaTrigger, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString assetPathVStr => TDBaseTable<TDWorldAreaTriggerTable, TDWorldAreaTrigger, int>.GetInstance().GetVString(rowOffset, 1);

	public static bool operator ==(TDWorldAreaTrigger left, TDWorldAreaTrigger right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldAreaTrigger left, TDWorldAreaTrigger right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldAreaTrigger? left, TDWorldAreaTrigger? right)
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

	public static bool operator !=(TDWorldAreaTrigger? left, TDWorldAreaTrigger? right)
	{
		return !(left == right);
	}
}
