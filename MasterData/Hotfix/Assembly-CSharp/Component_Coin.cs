using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class Component_Coin : MonoBehaviour
{
	public int ItemId;

	public int ActivityId;

	public UI2DSprite sprite_icon;

	public UILabel label_num;

	private void OnEnable()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Item__Change>(RefreshCount);
		Singleton<SignalManager>.Get().Subscribe<Signal_Item__TicketChange>(RefreshTicketCount);
		Init();
	}

	public void SetItemId(int itemId)
	{
		ItemId = itemId;
		Init();
	}

	public void Init()
	{
		if (ActivityId > 0)
		{
			(GameData_Item, int) actTicket = Singleton<ActivityCharacterManager>.Get().GetActTicket(ActivityId);
			GameData_Item item = actTicket.Item1;
			int item2 = actTicket.Item2;
			CommonActivityData activity = Singleton<ActivityCharacterManager>.Get().GetActivity(ActivityId);
			if (activity == null || activity.csvData == null)
			{
				return;
			}
			GameData_ActivityEx data = Singleton<DataHub>.Get().GetData<GameData_ActivityEx>(activity.csvData.ID);
			if (data != null)
			{
				if (item != null)
				{
					GLMisc.SetUI2DSprite(sprite_icon, item.Coin);
				}
				GLMisc.SetText(label_num, GLMisc.DealItemNum(item2) + "/" + GLMisc.DealItemNum(data.dailyPoint));
			}
		}
		else
		{
			GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(ItemId);
			if (data2 != null)
			{
				GLMisc.SetUI2DSprite(sprite_icon, data2.Coin);
				RefreshCount(ItemId);
			}
		}
	}

	private void RefreshCount(int itemId)
	{
		if (itemId == ItemId)
		{
			int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(ItemId);
			GLMisc.SetText(label_num, GLMisc.DealItemNum(itemNumber));
		}
	}

	private void RefreshTicketCount(int actId)
	{
		if (actId != ActivityId)
		{
			return;
		}
		int item = Singleton<ActivityCharacterManager>.Get().GetActTicket(actId).Item2;
		CommonActivityData activity = Singleton<ActivityCharacterManager>.Get().GetActivity(ActivityId);
		if (activity != null && activity.csvData != null)
		{
			GameData_ActivityEx data = Singleton<DataHub>.Get().GetData<GameData_ActivityEx>(activity.csvData.ID);
			if (data != null)
			{
				GLMisc.SetText(label_num, GLMisc.DealItemNum(item) + "/" + GLMisc.DealItemNum(data.dailyPoint));
			}
		}
	}

	public void CB_ClickToShop()
	{
		if (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Shop))
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Shop });
		}
	}

	public void CB_Exchangediamond()
	{
		EasyBuy.ExchangeDiamond();
	}

	public void CB_AddStamina()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_ExchangeStamina });
	}

	public void CB_ClickCoin()
	{
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(ItemId);
		if (data != null)
		{
			CommonUI.ShowCommonItemTips(data);
		}
	}

	private void OnDisable()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Item__Change>(RefreshCount);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Item__TicketChange>(RefreshTicketCount);
	}
}
