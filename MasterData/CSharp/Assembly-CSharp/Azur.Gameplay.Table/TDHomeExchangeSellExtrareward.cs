using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDHomeExchangeSellExtrareward
{
	public int rowOffset;

	public int rewardLevel => TDBaseTable<TDHomeExchangeSellExtrarewardTable, TDHomeExchangeSellExtrareward, int>.GetInstance().GetInt(rowOffset, 0);

	public int sellNum => TDBaseTable<TDHomeExchangeSellExtrarewardTable, TDHomeExchangeSellExtrareward, int>.GetInstance().GetInt(rowOffset, 1);

	public string itemReward => TDBaseTable<TDHomeExchangeSellExtrarewardTable, TDHomeExchangeSellExtrareward, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString itemRewardVStr => TDBaseTable<TDHomeExchangeSellExtrarewardTable, TDHomeExchangeSellExtrareward, int>.GetInstance().GetVString(rowOffset, 2);

	public int yieldIncreases => TDBaseTable<TDHomeExchangeSellExtrarewardTable, TDHomeExchangeSellExtrareward, int>.GetInstance().GetInt(rowOffset, 3);

	public string[] rewardIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeExchangeSellExtrarewardTable, TDHomeExchangeSellExtrareward, int>.GetInstance().GetVString(rowOffset, 4));

	public string[] tiTiIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeExchangeSellExtrarewardTable, TDHomeExchangeSellExtrareward, int>.GetInstance().GetVString(rowOffset, 5));

	public static bool operator ==(TDHomeExchangeSellExtrareward left, TDHomeExchangeSellExtrareward right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeExchangeSellExtrareward left, TDHomeExchangeSellExtrareward right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeExchangeSellExtrareward? left, TDHomeExchangeSellExtrareward? right)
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

	public static bool operator !=(TDHomeExchangeSellExtrareward? left, TDHomeExchangeSellExtrareward? right)
	{
		return !(left == right);
	}
}
