using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDMallShopGiftpackLogin
{
	public int rowOffset;

	public int id => TDBaseTable<TDMallShopGiftpackLoginTable, TDMallShopGiftpackLogin, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDMallShopGiftpackLoginTable, TDMallShopGiftpackLogin, int>.GetInstance().GetInt(rowOffset, 1);

	public int day => TDBaseTable<TDMallShopGiftpackLoginTable, TDMallShopGiftpackLogin, int>.GetInstance().GetInt(rowOffset, 2);

	public string reward => TDBaseTable<TDMallShopGiftpackLoginTable, TDMallShopGiftpackLogin, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString rewardVStr => TDBaseTable<TDMallShopGiftpackLoginTable, TDMallShopGiftpackLogin, int>.GetInstance().GetVString(rowOffset, 3);

	public string showItem => TDBaseTable<TDMallShopGiftpackLoginTable, TDMallShopGiftpackLogin, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString showItemVStr => TDBaseTable<TDMallShopGiftpackLoginTable, TDMallShopGiftpackLogin, int>.GetInstance().GetVString(rowOffset, 4);

	public List<int> light => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDMallShopGiftpackLoginTable, TDMallShopGiftpackLogin, int>.GetInstance().GetVString(rowOffset, 5));

	public string bubble => TDBaseTable<TDMallShopGiftpackLoginTable, TDMallShopGiftpackLogin, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString bubbleVStr => TDBaseTable<TDMallShopGiftpackLoginTable, TDMallShopGiftpackLogin, int>.GetInstance().GetVString(rowOffset, 6);

	public string tag => TDBaseTable<TDMallShopGiftpackLoginTable, TDMallShopGiftpackLogin, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString tagVStr => TDBaseTable<TDMallShopGiftpackLoginTable, TDMallShopGiftpackLogin, int>.GetInstance().GetVString(rowOffset, 7);

	public static bool operator ==(TDMallShopGiftpackLogin left, TDMallShopGiftpackLogin right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDMallShopGiftpackLogin left, TDMallShopGiftpackLogin right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDMallShopGiftpackLogin? left, TDMallShopGiftpackLogin? right)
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

	public static bool operator !=(TDMallShopGiftpackLogin? left, TDMallShopGiftpackLogin? right)
	{
		return !(left == right);
	}
}
