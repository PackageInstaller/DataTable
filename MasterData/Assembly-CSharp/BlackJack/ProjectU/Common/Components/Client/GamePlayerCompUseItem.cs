using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompUseItem : GamePlayerCompUseItemBase, IGamePlayerCompUseItem, IGamePlayerCompUseItemBase, IGamePlayerUseItemBase, IGamePlayerComp, IGamePlayerUseItem
{
	public GamePlayerCompUseItem(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public bool _0024iDD(ItemType _1, int _1, long _1, int _1, List<int> _1, bool _1, GameFunctionType _1, string _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (!_0024fkB(configDataItemInfo.FunType))
		{
			if (!_0024Xpc(_1, _1, _1, _1, _1, out var _2, _1))
			{
				return false;
			}
			if (!_0024IDD(_1, _1, _1, _1, _1, null, out _2, _1, _1))
			{
				return false;
			}
		}
		if (!_1)
		{
			_0024APc(_1, _1, _1, _1, _1);
		}
		return true;
	}

	protected override bool _0024IDD(ItemType _1, int _1, long _1, int _1, List<int> _1, List<BagItem> _1, out int _1, GameFunctionType _1, string _1)
	{
		_1 = 0;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (_0024fkB(configDataItemInfo.FunType))
		{
			return true;
		}
		base._0024IDD(_1, _1, _1, _1, _1, _1, out _1, _1, _1);
		return true;
	}

	private bool _0024fkB(ItemFunType _1)
	{
		switch (_1)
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
