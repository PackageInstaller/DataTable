using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeExchangeOrder
{
	public int rowOffset;

	public int orderID => TDBaseTable<TDHomeExchangeOrderTable, TDHomeExchangeOrder, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString orderName => Singleton<TableMgr>.Instance.GetLangStr("home_exchange_order", TDBaseTable<TDHomeExchangeOrderTable, TDHomeExchangeOrder, int>.GetInstance().GetVString(rowOffset, 1));

	public int orderSignature => TDBaseTable<TDHomeExchangeOrderTable, TDHomeExchangeOrder, int>.GetInstance().GetInt(rowOffset, 2);

	public int orderLevel => TDBaseTable<TDHomeExchangeOrderTable, TDHomeExchangeOrder, int>.GetInstance().GetInt(rowOffset, 3);

	public string orderUnlock => TDBaseTable<TDHomeExchangeOrderTable, TDHomeExchangeOrder, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString orderUnlockVStr => TDBaseTable<TDHomeExchangeOrderTable, TDHomeExchangeOrder, int>.GetInstance().GetVString(rowOffset, 4);

	public string orderNeedMaterials => TDBaseTable<TDHomeExchangeOrderTable, TDHomeExchangeOrder, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString orderNeedMaterialsVStr => TDBaseTable<TDHomeExchangeOrderTable, TDHomeExchangeOrder, int>.GetInstance().GetVString(rowOffset, 5);

	public string orderReward => TDBaseTable<TDHomeExchangeOrderTable, TDHomeExchangeOrder, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString orderRewardVStr => TDBaseTable<TDHomeExchangeOrderTable, TDHomeExchangeOrder, int>.GetInstance().GetVString(rowOffset, 6);

	public string orderReputation => TDBaseTable<TDHomeExchangeOrderTable, TDHomeExchangeOrder, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString orderReputationVStr => TDBaseTable<TDHomeExchangeOrderTable, TDHomeExchangeOrder, int>.GetInstance().GetVString(rowOffset, 7);

	public static bool operator ==(TDHomeExchangeOrder left, TDHomeExchangeOrder right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeExchangeOrder left, TDHomeExchangeOrder right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeExchangeOrder? left, TDHomeExchangeOrder? right)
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

	public static bool operator !=(TDHomeExchangeOrder? left, TDHomeExchangeOrder? right)
	{
		return !(left == right);
	}
}
