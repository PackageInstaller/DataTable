using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsCulGoodstype
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsCulGoodstypeTable, TDGameEventsCulGoodstype, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_goodstype", TDBaseTable<TDGameEventsCulGoodstypeTable, TDGameEventsCulGoodstype, int>.GetInstance().GetVString(rowOffset, 1));

	public int systemId => TDBaseTable<TDGameEventsCulGoodstypeTable, TDGameEventsCulGoodstype, int>.GetInstance().GetInt(rowOffset, 2);

	public int clienttype => TDBaseTable<TDGameEventsCulGoodstypeTable, TDGameEventsCulGoodstype, int>.GetInstance().GetInt(rowOffset, 3);

	public int limitbyday => TDBaseTable<TDGameEventsCulGoodstypeTable, TDGameEventsCulGoodstype, int>.GetInstance().GetInt(rowOffset, 4);

	public int limitbyall => TDBaseTable<TDGameEventsCulGoodstypeTable, TDGameEventsCulGoodstype, int>.GetInstance().GetInt(rowOffset, 5);

	public LangString limitbydaytips => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_goodstype", TDBaseTable<TDGameEventsCulGoodstypeTable, TDGameEventsCulGoodstype, int>.GetInstance().GetVString(rowOffset, 6));

	public LangString limitbyalltips => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_goodstype", TDBaseTable<TDGameEventsCulGoodstypeTable, TDGameEventsCulGoodstype, int>.GetInstance().GetVString(rowOffset, 7));

	public LangString limitshoptips => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_goodstype", TDBaseTable<TDGameEventsCulGoodstypeTable, TDGameEventsCulGoodstype, int>.GetInstance().GetVString(rowOffset, 8));

	public static bool operator ==(TDGameEventsCulGoodstype left, TDGameEventsCulGoodstype right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulGoodstype left, TDGameEventsCulGoodstype right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulGoodstype? left, TDGameEventsCulGoodstype? right)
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

	public static bool operator !=(TDGameEventsCulGoodstype? left, TDGameEventsCulGoodstype? right)
	{
		return !(left == right);
	}
}
