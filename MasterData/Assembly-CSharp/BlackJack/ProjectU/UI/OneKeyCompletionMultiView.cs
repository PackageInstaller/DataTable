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

	public static void Log(string _1, bool _1 = false)
	{
		if (_1)
		{
			Debug.Log($"[OneKeyCompletionMultiView] <color=#FF3535>{_1}</color>");
		}
		else
		{
			Debug.Log($"[OneKeyCompletionMultiView] {_1}");
		}
	}

	public static void LogWarning(string _1)
	{
		Debug.LogWarning($"[OneKeyCompletionMultiView] {_1}");
	}

	public static void LogError(string _1)
	{
		Debug.LogError($"[OneKeyCompletionMultiView] {_1}");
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

	public OneKeyCompletionMultiView SetBelongTask(UITask _1)
	{
		m_belongTask = _1;
		return this;
	}

	public static Dictionary<int, int> PickUniversalMaterials(Dictionary<int, int> _1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (_1.IsNullOrEmpty())
		{
			return dictionary;
		}
		foreach (KeyValuePair<int, int> item in _1)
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

	public static Dictionary<int, int> PickNotEnoughItems(List<ItemInfo> _1)
	{
		Dictionary<int, int> notEnoughItemDict = new Dictionary<int, int>(_1.Count);
		_1.ForEach((ItemInfo itemInfo) =>
		{
			int num = GameStaticVar.gamePlayer._0024nOd(itemInfo.ItemType, itemInfo.ItemId);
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

	public static int CalculateNeedUniversalMaterialCount(Dictionary<int, int> _1, int _1)
	{
		if (_1.IsNullOrEmpty() || _1 <= 0)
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
					ItemInfo itemInfo = configDataExchangeStoreItemInfo.NeedItems.Find((ItemInfo itemInfo2) => itemInfo2.ItemId == _1);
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

	public OneKeyCompletionMultiView Refresh(List<ItemInfo> _1, bool _1 = true)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_OmnipotentExchangeStore, _1: false))
		{
			Log("Hide: GameFunctionType_OmnipotentExchangeStore not open!");
			Hide();
			return this;
		}
		m_rawItemInfos = _1;
		Dictionary<int, int> dictionary = PickNotEnoughItems(m_rawItemInfos);
		if (dictionary.IsNullOrEmpty())
		{
			Log("OnConfirmClick: all items enough, no need to exchange!");
			Hide();
			return this;
		}
		m_universalMatDict = PickUniversalMaterials(dictionary);
		if (m_universalMatDict.IsNullOrEmpty())
		{
			Log("Hide: Not need universal material");
			Hide();
			return this;
		}
		ShowUniversalMaterials();
		if (_1)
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
			bool  = false;
			OneKeyCompletionMultiItemCtrl oneKeyCompletionMultiItemCtrl = m_itemPool.Allocate(out );
			if ()
			{
				oneKeyCompletionMultiItemCtrl.SetBtnItemClickListener(OnItemClick);
			}
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.Key);
			if (configDataItemInfo != null)
			{
				int num2 = PlayerContext.GamePlayer._0024nOd(configDataItemInfo.ItemType, item.Key);
				oneKeyCompletionMultiItemCtrl.Show(item.Key, configDataItemInfo.ItemType, item.Value, num2);
			}
			num++;
		}
		bool flag = CheckAllMaterialsEnough();
		gameObject.SetActiveSafely(_1: true);
		UpdateConfirmButton(flag);
	}

	private bool CheckAllMaterialsEnough()
	{
		foreach (KeyValuePair<int, int> item in m_universalMatDict)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.Key);
			if (configDataItemInfo != null && PlayerContext.GamePlayer._0024nOd(configDataItemInfo.ItemType, item.Key) < item.Value)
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
			if (configDataItemInfo != null && PlayerContext.GamePlayer._0024nOd(configDataItemInfo.ItemType, item.Key) < item.Value)
			{
				return new KeyValuePair<int, int>(item.Key, item.Value);
			}
		}
		return null;
	}

	private void UpdateConfirmButton(bool _1)
	{
		if ((bool)m_btnStateCtrl)
		{
			m_btnStateCtrl.SetToUIStateExtra(_1 ? "Normal" : "Gray");
		}
	}

	private void OnItemClick(OneKeyCompletionMultiItemCtrl _1)
	{
		if (_1.NeedItemId == 0 || _1.NeedItemCount == 0 || _1.NeedItemType == ItemType.ItemType_Unknow)
		{
			LogWarning("OnItemClick: invalid");
			return;
		}
		int num = PlayerContext.GamePlayer._0024nOd(_1.NeedItemType, _1.NeedItemId);
		Log($"OnItemClick: {num} / {_1.NeedItemCount}");
		if (num < _1.NeedItemCount)
		{
			UIIntent uIIntent = ((m_belongTask != null) ? m_belongTask.CurrentIntent : null);
			ItemGetApproachUITask.StartUITask(_1.NeedItemType, _1.NeedItemId, uIIntent, _1.NeedItemCount);
		}
		else
		{
			CommonItemIconUIController.ShowDefaultItemClickDesc(_1.NeedItemType, _1.NeedItemId, _1.IconGameObject);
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
					PlayerContext.GamePlayer._0024nOd(configDataItemInfo.ItemType, firstNotEnoughMaterial.Value.Key);
					UIIntent uIIntent = ((m_belongTask != null) ? m_belongTask.CurrentIntent : null);
					ItemGetApproachUITask.StartUITask(configDataItemInfo.ItemType, firstNotEnoughMaterial.Value.Key, uIIntent, firstNotEnoughMaterial.Value.Value);
				}
			}
			return;
		}
		Dictionary<int, int> dictionary = PickNotEnoughItems(m_rawItemInfos);
		if (dictionary.IsNullOrEmpty())
		{
			Log("OnConfirmClick: all items enough, no need to exchange!");
			return;
		}
		Dictionary<int, int> dictionary2 = CalculateStoreItemDict(dictionary);
		if (dictionary2.IsNullOrEmpty())
		{
			LogWarning("OnConfirmClick: storeItemDict is empty!");
		}
		else
		{
			RequestOneKeyCompletion(dictionary2);
		}
	}

	private Dictionary<int, int> CalculateStoreItemDict(Dictionary<int, int> _1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<int, int> item in _1)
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

	private int ConvertItemCfgCountToStoreItemCfgCount(int _1, ConfigDataExchangeStoreItemInfo _1)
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

	protected void RequestOneKeyCompletion(Dictionary<int, int> _1)
	{
		if (_1.IsNullOrEmpty())
		{
			LogWarning("RequestOneKeyCompletion: storeItemDict IsNullOrEmpty!");
			return;
		}
		StoreId storeId = StoreId.StoreId_UniversalMaterialStore;
		if (!PlayerContext.GamePlayer._0024dnD((int)storeId, _1, out var _, out var _, out var _4))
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
				Refresh(m_rawItemInfos, _1: false);
				Singleton<EventManager>.Instance._0024RNb(EventID.Bag_ItemChange);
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
		gameObject.SetActiveSafely(_1: false);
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
		Refresh(m_rawItemInfos, _1: false);
	}
}
