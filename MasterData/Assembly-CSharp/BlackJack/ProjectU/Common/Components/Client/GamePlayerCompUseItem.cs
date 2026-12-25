using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompUseItem : GamePlayerCompUseItemBase, IGamePlayerCompUseItem, IGamePlayerCompUseItemBase, IGamePlayerUseItemBase, IGamePlayerComp, IGamePlayerUseItem
{
	public GamePlayerCompUseItem(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public bool _0024kED(ItemType p1, int p2, long p3, int p4, List<int> p5, bool p6, GameFunctionType p7, string p8)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p2);
		if (!_0024NKB(configDataItemInfo.FunType))
		{
			if (!_0024Rqc(p1, p2, p3, p4, p5, out var p9, p6))
			{
				return false;
			}
			if (!_0024KED(p1, p2, p3, p4, p5, null, out p9, p7, p8))
			{
				return false;
			}
		}
		if (!p6)
		{
			_0024Uqc(p1, p2, p4, p3, p8);
		}
		return true;
	}

	protected override bool _0024KED(ItemType p1, int p2, long p3, int p4, List<int> p5, List<BagItem> p6, out int p7, GameFunctionType p8, string p9)
	{
		p7 = 0;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p2);
		if (_0024NKB(configDataItemInfo.FunType))
		{
			return true;
		}
		base._0024KED(p1, p2, p3, p4, p5, p6, out p7, p8, p9);
		return true;
	}

	private bool _0024NKB(ItemFunType p1)
	{
		switch (p1)
		{
		case ItemFunType.ItemFunType_TreasureBox:
		case ItemFunType.ItemFunType_SelfTreasureBox:
		case ItemFunType.ItemFunType_SelfSkinBox:
		case ItemFunType.ItemFunType_ComposeRecipe:
		case ItemFunType.ItemFunType_GenerateHuanShouCrystal:
			return true;
		default:
			return false;
		}
	}
}
