using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDShopFurnitureBox
{
	public int rowOffset;

	public int id => TDBaseTable<TDShopFurnitureBoxTable, TDShopFurnitureBox, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDShopFurnitureBoxTable, TDShopFurnitureBox, int>.GetInstance().GetInt(rowOffset, 1);

	public int type => TDBaseTable<TDShopFurnitureBoxTable, TDShopFurnitureBox, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("shop_furniture_box", TDBaseTable<TDShopFurnitureBoxTable, TDShopFurnitureBox, int>.GetInstance().GetVString(rowOffset, 3));

	public string rewardShow => TDBaseTable<TDShopFurnitureBoxTable, TDShopFurnitureBox, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString rewardShowVStr => TDBaseTable<TDShopFurnitureBoxTable, TDShopFurnitureBox, int>.GetInstance().GetVString(rowOffset, 4);

	public string giftShow => TDBaseTable<TDShopFurnitureBoxTable, TDShopFurnitureBox, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString giftShowVStr => TDBaseTable<TDShopFurnitureBoxTable, TDShopFurnitureBox, int>.GetInstance().GetVString(rowOffset, 5);

	public static bool operator ==(TDShopFurnitureBox left, TDShopFurnitureBox right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDShopFurnitureBox left, TDShopFurnitureBox right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDShopFurnitureBox? left, TDShopFurnitureBox? right)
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

	public static bool operator !=(TDShopFurnitureBox? left, TDShopFurnitureBox? right)
	{
		return !(left == right);
	}
}
