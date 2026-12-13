using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.WorldMap;
using BlackJack.UtilityTools;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.Utility;

public static class UIUtility
{
	public static Color32 ColorYellow = new Color32(236, 103, 62, byte.MaxValue);

	private static List<ItemInfo> m_tempItemInfoList = new List<ItemInfo>();

	private static List<int> m_tempIntList = new List<int>();

	private static List<BagItem> m_tempBagItemList = new List<BagItem>();

	public static int m_xOffset = 120;

	public static bool m_offsetInit = false;

	private static readonly string no_breaking_space = "\u00a0";

	private static Vector3[] m_corners = new Vector3[4];

	public static void SetLayerProperty(SceneLayerBase _1, int _1)
	{
		_1.SetLayerPriority(_1);
	}

	public static void SetUIStateOpen(CommonUIStateController _1, string _1, Action _1 = null, bool _1 = false, bool _1 = true)
	{
		SetUIStateOpen(_1, _1, _1, null, _1);
	}

	public static void SetUIStateClose(CommonUIStateController _1, string _1, Action _1 = null, bool _1 = false, bool _1 = true)
	{
		SetUIStateClose(_1, _1, _1, null, _1);
	}

	public static void SetUIStateOpen(CommonUIStateController _1, string _1, Action _1 = null, Action<bool> _1 = null, bool _1 = true)
	{
		if (_1 == null || string.IsNullOrEmpty(_1))
		{
			return;
		}
		if (_1 != null)
		{
			_1(obj: false);
		}
		_1.gameObject.SetActive(value: true);
		_1.SetToUIStateExtra(_1, _1: false, _1, delegate
		{
			if (_1 != null)
			{
				_1(obj: true);
			}
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public static void SetUIStateClose(CommonUIStateController _1, string _1, Action _1 = null, Action<bool> _1 = null, bool _1 = true)
	{
		if (_1 == null || string.IsNullOrEmpty(_1) || !_1.gameObject.activeSelf)
		{
			return;
		}
		if (_1 != null)
		{
			_1(obj: false);
		}
		_1.SetToUIStateExtra(_1, _1: false, _1, delegate
		{
			MonoBehaviour monoBehaviour = null;
			if (_1 != null && _1.transform.parent != null)
			{
				monoBehaviour = _1.transform.parent.GetComponentInParent<MonoBehaviour>();
			}
			if (monoBehaviour != null)
			{
				monoBehaviour.StartCoroutine(Co_UIStateCloseFinished(_1, _1, _1));
			}
			else
			{
				_1.gameObject.SetActive(value: false);
				if (_1 != null)
				{
					_1(obj: true);
				}
				if (_1 != null)
				{
					_1();
				}
			}
		});
	}

	private static IEnumerator<object> Co_UIStateCloseFinished(CommonUIStateController _1, Action _1, Action<bool> _1)
	{
		_1.gameObject.SetActive(value: false);
		yield return null;
		_1?.Invoke(obj: true);
		_1?.Invoke();
	}

	public static void SetUIStatePlay(CommonUIStateController _1, string _1, Action _1 = null, bool _1 = false, bool _1 = true)
	{
		if (_1 == null || string.IsNullOrEmpty(_1) || !_1.gameObject.activeSelf)
		{
			return;
		}
		if (_1)
		{
			LockUITask.ShowLockUI(LockUIType.GameLock);
		}
		_1.SetToUIStateExtra(_1, _1: false, _1, delegate
		{
			if (_1)
			{
				LockUITask.HideLockUI();
			}
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public static void UpdateTargetGoPosByReferenceGo(GameObject _1, GameObject _1, RectTransform _1, Camera _1)
	{
		if (_1 == null || _1 == null || _1 == null || _1 == null)
		{
			Debug.LogError("UpdateTargetGoPosByReferenceGo :: null parameter passed in.");
			return;
		}
		RectTransform rectTransform = _1.transform as RectTransform;
		RectTransform rectTransform2 = _1.transform as RectTransform;
		Vector3 vector = _1.WorldToScreenPoint(rectTransform.position);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(_1, vector, _1, out var localPoint);
		rectTransform2.anchoredPosition = new Vector2(localPoint.x, rectTransform2.anchoredPosition.y);
		LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform2);
		float num = rectTransform.rect.width / 2f + rectTransform2.rect.width / 2f;
		if (rectTransform.position.x > 0f)
		{
			num = 0f - num;
		}
		rectTransform2.anchoredPosition += new Vector2(num, 0f);
	}

	public static Vector2 WorldToLocalPosition(Vector3 _1, Camera _1, RectTransform _1, Camera _1)
	{
		return ScreenToLocalPosition(_1.WorldToScreenPoint(_1), _1, _1);
	}

	public static Vector2 ScreenToLocalPosition(Vector2 _1, RectTransform _1, Camera _1)
	{
		Vector2 localPoint = Vector2.zero;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(_1, _1, _1, out localPoint);
		return localPoint;
	}

	public static void SetGameObjectChildrenActive(GameObject _1, int _1)
	{
		if (!(_1 == null))
		{
			int childCount = _1.transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				_1.transform.GetChild(i).gameObject.SetActiveSafely(i < _1);
			}
		}
	}

	public static void SetSpriteSafely(this Image _1, string _1)
	{
		if (_1 != null)
		{
			_1.sprite = AssetUtility.GetAsset<Sprite>(_1);
		}
	}

	public static void SetImageGray(GameObject _1)
	{
		if (!(_1 == null))
		{
			Image[] componentsInChildren = _1.GetComponentsInChildren<Image>();
			Material asset = AssetUtility.GetAsset<Material>("Assets/GameProject/RuntimeAssets/UI/Material/GrayUIMaterial.mat");
			Image[] array = componentsInChildren;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].material = asset;
			}
		}
	}

	public static void SetImageDefault(GameObject _1)
	{
		if (!(_1 == null))
		{
			Image[] componentsInChildren = _1.GetComponentsInChildren<Image>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].material = null;
			}
		}
	}

	public static void SetImageMat(GameObject _1, string _1)
	{
		if (!(_1 == null))
		{
			Image[] componentsInChildren = _1.GetComponentsInChildren<Image>();
			Material asset = AssetUtility.GetAsset<Material>(_1);
			Image[] array = componentsInChildren;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].material = asset;
			}
		}
	}

	public static void SetTextGray(GameObject _1)
	{
		if (!(_1 == null))
		{
			Text[] componentsInChildren = _1.GetComponentsInChildren<Text>();
			Material asset = AssetUtility.GetAsset<Material>("Assets/GameProject/RuntimeAssets/UI/Material/GrayUIMaterial.mat");
			Text[] array = componentsInChildren;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].material = asset;
			}
		}
	}

	public static void SetWeakComp(GameObject _1)
	{
		if (!(_1 == null))
		{
			ColorWeaknessComp[] componentsInChildren = _1.GetComponentsInChildren<ColorWeaknessComp>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].ChangeSprite();
			}
		}
	}

	public static void SetTextDefault(GameObject _1)
	{
		if (!(_1 == null))
		{
			Text[] componentsInChildren = _1.GetComponentsInChildren<Text>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].material = null;
			}
		}
	}

	public static T FindChildComponent<T>(GameObject _1, string _1, bool _1 = true) where T : Component
	{
		if (_1 == null)
		{
			return null;
		}
		Transform transform = _1.transform.Find(_1);
		if (transform == null)
		{
			if (_1)
			{
				Debug.LogError("go name " + _1.name + "  find " + _1 + " not found.");
			}
			return null;
		}
		T component = transform.GetComponent<T>();
		if (component == null)
		{
			if (_1)
			{
				Debug.LogError(typeof(T).Name + " componnent not found.");
			}
			return null;
		}
		return component;
	}

	public static GameObject FindChildGameObject(GameObject _1, string _1, bool _1 = true)
	{
		if (_1 == null)
		{
			return null;
		}
		Transform transform = _1.transform.Find(_1);
		if (transform == null)
		{
			if (_1)
			{
				Debug.LogError(_1 + " not found.");
			}
			return null;
		}
		return transform.gameObject;
	}

	public static string AddColorTag(string _1, Color _1)
	{
		return $"<color=#{ColorUtility.ToHtmlStringRGBA(_1)}>{_1}</color>";
	}

	public static string AddColorTag(string _1, Color32 _1)
	{
		Color color = _1;
		return $"<color=#{ColorUtility.ToHtmlStringRGBA(color)}>{_1}</color>";
	}

	public static string AddColorTag(string _1, string _1 = "#F43028")
	{
		return $"<color={_1}>{_1}</color>";
	}

	public static string GetNumberStr(int _1, int _1, string _1 = "#F43028")
	{
		if (_1 > _1)
		{
			return $"<color={_1}>{_1}</color>/{_1}";
		}
		return $"{_1}/{_1}";
	}

	public static void SetNumberTextColor(Text _1, int _1, int _1, string _1 = "#F43028")
	{
		if (_1 == null)
		{
			Debug.Log("in SetNumberTextColor, txt is error !");
			return;
		}
		string numberStr = GetNumberStr(_1, _1, _1);
		_1.text = numberStr;
		_1.supportRichText = true;
	}

	public static void SetCurrecncyCost(Text _1, long _1, CurrencyType _1, Color32 _1, Color32 _1)
	{
		if (!(_1 == null) && GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			if (_1 == Color.clear)
			{
				_1 = Color.white;
			}
			if (_1 == Color.clear)
			{
				_1 = ColorYellow;
			}
			projectUPlayerContext.GamePlayer._0024BeD(_1);
			if (!GameStaticVar.gamePlayer._0024reD(_1, _1))
			{
				_1.text = AddColorTag(_1.ToString(), _1);
			}
			else
			{
				_1.text = AddColorTag(_1.ToString(), _1);
			}
		}
	}

	public static bool IsCurrencyEnough(CurrencyType _1, long _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return true;
		}
		return projectUPlayerContext.GamePlayer._0024reD(_1, _1);
	}

	public static long GetCurrencyLeft(CurrencyType _1, long _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return 0L;
		}
		return projectUPlayerContext.GamePlayer._0024BeD(_1) - _1;
	}

	public static string GetUIStateCurrentStateName(CommonUIStateController _1)
	{
		if (_1 == null)
		{
			return string.Empty;
		}
		UIStateDesc currentUIState = _1.GetCurrentUIState();
		if (currentUIState != null)
		{
			return currentUIState.StateName;
		}
		return string.Empty;
	}

	public static UITaskBase FindUITaskWithType(Type _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return UIManager.Instance.FindUITaskWithName(_1.Name);
	}

	public static T FindUITaskWithType<T>() where T : class
	{
		return FindUITaskWithType(typeof(T)) as T;
	}

	public static bool IsActiveWithType<T>() where T : class
	{
		if (FindUITaskWithType<T>() is UITaskBase { State: Task.TaskState.Running })
		{
			return true;
		}
		return false;
	}

	public static bool CheckFunctionOpen(GameObject _1)
	{
		if (_1 == null)
		{
			return true;
		}
		FunctionOpenCompoment component = _1.GetComponent<FunctionOpenCompoment>();
		if (component == null)
		{
			return true;
		}
		return CheckFunctionOpen(component.functionType);
	}

	public static void SetNormalizeOfScrollIndex(ScrollRect _1, int _1, int _1)
	{
		if (!(_1 == null))
		{
			int index = ((!_1.horizontal) ? 1 : 0);
			LayoutRebuilder.ForceRebuildLayoutImmediate(_1.content);
			Vector2 size = _1.content.rect.size;
			Vector2 size2 = _1.viewport.rect.size;
			Vector2 normalizedPosition = _1.normalizedPosition;
			normalizedPosition.set_Item(index, Mathf.Clamp01((float)_1 / (float)_1 * size.get_Item(index) / (size.get_Item(index) - size2.get_Item(index))));
			if (!_1.horizontal)
			{
				normalizedPosition.set_Item(index, 1f - normalizedPosition.get_Item(index));
			}
			_1.normalizedPosition = normalizedPosition;
		}
	}

	public static void RefreshItemCtrlByDropGroup(CommonItemIconUIController _1, int _1, bool _1, Action<CommonItemIconUIController, ItemInfo> _1 = null)
	{
		if (!(_1 == null))
		{
			m_tempItemInfoList.Clear();
			AddItemInfoToListByDropGroup(_1, m_tempItemInfoList);
			if (m_tempItemInfoList.Count > 0)
			{
				ItemInfo itemInfo = m_tempItemInfoList.get_Item(0);
				_1.SetItemInfo(itemInfo, _1 && itemInfo.Count > 0);
				_1?.Invoke(_1, itemInfo);
			}
			m_tempItemInfoList.Clear();
		}
	}

	public static void RefreshItemCtrlListByDropGroup(List<CommonItemIconUIController> _1, int _1, bool _1 = false, Comparison<ItemInfo> _1 = null, int _1 = 0, Action<CommonItemIconUIController, ItemInfo> _1 = null)
	{
		m_tempIntList.Add(_1);
		RefreshItemCtrlListByDropGroupList(_1, m_tempIntList, _1, _1, _1, _1);
		m_tempIntList.Clear();
	}

	public static void RefreshItemCtrlListByDropGroupList(List<CommonItemIconUIController> _1, List<int> _1, bool _1 = false, Comparison<ItemInfo> _1 = null, int _1 = 0, Action<CommonItemIconUIController, ItemInfo> _1 = null)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			AddItemInfoToListByDropGroup(_1.get_Item(i), m_tempItemInfoList);
		}
		if (_1 != null)
		{
			m_tempItemInfoList.Sort(_1);
		}
		else
		{
			m_tempItemInfoList.Sort(OnBagItemSort);
		}
		RefreshItemCtrlList(_1, m_tempItemInfoList, _1, _1, _1);
		m_tempItemInfoList.Clear();
	}

	public static void RefreshItemCtrlList(List<CommonItemIconUIController> _1, List<ItemInfo> _1, bool _1 = false, int _1 = 0, Action<CommonItemIconUIController, ItemInfo> _1 = null)
	{
		for (int i = _1; i < _1.Count; i++)
		{
			if (i < _1.Count)
			{
				ItemInfo itemInfo = _1.get_Item(i);
				CommonItemIconUIController commonItemIconUIController = _1.get_Item(i);
				commonItemIconUIController.SetItemInfo(itemInfo, _1 && itemInfo.Count > 0);
				commonItemIconUIController.SetActiveSafely(_1: true);
				_1?.Invoke(commonItemIconUIController, itemInfo);
			}
			else
			{
				_1.get_Item(i).SetActiveSafely(_1: false);
			}
		}
	}

	public static void RefreshItemPoolByDropGroup(GameObjectPool _1, int _1, bool _1 = false, Comparison<ItemInfo> _1 = null, bool _1 = true, Action<CommonItemIconUIController, ItemInfo> _1 = null)
	{
		m_tempIntList.Add(_1);
		RefreshItemPoolByDropGroupList(_1, m_tempIntList, _1, _1, _1, _1);
		m_tempIntList.Clear();
	}

	public static void RefreshItemPoolByDropGroupList(GameObjectPool _1, List<int> _1, bool _1 = false, Comparison<ItemInfo> _1 = null, bool _1 = true, Action<CommonItemIconUIController, ItemInfo> _1 = null)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			AddItemInfoToListByDropGroup(_1.get_Item(i), m_tempItemInfoList);
		}
		if (_1 != null)
		{
			m_tempItemInfoList.Sort(_1);
		}
		else
		{
			m_tempItemInfoList.Sort(OnBagItemSort);
		}
		RefreshItemPool(_1, m_tempItemInfoList, _1, _1, _1);
		m_tempItemInfoList.Clear();
	}

	public static void RefreshItemPool(GameObjectPool _1, List<ItemInfo> _1, bool _1 = false, bool _1 = true, Action<CommonItemIconUIController, ItemInfo> _1 = null, GameObject _1 = null)
	{
		if (_1)
		{
			_1.ReleaseAll();
		}
		for (int i = 0; i < _1.Count; i++)
		{
			ItemInfo itemInfo = _1.get_Item(i);
			CommonItemIconUIController commonItemIconUIController = _1.FetchComponent<CommonItemIconUIController>(_1);
			commonItemIconUIController.SetItemInfo(itemInfo, _1 && itemInfo.Count > 0);
			_1?.Invoke(commonItemIconUIController, itemInfo);
		}
	}

	public static void AddItemInfoToListByDropGroup(int _1, List<ItemInfo> _1)
	{
		ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(_1);
		if (configDataDropGroupInfo == null)
		{
			return;
		}
		if (configDataDropGroupInfo.ShowItems == null || configDataDropGroupInfo.ShowItems.Count == 0)
		{
			foreach (int randomDropId in configDataDropGroupInfo.RandomDropIds)
			{
				ConfigDataRandomDropRewardInfo configDataRandomDropRewardInfo = ConfigDataLoader.Instance.GetConfigDataRandomDropRewardInfo(randomDropId);
				if (configDataRandomDropRewardInfo != null && configDataRandomDropRewardInfo.ShowItems != null)
				{
					AddRangeItemInfoToList(configDataRandomDropRewardInfo.ShowItems, _1);
				}
			}
			{
				foreach (int constantDropId in configDataDropGroupInfo.ConstantDropIds)
				{
					ConfigDataDropRewardInfo configDataDropRewardInfo = ConfigDataLoader.Instance.GetConfigDataDropRewardInfo(constantDropId);
					if (configDataDropRewardInfo != null && configDataDropRewardInfo.DropRewards != null)
					{
						AddRangeItemInfoToList(configDataDropRewardInfo.DropRewards, _1);
					}
				}
				return;
			}
		}
		if (configDataDropGroupInfo.ShowItems != null)
		{
			AddRangeItemInfoToList(configDataDropGroupInfo.ShowItems, _1);
		}
	}

	public static int OnBagItemSort(ItemInfo _1, ItemInfo _1)
	{
		return OnBagItemSort(_1.ItemId, _1.ItemType, _1.ItemId, _1.ItemType);
	}

	public static int OnBagItemSort(BagItem _1, BagItem _1)
	{
		return OnBagItemSort(_1.m_itemId, _1.m_type, _1.m_itemId, _1.m_type);
	}

	public static int OnBagItemSort(int _1, ItemType _1, int _1, ItemType _1)
	{
		int num = 0;
		num = GetItemSortValue(_1, _1).CompareTo(GetItemSortValue(_1, _1));
		if (num == 0)
		{
			num = GetItemRarity(_1, _1).CompareTo(GetItemRarity(_1, _1));
			if (num == 0)
			{
				num = _1.CompareTo(_1);
			}
		}
		return num;
	}

	private static void AddRangeItemInfoToList(List<ItemInfo> _1, List<ItemInfo> _1)
	{
		if (_1 != null)
		{
			for (int i = 0; i < _1.Count; i++)
			{
				AddItemInfoToList(_1.get_Item(i), _1);
			}
		}
	}

	public static void AddBagItemList(IEnumerable<BagItem> _1, List<BagItem> _1)
	{
		foreach (BagItem item in _1)
		{
			BagItem bagItem = null;
			for (int i = 0; i < _1.Count; i++)
			{
				if (_1.get_Item(i).m_itemId == item.m_itemId && _1.get_Item(i).m_type == item.m_type)
				{
					bagItem = _1.get_Item(i);
					break;
				}
			}
			if (bagItem != null)
			{
				if (m_tempBagItemList.Contains(bagItem))
				{
					_1.Remove(bagItem);
					bagItem = new BagItem(bagItem);
					_1.Add(bagItem);
				}
				bagItem.m_count += item.m_count;
			}
			else
			{
				_1.Add(item);
				m_tempBagItemList.Add(item);
			}
		}
		m_tempBagItemList.Clear();
	}

	private static void AddItemInfoToList(ItemInfo _1, List<ItemInfo> _1)
	{
		ItemInfo itemInfo = null;
		int index = -1;
		for (int i = 0; i < _1.Count; i++)
		{
			ItemInfo itemInfo2 = _1.get_Item(i);
			if (itemInfo2.ItemId == _1.ItemId && itemInfo2.ItemType == _1.ItemType)
			{
				itemInfo = itemInfo2;
				index = i;
				break;
			}
		}
		if (itemInfo == null)
		{
			_1.Add(_1);
		}
		else if (itemInfo.Count > 0 && _1.Count > 0)
		{
			ItemInfo itemInfo3 = new ItemInfo();
			itemInfo3.ItemType = _1.ItemType;
			itemInfo3.ItemId = _1.ItemId;
			itemInfo3.Count = itemInfo.Count + _1.Count;
			_1.set_Item(index, itemInfo3);
		}
		else if ((itemInfo.Count != -1 || _1.Count != -1) && itemInfo.Count != 0)
		{
			if (_1.Count == 0)
			{
				_1.set_Item(index, _1);
				return;
			}
			ItemInfo itemInfo4 = new ItemInfo();
			itemInfo4.ItemType = _1.ItemType;
			itemInfo4.ItemId = _1.ItemId;
			itemInfo4.Count = 0;
			_1.set_Item(index, itemInfo4);
		}
	}

	public static string GetChildGameObjectPath(GameObject _1, GameObject _1)
	{
		string text = _1.name;
		Transform transform = _1.transform;
		while (transform.parent != null)
		{
			text = transform.parent.gameObject.name + "/" + text;
			transform = transform.parent;
			if (transform == _1)
			{
				break;
			}
		}
		return text;
	}

	public static bool CheckFunctionOpen(GameFunctionType _1, bool _1 = true)
	{
		if (_1 == GameFunctionType.GameFunctionType_Appoint)
		{
			return false;
		}
		if (GameManager.Instance == null || GameManager.Instance.PlayerContext == null)
		{
			return true;
		}
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			int _2 = 0;
			bool flag = projectUPlayerContext.GamePlayer._0024lpD(_1, out _2);
			if (!flag & _1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(_1);
			}
			return flag;
		}
		return true;
	}

	public static bool CheckFunctionGMTClose(ClientFuncEntry _1, bool _1 = true)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return true;
		}
		bool flag = projectUPlayerContext.GamePlayer._0024jqd(_1);
		if (_1 & flag)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_TempBlockFunctionTip));
		}
		return flag;
	}

	public static bool CheckFunctionGMTClose(LockedGameFunction _1, int _1, bool _1 = true, string _1 = null)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return true;
		}
		bool flag = projectUPlayerContext.GamePlayer._0024lsd(_1, _1, _1);
		if (_1 & flag)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_TempBlockFunctionTip));
		}
		return flag;
	}

	public static bool CheckFunOtherCond(GameFunctionType _1, int _1 = 0)
	{
		switch (_1)
		{
		case GameFunctionType.GameFunctionType_OperationalActivity:
			return OperateActivityUIUtil.HasAnyActivity();
		case GameFunctionType.GameFunctionType_BackFlowActivity:
		{
			LBBackFlowOperationalActivityBase backFlowActivityBase2 = OperateBackFlowUtil.GetBackFlowActivityBase();
			if (backFlowActivityBase2 == null)
			{
				return false;
			}
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo2 = backFlowActivityBase2._0024ECe();
			if (configDataOperationalActivityInfo2 == null || configDataOperationalActivityInfo2.OperationalActivityParms.Count == 0)
			{
				return false;
			}
			return configDataOperationalActivityInfo2.OperationalActivityParms.get_Item(0).P3 == 0;
		}
		case GameFunctionType.GameFunctionType_LongTimeBackFlowActivity:
		{
			LBBackFlowOperationalActivityBase backFlowActivityBase = OperateBackFlowUtil.GetBackFlowActivityBase();
			if (backFlowActivityBase == null)
			{
				return false;
			}
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = backFlowActivityBase._0024ECe();
			if (configDataOperationalActivityInfo == null || configDataOperationalActivityInfo.OperationalActivityParms.Count == 0)
			{
				return false;
			}
			return configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P3 == 1;
		}
		case GameFunctionType.GameFunctionType_SevenActivity:
			return !GameStaticVar.gamePlayer._0024YsD();
		case GameFunctionType.GameFunctionType_NoviceLevelMission:
			return FreshLevelActivityUITask.IsFreshLevelActivityOpen4Worldmap();
		case GameFunctionType.GameFunctionType_Chasm:
			return ChasmUIUtil.GetChasm() != null;
		case GameFunctionType.GameFunctionType_OldRegionBattle:
			return OldRegionUtils.IsShowRegion();
		case GameFunctionType.GameFunctionType_BattlePass:
			return BattlePassUtil.IsBattlePassOpen();
		case GameFunctionType.GameFunctionType_BossChallengeBattle:
		{
			bool _2 = false;
			DateTime _3 = DateTime.MaxValue;
			XianJianChallengeUtils.GetBossChallegneOpen(ref _2, ref _3);
			return _2;
		}
		case GameFunctionType.GameFunctionType_CatDiceTable:
			return RotaryTableUtils.CanEnterDice();
		case GameFunctionType.GameFunctionType_BaoQingTian:
			return BaoQTUtilty.IsActivityOpen();
		case GameFunctionType.GameFunctionType_MidAutumn:
			return MidAutumnActivityUtils.IsActivityOpen(_1: false);
		case GameFunctionType.GameFunctionType_BossChallengeExBattle:
			return NewBossChallengeUtils.IsNewBossChallengeOpen(_1: false);
		case GameFunctionType.GameFunctionType_WebActivityJump:
			return OperateActivityUIUtil.GetActivityInfo(_1) != null;
		case GameFunctionType.GameFunctionType_GreenSnake:
			return !GreenSnakeUtils.IsActivityEnd();
		case GameFunctionType.GameFunctionType_TianDiZhanJi:
			return TianDiZhanJiUtils.IsActivityOpen();
		case GameFunctionType.GameFunctionType_QuShuiLiuShang:
			return QuShuiLiuShangUIHelper.IsActivityOpen(_1: false);
		case GameFunctionType.GameFunctionType_DunHuang:
			return DunHuangHelper.IsActivityOpen();
		case GameFunctionType.GameFunctionType_FuYunZhaoLu:
			return GaoHuangJunUtils.IsActivityOpen();
		case GameFunctionType.GameFunctionType_ShenQueGift:
			return NewPlayerGiftUITask.NeedShowForCurrentUser();
		case GameFunctionType.GameFunctionType_WorldMapFortuitous:
		case GameFunctionType.GameFunctionType_CliqueChallenge:
			return !OldWorldClassicUtil.OldWorldClassicOpen;
		default:
			return true;
		}
	}

	public static bool CanShowAchievement(BattleType _1, bool _1)
	{
		switch (_1)
		{
		case BattleType.BattleType_Rift:
		case BattleType.BattleType_UnrealSea:
		case BattleType.BattleType_OldRegion:
		case BattleType.BattleType_CliqueChallengeNormal:
		case BattleType.BattleType_CliqueChallengeChallenge:
		case BattleType.BattleType_PreviewLevel:
		case BattleType.BattleType_RiftReview:
		case BattleType.BattleType_FaBaoChallenge:
		case BattleType.BattleType_EightDiagram:
		case BattleType.BattleType_SixXuanXu:
			return true;
		case BattleType.BattleType_GuildBattlePveMonster:
		case BattleType.BattleType_GuildBattlePveHero:
			return !_1;
		case BattleType.BattleType_SouShenBoss:
			return true;
		case BattleType.BattleType_Crossword:
			return true;
		case BattleType.BattleType_AbysslChallengeNewHard:
			return true;
		case BattleType.BattleType_GDTribulation:
			return true;
		case BattleType.BattleType_WuDaoCup:
			return true;
		default:
			return false;
		}
	}

	public static string GetAskRaraImg(Rarity _1)
	{
		return _1 switch
		{
			Rarity.Rarity_N => "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/N.png@N", 
			Rarity.Rarity_R => "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/R.png@R", 
			Rarity.Rarity_SR => "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/SR.png@SR", 
			Rarity.Rarity_SSR => "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/SSR.png@SSR", 
			_ => "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/SR.png@SR", 
		};
	}

	public static void SetRareImg(Image _1, Rarity _1, int _1 = 0)
	{
		CommonUIStateController commonUIStateController = null;
		if (_1 > 0)
		{
			commonUIStateController = _1.GetComponent<CommonUIStateController>();
			if (commonUIStateController != null)
			{
				commonUIStateController.SetToUIStateExtra("Normal");
			}
		}
		string text;
		switch (_1)
		{
		case Rarity.Rarity_N:
			text = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_N.png@Font_N";
			break;
		case Rarity.Rarity_R:
			text = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_R.png@Font_R";
			break;
		case Rarity.Rarity_SR:
			text = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_SR.png@Font_SR";
			break;
		case Rarity.Rarity_SSR:
		{
			bool flag = CharacterUtil.IsURLCollectionChr(_1);
			text = (flag ? "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_ULR.png@Font_ULR" : "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_SSR.png@Font_SSR");
			if (commonUIStateController != null)
			{
				commonUIStateController.SetToUIStateExtra(flag ? "ULR" : "Normal");
			}
			break;
		}
		default:
			text = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_SR.png@Font_SR";
			break;
		}
		_1.sprite = AssetUtility.GetSprite(text);
	}

	public static void SetCharacterRareBg(Image _1, Rarity _1, int _1 = 0)
	{
		_1.sprite = AssetUtility.GetSprite(_1 switch
		{
			Rarity.Rarity_N => "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_HeroN.png@Frame_HeroN", 
			Rarity.Rarity_R => "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_HeroR.png@Frame_HeroR", 
			Rarity.Rarity_SR => "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_HeroSR.png@Frame_HeroSR", 
			Rarity.Rarity_SSR => CharacterUtil.IsURLCollectionChr(_1) ? "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_HeroULR.png@Frame_HeroULR" : "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_HeroSSR.png@Frame_HeroSSR", 
			_ => "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_HeroSR.png@Frame_HeroSR", 
		});
	}

	public static string RarityName(Rarity _1)
	{
		return ConfigDataUtils._0024kGb(ConfigDataLoader.Instance.GetConfigDataRarityInfo((int)_1).NameStrKey);
	}

	public static string GetRarityStateName(Rarity _1, int _1 = 0)
	{
		switch (_1)
		{
		case Rarity.Rarity_R:
			return "R";
		case Rarity.Rarity_SR:
			return "SR";
		case Rarity.Rarity_SSR:
			if (!CharacterUtil.IsURLCollectionChr(_1))
			{
				return "SSR";
			}
			return "LLR";
		default:
			return "N";
		}
	}

	public static ConfigDataCharacterShowInfo GetCharacterShowInfo(int _1, int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1)?.GetCharacterShowInfo(_1);
	}

	public static ConfigDataCharacterShowInfo GetCharacterShowInfoByHeadIcon(long _1, long _1 = 0L)
	{
		long num = ((_1 <= 0) ? _1 : _1);
		int num2 = HeadIconTools.GetHeadPortrait(num);
		int charSkin = HeadIconTools.GetCharSkin(num);
		if (charSkin != 0)
		{
			return ConfigDataLoader.Instance.GetCharacterShowInfoByHeadSkinId(charSkin);
		}
		ConfigDataCustomizedHeadInfo configDataCustomizedHeadInfo = ConfigDataLoader.Instance.GetConfigDataCustomizedHeadInfo(num2);
		if (configDataCustomizedHeadInfo != null && configDataCustomizedHeadInfo.HeadType == HeadIconType.HeadIconType_Customized)
		{
			num2 = 100100000;
		}
		return GetCharacterShowInfo(num2, 0);
	}

	public static string GetPlayerHeadIconImageName(int _1, int _1 = 0)
	{
		ConfigDataCharacterShowInfo characterShowInfo = GetCharacterShowInfo(_1, _1);
		if (characterShowInfo != null)
		{
			return characterShowInfo.Head;
		}
		return string.Empty;
	}

	public static string GetHeadIconNameByHeadIcon(long _1, long _1 = 0L)
	{
		ConfigDataCharacterShowInfo characterShowInfoByHeadIcon = GetCharacterShowInfoByHeadIcon(_1, _1);
		if (characterShowInfoByHeadIcon == null)
		{
			return string.Empty;
		}
		return characterShowInfoByHeadIcon.Head;
	}

	public static string GetPlayerSmallHeadIconImageName(int _1, int _1 = 0)
	{
		ConfigDataCustomizedHeadInfo configDataCustomizedHeadInfo = ConfigDataLoader.Instance.GetConfigDataCustomizedHeadInfo(_1);
		if (configDataCustomizedHeadInfo != null && configDataCustomizedHeadInfo.HeadType == HeadIconType.HeadIconType_Customized)
		{
			return configDataCustomizedHeadInfo.ResourcePath;
		}
		ConfigDataCharacterShowInfo characterShowInfo = GetCharacterShowInfo(_1, _1);
		if (characterShowInfo == null)
		{
			return string.Empty;
		}
		return characterShowInfo.CircleHead;
	}

	public static string GetHeadSmallIconNameByHeadIcon(long _1)
	{
		int headPortrait = HeadIconTools.GetHeadPortrait(_1);
		ConfigDataCustomizedHeadInfo configDataCustomizedHeadInfo = ConfigDataLoader.Instance.GetConfigDataCustomizedHeadInfo(headPortrait);
		if (configDataCustomizedHeadInfo != null && configDataCustomizedHeadInfo.HeadType == HeadIconType.HeadIconType_Customized)
		{
			return configDataCustomizedHeadInfo.ResourcePath;
		}
		ConfigDataCharacterShowInfo characterShowInfoByHeadIcon = GetCharacterShowInfoByHeadIcon(_1, 0L);
		if (characterShowInfoByHeadIcon == null)
		{
			return string.Empty;
		}
		return characterShowInfoByHeadIcon.CircleHead;
	}

	public static string GetPlayerHeadFrameName(int _1)
	{
		ConfigDataHeadFrameInfo configDataHeadFrameInfo = ConfigDataLoader.Instance.GetConfigDataHeadFrameInfo(_1);
		if (configDataHeadFrameInfo != null)
		{
			return configDataHeadFrameInfo.ResourcePath;
		}
		return string.Empty;
	}

	public static string GetHeadRarityPathByHeadIcon(long _1)
	{
		int num = HeadIconTools.GetCharRarity(_1);
		if (CharacterUtil.IsURLCollectionChr(HeadIconTools.GetHeadPortrait(_1)))
		{
			num++;
		}
		ConfigDataRarityInfo configDataRarityInfo = ConfigDataLoader.Instance.GetConfigDataRarityInfo(num);
		if (configDataRarityInfo == null)
		{
			return string.Empty;
		}
		return configDataRarityInfo.HeroCircleBg;
	}

	public static string GetPlayerNameplate(int _1)
	{
		ConfigDataNameplateInfo configDataNameplateInfo = ConfigDataLoader.Instance.GetConfigDataNameplateInfo(_1);
		if (configDataNameplateInfo != null)
		{
			return configDataNameplateInfo.ResourcePath;
		}
		int num = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_DefaultNameplate);
		configDataNameplateInfo = ConfigDataLoader.Instance.GetConfigDataNameplateInfo(num);
		if (configDataNameplateInfo == null)
		{
			return string.Empty;
		}
		return configDataNameplateInfo.ResourcePath;
	}

	public static string GetPlayerBadge(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataBadgeInfo(_1)?.ResourcePath;
	}

	public static void SetCircleRarityImgByCharId(int _1, Rarity _1, Image _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1) != null)
		{
			if (CharacterUtil.IsURLCollectionChr(_1))
			{
				_1++;
			}
			ConfigDataRarityInfo configDataRarityInfo = ConfigDataLoader.Instance.GetConfigDataRarityInfo((int)_1);
			if (configDataRarityInfo != null)
			{
				_1.sprite = AssetUtility.GetSprite(configDataRarityInfo.HeroCircleBg);
			}
		}
	}

	public static void SetCircleRarityImg(int _1, Image _1)
	{
		ConfigDataRarityInfo configDataRarityInfo = ConfigDataLoader.Instance.GetConfigDataRarityInfo(_1);
		if (configDataRarityInfo != null)
		{
			_1.sprite = AssetUtility.GetSprite(configDataRarityInfo.HeroCircleBg);
		}
	}

	public static string GetSpinePathByHeadIcon(long _1, long _1)
	{
		ConfigDataCharacterShowInfo characterShowInfoByHeadIcon = GetCharacterShowInfoByHeadIcon(_1, _1);
		if (characterShowInfoByHeadIcon == null)
		{
			return string.Empty;
		}
		return characterShowInfoByHeadIcon.Spine;
	}

	public static void SetPlayerHead(UserSummary _1, Image _1, Image _1, Transform _1, bool _1 = true)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			if (_1 == null || _1.UserId == projectUPlayerContext.GamePlayer._0024PeD())
			{
				bool flag = projectUPlayerContext.GamePlayer._0024meD(PeakArenaFlag.HeadIcon);
				SetPlayerHeadIcon(projectUPlayerContext.GamePlayer._0024XdD(), _1, _1, _1, _1: false, !flag);
			}
			else
			{
				bool flag2 = _1 && !_1.Online;
				SetPlayerHeadIcon(_1, _1, _1, _1, flag2);
			}
		}
	}

	public static void SetPlayerHeadIcon(UserSummary _1, Image _1, Image _1, Transform _1, bool _1 = false)
	{
		SetPlayerHeadIcon(_1.HeadIcon, _1, _1, _1, _1, !_1._0024rib(PeakArenaFlag.HeadIcon));
	}

	public static void SetSelfPlayerHeadIcon(long _1, Image _1, Image _1, Transform _1, bool _1 = false)
	{
		bool flag = !GameStaticVar.gamePlayer._0024meD(PeakArenaFlag.HeadIcon);
		SetPlayerHeadIcon(_1, _1, _1, _1, _1, flag);
	}

	public static void SetPlayerHeadIcon(long _1, Image _1, Image _1, Transform _1, bool _1 = false, bool _1 = false)
	{
		if (_1 == null)
		{
			return;
		}
		string headRarityPathByHeadIcon = GetHeadRarityPathByHeadIcon(_1);
		if (_1 != null)
		{
			if (string.IsNullOrEmpty(headRarityPathByHeadIcon))
			{
				_1.enabled = false;
			}
			else
			{
				_1.enabled = true;
				_1.sprite = AssetUtility.GetSprite(headRarityPathByHeadIcon);
			}
		}
		_1.sprite = AssetUtility.GetSprite(GetHeadSmallIconNameByHeadIcon(_1));
		if (_1)
		{
			Material asset = AssetUtility.GetAsset<Material>("Assets/GameProject/RuntimeAssets/UI/Material/GrayUIMaterial.mat");
			if (_1 != null)
			{
				_1.material = asset;
			}
			_1.material = asset;
		}
		else
		{
			if (_1 != null)
			{
				_1.material = null;
			}
			_1.material = null;
		}
		SetPlayerHeadFrame(_1, HeadIconTools.GetHeadFrame(_1), _1 ? "Grey" : "Normal", _1);
	}

	public static GameObject SetSelfPlayerHeadFrame(Transform _1, int _1, string _1 = "Normal")
	{
		if (_1 == null)
		{
			return null;
		}
		bool flag = !GameStaticVar.gamePlayer._0024meD(PeakArenaFlag.HeadIcon);
		return SetPlayerHeadFrame(_1, _1, _1, flag);
	}

	public static GameObject SetPlayerHeadFrame(Transform _1, int _1, string _1 = "Normal", bool _1 = false)
	{
		if (_1 == null)
		{
			return null;
		}
		GameObjectUtility.DestroyChildren(_1.gameObject);
		string playerHeadFrameName = GetPlayerHeadFrameName(_1);
		ConfigDataHeadFrameInfo configDataHeadFrameInfo = ConfigDataLoader.Instance.GetConfigDataHeadFrameInfo(_1);
		if (string.IsNullOrEmpty(playerHeadFrameName))
		{
			return null;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(playerHeadFrameName);
		if (asset == null)
		{
			return null;
		}
		GameObject gameObject = GameObjectUtility.CloneGameObject(asset, _1);
		CommonUIStateController componentInChildren = gameObject.GetComponentInChildren<CommonUIStateController>();
		if (componentInChildren != null)
		{
			componentInChildren.SetToUIStateExtra(_1);
		}
		GameObject gameObject2 = GameObjectUtility.FindChildGameObject_R(gameObject, "SessionGroup");
		GameObject gameObject3 = GameObjectUtility.FindChildGameObject_R(gameObject, "TitleGroup");
		if (gameObject2 != null && gameObject3 != null && configDataHeadFrameInfo != null)
		{
			gameObject2.SetActiveSafely(_1);
			gameObject3.SetActiveSafely(_1);
		}
		return gameObject;
	}

	public static GameObject SetPlayerNameplate(Transform _1, int _1)
	{
		if (_1 == null)
		{
			return null;
		}
		GameObjectUtility.DestroyChildren(_1.gameObject);
		string playerNameplate = GetPlayerNameplate(_1);
		if (string.IsNullOrEmpty(playerNameplate))
		{
			return null;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(playerNameplate);
		if (asset == null)
		{
			return null;
		}
		return GameObjectUtility.CloneGameObject(asset, _1);
	}

	public static GameObject SetPlayerBadge(Transform _1, int _1)
	{
		if (_1 == null)
		{
			return null;
		}
		GameObjectUtility.DestroyChildren(_1.gameObject);
		string playerBadge = GetPlayerBadge(_1);
		if (string.IsNullOrEmpty(playerBadge))
		{
			return null;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(playerBadge);
		if (asset == null)
		{
			return null;
		}
		return GameObjectUtility.CloneGameObject(asset, _1);
	}

	public static GameObject SetCharacterName(Transform _1, ConfigDataCharacterShowInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		GameObjectUtility.DestroyChildren(_1.gameObject);
		string nameImgPrefab = _1.NameImgPrefab;
		if (string.IsNullOrEmpty(nameImgPrefab))
		{
			return null;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(nameImgPrefab);
		if (asset == null)
		{
			return null;
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset);
		gameObject.transform.SetParent(_1, worldPositionStays: false);
		return gameObject;
	}

	public static void SetCharacterPropImg(Image _1, PropertiesId _1)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)_1);
		if (configDataPropertiesInfo == null)
		{
			Debug.LogError("in  SetCharacterPropImg , get conf error !");
			return;
		}
		string smallIconImage = configDataPropertiesInfo.SmallIconImage;
		if (!string.IsNullOrEmpty(smallIconImage))
		{
			_1.sprite = AssetUtility.GetSprite(smallIconImage);
		}
	}

	public static void SetRankImage(int _1, Image _1, Text _1)
	{
		if (_1 <= 3)
		{
			_1.SetActiveSafely(_1: true);
			_1.SetActiveSafely(_1: false);
			string text = "Assets/GameProject/RuntimeAssets/UI/UIImage/TopArenaImage_ABS/Font_JiJun.png@Font_JiJun";
			switch (_1)
			{
			case 1:
				text = "Assets/GameProject/RuntimeAssets/UI/UIImage/TopArenaImage_ABS/Font_GuanJun.png@Font_GuanJun";
				break;
			case 2:
				text = "Assets/GameProject/RuntimeAssets/UI/UIImage/TopArenaImage_ABS/Font_YaJun.png@Font_YaJun";
				break;
			}
			_1.sprite = AssetUtility.GetSprite(text);
			_1.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_PeakArenaKOGrade), _1);
		}
		else
		{
			_1.SetActiveSafely(_1: false);
			_1.SetActiveSafely(_1: true);
			_1.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_PeakArenaKOGrade), _1);
		}
	}

	public static string GetItemFrame(Rarity _1)
	{
		string result = string.Empty;
		switch (_1)
		{
		case Rarity.Rarity_N:
			result = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/Pattern_SkillN.png@Pattern_SkillN";
			break;
		case Rarity.Rarity_R:
			result = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/Pattern_SkillR.png@Pattern_SkillR";
			break;
		case Rarity.Rarity_SR:
			result = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/Pattern_SkillSR.png@Pattern_SkillSR";
			break;
		case Rarity.Rarity_SSR:
			result = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/Pattern_SkillSSR.png@Pattern_SkillSSR";
			break;
		case Rarity.Rarity_LLR:
			result = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/Pattern_SkillSSR.png@Pattern_SkillSSR";
			break;
		}
		return result;
	}

	[Obsolete]
	public static ItemUIInfo GetItemUIInfo(int _1, ItemType _1)
	{
		ItemUIInfo result = default;
		if (_1 == ItemType.ItemType_Character)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
			result.m_rare = (int)configDataCharacterInfo.Rarity;
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
			result.m_icon = configDataCharacterShowInfo.CircleHead;
			result.m_desc = ConfigDataUtils._0024kGb(configDataCharacterInfo.CharacterDescStrKey);
			result.m_name = ConfigDataUtils._0024kGb(configDataCharacterInfo.NameStrKey);
			result.m_rareImgStr = GetItemFrame(configDataCharacterInfo.Rarity);
			result.m_funType = ItemFunType.ItemFunType_None;
			result.m_sort = (int)(10000 + _1);
		}
		else
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
			if (configDataItemInfo == null)
			{
				result.m_name = "？？？";
			}
			else
			{
				result.m_rare = (int)configDataItemInfo.Rarity;
				result.m_icon = configDataItemInfo.ItemIcon;
				result.m_specialTagIcon = configDataItemInfo.SpecialTagIcon;
				result.m_desc = ConfigDataUtils._0024kGb(configDataItemInfo.ItemDescStrKey);
				result.m_name = ConfigDataUtils._0024kGb(configDataItemInfo.ItemNameStrKey);
				result.m_rareImgStr = GetItemFrame(configDataItemInfo.Rarity);
				result.m_funType = configDataItemInfo.FunType;
				result.m_sort = configDataItemInfo.RewardSortIndex;
				if (_1 == ItemType.ItemType_Soul)
				{
					ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(_1);
					if (configDataSoulStoneInfo != null)
					{
						result.m_soultype = configDataSoulStoneInfo.SoulType;
					}
					else
					{
						result.m_soultype = SoulStoneType.SoulStoneType_None;
					}
				}
			}
		}
		return result;
	}

	public static Rarity GetItemRarity(int _1, ItemType _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		switch (_1)
		{
		case ItemType.ItemType_Character:
		{
			ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
			int num2 = (int)(configDataCharacterInfo2?.Rarity ?? Rarity.Rarity_None);
			if (configDataCharacterInfo2 != null && CharacterUtil.IsURLCollectionChr(configDataCharacterInfo2.ID))
			{
				num2++;
			}
			return (Rarity)num2;
		}
		case ItemType.ItemType_CharacterFragment:
		{
			int value = 0;
			ConfigDataBagInfo.CharFragmentID2CharID.TryGetValue(_1, out value);
			if (value == 0)
			{
				return configDataItemInfo?.Rarity ?? Rarity.Rarity_None;
			}
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(value);
			int num = (int)(configDataCharacterInfo?.Rarity ?? Rarity.Rarity_None);
			if (configDataCharacterInfo != null && CharacterUtil.IsURLCollectionChr(configDataCharacterInfo.ID))
			{
				num++;
			}
			return (Rarity)num;
		}
		default:
			return configDataItemInfo?.Rarity ?? Rarity.Rarity_None;
		}
	}

	public static void SetItemRarityIcon(Image _1, int _1, ItemType _1 = ItemType.ItemType_Unknow)
	{
		if (!(_1 == null))
		{
			Rarity itemRarity = GetItemRarity(_1, _1);
			_1.sprite = AssetUtility.GetSprite(GetItemFrame(itemRarity));
		}
	}

	public static string GetItemIcon(int _1, ItemType _1)
	{
		if (_1 == ItemType.ItemType_Character)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ((configDataCharacterInfo != null) ? ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId) : null);
			if (configDataCharacterShowInfo == null)
			{
				return string.Empty;
			}
			return configDataCharacterShowInfo.CircleHead;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null)
		{
			return string.Empty;
		}
		return configDataItemInfo.ItemIcon;
	}

	public static string GetItemName(int _1, ItemType _1)
	{
		if (_1 == ItemType.ItemType_Character)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
			if (configDataCharacterInfo == null)
			{
				return string.Empty;
			}
			return configDataCharacterInfo.Name;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null)
		{
			return string.Empty;
		}
		return configDataItemInfo.ItemName;
	}

	public static string GetItemDesc(int _1, ItemType _1)
	{
		if (_1 == ItemType.ItemType_Character)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
			if (configDataCharacterInfo == null)
			{
				return string.Empty;
			}
			return configDataCharacterInfo.CharacterDesc;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null)
		{
			return string.Empty;
		}
		return configDataItemInfo.ItemDesc;
	}

	public static int GetItemSortValue(int _1, ItemType _1)
	{
		if (_1 == ItemType.ItemType_Character)
		{
			return (int)(10000 + _1);
		}
		return ConfigDataLoader.Instance.GetConfigDataItemInfo(_1)?.RewardSortIndex ?? 0;
	}

	public static ItemFunType GetItemFunType(int _1, ItemType _1)
	{
		if (_1 == ItemType.ItemType_Character)
		{
			return ItemFunType.ItemFunType_None;
		}
		return ConfigDataLoader.Instance.GetConfigDataItemInfo(_1)?.FunType ?? ItemFunType.ItemFunType_None;
	}

	public static void SetItemIcon(Image _1, int _1, ItemType _1 = ItemType.ItemType_Unknow)
	{
		if (_1 == null)
		{
			return;
		}
		string text = null;
		if (_1 == ItemType.ItemType_Character)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
			text = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId).Head;
		}
		else
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
			if (configDataItemInfo != null)
			{
				text = configDataItemInfo.ItemIcon;
			}
		}
		_1.sprite = AssetUtility.GetSprite(text);
	}

	public static List<GetPathData> GetItemPathDataList(int _1, ItemType _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataItemInfo(_1)?.GetPathList;
	}

	public static void CollectItemsSprite(List<BagItem> _1, List<string> _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (BagItem item in _1)
		{
			string itemIcon = GetItemIcon(item.m_itemId, item.m_type);
			if (!string.IsNullOrEmpty(itemIcon))
			{
				_1.Add(itemIcon);
			}
		}
	}

	public static BagType GetBagTypeByItemType(ItemType _1)
	{
		foreach (KeyValuePair<int, ConfigDataItemType2BagType> item in ConfigDataLoader.Instance.GetAllConfigDataItemType2BagType())
		{
			if (item.Value.ItemType == _1)
			{
				return item.Value.BagType;
			}
		}
		return BagType.BagType_Item;
	}

	public static void SetCurrencyImg(Image _1, CurrencyType _1)
	{
		if (!(_1 == null))
		{
			ConfigDataCurrencyInfo configDataCurrencyInfo = ConfigDataCurrencyInfo.Type2Data.get_Item(_1);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataCurrencyInfo.ID);
			if (configDataItemInfo != null && !string.IsNullOrEmpty(configDataItemInfo.ItemIcon))
			{
				_1.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			}
		}
	}

	public static int GetInputFieldCharacterLimit(int _1)
	{
		if (_1 > 0)
		{
			if (Application.platform == RuntimePlatform.IPhonePlayer)
			{
				return _1 + 4;
			}
			return _1;
		}
		return 0;
	}

	public static string DateTimeToString(DateTime _1)
	{
		return _1.ToString("yyyy/MM/dd");
	}

	public static string DateTimeToString2(DateTime _1)
	{
		return _1.ToString("yyyy:MM:dd");
	}

	public static string DateTimeHoursString(DateTime _1)
	{
		return _1.ToString("HH:mm:ss");
	}

	public static string DateTimeMinuteString(DateTime _1)
	{
		return _1.ToString("yyyy/MM/dd HH:mm");
	}

	public static string DateTimeToStringNoYear(DateTime _1)
	{
		return _1.ToString("MM/dd");
	}

	public static void SetDailyRewardCount(Text _1, int _1, int _1)
	{
		if (_1 == 0)
		{
			_1.text = AddColorTag(_1.ToString(), new Color32(220, 10, 10, byte.MaxValue)) + "/" + _1;
		}
		else
		{
			_1.text = _1 + "/" + _1;
		}
	}

	public static void SetDailyChallengeCount(Text _1, int _1, int _1)
	{
		string text = ((_1 <= 0) ? "∞" : _1.ToString());
		if (_1 == 0)
		{
			_1.text = AddColorTag(_1.ToString(), new Color32(220, 10, 10, byte.MaxValue)) + "/" + text;
		}
		else
		{
			_1.text = _1 + "/" + _1;
		}
	}

	public static string TimeSpanToString(TimeSpan _1, bool _1 = false, StringBuilder _1 = null)
	{
		string value = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Day);
		string value2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Hour);
		string value3 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Minute);
		string value4 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Second);
		if (_1 == null)
		{
			_1 = new StringBuilder();
		}
		if (_1.Days > 0)
		{
			_1.Append(_1.Days.ToString());
			_1.Append(value);
			_1.Append(_1.Hours.ToString());
			_1.Append(value2);
		}
		else if (_1.Hours > 0)
		{
			_1.Append(_1.Hours.ToString());
			_1.Append(value2);
			_1.Append(_1.Minutes.ToString());
			_1.Append(value3);
		}
		else
		{
			if (_1.Minutes == 0 && _1.Seconds == 0)
			{
				_1.Append("0");
				_1.Append(value3);
				return _1.ToString();
			}
			if (_1.Minutes == 0)
			{
				if (_1)
				{
					_1.Append(_1.Seconds.ToString());
					_1.Append(value4);
				}
				else
				{
					_1.Append("1");
					_1.Append(value3);
				}
			}
			else
			{
				_1.Append(_1.Minutes.ToString());
				_1.Append(value3);
			}
		}
		return _1.ToString();
	}

	public static string RefreshDayToString(DateTime _1, DateTime _1)
	{
		string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Day);
		DateTime dateTime = new DateTime(_1.Year, _1.Month, _1.Day);
		DateTime dateTime2 = new DateTime(_1.Year, _1.Month, _1.Day);
		return (dateTime - dateTime2).Days + text;
	}

	public static string TimeSpanToString2(TimeSpan _1)
	{
		string value = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Day);
		string value2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Hour);
		string value3 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Common_LessThan);
		StringBuilder stringBuilder = new StringBuilder();
		if (_1.Days > 0)
		{
			stringBuilder.Append(_1.Days.ToString());
			stringBuilder.Append(value);
		}
		else if (_1.Hours > 0)
		{
			stringBuilder.Append(_1.Hours.ToString());
			stringBuilder.Append(value2);
		}
		else if (_1.Minutes > 0 || _1.Seconds > 0)
		{
			stringBuilder.Append(value3);
			stringBuilder.Append("1");
			stringBuilder.Append(value2);
		}
		return stringBuilder.ToString();
	}

	public static string TimeSpanToString3(TimeSpan _1, string _1 = "")
	{
		string value = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Day);
		string value2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Hour);
		string value3 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Minute);
		string value4 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Second);
		StringBuilder stringBuilder = new StringBuilder();
		if (_1.Days > 0)
		{
			stringBuilder.Append(_1.Days.ToString());
			stringBuilder.Append(value);
		}
		else if (_1.Hours > 0)
		{
			stringBuilder.Append(_1.Hours.ToString());
			stringBuilder.Append(value2);
		}
		else
		{
			if (_1.Minutes <= 0 && _1.Seconds <= 0)
			{
				return _1;
			}
			stringBuilder.Append(_1.Minutes);
			stringBuilder.Append(value3);
			stringBuilder.Append(_1.Seconds);
			stringBuilder.Append(value4);
		}
		return stringBuilder.ToString();
	}

	public static string TimeSpanToString4(TimeSpan _1, string _1 = "", bool _1 = false)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (_1.Days > 0)
		{
			Append(stringBuilder, _1.Days, StringTableId.StringTableId_Time_Day, _1);
			if (_1)
			{
				stringBuilder.Append("\n");
			}
			Append(stringBuilder, _1.Hours, StringTableId.StringTableId_Time_Hour, _1);
		}
		else if (_1.Hours > 0)
		{
			Append(stringBuilder, _1.Hours, StringTableId.StringTableId_Time_Hour, _1);
			if (_1)
			{
				stringBuilder.Append("\n");
			}
			Append(stringBuilder, _1.Minutes, StringTableId.StringTableId_Time_Minute, _1);
		}
		else if (_1.Minutes > 0)
		{
			Append(stringBuilder, _1.Minutes, StringTableId.StringTableId_Time_Minute, _1);
			if (_1)
			{
				stringBuilder.Append("\n");
			}
			Append(stringBuilder, _1.Seconds, StringTableId.StringTableId_Time_Second, _1);
		}
		else
		{
			if (_1.Seconds <= 0)
			{
				return _1;
			}
			Append(stringBuilder, _1.Seconds, StringTableId.StringTableId_Time_Second, _1);
		}
		return stringBuilder.ToString();
	}

	public static string TimeSpanToString5(TimeSpan _1)
	{
		int num = Mathf.CeilToInt((float)_1.TotalSeconds / 60f / 60f);
		if (num > 24)
		{
			return string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_DaysAgo), num / 24);
		}
		return string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_HoursAgo), num);
	}

	public static string TimeSpanToString6(TimeSpan _1, string _1 = "", StringBuilder _1 = null)
	{
		if (_1 == null)
		{
			_1 = new StringBuilder();
		}
		if (_1.Days > 0)
		{
			Append(_1, _1.Days, StringTableId.StringTableId_Time_Day, _1: false);
		}
		else if (_1.Hours > 0)
		{
			Append(_1, _1.Hours, StringTableId.StringTableId_Time_Hour, _1: false);
		}
		else if (_1.Minutes > 0)
		{
			Append(_1, _1.Minutes, StringTableId.StringTableId_Time_Minute, _1: false);
		}
		else
		{
			if (_1.Seconds <= 0)
			{
				return _1;
			}
			Append(_1, _1.Seconds, StringTableId.StringTableId_Time_Second, _1: false);
		}
		return _1.ToString();
	}

	private static void Append(StringBuilder _1, int _1, StringTableId _1, bool _1)
	{
		_1.Append(_1);
		if (_1)
		{
			_1.Append("\n");
		}
		string text = ConfigDataUtils._0024KGb(_1);
		if (_1)
		{
			for (int i = 0; i < text.Length; i++)
			{
				if (i != 0)
				{
					_1.Append("\n");
				}
				_1.Append(text.get_Chars(i));
			}
		}
		else
		{
			_1.Append(text);
		}
	}

	public static string TimeSpanToStringMS(TimeSpan _1, bool _1 = true)
	{
		string format = "{0:d2}:{1:d2}";
		if (_1)
		{
			return string.Format(format, Math.Max(0, _1.Minutes), Math.Max(0, _1.Seconds));
		}
		return string.Format(format, _1.Minutes, _1.Seconds);
	}

	public static string TimeSpanToStringHMS(TimeSpan _1, bool _1 = false)
	{
		string format = "{0:d2}:{1:d2}:{2:d2}";
		if (_1)
		{
			return string.Format(format, Math.Max(0, (int)_1.TotalHours), Math.Max(0, _1.Minutes), Math.Max(0, _1.Seconds));
		}
		return string.Format(format, (int)_1.TotalHours, _1.Minutes, _1.Seconds);
	}

	public static string TimeSpanToStringHM(TimeSpan _1)
	{
		return $"{(int)_1.TotalHours:d2}:{_1.Minutes:d2}";
	}

	public static string TimeSpanToStringDay(TimeSpan _1)
	{
		string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Day);
		string format = "{0}:{1}:{2}";
		if (_1.Days > 0)
		{
			return _1.Days + text;
		}
		return string.Format(format, _1.Hours, _1.Minutes, _1.Seconds);
	}

	public static string TimeSpanToStringDay2(TimeSpan _1)
	{
		string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Day);
		string format = "{0:d2}:{1:d2}:{2:d2}";
		if (_1.Days > 0)
		{
			return _1.Days + text;
		}
		return string.Format(format, Mathf.Max(_1.Hours, 0), Mathf.Max(_1.Minutes, 0), Mathf.Max(_1.Seconds, 0));
	}

	public static string TimeSpanToStringJustDay(TimeSpan _1, bool _1 = true)
	{
		string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Day);
		return (_1 ? Math.Ceiling(_1.TotalDays) : Math.Floor(_1.TotalDays)) + text;
	}

	public static string TimeSpanToStringJustHour(TimeSpan _1, bool _1 = true)
	{
		string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Hour);
		return (_1 ? Math.Ceiling(_1.TotalHours) : Math.Floor(_1.TotalHours)) + text;
	}

	public static string TimeSpanToStringJustMinu(TimeSpan _1, bool _1 = true)
	{
		string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Minute);
		return (_1 ? Math.Ceiling(_1.TotalMinutes) : Math.Floor(_1.TotalMinutes)) + text;
	}

	public static string TimeSpanToStringByMinu(TimeSpan _1)
	{
		string value = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Day);
		string value2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Hour);
		string value3 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Minute);
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		if (_1.Days > 0)
		{
			stringBuilder.Append(_1.Days.ToString());
			stringBuilder.Append(value);
			flag = true;
		}
		if (_1.Hours > 0)
		{
			stringBuilder.Append(_1.Hours.ToString());
			stringBuilder.Append(value2);
			flag = true;
		}
		if (_1.Minutes > 0)
		{
			stringBuilder.Append(_1.Minutes);
			stringBuilder.Append(value3);
		}
		else if (!flag)
		{
			stringBuilder.Append("1");
			stringBuilder.Append(value3);
		}
		return stringBuilder.ToString();
	}

	public static string GetLimitText(string _1, int _1)
	{
		if (_1.Length <= _1)
		{
			return _1;
		}
		return _1.Substring(0, _1) + "...";
	}

	public static void SetSkinedActor(this FlatActorWrap _1, int _1, EFlatActorRootType _1, EFlatActorType _1 = EFlatActorType.None)
	{
		if (_1 == null)
		{
			return;
		}
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(_1);
		if (staticActor == null)
		{
			return;
		}
		int num = staticActor._0024ReC();
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo != null)
		{
			ConfigDataCharacterShowInfo characterShowInfo = configDataCharacterInfo.GetCharacterShowInfo(num);
			if (characterShowInfo != null)
			{
				_1.SetActor(characterShowInfo.ID, _1, EFlatActorResourceType.CharacterShow, _1);
			}
		}
	}

	public static void SetSmallHeadIcon(Image _1, Image _1, int _1, bool _1 = true, int _1 = 0, int _1 = 0)
	{
		Sprite sprite = null;
		Sprite sprite2 = null;
		IStaticActor staticActor = null;
		Rarity rarity = Rarity.Rarity_None;
		if (_1)
		{
			staticActor = GameStaticVar.gamePlayer._0024ahD(_1);
		}
		if (staticActor != null)
		{
			sprite = AssetUtility.GetSprite(GetPlayerSmallHeadIconImageName(_1, (_1 == 0) ? staticActor._0024ReC() : _1));
			rarity = ((_1 == 0) ? staticActor._0024IbC() : CharacterHelper.GetRarity(_1, _1));
		}
		else
		{
			ConfigDataCustomizedHeadInfo configDataCustomizedHeadInfo = ConfigDataLoader.Instance.GetConfigDataCustomizedHeadInfo(_1);
			ConfigDataCharacterInfo configDataCharacterInfo = ((configDataCustomizedHeadInfo == null) ? ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1) : null);
			string text = ((configDataCustomizedHeadInfo != null) ? configDataCustomizedHeadInfo.ResourcePath : string.Empty);
			rarity = configDataCustomizedHeadInfo?.Rarity ?? rarity;
			if (configDataCharacterInfo != null)
			{
				ConfigDataCharacterShowInfo characterShowInfo = configDataCharacterInfo.GetCharacterShowInfo(_1);
				if (characterShowInfo != null)
				{
					text = characterShowInfo.CircleHead;
				}
				rarity = ((_1 == 0) ? configDataCharacterInfo.Rarity : CharacterHelper.GetRarity(_1, _1));
			}
			sprite = AssetUtility.GetSprite(text);
		}
		if (CharacterUtil.IsURLCollectionChr(_1))
		{
			rarity++;
		}
		ConfigDataRarityInfo configDataRarityInfo = ConfigDataLoader.Instance.GetConfigDataRarityInfo((int)rarity);
		if (configDataRarityInfo != null)
		{
			sprite2 = AssetUtility.GetSprite(configDataRarityInfo.HeroCircleBg);
		}
		if (_1 != null)
		{
			if (sprite != null)
			{
				_1.enabled = true;
				_1.sprite = sprite;
			}
			else
			{
				_1.enabled = false;
			}
		}
		if (_1 != null)
		{
			if (sprite2 != null)
			{
				_1.enabled = true;
				_1.sprite = sprite2;
			}
			else
			{
				_1.enabled = false;
			}
		}
	}

	public static void SetSmallHeadIconWithoutSkin(Image _1, Image _1, int _1)
	{
		Sprite sprite = null;
		Sprite sprite2 = null;
		Rarity rarity = Rarity.Rarity_None;
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo != null)
		{
			ConfigDataCharacterShowInfo characterShowInfo = configDataCharacterInfo.GetCharacterShowInfo();
			if (characterShowInfo != null)
			{
				sprite = AssetUtility.GetSprite(characterShowInfo.CircleHead);
			}
			rarity = configDataCharacterInfo.Rarity;
		}
		ConfigDataRarityInfo configDataRarityInfo = ConfigDataLoader.Instance.GetConfigDataRarityInfo((int)rarity);
		if (configDataRarityInfo != null)
		{
			sprite2 = AssetUtility.GetSprite(configDataRarityInfo.HeroCircleBg);
		}
		if (_1 != null)
		{
			if (sprite != null)
			{
				_1.enabled = true;
				_1.sprite = sprite;
			}
			else
			{
				_1.enabled = false;
			}
		}
		if (_1 != null)
		{
			if (sprite2 != null)
			{
				_1.enabled = true;
				_1.sprite = sprite2;
			}
			else
			{
				_1.enabled = false;
			}
		}
	}

	public static void SetSmallHeadIconWithCharSimpleInfo(Image _1, Image _1, CharSimpleInfo _1)
	{
		Sprite sprite = null;
		Sprite sprite2 = null;
		Rarity rarity = Rarity.Rarity_None;
		sprite = AssetUtility.GetSprite(GetPlayerSmallHeadIconImageName(_1.CharId, _1.SkinId));
		rarity = _1._0024zFb();
		ConfigDataRarityInfo configDataRarityInfo = ConfigDataLoader.Instance.GetConfigDataRarityInfo((int)rarity);
		if (configDataRarityInfo != null)
		{
			sprite2 = AssetUtility.GetSprite(configDataRarityInfo.HeroCircleBg);
		}
		if (_1 != null)
		{
			if (sprite != null)
			{
				_1.enabled = true;
				_1.sprite = sprite;
			}
			else
			{
				_1.enabled = false;
			}
		}
		if (_1 != null)
		{
			if (sprite2 != null)
			{
				_1.enabled = true;
				_1.sprite = sprite2;
			}
			else
			{
				_1.enabled = false;
			}
		}
	}

	public static void SetHeadIcon(Image _1, int _1)
	{
		Sprite sprite = null;
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(_1);
		if (staticActor != null)
		{
			sprite = AssetUtility.GetSprite(GetPlayerSmallHeadIconImageName(_1, staticActor._0024ReC()));
		}
		else
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
			if (configDataCharacterInfo != null)
			{
				ConfigDataCharacterShowInfo characterShowInfo = configDataCharacterInfo.GetCharacterShowInfo();
				if (characterShowInfo != null)
				{
					sprite = AssetUtility.GetSprite(characterShowInfo.CircleHead);
				}
			}
		}
		if (_1 != null)
		{
			if (sprite != null)
			{
				_1.enabled = true;
				_1.sprite = sprite;
			}
			else
			{
				_1.enabled = false;
			}
		}
	}

	public static Sprite GetHeadIconWithSkin(int _1, bool _1 = true)
	{
		Sprite result = null;
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(_1);
		if (staticActor != null)
		{
			result = AssetUtility.GetSprite(_1 ? GetPlayerSmallHeadIconImageName(_1, staticActor._0024ReC()) : GetPlayerHeadIconImageName(_1, staticActor._0024ReC()));
		}
		else
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
			if (configDataCharacterInfo != null)
			{
				ConfigDataCharacterShowInfo characterShowInfo = configDataCharacterInfo.GetCharacterShowInfo();
				if (characterShowInfo != null)
				{
					result = AssetUtility.GetSprite(_1 ? characterShowInfo.CircleHead : characterShowInfo.Head);
				}
			}
		}
		return result;
	}

	public static string GetChineseNumbers(int _1)
	{
		if (_1 <= 10)
		{
			return GetSingleChineseNumber(_1);
		}
		if (_1 < 20)
		{
			int num = _1 % 10;
			return $"{GetChineseNumbers(10)}{GetChineseNumbers(num)}";
		}
		if (_1 < 100)
		{
			int num2 = _1 % 10;
			int num3 = _1 / 10;
			if (num2 == 0)
			{
				return $"{GetChineseNumbers(num3)}{GetChineseNumbers(10)}";
			}
			return $"{GetChineseNumbers(num3)}{GetChineseNumbers(10)}{GetChineseNumbers(num2)}";
		}
		StringBuilder stringBuilder = new StringBuilder();
		do
		{
			int num4 = ((_1 > 10) ? (_1 % 10) : _1);
			_1 = ((_1 > 10) ? (_1 / 10) : 0);
			stringBuilder.Insert(0, GetSingleChineseNumber(num4));
		}
		while (_1 > 0);
		return stringBuilder.ToString();
	}

	public static string GetSingleChineseNumber(int _1)
	{
		ConfigDataNumberInfo configDataNumberInfo = ConfigDataLoader.Instance.GetConfigDataNumberInfo(_1);
		if (configDataNumberInfo != null)
		{
			return configDataNumberInfo.Simplified;
		}
		return "";
	}

	public static string GetComplexChineseNumber(int _1)
	{
		ConfigDataNumberInfo configDataNumberInfo = ConfigDataLoader.Instance.GetConfigDataNumberInfo(_1);
		if (configDataNumberInfo != null)
		{
			return configDataNumberInfo.Complex;
		}
		return "";
	}

	public static RewardItemWithTagUIController AttachRewardItemWithTagCtrl(Transform _1, bool _1, bool _1)
	{
		RewardItemWithTagUIController rewardItemWithTagUIController = AttachPrefabCtrl<RewardItemWithTagUIController>(ConstDefine.m_rewardItemWithTagResPath, _1, _1);
		rewardItemWithTagUIController.Init();
		if (_1)
		{
			rewardItemWithTagUIController.ItemCtrl.RegisterDefaultItemClick();
		}
		else
		{
			rewardItemWithTagUIController.ItemCtrl.Init();
		}
		return rewardItemWithTagUIController;
	}

	public static BagItem ConvertBagItemToRewardItem(BagItem _1, RewardItemWithTagUIController.ERewardState _1)
	{
		if (_1 is SoulItemInfo)
		{
			return new RewardSoulItemInfo(_1 as SoulItemInfo, _1);
		}
		return new RewardItem(_1, _1);
	}

	public static CommonItemIconUIController AttachCommonItemIconCtrl(Transform _1, bool _1, bool _1, Action<UIControllerBase> _1 = null)
	{
		CommonItemIconUIController commonItemIconUIController = AttachPrefabCtrl<CommonItemIconUIController>(ConstDefine.m_bagItemResPath, _1, _1);
		if (!_1)
		{
			commonItemIconUIController.Init();
			commonItemIconUIController.SetEnableItemClick(_1: false);
		}
		else if (_1 == null)
		{
			commonItemIconUIController.RegisterDefaultItemClick();
		}
		else
		{
			commonItemIconUIController.Init();
			commonItemIconUIController.RegisterItemClickEvent(_1);
		}
		return commonItemIconUIController;
	}

	public static T AttachPrefabCtrl<T>(string _1, Transform _1, bool _1) where T : UIControllerBase
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(_1), _1);
		T result = GameObjectUtility.AddControllerToGameObject<T>(gameObject);
		if (_1)
		{
			RectTransform obj = gameObject.transform as RectTransform;
			obj.localScale = Vector3.one;
			obj.localPosition = Vector3.zero;
			obj.anchorMin = Vector2.zero;
			obj.anchorMax = Vector2.one;
			obj.offsetMin = Vector2.zero;
			obj.offsetMax = Vector2.zero;
		}
		return result;
	}

	public static bool CheckUILayerIsTop(string _1)
	{
		GameObject rootCanvas = SceneManager.Instance.GetRootCanvas();
		if (rootCanvas == null)
		{
			return false;
		}
		int num = -1;
		for (int i = 0; i < rootCanvas.transform.childCount; i++)
		{
			string name = rootCanvas.transform.GetChild(i).name;
			if (name.StartsWith(_1))
			{
				num = i;
			}
			else if (num >= 0 && !name.StartsWith("GuideUI") && !name.StartsWith("GuideGMUI") && !name.StartsWith("CommonUI") && !name.StartsWith("Loading") && !name.StartsWith("LockUI") && !name.StartsWith("FunctionAchTipUI") && !name.StartsWith("TipWindowUI") && !name.StartsWith("ArtifactNewQuestUI") && !name.StartsWith("QuickEnterUI"))
			{
				return false;
			}
		}
		return num >= 0;
	}

	public static string GetUILayerIsTop(string _1)
	{
		GameObject rootCanvas = SceneManager.Instance.GetRootCanvas();
		if (rootCanvas == null)
		{
			return string.Empty;
		}
		int num = -1;
		for (int i = 0; i < rootCanvas.transform.childCount; i++)
		{
			string name = rootCanvas.transform.GetChild(i).name;
			if (name.StartsWith(_1))
			{
				num = i;
			}
			else if (num >= 0 && !name.StartsWith("GuideUI") && !name.StartsWith("GuideGMUI") && !name.StartsWith("CommonUI") && !name.StartsWith("Loading") && !name.StartsWith("LockUI") && !name.StartsWith("TipWindowUI"))
			{
				return name;
			}
		}
		return _1;
	}

	public static bool MarginAdjustHorizontal(RectTransform _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (Singleton<SDKProxy>.Instance == null || Singleton<SDKProxy>.Instance.GetSafeAreaX() <= 0)
		{
			return false;
		}
		_1.offsetMin = new Vector2(Singleton<SDKProxy>.Instance.GetSafeAreaX(), _1.offsetMin.y);
		_1.offsetMax = new Vector2(-Singleton<SDKProxy>.Instance.GetSafeAreaX(), _1.offsetMax.y);
		return true;
	}

	public static bool MarginReverseHorizontal(RectTransform _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (Singleton<SDKProxy>.Instance == null || Singleton<SDKProxy>.Instance.GetSafeAreaX() <= 0)
		{
			return false;
		}
		int safeAreaX = Singleton<SDKProxy>.Instance.GetSafeAreaX();
		_1.offsetMin = new Vector2(_1.offsetMin.x - (float)safeAreaX, _1.offsetMin.y);
		_1.offsetMax = new Vector2(_1.offsetMax.x + (float)safeAreaX, _1.offsetMax.y);
		return true;
	}

	private static int GetXOffset()
	{
		m_xOffset = UIMarginTestTool.XOffset;
		m_offsetInit = true;
		m_xOffset = ((m_xOffset >= 0) ? m_xOffset : 0);
		return m_xOffset;
	}

	public static bool MarginAdjustHorizontal2(RectTransform _1)
	{
		return true;
	}

	public static bool MarginAdjustHorizontal3(RectTransform _1)
	{
		return true;
	}

	public static bool ReverseAdjustHorizontal2(RectTransform _1)
	{
		return true;
	}

	public static IEnumerator AddProgressBar(Image _1, float _1, float _1, int _1, float _1 = 0.15f, Action _1 = null, float _1 = 0.1f, Action _1 = null)
	{
		if ((_1 <= _1 || _1 <= 0.0001f) && _1 == 0)
		{
			_1.fillAmount = _1;
			yield return null;
		}
		_1 += (float)_1 * _1;
		float addValue = (_1 + (float)_1 - _1) / (_1 / Time.deltaTime);
		float curPercent = _1;
		bool isChangeVaue = true;
		if (_1 > 0)
		{
			while (isChangeVaue)
			{
				curPercent += addValue;
				if (curPercent > 1f && _1 > 0)
				{
					_1--;
					curPercent = 0f;
					_1?.Invoke();
				}
				else if (_1 == 0 && curPercent >= _1)
				{
					curPercent = _1;
					isChangeVaue = false;
				}
				_1.fillAmount = curPercent;
				yield return null;
			}
		}
		else
		{
			while (isChangeVaue)
			{
				curPercent += addValue;
				if ((double)Mathf.Abs(addValue) > 1E-07)
				{
					curPercent = _1;
					isChangeVaue = false;
				}
				else if (addValue > 0f)
				{
					if (curPercent >= _1)
					{
						curPercent = _1;
						isChangeVaue = false;
					}
				}
				else if (addValue < 0f && curPercent < _1)
				{
					curPercent = _1;
					isChangeVaue = false;
				}
				_1.fillAmount = curPercent;
				yield return null;
			}
		}
		_1.fillAmount = _1;
		_1?.Invoke();
	}

	public static void SetSortingOrder(GameObject _1, int _1)
	{
		if (!(_1 == null))
		{
			Renderer[] componentsInChildren = _1.GetComponentsInChildren<Renderer>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].sortingOrder = _1;
			}
		}
	}

	public static void SetMatRenderQueue(GameObject _1, int _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (Renderer item in _1.GetComponentsInChildren<Renderer>(includeInactive: true).ToList())
		{
			Material[] materials = item.materials;
			if (materials != null && materials.Length != 0)
			{
				Material[] array = materials;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].renderQueue = _1;
				}
			}
		}
	}

	public static void SetObjRayCastFalse(GameObject _1, bool _1 = false)
	{
		Graphic[] componentsInChildren = _1.GetComponentsInChildren<Graphic>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].raycastTarget = _1;
		}
		Text[] componentsInChildren2 = _1.GetComponentsInChildren<Text>(includeInactive: true);
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			componentsInChildren2[i].raycastTarget = _1;
		}
	}

	public static void SetColliderEnable(GameObject _1, bool _1)
	{
		if (!(_1 == null))
		{
			Collider[] componentsInChildren = _1.GetComponentsInChildren<Collider>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].enabled = _1;
			}
		}
	}

	public static void SetImageAndTextActive(GameObject _1, bool _1)
	{
		if (!(_1 == null))
		{
			Graphic[] componentsInChildren = _1.GetComponentsInChildren<Graphic>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].enabled = _1;
			}
			Text[] componentsInChildren2 = _1.GetComponentsInChildren<Text>(includeInactive: true);
			for (int i = 0; i < componentsInChildren2.Length; i++)
			{
				componentsInChildren2[i].enabled = _1;
			}
		}
	}

	public static void SetItemUIInfo(int _1, GameObject _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		Text text = FindChildComponent<Text>(_1, "/Text", _1: false);
		Image image = FindChildComponent<Image>(_1, "/CoinIcon", _1: false);
		if ((bool)text)
		{
			text.text = BagUtilty.GetItemNum(_1, configDataItemInfo.ItemType).ToString();
		}
		if ((bool)image)
		{
			image.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		}
	}

	public static string ReplaceBreakingSpaceStr(string _1)
	{
		_1 = _1.Replace(" ", no_breaking_space);
		return _1;
	}

	public static void AdjustActorPos(GameObject _1, GameObject _1, Camera _1)
	{
		if (!(_1 == null))
		{
			Camera componentInParent = _1.GetComponentInParent<Camera>();
			if (componentInParent == null)
			{
				Debug.LogError("in the AdjustActorPos , get camera error !");
				return;
			}
			Vector3 position = componentInParent.WorldToScreenPoint(_1.transform.position);
			Vector3 vector = _1.ScreenToWorldPoint(position);
			_1.transform.position = new Vector3(vector.x, _1.transform.position.y, _1.transform.position.z);
		}
	}

	public static void UITaskLoadAllResCompleted(Type _1)
	{
		CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		FindUITaskWithType(_1)?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
	}

	public static void ShowUITaskFade<T>(out Action _1, Action _1 = null, float _1 = 0f, float _1 = 0f) where T : UITask
	{
		CommonUITask.Instance.ShowFade(_1: true);
		_1 = () =>
		{
			CommonUITask.Instance.ShowFade(_1: false);
			if (_1 != null)
			{
				_1();
			}
			FindUITaskWithType(typeof(T))?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
		};
	}

	public static void StopUITask(string _1)
	{
		UIManager.Instance.FindUITaskWithName(_1)?.Stop();
	}

	public static void RefreshUISound()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
	}

	public static void RefreshDropItems(int _1, List<CommonItemIconUIController> _1)
	{
		CommonLogicUtil.ConvertDropIdToBagItemBase(_1, out var _2);
		for (int i = 0; i < _1.Count; i++)
		{
			CommonItemIconUIController commonItemIconUIController = _1.get_Item(i);
			if (i < _2.Count)
			{
				commonItemIconUIController.SetActiveSafely(_1: true);
				commonItemIconUIController.SetItemInfo(_2.get_Item(i));
				commonItemIconUIController.RegisterDefaultItemClick();
			}
			else
			{
				commonItemIconUIController.SetActiveSafely(_1: false);
			}
		}
	}

	public static string GetString(this StringTableId _1)
	{
		if (ConfigDataHelper.ConfigDataLoader != null)
		{
			ConfigDataStringTable configDataStringTable = ConfigDataHelper.ConfigDataLoader.GetConfigDataStringTable((int)_1);
			if (configDataStringTable != null)
			{
				return ConfigDataUtils._0024kGb(configDataStringTable.ValueStrKey);
			}
		}
		return "";
	}

	public static string GetString(this ConfigableConstId _1)
	{
		return ConfigDataUtils._0024LGb(_1);
	}

	public static int GetInt(this ConfigableConstId _1)
	{
		return ConfigDataUtils._0024mGb(_1);
	}

	public static string GetCurrencyType()
	{
		return "¥";
	}

	public static void OnContentLinkTextClick(string _1, string _1, GameObject _1, bool _1 = true)
	{
		if (_1.Equals("item"))
		{
			if (int.TryParse(_1, out var result) && ConfigDataLoader.Instance.GetConfigDataItemInfo(result) != null)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(result);
				CommonUITask.Instance.ShowItemDescView(configDataItemInfo.ItemType, configDataItemInfo.ID, _1);
			}
		}
		else if (_1.Equals("JewelrySuitInfo"))
		{
			if (int.TryParse(_1, out var result2) && ConfigDataLoader.Instance.GetConfigDataJewelrySuitInfo(result2) != null)
			{
				EnchantmentTipUITask.StartUITask(result2);
			}
		}
		else if (_1.Equals("skill"))
		{
			int num = int.Parse(_1);
			SkillTypeEnum skillTypeEnum = ((ConfigDataLoader.Instance.GetConfigDataSkillInfo(num) != null) ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
			CommonSkillDescUITask.StartUITask(num, skillTypeEnum, _1, _1);
		}
		else if (_1.Equals("buff"))
		{
			CommonSkillDescUITask.StartUITaskForSingleBuff(int.Parse(_1), _1, _1);
		}
	}

	public static void GetScreenMinMax(RectTransform _1, Camera _1, out Vector2 _1, out Vector2 _1)
	{
		_1.GetWorldCorners(m_corners);
		_1 = new Vector2(float.MaxValue, float.MaxValue);
		_1 = new Vector2(float.MinValue, float.MinValue);
		for (int i = 0; i < m_corners.Length; i++)
		{
			Vector2 lhs = RectTransformUtility.WorldToScreenPoint(_1, m_corners[i]);
			_1 = Vector2.Min(lhs, _1);
			_1 = Vector2.Max(lhs, _1);
		}
	}

	public static void RefreshTipPos(RectTransform _1, RectTransform _1, float _1, bool _1, bool _1, bool _1, float _1 = 0f)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1 == null)
		{
			_1.localPosition = Vector3.zero;
			return;
		}
		_1.pivot = new Vector2(0.5f, 0.5f);
		LayoutRebuilder.ForceRebuildLayoutImmediate(_1);
		Vector2 _2 = Vector2.zero;
		Vector2 _3 = Vector2.zero;
		Camera componentInParent = _1.GetComponentInParent<Camera>();
		GetScreenMinMax(_1, componentInParent, out _2, out _3);
		Vector2 localPoint = Vector2.zero;
		Vector2 localPoint2 = Vector2.zero;
		Camera componentInParent2 = _1.GetComponentInParent<Camera>();
		RectTransformUtility.ScreenPointToLocalPointInRectangle(_1.parent as RectTransform, _2, componentInParent2, out localPoint);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(_1.parent as RectTransform, _3, componentInParent2, out localPoint2);
		Vector2 anchoredPosition = Vector3.zero;
		Vector2 size = _1.rect.size;
		Vector2 vector = size / 2f;
		Vector2 size2 = (_1.parent as RectTransform).rect.size;
		Vector2 vector2 = size2 / 2f;
		vector2.x -= _1;
		vector2.y -= _1;
		if (_1)
		{
			if (_1)
			{
				if (localPoint2.y + _1 + size.y > vector2.y && localPoint.y - _1 - size.y > 0f - vector2.y)
				{
					_1 = false;
				}
			}
			else if (localPoint.y - _1 - size.y < 0f - vector2.y && localPoint2.y + _1 + size.y < vector2.y)
			{
				_1 = true;
			}
			if (_1)
			{
				anchoredPosition.y = Mathf.Min(localPoint2.y + _1 + vector.y, vector2.y - vector.y);
			}
			else
			{
				anchoredPosition.y = Mathf.Max(localPoint.y - _1 - vector.y, 0f - vector2.y + vector.y);
			}
			if (_1)
			{
				anchoredPosition.x = Mathf.Max(localPoint2.x - vector.x, 0f - vector2.x + vector.x);
			}
			else
			{
				anchoredPosition.x = Mathf.Min(localPoint.x + vector.x, vector2.x - vector.x);
			}
		}
		else
		{
			if (_1)
			{
				if (localPoint2.x + _1 + size.x > vector2.x && localPoint.x - _1 - size.x > 0f - vector2.x)
				{
					_1 = false;
				}
			}
			else if (localPoint.x - _1 - size.x < 0f - vector2.x && localPoint2.x + _1 + size.x < vector2.x)
			{
				_1 = true;
			}
			if (_1)
			{
				anchoredPosition.x = Mathf.Min(localPoint2.x + _1 + vector.x, vector2.x - vector.x);
			}
			else
			{
				anchoredPosition.x = Mathf.Max(localPoint.x - _1 - vector.x, 0f - vector2.x + vector.x);
			}
			if (_1 && localPoint2.y - _1 - size.y < 0f - vector2.y && localPoint.y + _1 + size.y < vector2.y)
			{
				_1 = false;
			}
			else if (!_1 && localPoint.y + _1 + size.y > vector2.y && localPoint2.y - _1 - size.y > 0f - vector2.y)
			{
				_1 = true;
			}
			if (_1)
			{
				anchoredPosition.y = Mathf.Max(localPoint2.y - _1 - vector.y, 0f - vector2.y + vector.y);
				anchoredPosition.y = Mathf.Min(anchoredPosition.y, vector2.y - vector.y);
			}
			else
			{
				anchoredPosition.y = Mathf.Min(localPoint.y + _1 + vector.y, vector2.y - vector.y);
				anchoredPosition.y = Mathf.Max(anchoredPosition.y, 0f - vector2.y + vector.y);
			}
		}
		Vector2 vector3 = (_1.anchorMin + _1.anchorMax) / 2f;
		anchoredPosition.x = (float)((double)anchoredPosition.x - ((double)vector3.x - 0.5) * (double)size2.x);
		anchoredPosition.y = (float)((double)anchoredPosition.y - ((double)vector3.y - 0.5) * (double)size2.y);
		_1.anchoredPosition = anchoredPosition;
	}

	public static string GetPath(this Transform _1)
	{
		string text = _1.name;
		Transform parent = _1.parent;
		while (parent != null)
		{
			text = $"{parent.name}/{text}";
			parent = parent.parent;
		}
		return text;
	}

	public static T CreateUIController<T>(string _1, Transform _1) where T : UIControllerBase
	{
		GameObject asset = AssetUtility.GetAsset<GameObject>(_1);
		if (asset == null)
		{
			return null;
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset, _1, _1: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		return GameObjectUtility.AddControllerToGameObject<T>(gameObject);
	}

	public static void RefreshRedComp(GameObject _1)
	{
		foreach (RedPointComponent item in _1.GetComponentsInChildren<RedPointComponent>(includeInactive: true).ToList())
		{
			item._0024cpb();
		}
	}

	public static Vector3 GetCurrentTouchPosition()
	{
		if (Input.touchCount >= 1)
		{
			return Input.GetTouch(0).position;
		}
		return Vector3.zero;
	}

	public static string GetOneToTenNumText(int _1)
	{
		if (_1 > 10 || _1 < 1)
		{
			Debug.LogError("数字只能1-10");
			return null;
		}
		return _1 switch
		{
			1 => StringTableId.StringTableId_InnerPower2.GetString(), 
			2 => StringTableId.StringTableId_InnerPower3.GetString(), 
			3 => StringTableId.StringTableId_InnerPower4.GetString(), 
			4 => StringTableId.StringTableId_InnerPower5.GetString(), 
			5 => StringTableId.StringTableId_InnerPower6.GetString(), 
			6 => StringTableId.StringTableId_InnerPower7.GetString(), 
			7 => StringTableId.StringTableId_InnerPower8.GetString(), 
			8 => StringTableId.StringTableId_InnerPower9.GetString(), 
			9 => StringTableId.StringTableId_InnerPower10.GetString(), 
			10 => StringTableId.StringTableId_InnerPower11.GetString(), 
			_ => null, 
		};
	}

	public static void SetCharMoveTypeInfo(int _1, float _1, Text _1, Text _1 = null, Image _1 = null)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo == null)
		{
			return;
		}
		ConfigDataActorMoveTypeInfo configDataActorMoveTypeInfo = ConfigDataLoader.Instance.GetConfigDataActorMoveTypeInfo((int)configDataCharacterInfo.MoveType);
		if (configDataActorMoveTypeInfo != null)
		{
			if (_1 != null)
			{
				_1.text = _1.ToString();
			}
			if (_1 != null)
			{
				_1.text = configDataActorMoveTypeInfo.Name;
			}
			if (_1 != null)
			{
				_1.sprite = AssetUtility.GetSprite(configDataActorMoveTypeInfo.IconPath);
			}
		}
	}

	public static string GetMoveTypeStr(int _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo == null)
		{
			return string.Empty;
		}
		return GetMoveTypeStr(configDataCharacterInfo.MoveType);
	}

	public static string GetMoveTypeStr(MoveType _1)
	{
		ConfigDataActorMoveTypeInfo configDataActorMoveTypeInfo = ConfigDataLoader.Instance.GetConfigDataActorMoveTypeInfo((int)_1);
		if (configDataActorMoveTypeInfo == null)
		{
			return string.Empty;
		}
		return configDataActorMoveTypeInfo.Name;
	}

	public static Color HexToColor(uint _1)
	{
		return new Color((float)((_1 >> 16) & 0xFF) / 255f, (float)((_1 >> 8) & 0xFF) / 255f, (float)(_1 & 0xFF) / 255f);
	}

	public static void SetOutlinesColor(this Text _1, string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return;
		}
		if (!_1.StartsWith("'#'"))
		{
			_1 = "#" + _1;
		}
		if (!ColorUtility.TryParseHtmlString(_1, out var color))
		{
			Debug.LogError("Parse color failed : " + _1);
			return;
		}
		Outline[] components = _1.GetComponents<Outline>();
		if (components != null && components.Length != 0)
		{
			Outline[] array = components;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].effectColor = color;
			}
		}
	}

	public static CharSimpleInfo GetCharSimpleInfo(CharInstanceInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return StaticActor.Builder._0024UnB(_1)?._0024OGD();
	}
}
