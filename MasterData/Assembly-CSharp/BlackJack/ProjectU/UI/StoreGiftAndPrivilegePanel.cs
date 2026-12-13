using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

[Serializable]
public class StoreGiftAndPrivilegePanel
{
	public StoreGiftPanel giftPanel;

	public StorePrivilegePanel privilegePanel;

	public StoreGiftFilterUIController giftFilterUICtrl;

	public GameObject rootPanel;

	public Transform tabBtnsLayout;

	public StoreId[] storeType = new StoreId[6]
	{
		StoreId.StoreId_NewPlayerLimitGift,
		StoreId.StoreId_SpGift,
		StoreId.StoreId_Gift,
		StoreId.StoreId_Privilege,
		StoreId.StoreId_BackGift,
		StoreId.StoreId_LevelGift
	};

	public ButtonEx[] storeTab = new ButtonEx[6];

	public StoreId m_showStoreId;

	public CommonUIStateController m_commonUIState;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public void ResetGiftFilter()
	{
		giftPanel.ResetFilter(null);
		RefreshTabFilterBubble(null);
	}

	public int CountGiftStoreItem(StoreId _1)
	{
		if (!StoreUITask.IsStoreUnlock(_1))
		{
			return 0;
		}
		Dictionary<int, ConfigDataGiftStoreItemInfo> allConfigDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetAllConfigDataGiftStoreItemInfo();
		DateTime currServerTime = PlayerContext.GetCurrServerTime();
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataGiftStoreItemInfo> item in allConfigDataGiftStoreItemInfo)
		{
			ConfigDataGiftStoreItemInfo value = item.Value;
			bool flag = value.GiftType == GiftType.GiftType_Item || value.GiftType == GiftType.GiftType_BackFlow || value.GiftType == GiftType.GiftType_Collection;
			if (((value.StoreId == _1) & flag) && GameDoPay.CheckGoods(value.CommodityID))
			{
				GiftStoreItem giftStoreItem = PlayerContext.GamePlayer._0024TTD(value.ID);
				if (StoreGiftPanel.IsValidGiftGood(value, giftStoreItem, currServerTime))
				{
					num++;
				}
			}
		}
		StoreId fixedStoreIdByGift = StoreGiftUtility.GetFixedStoreIdByGift(_1);
		if (fixedStoreIdByGift != StoreId.StoreId_None)
		{
			FixedStore fixedStore = PlayerContext.GamePlayer._0024nOD((int)fixedStoreIdByGift);
			if (fixedStore != null)
			{
				IEnumerable<FixedStoreItem> enumerable = fixedStore._0024Hib();
				if (enumerable != null)
				{
					foreach (FixedStoreItem item2 in enumerable)
					{
						if (StoreGoldPanel.IsShouldShow(item2))
						{
							num++;
						}
					}
				}
			}
		}
		return num;
	}

	public void Refresh()
	{
		giftPanel.Refresh();
		privilegePanel.Refresh();
	}

	public void RefreshGiftPanelWithFilter(HashSet<int> _1)
	{
		giftPanel.ResetFilter(_1, StoreGiftUtility.ShowFilterStoreIds.Contains(m_showStoreId));
		RefreshTabFilterBubble(_1);
	}

	public void UpdateContent(StoreId _1)
	{
		m_showStoreId = _1;
		RefreshTab();
		UpdateView(_1: true);
	}

	public void UpdateView(bool _1)
	{
		StoreUITask.UpdateRedPoint();
		if (m_showStoreId != StoreId.StoreId_Privilege)
		{
			if (!_1)
			{
				m_commonUIState.SetToUIStateExtra("Package", true);
				giftFilterUICtrl.UpdateFilter(true);
			}
			giftPanel.UpdateContent(m_showStoreId);
		}
		else
		{
			if (!_1)
			{
				m_commonUIState.SetToUIStateExtra("MonthCard", true);
			}
			privilegePanel.UpdateContent();
			giftFilterUICtrl.UpdateFilter(false);
		}
	}

	public void CreateTabBtn()
	{
		Transform transform = tabBtnsLayout.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			if (i < storeType.Length)
			{
				StoreId storeTp = storeType[i];
				storeTab[i] = transform.GetChild(i).GetComponent<ButtonEx>();
				storeTab[i].onClick.AddListener(() =>
				{
					OnSelectStore(storeTp);
				});
				GiftStoreTabBtnController giftStoreTabBtnController = GameObjectUtility.AddControllerToGameObject<GiftStoreTabBtnController>(storeTab[i].gameObject);
				giftStoreTabBtnController.SubStoreId = storeTp;
				giftStoreTabBtnController.UpdateFilterBubble(false);
				continue;
			}
			break;
		}
	}

	public void OnSelectStore(StoreId _1)
	{
		m_showStoreId = _1;
		RefreshTab();
		UpdateView(_1: false);
	}

	public void RefreshTab()
	{
		int num = CountGiftStoreItem(StoreId.StoreId_SpGift);
		int num2 = CountGiftStoreItem(StoreId.StoreId_Gift);
		int num3 = CountGiftStoreItem(StoreId.StoreId_BackGift);
		int num4 = CountGiftStoreItem(StoreId.StoreId_LevelGift);
		int num5 = CountGiftStoreItem(StoreId.StoreId_NewPlayerLimitGift);
		Debug.Log($"[StoreGiftAndPrivilegePanel] RefreshTab {m_showStoreId.ToString()}, spGiftCount {num}, giftCount {num2}, backGiftCount {num3}, levelGiftCount {num4}, newPlayerLimitGiftCount {num5}");
		if (m_showStoreId == StoreId.StoreId_BackGift)
		{
			if (num3 <= 0)
			{
				m_showStoreId = StoreId.StoreId_None;
			}
		}
		else if (m_showStoreId == StoreId.StoreId_SpGift)
		{
			if (num <= 0)
			{
				m_showStoreId = StoreId.StoreId_None;
			}
		}
		else if (m_showStoreId == StoreId.StoreId_Gift)
		{
			if (num2 <= 0)
			{
				m_showStoreId = StoreId.StoreId_None;
			}
		}
		else if (m_showStoreId == StoreId.StoreId_LevelGift)
		{
			if (num4 <= 0)
			{
				m_showStoreId = StoreId.StoreId_None;
			}
		}
		else if (m_showStoreId == StoreId.StoreId_NewPlayerLimitGift && num5 <= 0)
		{
			m_showStoreId = StoreId.StoreId_None;
		}
		if (m_showStoreId == StoreId.StoreId_None)
		{
			if (num5 > 0)
			{
				m_showStoreId = StoreId.StoreId_NewPlayerLimitGift;
			}
			else if (num > 0)
			{
				m_showStoreId = StoreId.StoreId_SpGift;
			}
			else if (num2 > 0)
			{
				m_showStoreId = StoreId.StoreId_Gift;
			}
			else if (num3 > 0)
			{
				m_showStoreId = StoreId.StoreId_BackGift;
			}
			else if (num4 > 0)
			{
				m_showStoreId = StoreId.StoreId_LevelGift;
			}
			else
			{
				m_showStoreId = StoreId.StoreId_Privilege;
			}
		}
		for (int i = 0; i < storeType.Length; i++)
		{
			switch (storeType[i])
			{
			case StoreId.StoreId_SpGift:
				storeTab[i].SetActiveSafely(num > 0);
				break;
			case StoreId.StoreId_Gift:
				storeTab[i].SetActiveSafely(num2 > 0);
				break;
			case StoreId.StoreId_BackGift:
				storeTab[i].SetActiveSafely(num3 > 0);
				break;
			case StoreId.StoreId_Privilege:
				if (Singleton<SDKProxy>.Instance.iOSReview)
				{
					storeTab[i].SetActiveSafely(_1: false);
				}
				break;
			case StoreId.StoreId_LevelGift:
				storeTab[i].SetActiveSafely(num4 > 0);
				break;
			case StoreId.StoreId_NewPlayerLimitGift:
				storeTab[i].SetActiveSafely(num5 > 0);
				break;
			}
		}
		for (int j = 0; j < storeType.Length; j++)
		{
			if (storeTab[j].gameObject.activeSelf)
			{
				storeTab[j].GetComponent<CommonUIStateController>().SetToUIStateExtra((storeType[j] == m_showStoreId) ? "Select" : "Unselect");
			}
		}
	}

	private void RefreshTabFilterBubble(HashSet<int> _1)
	{
		bool flag = _1 != null;
		ButtonEx[] array = storeTab;
		for (int i = 0; i < array.Length; i++)
		{
			GiftStoreTabBtnController component = array[i].GetComponent<GiftStoreTabBtnController>();
			if (component != null && StoreGiftUtility.ShowFilterStoreIds.Contains(component.SubStoreId))
			{
				if (flag)
				{
					int validGiftWareItems = StoreGiftUtility.GetValidGiftWareItems(component.SubStoreId, out var _, _1, _1: true);
					component.UpdateFilterBubble(_1: true, validGiftWareItems);
				}
				else
				{
					component.UpdateFilterBubble(false);
				}
			}
		}
	}
}
