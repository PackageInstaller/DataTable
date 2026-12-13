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

	public static void Log(string _1, bool _1 = false)
	{
		if (_1)
		{
			Debug.Log($"[OneKeyCompletionView] <color=#FF3535>{_1}</color>");
		}
		else
		{
			Debug.Log($"[OneKeyCompletionView] {_1}");
		}
	}

	public static void LogWarning(string _1)
	{
		Debug.LogWarning($"[OneKeyCompletionView] {_1}");
	}

	public static void LogError(string _1)
	{
		Debug.LogError($"[OneKeyCompletionView] {_1}");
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

	public OneKeyCompletionView SetBelongTask(UITask _1)
	{
		m_belongTask = _1;
		return this;
	}

	public static Dictionary<int, int> PickNotEnoughItems(List<ItemInfo> _1, Func<ItemInfo, bool> _1 = null)
	{
		Dictionary<int, int> notEnoughItemDict = new Dictionary<int, int>(_1.Count);
		_1.ForEach((ItemInfo itemInfo) =>
		{
			if (_1 == null || _1(itemInfo))
			{
				int num = GameStaticVar.gamePlayer._0024rtd(itemInfo.ItemType, itemInfo.ItemId);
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

	public static Dictionary<int, int> PickNotEnoughItemsWithoutCurrency(List<ItemInfo> _1)
	{
		return PickNotEnoughItems(_1, (ItemInfo itemInfo) => itemInfo.ItemType != ItemType.ItemType_Currency);
	}

	public static int CalculateNeedUniversalMaterialCount(List<ItemInfo> _1, int _1, out Dictionary<int, int> _1, out Dictionary<int, int> _1)
	{
		if (_1.IsNullOrEmpty() || _1 <= 0)
		{
			_1 = null;
			_1 = null;
			return 0;
		}
		_1 = PickNotEnoughItemsWithoutCurrency(_1);
		_1 = new Dictionary<int, int>();
		if (_1.IsNullOrEmpty())
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<int, int> item in _1)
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
					ItemInfo itemInfo = configDataExchangeStoreItemInfo2.NeedItems.Find((ItemInfo itemInfo2) => itemInfo2.ItemId == _1);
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
				if (_1.ContainsKey(configDataExchangeStoreItemInfo.ID))
				{
					_1.get_Item(configDataExchangeStoreItemInfo.ID) += num3;
				}
				else
				{
					_1.Add(configDataExchangeStoreItemInfo.ID, num3);
				}
			}
		}
		return num;
	}

	public static int ConvertItemCfgCountToStoreItemCfgCount(int _1, ConfigDataExchangeStoreItemInfo _1)
	{
		int num = _1?.Count ?? 0;
		if (_1 <= 0 || num <= 0)
		{
			return 0;
		}
		int num2 = _1 / num;
		if (_1 % num > 0)
		{
			num2++;
		}
		return num2;
	}

	public OneKeyCompletionView Refresh(List<ItemInfo> _1, int _1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_OmnipotentExchangeStore, _1: false))
		{
			Log("Hide: GameFunctionType_OmnipotentExchangeStore not open!");
			Hide();
			return this;
		}
		int num = CalculateNeedUniversalMaterialCount(_1, _1, out var _2, out var _3);
		if (num > 0)
		{
			Show(_1, num, _2, _3);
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

	public OneKeyCompletionView Show(int _1, int _1, Dictionary<int, int> _1, Dictionary<int, int> _1)
	{
		NeedItemId = _1;
		NeedItemCount = _1;
		NotEnoughItemDict = _1;
		StoreItemDict = _1;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		string icon;
		int num;
		if (configDataItemInfo != null)
		{
			NeedItemType = configDataItemInfo.ItemType;
			icon = configDataItemInfo.ItemIcon;
			num = PlayerContext.GamePlayer._0024rtd(configDataItemInfo.ItemType, _1);
			Log($"Show: {_1} {ConfigDataUtils._0024MGb(configDataItemInfo.ItemNameStrKey)}, {num} / {_1}");
		}
		else
		{
			NeedItemType = ItemType.ItemType_Unknow;
			icon = string.Empty;
			num = 0;
			LogWarning("Show: itemCfg is null");
		}
		gameObject.SetActiveSafely(_1: true);
		SetIcon(icon);
		SetAmount(num, _1);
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
		gameObject.SetActiveSafely(_1: false);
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
			playerContext.GamePlayer?._0024kOd(OnEventGetBagItem, NeedItemType, NeedItemId);
		}
	}

	protected void UnRegisterGameEvents()
	{
		ProjectUPlayerContext playerContext = PlayerContext;
		if (playerContext != null)
		{
			playerContext.EventOnPlayerInfoInitEnd -= OnPlayerInfoInitEnd;
			playerContext.GamePlayer?._0024KOd(OnEventGetBagItem, NeedItemType, NeedItemId);
		}
	}

	public void SetBtnOneKeyCompletionClickListener(Action<OneKeyCompletionView> _1)
	{
		if (_1 == null)
		{
			SetButtonClickListener("m_btnOneKeyCompletion", null);
			return;
		}
		SetButtonClickListener("m_btnOneKeyCompletion", (UIControllerBase uIControllerBase) =>
		{
			_1(uIControllerBase as OneKeyCompletionView);
		});
	}

	public void SetBtnItemClickListener(Action<OneKeyCompletionView> _1)
	{
		if (_1 == null)
		{
			SetButtonClickListener("m_btnItem", null);
			return;
		}
		SetButtonClickListener("m_btnItem", (UIControllerBase uIControllerBase) =>
		{
			_1(uIControllerBase as OneKeyCompletionView);
		});
	}

	public void SetIcon(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			m_imgIcon.SetSpriteSafely(null);
			return;
		}
		m_imgIcon.preserveAspect = true;
		m_imgIcon.SetSpriteSafely(AssetUtility.GetSprite(_1));
	}

	public void SetAmount(string _1)
	{
		m_txtAmount.supportRichText = true;
		m_txtAmount.SetTextSafely(_1);
	}

	public void SetAmount(int _1, int _1)
	{
		if (_1 < _1)
		{
			SetAmount(string.Format("<color={0}>{1}</color>/{2}", "#F43028", _1, _1));
			SetBtnStyle(_1: true);
		}
		else
		{
			SetAmount($"{_1}/{_1}");
			SetBtnStyle(_1: false);
		}
	}

	public void SetBtnStyle(bool _1)
	{
		if ((bool)m_btnStateCtrl)
		{
			m_btnStateCtrl.SetToUIStateExtra(_1 ? "Gray" : "Normal");
		}
	}

	public void DefaultBtnItemOnClicked(OneKeyCompletionView _1)
	{
		if (NeedItemId == 0 || NeedItemCount == 0 || NeedItemType == ItemType.ItemType_Unknow)
		{
			LogWarning("Default BtnItem Clicked: invalid");
			return;
		}
		int num = PlayerContext.GamePlayer._0024rtd(NeedItemType, NeedItemId);
		Log($"Default BtnItem Clicked: {num} / {NeedItemCount}");
		if (num < NeedItemCount)
		{
			UIIntent uIIntent = ((m_belongTask != null) ? m_belongTask.CurrentIntent : null);
			ItemGetApproachUITask.StartUITask(NeedItemType, NeedItemId, uIIntent, NeedItemCount);
		}
		else
		{
			CommonItemIconUIController.ShowDefaultItemClickDesc(NeedItemType, NeedItemId, m_imgIcon.gameObject);
		}
	}

	public void DefaultBtnOneKeyCompletionOnClicked(OneKeyCompletionView _1)
	{
		if (NeedItemId == 0 || NeedItemCount == 0 || NeedItemType == ItemType.ItemType_Unknow)
		{
			LogWarning("Default BtnOneKeyCompletion Clicked: invalid");
			return;
		}
		int num = PlayerContext.GamePlayer._0024rtd(NeedItemType, NeedItemId);
		Log($"Default BtnOneKeyCompletion Clicked: {num} / {NeedItemCount}");
		if (num < NeedItemCount)
		{
			UIIntent uIIntent = ((m_belongTask != null) ? m_belongTask.CurrentIntent : null);
			ItemGetApproachUITask.StartUITask(NeedItemType, NeedItemId, uIIntent, NeedItemCount);
		}
		else
		{
			RequestOneKeyCompletion(StoreItemDict);
		}
	}

	protected void RequestOneKeyCompletion(Dictionary<int, int> _1)
	{
		if (_1.IsNullOrEmpty())
		{
			LogWarning("RequestOneKeyCompletion: storeItemDict IsNullOrEmpty!");
			return;
		}
		StoreId storeId = StoreId.StoreId_UniversalMaterialStore;
		if (!PlayerContext.GamePlayer._0024tsD((int)storeId, _1, out var _, out var _, out var _4))
		{
			Log("RequestOneKeyCompletion: can't buy errCode " + _4);
			CommonUtility.ShowErrorCodeStringInfo(_4);
			return;
		}
		Log("RequestOneKeyCompletion: send req");
		BuyItemFromExchangeStoreBatchNetTask buyItemFromExchangeStoreBatchNetTask = new BuyItemFromExchangeStoreBatchNetTask(storeId, _1);
		buyItemFromExchangeStoreBatchNetTask.EventOnStop += OnNetTaskStopEvent;
		buyItemFromExchangeStoreBatchNetTask.Start();
	}

	protected void OnNetTaskStopEvent(Task _1)
	{
		if (_1 is BuyItemFromExchangeStoreBatchNetTask { IsNetworkError: false, Result: var result } buyItemFromExchangeStoreBatchNetTask)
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
				Singleton<EventManager>.Instance._0024vNb(EventID.Bag_ItemChange);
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
				gamePlayer._0024KOd(OnEventGetBagItem, NeedItemType, NeedItemId);
				gamePlayer._0024kOd(OnEventGetBagItem, NeedItemType, NeedItemId);
			}
		}
	}

	public void OnEventGetBagItem(BagItem _1)
	{
		Log("OnEventGetBagItem");
		RefreshInternal();
	}
}
