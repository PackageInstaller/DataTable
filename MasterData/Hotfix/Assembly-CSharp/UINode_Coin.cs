using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

public class UINode_Coin : MonoBehaviour
{
	public UI2DSprite sprite_coin;

	public UILabel label_coin;

	private GameData_Item _itemData;

	public void RefreshCoin(int citemId)
	{
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(citemId);
		if (data != null)
		{
			_itemData = data;
			GLMisc.SetUI2DSprite_Coin(sprite_coin, _itemData.icon);
			RefreshCount(citemId);
		}
	}

	public void RefreshItem(int citemId)
	{
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(citemId);
		if (data != null)
		{
			_itemData = data;
			GLMisc.SetUI2DSprite_Item(sprite_coin, _itemData.icon);
			RefreshCount(citemId);
		}
	}

	public void CB_ClickCoin()
	{
		if (_itemData != null)
		{
			if (_itemData.ID == 5)
			{
				EasyBuy.ExchangeDiamond();
			}
			else if (_itemData.ID == 1)
			{
				HelperGotoUI.Go("34;3;1");
			}
			else
			{
				CommonUI.ShowCommonItemTips(_itemData);
			}
		}
	}

	private void OnEnable()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Item__Change>(RefreshCount);
	}

	private void RefreshCount(int cItemId)
	{
		if (label_coin != null && cItemId == _itemData.ID)
		{
			int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(cItemId);
			GLMisc.SetText(label_coin, GLMisc.DealItemNum(itemNumber));
		}
	}

	private void OnDisable()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Item__Change>(RefreshCount);
	}
}
