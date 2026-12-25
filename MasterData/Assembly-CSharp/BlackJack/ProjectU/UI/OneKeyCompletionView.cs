using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OneKeyCompletionView : UIControllerBase
{
	public const string NotEnoughColor = "#F43028";

	protected UITask m_belongTask;

	public int NeedItemId;

	public int NeedItemCount;

	public ItemType NeedItemType;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnItem;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgIcon;

	[AutoBind("./MoneyValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtAmount;

	[AutoBind("./BuqiButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnOneKeyCompletion;

	[AutoBind("./BuqiButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_btnStateCtrl;

	private GMAddItemView m_gmAddItemView;

	public ProjectUPlayerContext PlayerContext
	{
		get
		{
			if (GameManager.Instance == null)
			{
				return null;
			}
			return GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		}
	}

	public Dictionary<int, int> NotEnoughItemDict { get; private set; }

	public Dictionary<int, int> StoreItemDict { get; private set; }

	public event Action<OneKeyCompletionView, int> EventOneKeyCompletionDone;

	public static void Log(string p1, bool p2 = false)
	{
		if (p2)
		{
			Debug.Log($"[OneKeyCompletionView] <color=#FF3535>{p1}</color>");
		}
		else
		{
			Debug.Log($"[OneKeyCompletionView] {p1}");
		}
	}

	public static void LogWarning(string p1)
	{
		Debug.LogWarning($"[OneKeyCompletionView] {p1}");
	}

	public static void LogError(string p1)
	{
		Debug.LogError($"[OneKeyCompletionView] {p1}");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetEmptyView();
	}

	protected override void OnDestroy()
	{
		UnRegisterGameEvents();
		base.OnDestroy();
	}

	public OneKeyCompletionView SetBelongTask(UITask p1)
	{
		m_belongTask = p1;
		return this;
	}

	public static Dictionary<int, int> PickNotEnoughItems(List<ItemInfo> p1, Func<ItemInfo, bool> p2 = null)
	{
		Dictionary<int, int> notEnoughItemDict = new Dictionary<int, int>(p1.Count);
		p1.ForEach((ItemInfo itemInfo) =>
		{
			if (p2 == null || p2(itemInfo))
			{
				int num = GameStaticVar.gamePlayer._0024tud(itemInfo.ItemType, itemInfo.ItemId);
				int count = itemInfo.Count;
				if (num < count)
				{
					int num2 = count - num;
					if (notEnoughItemDict.ContainsKey(itemInfo.ItemId))
					{
						notEnoughItemDict.get_Item(itemInfo.ItemId) += num2;
					}
					else
					{
						notEnoughItemDict.Add(itemInfo.ItemId, num2);
					}
				}
			}
		});
		return notEnoughItemDict;
	}

	public static Dictionary<int, int> PickNotEnoughItemsWithoutCurrency(List<ItemInfo> p1)
	{
		return PickNotEnoughItems(p1, (ItemInfo itemInfo) => itemInfo.ItemType != ItemType.ItemType_Currency);
	}

	public static int CalculateNeedUniversalMaterialCount(List<ItemInfo> p1, int p2, out Dictionary<int, int> p3, out Dictionary<int, int> p4)
	{
		if (p1.IsNullOrEmpty() || p2 <= 0)
		{
			p3 = null;
			p4 = null;
			return 0;
		}
		p3 = PickNotEnoughItemsWithoutCurrency(p1);
		p4 = new Dictionary<int, int>();
		if (p3.IsNullOrEmpty())
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<int, int> item in p3)
		{
			int key = item.Key;
			int value = item.Value;
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(key);
			if (configDataItemInfo == null)
			{
				continue;
			}
			int num2 = 0;
			ConfigDataExchangeStoreItemInfo configDataExchangeStoreItemInfo = null;
			foreach (GetPathData getPath in configDataItemInfo.GetPathList)
			{
				if (getPath.PathType != GetPathType.GetPathType_CommonMaterial)
				{
					continue;
				}
				int iD = getPath.ID;
				ConfigDataExchangeStoreItemInfo configDataExchangeStoreItemInfo2 = ConfigDataLoader.Instance.GetConfigDataExchangeStoreItemInfo(iD);
				if (configDataExchangeStoreItemInfo2 != null && configDataExchangeStoreItemInfo2.ItemId == key)
				{
					ItemInfo itemInfo = configDataExchangeStoreItemInfo2.NeedItems.Find((ItemInfo itemInfo2) => itemInfo2.ItemId == p2);
					if (itemInfo != null)
					{
						num2 = itemInfo.Count;
						configDataExchangeStoreItemInfo = configDataExchangeStoreItemInfo2;
						break;
					}
				}
			}
			if (num2 > 0)
			{
				num += value * num2;
			}
			if (configDataExchangeStoreItemInfo != null)
			{
				int num3 = ConvertItemCfgCountToStoreItemCfgCount(value, configDataExchangeStoreItemInfo);
				if (p4.ContainsKey(configDataExchangeStoreItemInfo.ID))
				{
					p4.get_Item(configDataExchangeStoreItemInfo.ID) += num3;
				}
				else
				{
					p4.Add(configDataExchangeStoreItemInfo.ID, num3);
				}
			}
		}
		return num;
	}

	public static int ConvertItemCfgCountToStoreItemCfgCount(int p1, ConfigDataExchangeStoreItemInfo p2)
	{
		int num = p2?.Count ?? 0;
		if (p1 <= 0 || num <= 0)
		{
			return 0;
		}
		int num2 = p1 / num;
		if (p1 % num > 0)
		{
			num2++;
		}
		return num2;
	}

	public OneKeyCompletionView Refresh(List<ItemInfo> p1, int p2)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_OmnipotentExchangeStore, p2: false))
		{
			Log("Hide: GameFunctionType_OmnipotentExchangeStore not open!");
			Hide();
			return this;
		}
		int num = CalculateNeedUniversalMaterialCount(p1, p2, out var p3, out var p4);
		if (num > 0)
		{
			Show(p2, num, p3, p4);
		}
		else
		{
			Log("Hide: Not need universal material");
			Hide();
		}
		return this;
	}

	protected void RefreshInternal()
	{
		if ((bool)gameObject && gameObject.activeInHierarchy && NeedItemId != 0)
		{
			Show(NeedItemId, NeedItemCount, NotEnoughItemDict, StoreItemDict);
		}
	}

	public OneKeyCompletionView Show(int p1, int p2, Dictionary<int, int> p3, Dictionary<int, int> p4)
	{
		NeedItemId = p1;
		NeedItemCount = p2;
		NotEnoughItemDict = p3;
		StoreItemDict = p4;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		string icon;
		int num;
		if (configDataItemInfo != null)
		{
			NeedItemType = configDataItemInfo.ItemType;
			icon = configDataItemInfo.ItemIcon;
			num = PlayerContext.GamePlayer._0024tud(configDataItemInfo.ItemType, p1);
			Log($"Show: {p1} {ConfigDataUtils._0024Shb(configDataItemInfo.ItemNameStrKey)}, {num} / {p2}");
		}
		else
		{
			NeedItemType = ItemType.ItemType_Unknow;
			icon = string.Empty;
			num = 0;
			LogWarning("Show: itemCfg is null");
		}
		gameObject.SetActiveSafely(p2: true);
		SetIcon(icon);
		SetAmount(num, p2);
		SetBtnOneKeyCompletionClickListener(DefaultBtnOneKeyCompletionOnClicked);
		SetBtnItemClickListener(DefaultBtnItemOnClicked);
		UnRegisterGameEvents();
		RegisterGameEvents();
		return this;
	}

	public void Hide()
	{
		UnRegisterGameEvents();
		SetEmptyView();
		gameObject.SetActiveSafely(p2: false);
	}

	public void SetEmptyView()
	{
		ResetData();
		SetIcon(string.Empty);
		SetAmount(string.Empty);
		SetBtnOneKeyCompletionClickListener(null);
		SetBtnItemClickListener(null);
	}

	protected void ResetData()
	{
		NeedItemId = 0;
		NeedItemCount = 0;
		NeedItemType = ItemType.ItemType_Unknow;
		NotEnoughItemDict = null;
		StoreItemDict = null;
	}

	protected void RegisterGameEvents()
	{
		ProjectUPlayerContext playerContext = PlayerContext;
		if (playerContext != null)
		{
			playerContext.EventOnPlayerInfoInitEnd += OnPlayerInfoInitEnd;
			playerContext.GamePlayer?._0024mPd(OnEventGetBagItem, NeedItemType, NeedItemId);
		}
	}

	protected void UnRegisterGameEvents()
	{
		ProjectUPlayerContext playerContext = PlayerContext;
		if (playerContext != null)
		{
			playerContext.EventOnPlayerInfoInitEnd -= OnPlayerInfoInitEnd;
			playerContext.GamePlayer?._0024MPd(OnEventGetBagItem, NeedItemType, NeedItemId);
		}
	}

	public void SetBtnOneKeyCompletionClickListener(Action<OneKeyCompletionView> p1)
	{
		if (p1 == null)
		{
			SetButtonClickListener("m_btnOneKeyCompletion", null);
			return;
		}
		SetButtonClickListener("m_btnOneKeyCompletion", (UIControllerBase uIControllerBase) =>
		{
			p1(uIControllerBase as OneKeyCompletionView);
		});
	}

	public void SetBtnItemClickListener(Action<OneKeyCompletionView> p1)
	{
		if (p1 == null)
		{
			SetButtonClickListener("m_btnItem", null);
			return;
		}
		SetButtonClickListener("m_btnItem", (UIControllerBase uIControllerBase) =>
		{
			p1(uIControllerBase as OneKeyCompletionView);
		});
	}

	public void SetIcon(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			m_imgIcon.SetSpriteSafely(null);
			return;
		}
		m_imgIcon.preserveAspect = true;
		m_imgIcon.SetSpriteSafely(AssetUtility.GetSprite(p1));
	}

	public void SetAmount(string p1)
	{
		m_txtAmount.supportRichText = true;
		m_txtAmount.SetTextSafely(p1);
	}

	public void SetAmount(int p1, int p2)
	{
		if (p1 < p2)
		{
			SetAmount(string.Format("<color={0}>{1}</color>/{2}", "#F43028", p1, p2));
			SetBtnStyle(p1: true);
		}
		else
		{
			SetAmount($"{p1}/{p2}");
			SetBtnStyle(p1: false);
		}
	}

	public void SetBtnStyle(bool p1)
	{
		if ((bool)m_btnStateCtrl)
		{
			m_btnStateCtrl.SetToUIStateExtra(p1 ? "Gray" : "Normal");
		}
	}

	public void DefaultBtnItemOnClicked(OneKeyCompletionView p1)
	{
		if (NeedItemId == 0 || NeedItemCount == 0 || NeedItemType == ItemType.ItemType_Unknow)
		{
			LogWarning("Default BtnItem Clicked: invalid");
			return;
		}
		int num = PlayerContext.GamePlayer._0024tud(NeedItemType, NeedItemId);
		Log($"Default BtnItem Clicked: {num} / {NeedItemCount}");
		if (num < NeedItemCount)
		{
			UIIntent p2 = ((m_belongTask != null) ? m_belongTask.CurrentIntent : null);
			ItemGetApproachUITask.StartUITask(NeedItemType, NeedItemId, p2, NeedItemCount);
		}
		else
		{
			CommonItemIconUIController.ShowDefaultItemClickDesc(NeedItemType, NeedItemId, m_imgIcon.gameObject);
		}
	}

	public void DefaultBtnOneKeyCompletionOnClicked(OneKeyCompletionView p1)
	{
		if (NeedItemId == 0 || NeedItemCount == 0 || NeedItemType == ItemType.ItemType_Unknow)
		{
			LogWarning("Default BtnOneKeyCompletion Clicked: invalid");
			return;
		}
		int num = PlayerContext.GamePlayer._0024tud(NeedItemType, NeedItemId);
		Log($"Default BtnOneKeyCompletion Clicked: {num} / {NeedItemCount}");
		if (num < NeedItemCount)
		{
			UIIntent p2 = ((m_belongTask != null) ? m_belongTask.CurrentIntent : null);
			ItemGetApproachUITask.StartUITask(NeedItemType, NeedItemId, p2, NeedItemCount);
		}
		else
		{
			RequestOneKeyCompletion(StoreItemDict);
		}
	}

	protected void RequestOneKeyCompletion(Dictionary<int, int> p1)
	{
		if (p1.IsNullOrEmpty())
		{
			LogWarning("RequestOneKeyCompletion: storeItemDict IsNullOrEmpty!");
			return;
		}
		StoreId p2 = StoreId.StoreId_UniversalMaterialStore;
		if (!PlayerContext.GamePlayer._0024vtD((int)p2, p1, out var _, out var _, out var p5))
		{
			Log("RequestOneKeyCompletion: can't buy errCode " + p5);
			CommonUtility.ShowErrorCodeStringInfo(p5);
			return;
		}
		Log("RequestOneKeyCompletion: send req");
		BuyItemFromExchangeStoreBatchNetTask buyItemFromExchangeStoreBatchNetTask = new BuyItemFromExchangeStoreBatchNetTask(p2, p1);
		buyItemFromExchangeStoreBatchNetTask.EventOnStop += OnNetTaskStopEvent;
		buyItemFromExchangeStoreBatchNetTask.Start();
	}

	protected void OnNetTaskStopEvent(Task p1)
	{
		if (p1 is BuyItemFromExchangeStoreBatchNetTask { IsNetworkError: false, Result: var result } buyItemFromExchangeStoreBatchNetTask)
		{
			if (result == 0)
			{
				if (!buyItemFromExchangeStoreBatchNetTask.RespChangedItems.IsNullOrEmpty())
				{
					ShowRewardUITask.StartUITask(buyItemFromExchangeStoreBatchNetTask.RespChangedItems);
				}
				if (EventOneKeyCompletionDone != null)
				{
					EventOneKeyCompletionDone(this, result);
				}
				Singleton<EventManager>.Instance._0024bOb(EventID.Bag_ItemChange);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(result);
				if (EventOneKeyCompletionDone != null)
				{
					EventOneKeyCompletionDone(this, result);
				}
			}
		}
		else
		{
			LogWarning("BuyItemFromExchangeStoreBatchNetTask IsNetworkError!");
		}
	}

	protected void OnPlayerInfoInitEnd()
	{
		Log("OnReconnect");
		ProjectUPlayerContext playerContext = PlayerContext;
		if (playerContext != null)
		{
			IGamePlayer gamePlayer = playerContext.GamePlayer;
			if (gamePlayer != null)
			{
				gamePlayer._0024MPd(OnEventGetBagItem, NeedItemType, NeedItemId);
				gamePlayer._0024mPd(OnEventGetBagItem, NeedItemType, NeedItemId);
			}
		}
	}

	public void OnEventGetBagItem(BagItem p1)
	{
		Log("OnEventGetBagItem");
		RefreshInternal();
	}
}
