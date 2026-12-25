using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class OneKeyCompletionMultiView : UIControllerBase
{
	public const string NotEnoughColor = "#F43028";

	protected UITask m_belongTask;

	private List<ItemInfo> m_rawItemInfos;

	private Dictionary<int, int> m_universalMatDict;

	public GameObjectPool<OneKeyCompletionMultiItemCtrl> m_itemPool = new GameObjectPool<OneKeyCompletionMultiItemCtrl>();

	[AutoBind("./CostList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_container;

	[AutoBind("./CostList/CostGroup0", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_prefab;

	[AutoBind("./BuqiButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnConfirm;

	[AutoBind("./BuqiButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_btnStateCtrl;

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

	public event Action<OneKeyCompletionMultiView, int> EventOneKeyCompletionDone;

	public static void Log(string p1, bool p2 = false)
	{
		if (p2)
		{
			Debug.Log($"[OneKeyCompletionMultiView] <color=#FF3535>{p1}</color>");
		}
		else
		{
			Debug.Log($"[OneKeyCompletionMultiView] {p1}");
		}
	}

	public static void LogWarning(string p1)
	{
		Debug.LogWarning($"[OneKeyCompletionMultiView] {p1}");
	}

	public static void LogError(string p1)
	{
		Debug.LogError($"[OneKeyCompletionMultiView] {p1}");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Setup(m_prefab, m_container);
		m_btnConfirm.onClick.AddListener(OnConfirmClick);
		SetEmptyView();
	}

	protected override void OnDestroy()
	{
		UnRegisterGameEvents();
		base.OnDestroy();
	}

	public OneKeyCompletionMultiView SetBelongTask(UITask p1)
	{
		m_belongTask = p1;
		return this;
	}

	public static Dictionary<int, int> PickUniversalMaterials(Dictionary<int, int> p1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (p1.IsNullOrEmpty())
		{
			return dictionary;
		}
		foreach (KeyValuePair<int, int> item in p1)
		{
			int key = item.Key;
			int value = item.Value;
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(key);
			if (configDataItemInfo == null)
			{
				continue;
			}
			foreach (GetPathData getPath in configDataItemInfo.GetPathList)
			{
				if (getPath.PathType != GetPathType.GetPathType_CommonMaterial)
				{
					continue;
				}
				int iD = getPath.ID;
				ConfigDataExchangeStoreItemInfo configDataExchangeStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataExchangeStoreItemInfo(iD);
				if (configDataExchangeStoreItemInfo == null || configDataExchangeStoreItemInfo.ItemId != key)
				{
					continue;
				}
				foreach (ItemInfo needItem in configDataExchangeStoreItemInfo.NeedItems)
				{
					if (needItem.ItemType != ItemType.ItemType_Material)
					{
						continue;
					}
					int count = needItem.Count;
					int count2 = configDataExchangeStoreItemInfo.Count;
					int num = 0;
					if (count2 > 0 && count > 0)
					{
						num = value / count2 * count;
						if (value % count2 > 0)
						{
							num += count;
						}
					}
					if (num > 0)
					{
						if (dictionary.ContainsKey(needItem.ItemId))
						{
							dictionary.get_Item(needItem.ItemId) += num;
						}
						else
						{
							dictionary.Add(needItem.ItemId, num);
						}
					}
					break;
				}
				break;
			}
		}
		return dictionary;
	}

	public static Dictionary<int, int> PickNotEnoughItems(List<ItemInfo> p1)
	{
		Dictionary<int, int> notEnoughItemDict = new Dictionary<int, int>(p1.Count);
		p1.ForEach((ItemInfo itemInfo) =>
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
		});
		return notEnoughItemDict;
	}

	public static int CalculateNeedUniversalMaterialCount(Dictionary<int, int> p1, int p2)
	{
		if (p1.IsNullOrEmpty() || p2 <= 0)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<int, int> item in p1)
		{
			int key = item.Key;
			int value = item.Value;
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(key);
			if (configDataItemInfo == null)
			{
				continue;
			}
			int num2 = 0;
			foreach (GetPathData getPath in configDataItemInfo.GetPathList)
			{
				if (getPath.PathType != GetPathType.GetPathType_CommonMaterial)
				{
					continue;
				}
				int iD = getPath.ID;
				ConfigDataExchangeStoreItemInfo configDataExchangeStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataExchangeStoreItemInfo(iD);
				if (configDataExchangeStoreItemInfo != null && configDataExchangeStoreItemInfo.ItemId == key)
				{
					ItemInfo itemInfo = configDataExchangeStoreItemInfo.NeedItems.Find((ItemInfo itemInfo2) => itemInfo2.ItemId == p2);
					if (itemInfo != null)
					{
						num2 = itemInfo.Count;
						break;
					}
				}
			}
			if (num2 > 0)
			{
				num += value * num2;
			}
		}
		return num;
	}

	public OneKeyCompletionMultiView Refresh(List<ItemInfo> p1, bool p2 = true)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_OmnipotentExchangeStore, p2: false))
		{
			Log("Hide: GameFunctionType_OmnipotentExchangeStore not open!");
			Hide();
			return this;
		}
		m_rawItemInfos = p1;
		Dictionary<int, int> p3 = PickNotEnoughItems(m_rawItemInfos);
		if (p3.IsNullOrEmpty())
		{
			Log("OnConfirmClick: all items enough, no need to exchange!");
			Hide();
			return this;
		}
		m_universalMatDict = PickUniversalMaterials(p3);
		if (m_universalMatDict.IsNullOrEmpty())
		{
			Log("Hide: Not need universal material");
			Hide();
			return this;
		}
		ShowUniversalMaterials();
		if (p2)
		{
			UnRegisterGameEvents();
			RegisterGameEvents();
		}
		return this;
	}

	private void ShowUniversalMaterials()
	{
		m_itemPool.Deactive();
		List<KeyValuePair<int, int>> list = m_universalMatDict.OrderBy((KeyValuePair<int, int> keyValuePair) => keyValuePair.Key).ToList();
		int num = 0;
		foreach (KeyValuePair<int, int> item in list)
		{
			bool p = false;
			OneKeyCompletionMultiItemCtrl oneKeyCompletionMultiItemCtrl = m_itemPool.Allocate(out p);
			if (p)
			{
				oneKeyCompletionMultiItemCtrl.SetBtnItemClickListener(OnItemClick);
			}
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.Key);
			if (configDataItemInfo != null)
			{
				int p2 = PlayerContext.GamePlayer._0024tud(configDataItemInfo.ItemType, item.Key);
				oneKeyCompletionMultiItemCtrl.Show(item.Key, configDataItemInfo.ItemType, item.Value, p2);
			}
			num++;
		}
		bool p3 = CheckAllMaterialsEnough();
		gameObject.SetActiveSafely(p2: true);
		UpdateConfirmButton(p3);
	}

	private bool CheckAllMaterialsEnough()
	{
		foreach (KeyValuePair<int, int> item in m_universalMatDict)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.Key);
			if (configDataItemInfo != null && PlayerContext.GamePlayer._0024tud(configDataItemInfo.ItemType, item.Key) < item.Value)
			{
				return false;
			}
		}
		return true;
	}

	private KeyValuePair<int, int>? GetFirstNotEnoughMaterial()
	{
		foreach (KeyValuePair<int, int> item in m_universalMatDict)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.Key);
			if (configDataItemInfo != null && PlayerContext.GamePlayer._0024tud(configDataItemInfo.ItemType, item.Key) < item.Value)
			{
				return new KeyValuePair<int, int>(item.Key, item.Value);
			}
		}
		return null;
	}

	private void UpdateConfirmButton(bool p1)
	{
		if ((bool)m_btnStateCtrl)
		{
			m_btnStateCtrl.SetToUIStateExtra(p1 ? "Normal" : "Gray");
		}
	}

	private void OnItemClick(OneKeyCompletionMultiItemCtrl p1)
	{
		if (p1.NeedItemId == 0 || p1.NeedItemCount == 0 || p1.NeedItemType == ItemType.ItemType_Unknow)
		{
			LogWarning("OnItemClick: invalid");
			return;
		}
		int num = PlayerContext.GamePlayer._0024tud(p1.NeedItemType, p1.NeedItemId);
		Log($"OnItemClick: {num} / {p1.NeedItemCount}");
		if (num < p1.NeedItemCount)
		{
			UIIntent p2 = ((m_belongTask != null) ? m_belongTask.CurrentIntent : null);
			ItemGetApproachUITask.StartUITask(p1.NeedItemType, p1.NeedItemId, p2, p1.NeedItemCount);
		}
		else
		{
			CommonItemIconUIController.ShowDefaultItemClickDesc(p1.NeedItemType, p1.NeedItemId, p1.IconGameObject);
		}
	}

	public void OnConfirmClick()
	{
		if (m_rawItemInfos.IsNullOrEmpty())
		{
			LogWarning("OnConfirmClick: rawItemInfos is empty!");
			return;
		}
		if (!CheckAllMaterialsEnough())
		{
			KeyValuePair<int, int>? firstNotEnoughMaterial = GetFirstNotEnoughMaterial();
			if (firstNotEnoughMaterial.HasValue)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(firstNotEnoughMaterial.Value.Key);
				if (configDataItemInfo != null)
				{
					PlayerContext.GamePlayer._0024tud(configDataItemInfo.ItemType, firstNotEnoughMaterial.Value.Key);
					UIIntent p = ((m_belongTask != null) ? m_belongTask.CurrentIntent : null);
					ItemGetApproachUITask.StartUITask(configDataItemInfo.ItemType, firstNotEnoughMaterial.Value.Key, p, firstNotEnoughMaterial.Value.Value);
				}
			}
			return;
		}
		Dictionary<int, int> p2 = PickNotEnoughItems(m_rawItemInfos);
		if (p2.IsNullOrEmpty())
		{
			Log("OnConfirmClick: all items enough, no need to exchange!");
			return;
		}
		Dictionary<int, int> p3 = CalculateStoreItemDict(p2);
		if (p3.IsNullOrEmpty())
		{
			LogWarning("OnConfirmClick: storeItemDict is empty!");
		}
		else
		{
			RequestOneKeyCompletion(p3);
		}
	}

	private Dictionary<int, int> CalculateStoreItemDict(Dictionary<int, int> p1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<int, int> item in p1)
		{
			int key = item.Key;
			int value = item.Value;
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(key);
			if (configDataItemInfo == null)
			{
				continue;
			}
			foreach (GetPathData getPath in configDataItemInfo.GetPathList)
			{
				if (getPath.PathType != GetPathType.GetPathType_CommonMaterial)
				{
					continue;
				}
				int iD = getPath.ID;
				ConfigDataExchangeStoreItemInfo configDataExchangeStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataExchangeStoreItemInfo(iD);
				if (configDataExchangeStoreItemInfo != null && configDataExchangeStoreItemInfo.ItemId == key)
				{
					int num = ConvertItemCfgCountToStoreItemCfgCount(value, configDataExchangeStoreItemInfo);
					if (dictionary.ContainsKey(configDataExchangeStoreItemInfo.ID))
					{
						dictionary.get_Item(configDataExchangeStoreItemInfo.ID) += num;
					}
					else
					{
						dictionary.Add(configDataExchangeStoreItemInfo.ID, num);
					}
					break;
				}
			}
		}
		return dictionary;
	}

	private int ConvertItemCfgCountToStoreItemCfgCount(int p1, ConfigDataExchangeStoreItemInfo p2)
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
				Refresh(m_rawItemInfos, p2: false);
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

	public void Hide()
	{
		UnRegisterGameEvents();
		SetEmptyView();
		gameObject.SetActiveSafely(p2: false);
	}

	public void SetEmptyView()
	{
		m_rawItemInfos = null;
		m_universalMatDict = null;
		m_itemPool.Deactive();
	}

	protected void RegisterGameEvents()
	{
		ProjectUPlayerContext playerContext = PlayerContext;
		if (playerContext != null)
		{
			playerContext.EventOnPlayerInfoInitEnd += OnPlayerInfoInitEnd;
		}
	}

	protected void UnRegisterGameEvents()
	{
		ProjectUPlayerContext playerContext = PlayerContext;
		if (playerContext != null)
		{
			playerContext.EventOnPlayerInfoInitEnd -= OnPlayerInfoInitEnd;
		}
	}

	protected void OnPlayerInfoInitEnd()
	{
		Log("OnReconnect");
		Refresh(m_rawItemInfos, p2: false);
	}
}
