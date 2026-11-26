using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDMallShopGoodsSuperscript
{
	public int rowOffset;

	public int id => TDBaseTable<TDMallShopGoodsSuperscriptTable, TDMallShopGoodsSuperscript, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("mall_shop_goods_superscript", TDBaseTable<TDMallShopGoodsSuperscriptTable, TDMallShopGoodsSuperscript, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString seconddesc => Singleton<TableMgr>.Instance.GetLangStr("mall_shop_goods_superscript", TDBaseTable<TDMallShopGoodsSuperscriptTable, TDMallShopGoodsSuperscript, int>.GetInstance().GetVString(rowOffset, 2));

	public string[] boardPic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDMallShopGoodsSuperscriptTable, TDMallShopGoodsSuperscript, int>.GetInstance().GetVString(rowOffset, 3));

	public string boardColor => TDBaseTable<TDMallShopGoodsSuperscriptTable, TDMallShopGoodsSuperscript, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString boardColorVStr => TDBaseTable<TDMallShopGoodsSuperscriptTable, TDMallShopGoodsSuperscript, int>.GetInstance().GetVString(rowOffset, 4);

	public int fontMaterial => TDBaseTable<TDMallShopGoodsSuperscriptTable, TDMallShopGoodsSuperscript, int>.GetInstance().GetInt(rowOffset, 5);

	public int animationSwitch => TDBaseTable<TDMallShopGoodsSuperscriptTable, TDMallShopGoodsSuperscript, int>.GetInstance().GetInt(rowOffset, 6);

	public static bool operator ==(TDMallShopGoodsSuperscript left, TDMallShopGoodsSuperscript right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDMallShopGoodsSuperscript left, TDMallShopGoodsSuperscript right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDMallShopGoodsSuperscript? left, TDMallShopGoodsSuperscript? right)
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

	public static bool operator !=(TDMallShopGoodsSuperscript? left, TDMallShopGoodsSuperscript? right)
	{
		return !(left == right);
	}
}
