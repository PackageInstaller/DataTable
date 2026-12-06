using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using UnityEngine;

public class UIPop_TimeGift : UIBase
{
	private class GiftItem
	{
		public Transform trans;

		public long endTime;

		public string gotoPath;
	}

	public UIGrid uiGrid_grid;

	public GameObject uiObj_base;

	public GameObject uiObj_logoCN;

	public GameObject uiObj_logoTW;

	private List<GiftItem> _giftItems = new List<GiftItem>();

	private float _nextUpdateTime;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		GLMisc.SetActive(uiObj_base, in_enable: false);
		GLMisc.SetActive(uiObj_logoCN, in_enable: true);
		GLMisc.SetActive(uiObj_logoTW, in_enable: false);
	}

	public override void RequestData()
	{
		base.RequestData();
		RefreshGiftList();
	}

	public override void Term()
	{
		base.Term();
		_giftItems.Clear();
	}

	public void CB_close()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { PrefabName });
	}

	private void RefreshGiftList()
	{
		_giftItems.Clear();
		GLMisc.HideAllChild(uiGrid_grid.transform);
		string str = GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_NEW_GIFT_PACKS_AVAILABLE);
		if (string.IsNullOrEmpty(str))
		{
			return;
		}
		long serverTime_tsSec = Misc.GetServerTime_tsSec();
		int num = 0;
		string[] array = str.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			if (string.IsNullOrEmpty(array[i]))
			{
				continue;
			}
			string[] array2 = array[i].Split('_');
			if (array2.Length < 4)
			{
				continue;
			}
			DateTime dateTime = GLMisc.ParseTimeFormStr(array2[0]);
			DateTime dateTime2 = GLMisc.ParseTimeFormStr(array2[1]);
			long num2 = (long)(dateTime - Misc.LocalDateTime197011()).TotalSeconds;
			long num3 = (long)(dateTime2 - Misc.LocalDateTime197011()).TotalSeconds;
			if (!int.TryParse(array2[2], out var result))
			{
				continue;
			}
			string text = array2[3];
			if (serverTime_tsSec < num2 || serverTime_tsSec >= num3)
			{
				continue;
			}
			Transform childWithClone = GLMisc.GetChildWithClone(uiGrid_grid.transform, num.ToString(), uiObj_base.transform);
			if (childWithClone == null)
			{
				continue;
			}
			childWithClone.gameObject.SetActive(value: true);
			GiftItem item = new GiftItem
			{
				trans = childWithClone,
				endTime = num3,
				gotoPath = text
			};
			_giftItems.Add(item);
			CSV_shop cSV_shop = ClientCsvCacheSystem.Get_shop(result);
			if (cSV_shop != null && cSV_shop.ArrItems != null && cSV_shop.ArrItems.Length != 0)
			{
				GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(cSV_shop.ArrItems[0].cItemId);
				if (data != null)
				{
					Transform transform = childWithClone.Find("icon");
					if (transform != null)
					{
						UI2DSprite component = transform.GetComponent<UI2DSprite>();
						if (component != null)
						{
							if (data.itemType == 103)
							{
								GLMisc.SetUI2DSprite(component, MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(data.icon));
							}
							else if (data.itemType == 101)
							{
								GLMisc.SetUI2DSprite(component, MonoSingleton<UIAtlasMgr>.Get().WeaponIcon.GetSprite(data.icon));
							}
							else if (data.itemType == 701)
							{
								GLMisc.SetUI2DSprite(component, MonoSingleton<UIAtlasMgr>.Get().StampIcon.GetSprite(data.icon));
							}
							else
							{
								GLMisc.SetUI2DSprite(component, MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data.icon));
							}
						}
					}
				}
			}
			if (cSV_shop != null)
			{
				Transform transform2 = childWithClone.Find("name");
				if (transform2 != null)
				{
					UILabel component2 = transform2.GetComponent<UILabel>();
					if (component2 != null)
					{
						component2.text = Localization.Get(cSV_shop.name);
					}
				}
			}
			UIEventTrigger component3 = childWithClone.GetComponent<UIEventTrigger>();
			if (component3 != null)
			{
				component3.onClick.Clear();
				string path = text;
				int capturedShopId = result;
				component3.onClick.Add(new EventDelegate(() =>
				{
					if (capturedShopId > 0)
					{
						Singleton<DataModelManager>.Get().GetModel<MallModel>().PendingAutoBuyShopId = capturedShopId;
					}
					HelperGotoUI.Go(path);
				}));
			}
			num++;
		}
		uiGrid_grid.Reposition();
	}

	protected override void UIUpdate()
	{
		base.UIUpdate();
		if (_giftItems.Count != 0 && !(Time.time < _nextUpdateTime))
		{
			_nextUpdateTime = Time.time + 0.5f;
			RefreshAllTimeLeft();
		}
	}

	private void RefreshAllTimeLeft()
	{
		long serverTime_tsSec = Misc.GetServerTime_tsSec();
		bool flag = false;
		for (int num = _giftItems.Count - 1; num >= 0; num--)
		{
			GiftItem giftItem = _giftItems.get_Item(num);
			if (!(giftItem.trans == null))
			{
				Transform transform = giftItem.trans.Find("timeLeft");
				if (!(transform == null))
				{
					UILabel component = transform.GetComponent<UILabel>();
					if (!(component == null))
					{
						long num2 = giftItem.endTime - serverTime_tsSec;
						if (num2 <= 0)
						{
							num2 = 0L;
							flag = true;
						}
						component.text = GLMisc.StringText("UI_CircuitActivityText12", GLMisc.ParseTimeStrDHM((int)num2));
					}
				}
			}
		}
		if (flag)
		{
			RefreshGiftList();
		}
	}
}
