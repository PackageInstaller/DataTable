using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsCulShoptype
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsCulShoptypeTable, TDGameEventsCulShoptype, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_shoptype", TDBaseTable<TDGameEventsCulShoptypeTable, TDGameEventsCulShoptype, int>.GetInstance().GetVString(rowOffset, 1));

	public int systemId => TDBaseTable<TDGameEventsCulShoptypeTable, TDGameEventsCulShoptype, int>.GetInstance().GetInt(rowOffset, 2);

	public int type => TDBaseTable<TDGameEventsCulShoptypeTable, TDGameEventsCulShoptype, int>.GetInstance().GetInt(rowOffset, 3);

	public int iscredit => TDBaseTable<TDGameEventsCulShoptypeTable, TDGameEventsCulShoptype, int>.GetInstance().GetInt(rowOffset, 4);

	public int introductionid => TDBaseTable<TDGameEventsCulShoptypeTable, TDGameEventsCulShoptype, int>.GetInstance().GetInt(rowOffset, 5);

	public int maxcount => TDBaseTable<TDGameEventsCulShoptypeTable, TDGameEventsCulShoptype, int>.GetInstance().GetInt(rowOffset, 6);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsCulShoptypeTable, TDGameEventsCulShoptype, int>.GetInstance().GetVString(rowOffset, 7));

	public static bool operator ==(TDGameEventsCulShoptype left, TDGameEventsCulShoptype right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulShoptype left, TDGameEventsCulShoptype right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulShoptype? left, TDGameEventsCulShoptype? right)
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

	public static bool operator !=(TDGameEventsCulShoptype? left, TDGameEventsCulShoptype? right)
	{
		return !(left == right);
	}
}
