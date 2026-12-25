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

	public static void SetLayerProperty(SceneLayerBase p1, int p2)
	{
		p1.SetLayerPriority(p2);
	}

	public static void SetUIStateOpen(CommonUIStateController p1, string p2, Action p3 = null, bool p4 = false, bool p5 = true)
	{
		SetUIStateOpen(p1, p2, p3, null, p5);
	}

	public static void SetUIStateClose(CommonUIStateController p1, string p2, Action p3 = null, bool p4 = false, bool p5 = true)
	{
		SetUIStateClose(p1, p2, p3, null, p5);
	}

	public static void SetUIStateOpen(CommonUIStateController p1, string p2, Action p3 = null, Action<bool> p4 = null, bool p5 = true)
	{
		if (p1 == null || string.IsNullOrEmpty(p2))
		{
			return;
		}
		if (p4 != null)
		{
			p4(obj: false);
		}
		p1.gameObject.SetActive(value: true);
		p1.SetToUIStateExtra(p2, p2: false, p5, (bool flag) =>
		{
			if (p4 != null)
			{
				p4(obj: true);
			}
			if (p3 != null)
			{
				p3();
			}
		});
	}

	public static void SetUIStateClose(CommonUIStateController p1, string p2, Action p3 = null, Action<bool> p4 = null, bool p5 = true)
	{
		if (p1 == null || string.IsNullOrEmpty(p2) || !p1.gameObject.activeSelf)
		{
			return;
		}
		if (p4 != null)
		{
			p4(obj: false);
		}
		p1.SetToUIStateExtra(p2, p2: false, p5, (bool flag) =>
		{
			MonoBehaviour monoBehaviour = null;
			if (p3 != null && p1.transform.parent != null)
			{
				monoBehaviour = p1.transform.parent.GetComponentInParent<MonoBehaviour>();
			}
			if (monoBehaviour != null)
			{
				monoBehaviour.StartCoroutine(Co_UIStateCloseFinished(p1, p3, p4));
			}
			else
			{
				p1.gameObject.SetActive(value: false);
				if (p4 != null)
				{
					p4(obj: true);
				}
				if (p3 != null)
				{
					p3();
				}
			}
		});
	}

	private static IEnumerator<object> Co_UIStateCloseFinished(CommonUIStateController p1, Action p2, Action<bool> p3)
	{
		p1.gameObject.SetActive(value: false);
		yield return null;
		p3?.Invoke(obj: true);
		p2?.Invoke();
	}

	public static void SetUIStatePlay(CommonUIStateController p1, string p2, Action p3 = null, bool p4 = false, bool p5 = true)
	{
		if (p1 == null || string.IsNullOrEmpty(p2) || !p1.gameObject.activeSelf)
		{
			return;
		}
		if (p4)
		{
			LockUITask.ShowLockUI(LockUIType.GameLock);
		}
		p1.SetToUIStateExtra(p2, p2: false, p5, (bool flag) =>
		{
			if (p4)
			{
				LockUITask.HideLockUI();
			}
			if (p3 != null)
			{
				p3();
			}
		});
	}

	public static void UpdateTargetGoPosByReferenceGo(GameObject p1, GameObject p2, RectTransform p3, Camera p4)
	{
		if (p1 == null || p2 == null || p3 == null || p4 == null)
		{
			Debug.LogError("UpdateTargetGoPosByReferenceGo :: null parameter passed in.");
			return;
		}
		RectTransform rectTransform = p2.transform as RectTransform;
		RectTransform rectTransform2 = p1.transform as RectTransform;
		Vector3 vector = p4.WorldToScreenPoint(rectTransform.position);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(p3, vector, p4, out var localPoint);
		rectTransform2.anchoredPosition = new Vector2(localPoint.x, rectTransform2.anchoredPosition.y);
		LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform2);
		float num = rectTransform.rect.width / 2f + rectTransform2.rect.width / 2f;
		if (rectTransform.position.x > 0f)
		{
			num = 0f - num;
		}
		rectTransform2.anchoredPosition += new Vector2(num, 0f);
	}

	public static Vector2 WorldToLocalPosition(Vector3 p1, Camera p2, RectTransform p3, Camera p4)
	{
		return ScreenToLocalPosition(p2.WorldToScreenPoint(p1), p3, p4);
	}

	public static Vector2 ScreenToLocalPosition(Vector2 p1, RectTransform p2, Camera p3)
	{
		Vector2 localPoint = Vector2.zero;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(p2, p1, p3, out localPoint);
		return localPoint;
	}

	public static void SetGameObjectChildrenActive(GameObject p1, int p2)
	{
		if (!(p1 == null))
		{
			int childCount = p1.transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				p1.transform.GetChild(i).gameObject.SetActiveSafely(i < p2);
			}
		}
	}

	public static void SetSpriteSafely(this Image p1, string p2)
	{
		if (p1 != null)
		{
			p1.sprite = AssetUtility.GetAsset<Sprite>(p2);
		}
	}

	public static void SetImageGray(GameObject p1)
	{
		if (!(p1 == null))
		{
			Image[] componentsInChildren = p1.GetComponentsInChildren<Image>();
			Material asset = AssetUtility.GetAsset<Material>("Assets/GameProject/RuntimeAssets/UI/Material/GrayUIMaterial.mat");
			Image[] array = componentsInChildren;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].material = asset;
			}
		}
	}

	public static void SetImageDefault(GameObject p1)
	{
		if (!(p1 == null))
		{
			Image[] componentsInChildren = p1.GetComponentsInChildren<Image>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].material = null;
			}
		}
	}

	public static void SetImageMat(GameObject p1, string p2)
	{
		if (!(p1 == null))
		{
			Image[] componentsInChildren = p1.GetComponentsInChildren<Image>();
			Material asset = AssetUtility.GetAsset<Material>(p2);
			Image[] array = componentsInChildren;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].material = asset;
			}
		}
	}

	public static void SetTextGray(GameObject p1)
	{
		if (!(p1 == null))
		{
			Text[] componentsInChildren = p1.GetComponentsInChildren<Text>();
			Material asset = AssetUtility.GetAsset<Material>("Assets/GameProject/RuntimeAssets/UI/Material/GrayUIMaterial.mat");
			Text[] array = componentsInChildren;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].material = asset;
			}
		}
	}

	public static void SetWeakComp(GameObject p1)
	{
		if (!(p1 == null))
		{
			ColorWeaknessComp[] componentsInChildren = p1.GetComponentsInChildren<ColorWeaknessComp>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].ChangeSprite();
			}
		}
	}

	public static void SetTextDefault(GameObject p1)
	{
		if (!(p1 == null))
		{
			Text[] componentsInChildren = p1.GetComponentsInChildren<Text>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].material = null;
			}
		}
	}

	public static T FindChildComponent<T>(GameObject p1, string p2, bool p3 = true) where T : Component
	{
		if (p1 == null)
		{
			return null;
		}
		Transform transform = p1.transform.Find(p2);
		if (transform == null)
		{
			if (p3)
			{
				Debug.LogError("go name " + p1.name + "  find " + p2 + " not found.");
			}
			return null;
		}
		T component = transform.GetComponent<T>();
		if (component == null)
		{
			if (p3)
			{
				Debug.LogError(typeof(T).Name + " componnent not found.");
			}
			return null;
		}
		return component;
	}

	public static GameObject FindChildGameObject(GameObject p1, string p2, bool p3 = true)
	{
		if (p1 == null)
		{
			return null;
		}
		Transform transform = p1.transform.Find(p2);
		if (transform == null)
		{
			if (p3)
			{
				Debug.LogError(p2 + " not found.");
			}
			return null;
		}
		return transform.gameObject;
	}

	public static string AddColorTag(string p1, Color p2)
	{
		return $"<color=#{ColorUtility.ToHtmlStringRGBA(p2)}>{p1}</color>";
	}

	public static string AddColorTag(string p1, Color32 p2)
	{
		Color color = p2;
		return $"<color=#{ColorUtility.ToHtmlStringRGBA(color)}>{p1}</color>";
	}

	public static string AddColorTag(string p1, string p2 = "#F43028")
	{
		return $"<color={p2}>{p1}</color>";
	}

	public static string GetNumberStr(int p1, int p2, string p3 = "#F43028")
	{
		if (p2 > p1)
		{
			return $"<color={p3}>{p1}</color>/{p2}";
		}
		return $"{p1}/{p2}";
	}

	public static void SetNumberTextColor(Text p1, int p2, int p3, string p4 = "#F43028")
	{
		if (p1 == null)
		{
			Debug.Log("in SetNumberTextColor, txt is error !");
			return;
		}
		string numberStr = GetNumberStr(p2, p3, p4);
		p1.text = numberStr;
		p1.supportRichText = true;
	}

	public static void SetCurrecncyCost(Text p1, long p2, CurrencyType p3, Color32 p4, Color32 p5)
	{
		if (!(p1 == null) && GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			if (p4 == Color.clear)
			{
				p4 = Color.white;
			}
			if (p5 == Color.clear)
			{
				p5 = ColorYellow;
			}
			projectUPlayerContext.GamePlayer._0024ckD(p3);
			if (!GameStaticVar.gamePlayer._0024RkD(p3, p2))
			{
				p1.text = AddColorTag(p2.ToString(), p5);
			}
			else
			{
				p1.text = AddColorTag(p2.ToString(), p4);
			}
		}
	}

	public static bool IsCurrencyEnough(CurrencyType p1, long p2)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return true;
		}
		return projectUPlayerContext.GamePlayer._0024RkD(p1, p2);
	}

	public static long GetCurrencyLeft(CurrencyType p1, long p2)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return 0L;
		}
		return projectUPlayerContext.GamePlayer._0024ckD(p1) - p2;
	}

	public static string GetUIStateCurrentStateName(CommonUIStateController p1)
	{
		if (p1 == null)
		{
			return string.Empty;
		}
		UIStateDesc currentUIState = p1.GetCurrentUIState();
		if (currentUIState != null)
		{
			return currentUIState.StateName;
		}
		return string.Empty;
	}

	public static UITaskBase FindUITaskWithType(Type p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return UIManager.Instance.FindUITaskWithName(p1.Name);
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

	public static bool CheckFunctionOpen(GameObject p1)
	{
		if (p1 == null)
		{
			return true;
		}
		FunctionOpenCompoment component = p1.GetComponent<FunctionOpenCompoment>();
		if (component == null)
		{
			return true;
		}
		return CheckFunctionOpen(component.functionType);
	}

	public static void SetNormalizeOfScrollIndex(ScrollRect p1, int p2, int p3)
	{
		if (!(p1 == null))
		{
			int index = ((!p1.horizontal) ? 1 : 0);
			LayoutRebuilder.ForceRebuildLayoutImmediate(p1.content);
			Vector2 size = p1.content.rect.size;
			Vector2 size2 = p1.viewport.rect.size;
			Vector2 normalizedPosition = p1.normalizedPosition;
			normalizedPosition.set_Item(index, Mathf.Clamp01((float)p2 / (float)p3 * size.get_Item(index) / (size.get_Item(index) - size2.get_Item(index))));
			if (!p1.horizontal)
			{
				normalizedPosition.set_Item(index, 1f - normalizedPosition.get_Item(index));
			}
			p1.normalizedPosition = normalizedPosition;
		}
	}

	public static void RefreshItemCtrlByDropGroup(CommonItemIconUIController p1, int p2, bool p3, Action<CommonItemIconUIController, ItemInfo> p4 = null)
	{
		if (!(p1 == null))
		{
			m_tempItemInfoList.Clear();
			AddItemInfoToListByDropGroup(p2, m_tempItemInfoList);
			if (m_tempItemInfoList.Count > 0)
			{
				ItemInfo itemInfo = m_tempItemInfoList.get_Item(0);
				p1.SetItemInfo(itemInfo, p3 && itemInfo.Count > 0);
				p4?.Invoke(p1, itemInfo);
			}
			m_tempItemInfoList.Clear();
		}
	}

	public static void RefreshItemCtrlListByDropGroup(List<CommonItemIconUIController> p1, int p2, bool p3 = false, Comparison<ItemInfo> p4 = null, int p5 = 0, Action<CommonItemIconUIController, ItemInfo> p6 = null)
	{
		m_tempIntList.Add(p2);
		RefreshItemCtrlListByDropGroupList(p1, m_tempIntList, p3, p4, p5, p6);
		m_tempIntList.Clear();
	}

	public static void RefreshItemCtrlListByDropGroupList(List<CommonItemIconUIController> p1, List<int> p2, bool p3 = false, Comparison<ItemInfo> p4 = null, int p5 = 0, Action<CommonItemIconUIController, ItemInfo> p6 = null)
	{
		for (int i = 0; i < p2.Count; i++)
		{
			AddItemInfoToListByDropGroup(p2.get_Item(i), m_tempItemInfoList);
		}
		if (p4 != null)
		{
			m_tempItemInfoList.Sort(p4);
		}
		else
		{
			m_tempItemInfoList.Sort(OnBagItemSort);
		}
		RefreshItemCtrlList(p1, m_tempItemInfoList, p3, p5, p6);
		m_tempItemInfoList.Clear();
	}

	public static void RefreshItemCtrlList(List<CommonItemIconUIController> p1, List<ItemInfo> p2, bool p3 = false, int p4 = 0, Action<CommonItemIconUIController, ItemInfo> p5 = null)
	{
		for (int i = p4; i < p1.Count; i++)
		{
			if (i < p2.Count)
			{
				ItemInfo itemInfo = p2.get_Item(i);
				CommonItemIconUIController commonItemIconUIController = p1.get_Item(i);
				commonItemIconUIController.SetItemInfo(itemInfo, p3 && itemInfo.Count > 0);
				commonItemIconUIController.SetActiveSafely(p2: true);
				p5?.Invoke(commonItemIconUIController, itemInfo);
			}
			else
			{
				p1.get_Item(i).SetActiveSafely(p2: false);
			}
		}
	}

	public static void RefreshItemPoolByDropGroup(GameObjectPool p1, int p2, bool p3 = false, Comparison<ItemInfo> p4 = null, bool p5 = true, Action<CommonItemIconUIController, ItemInfo> p6 = null)
	{
		m_tempIntList.Add(p2);
		RefreshItemPoolByDropGroupList(p1, m_tempIntList, p3, p4, p5, p6);
		m_tempIntList.Clear();
	}

	public static void RefreshItemPoolByDropGroupList(GameObjectPool p1, List<int> p2, bool p3 = false, Comparison<ItemInfo> p4 = null, bool p5 = true, Action<CommonItemIconUIController, ItemInfo> p6 = null)
	{
		for (int i = 0; i < p2.Count; i++)
		{
			AddItemInfoToListByDropGroup(p2.get_Item(i), m_tempItemInfoList);
		}
		if (p4 != null)
		{
			m_tempItemInfoList.Sort(p4);
		}
		else
		{
			m_tempItemInfoList.Sort(OnBagItemSort);
		}
		RefreshItemPool(p1, m_tempItemInfoList, p3, p5, p6);
		m_tempItemInfoList.Clear();
	}

	public static void RefreshItemPool(GameObjectPool p1, List<ItemInfo> p2, bool p3 = false, bool p4 = true, Action<CommonItemIconUIController, ItemInfo> p5 = null, GameObject p6 = null)
	{
		if (p4)
		{
			p1.ReleaseAll();
		}
		for (int i = 0; i < p2.Count; i++)
		{
			ItemInfo itemInfo = p2.get_Item(i);
			CommonItemIconUIController commonItemIconUIController = p1.FetchComponent<CommonItemIconUIController>(p6);
			commonItemIconUIController.SetItemInfo(itemInfo, p3 && itemInfo.Count > 0);
			p5?.Invoke(commonItemIconUIController, itemInfo);
		}
	}

	public static void AddItemInfoToListByDropGroup(int p1, List<ItemInfo> p2)
	{
		ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(p1);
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
					AddRangeItemInfoToList(configDataRandomDropRewardInfo.ShowItems, p2);
				}
			}
			{
				foreach (int constantDropId in configDataDropGroupInfo.ConstantDropIds)
				{
					ConfigDataDropRewardInfo configDataDropRewardInfo = ConfigDataLoader.Instance.GetConfigDataDropRewardInfo(constantDropId);
					if (configDataDropRewardInfo != null && configDataDropRewardInfo.DropRewards != null)
					{
						AddRangeItemInfoToList(configDataDropRewardInfo.DropRewards, p2);
					}
				}
				return;
			}
		}
		if (configDataDropGroupInfo.ShowItems != null)
		{
			AddRangeItemInfoToList(configDataDropGroupInfo.ShowItems, p2);
		}
	}

	public static int OnBagItemSort(ItemInfo p1, ItemInfo p2)
	{
		return OnBagItemSort(p1.ItemId, p1.ItemType, p2.ItemId, p2.ItemType);
	}

	public static int OnBagItemSort(BagItem p1, BagItem p2)
	{
		return OnBagItemSort(p1.m_itemId, p1.m_type, p2.m_itemId, p2.m_type);
	}

	public static int OnBagItemSort(int p1, ItemType p2, int p3, ItemType p4)
	{
		int num = 0;
		num = GetItemSortValue(p3, p4).CompareTo(GetItemSortValue(p1, p2));
		if (num == 0)
		{
			num = GetItemRarity(p3, p4).CompareTo(GetItemRarity(p1, p2));
			if (num == 0)
			{
				num = p3.CompareTo(p1);
			}
		}
		return num;
	}

	private static void AddRangeItemInfoToList(List<ItemInfo> p1, List<ItemInfo> p2)
	{
		if (p1 != null)
		{
			for (int i = 0; i < p1.Count; i++)
			{
				AddItemInfoToList(p1.get_Item(i), p2);
			}
		}
	}

	public static void AddBagItemList(IEnumerable<BagItem> p1, List<BagItem> p2)
	{
		foreach (BagItem item in p1)
		{
			BagItem bagItem = null;
			for (int i = 0; i < p2.Count; i++)
			{
				if (p2.get_Item(i).m_itemId == item.m_itemId && p2.get_Item(i).m_type == item.m_type)
				{
					bagItem = p2.get_Item(i);
					break;
				}
			}
			if (bagItem != null)
			{
				if (m_tempBagItemList.Contains(bagItem))
				{
					p2.Remove(bagItem);
					bagItem = new BagItem(bagItem);
					p2.Add(bagItem);
				}
				bagItem.m_count += item.m_count;
			}
			else
			{
				p2.Add(item);
				m_tempBagItemList.Add(item);
			}
		}
		m_tempBagItemList.Clear();
	}

	private static void AddItemInfoToList(ItemInfo p1, List<ItemInfo> p2)
	{
		ItemInfo itemInfo = null;
		int index = -1;
		for (int i = 0; i < p2.Count; i++)
		{
			ItemInfo itemInfo2 = p2.get_Item(i);
			if (itemInfo2.ItemId == p1.ItemId && itemInfo2.ItemType == p1.ItemType)
			{
				itemInfo = itemInfo2;
				index = i;
				break;
			}
		}
		if (itemInfo == null)
		{
			p2.Add(p1);
		}
		else if (itemInfo.Count > 0 && p1.Count > 0)
		{
			ItemInfo itemInfo3 = new ItemInfo();
			itemInfo3.ItemType = p1.ItemType;
			itemInfo3.ItemId = p1.ItemId;
			itemInfo3.Count = itemInfo.Count + p1.Count;
			p2.set_Item(index, itemInfo3);
		}
		else if ((itemInfo.Count != -1 || p1.Count != -1) && itemInfo.Count != 0)
		{
			if (p1.Count == 0)
			{
				p2.set_Item(index, p1);
				return;
			}
			ItemInfo itemInfo4 = new ItemInfo();
			itemInfo4.ItemType = p1.ItemType;
			itemInfo4.ItemId = p1.ItemId;
			itemInfo4.Count = 0;
			p2.set_Item(index, itemInfo4);
		}
	}

	public static string GetChildGameObjectPath(GameObject p1, GameObject p2)
	{
		string text = p2.name;
		Transform transform = p2.transform;
		while (transform.parent != null)
		{
			text = transform.parent.gameObject.name + "/" + text;
			transform = transform.parent;
			if (transform == p1)
			{
				break;
			}
		}
		return text;
	}

	public static bool CheckFunctionOpen(GameFunctionType p1, bool p2 = true)
	{
		if (p1 == GameFunctionType.GameFunctionType_Appoint)
		{
			return false;
		}
		if (GameManager.Instance == null || GameManager.Instance.PlayerContext == null)
		{
			return true;
		}
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			int p3 = 0;
			bool flag = projectUPlayerContext.GamePlayer._0024dVD(p1, out p3);
			if (!flag & p2)
			{
				CommonUtility.ShoGameFunctionOpenMessage(p1);
			}
			return flag;
		}
		return true;
	}

	public static bool CheckFunctionGMTClose(ClientFuncEntry p1, bool p2 = true)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return true;
		}
		bool flag = projectUPlayerContext.GamePlayer._0024pVd(p1);
		if (p2 & flag)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_TempBlockFunctionTip));
		}
		return flag;
	}

	public static bool CheckFunctionGMTClose(LockedGameFunction p1, int p2, bool p3 = true, string p4 = null)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return true;
		}
		bool flag = projectUPlayerContext.GamePlayer._0024rXd(p1, p2, p4);
		if (p3 & flag)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_TempBlockFunctionTip));
		}
		return flag;
	}

	public static bool CheckFunOtherCond(GameFunctionType p1, int p2 = 0)
	{
		switch (p1)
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
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo2 = backFlowActivityBase2._0024Fke();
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
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = backFlowActivityBase._0024Fke();
			if (configDataOperationalActivityInfo == null || configDataOperationalActivityInfo.OperationalActivityParms.Count == 0)
			{
				return false;
			}
			return configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P3 == 1;
		}
		case GameFunctionType.GameFunctionType_SevenActivity:
			return !GameStaticVar.gamePlayer._0024sYD();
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
			bool p3 = false;
			DateTime p4 = DateTime.MaxValue;
			XianJianChallengeUtils.GetBossChallegneOpen(ref p3, ref p4);
			return p3;
		}
		case GameFunctionType.GameFunctionType_CatDiceTable:
			return RotaryTableUtils.CanEnterDice();
		case GameFunctionType.GameFunctionType_BaoQingTian:
			return BaoQTUtilty.IsActivityOpen();
		case GameFunctionType.GameFunctionType_MidAutumn:
			return MidAutumnActivityUtils.IsActivityOpen(p1: false);
		case GameFunctionType.GameFunctionType_BossChallengeExBattle:
			return NewBossChallengeUtils.IsNewBossChallengeOpen(p1: false);
		case GameFunctionType.GameFunctionType_WebActivityJump:
			return OperateActivityUIUtil.GetActivityInfo(p2) != null;
		case GameFunctionType.GameFunctionType_GreenSnake:
			return !GreenSnakeUtils.IsActivityEnd();
		case GameFunctionType.GameFunctionType_TianDiZhanJi:
			return TianDiZhanJiUtils.IsActivityOpen();
		case GameFunctionType.GameFunctionType_QuShuiLiuShang:
			return QuShuiLiuShangUIHelper.IsActivityOpen(p1: false);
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

	public static bool CanShowAchievement(BattleType p1, bool p2)
	{
		switch (p1)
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
			return !p2;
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

	public static string GetAskRaraImg(Rarity p1)
	{
		return p1 switch
		{
			Rarity.Rarity_N => "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/N.png@N", 
			Rarity.Rarity_R => "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/R.png@R", 
			Rarity.Rarity_SR => "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/SR.png@SR", 
			Rarity.Rarity_SSR => "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/SSR.png@SSR", 
			_ => "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Frame/SR.png@SR", 
		};
	}

	public static void SetRareImg(Image p1, Rarity p2, int p3 = 0)
	{
		CommonUIStateController commonUIStateController = null;
		if (p3 > 0)
		{
			commonUIStateController = p1.GetComponent<CommonUIStateController>();
			if (commonUIStateController != null)
			{
				commonUIStateController.SetToUIStateExtra("Normal");
			}
		}
		string p4;
		switch (p2)
		{
		case Rarity.Rarity_N:
			p4 = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_N.png@Font_N";
			break;
		case Rarity.Rarity_R:
			p4 = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_R.png@Font_R";
			break;
		case Rarity.Rarity_SR:
			p4 = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_SR.png@Font_SR";
			break;
		case Rarity.Rarity_SSR:
		{
			bool flag = CharacterUtil.IsURLCollectionChr(p3);
			p4 = (flag ? "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_ULR.png@Font_ULR" : "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_SSR.png@Font_SSR");
			if (commonUIStateController != null)
			{
				commonUIStateController.SetToUIStateExtra(flag ? "ULR" : "Normal");
			}
			break;
		}
		default:
			p4 = "Assets/GameProject/RuntimeAssets/UI/UIImage/CommonImage_ABS/Font/Font_SR.png@Font_SR";
			break;
		}
		p1.sprite = AssetUtility.GetSprite(p4);
	}

	public static void SetCharacterRareBg(Image p1, Rarity p2, int p3 = 0)
	{
		p1.sprite = AssetUtility.GetSprite(p2 switch
		{
			Rarity.Rarity_N => "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_HeroN.png@Frame_HeroN", 
			Rarity.Rarity_R => "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_HeroR.png@Frame_HeroR", 
			Rarity.Rarity_SR => "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_HeroSR.png@Frame_HeroSR", 
			Rarity.Rarity_SSR => CharacterUtil.IsURLCollectionChr(p3) ? "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_HeroULR.png@Frame_HeroULR" : "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_HeroSSR.png@Frame_HeroSSR", 
			_ => "Assets/GameProject/RuntimeAssets/UI/UIImage/HeroFrame_ABS/Frame_HeroSR.png@Frame_HeroSR", 
		});
	}

	public static string RarityName(Rarity p1)
	{
		return ConfigDataUtils._0024Shb(ConfigDataLoader.Instance.GetConfigDataRarityInfo((int)p1).NameStrKey);
	}

	public static string GetRarityStateName(Rarity p1, int p2 = 0)
	{
		switch (p1)
		{
		case Rarity.Rarity_R:
			return "R";
		case Rarity.Rarity_SR:
			return "SR";
		case Rarity.Rarity_SSR:
			if (!CharacterUtil.IsURLCollectionChr(p2))
			{
				return "SSR";
			}
			return "LLR";
		default:
			return "N";
		}
	}

	public static ConfigDataCharacterShowInfo GetCharacterShowInfo(int p1, int p2)
	{
		return ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1)?.GetCharacterShowInfo(p2);
	}

	public static ConfigDataCharacterShowInfo GetCharacterShowInfoByHeadIcon(long p1, long p2 = 0L)
	{
		long p3 = ((p2 <= 0) ? p1 : p2);
		int p4 = HeadIconTools.GetHeadPortrait(p3);
		int charSkin = HeadIconTools.GetCharSkin(p3);
		if (charSkin != 0)
		{
			return ConfigDataLoader.Instance.GetCharacterShowInfoByHeadSkinId(charSkin);
		}
		ConfigDataCustomizedHeadInfo configDataCustomizedHeadInfo = ConfigDataLoader.Instance.GetConfigDataCustomizedHeadInfo(p4);
		if (configDataCustomizedHeadInfo != null && configDataCustomizedHeadInfo.HeadType == HeadIconType.HeadIconType_Customized)
		{
			p4 = 100100000;
		}
		return GetCharacterShowInfo(p4, 0);
	}

	public static string GetPlayerHeadIconImageName(int p1, int p2 = 0)
	{
		ConfigDataCharacterShowInfo characterShowInfo = GetCharacterShowInfo(p1, p2);
		if (characterShowInfo != null)
		{
			return characterShowInfo.Head;
		}
		return string.Empty;
	}

	public static string GetHeadIconNameByHeadIcon(long p1, long p2 = 0L)
	{
		ConfigDataCharacterShowInfo characterShowInfoByHeadIcon = GetCharacterShowInfoByHeadIcon(p1, p2);
		if (characterShowInfoByHeadIcon == null)
		{
			return string.Empty;
		}
		return characterShowInfoByHeadIcon.Head;
	}

	public static string GetPlayerSmallHeadIconImageName(int p1, int p2 = 0)
	{
		ConfigDataCustomizedHeadInfo configDataCustomizedHeadInfo = ConfigDataLoader.Instance.GetConfigDataCustomizedHeadInfo(p1);
		if (configDataCustomizedHeadInfo != null && configDataCustomizedHeadInfo.HeadType == HeadIconType.HeadIconType_Customized)
		{
			return configDataCustomizedHeadInfo.ResourcePath;
		}
		ConfigDataCharacterShowInfo characterShowInfo = GetCharacterShowInfo(p1, p2);
		if (characterShowInfo == null)
		{
			return string.Empty;
		}
		return characterShowInfo.CircleHead;
	}

	public static string GetHeadSmallIconNameByHeadIcon(long p1)
	{
		int headPortrait = HeadIconTools.GetHeadPortrait(p1);
		ConfigDataCustomizedHeadInfo configDataCustomizedHeadInfo = ConfigDataLoader.Instance.GetConfigDataCustomizedHeadInfo(headPortrait);
		if (configDataCustomizedHeadInfo != null && configDataCustomizedHeadInfo.HeadType == HeadIconType.HeadIconType_Customized)
		{
			return configDataCustomizedHeadInfo.ResourcePath;
		}
		ConfigDataCharacterShowInfo characterShowInfoByHeadIcon = GetCharacterShowInfoByHeadIcon(p1, 0L);
		if (characterShowInfoByHeadIcon == null)
		{
			return string.Empty;
		}
		return characterShowInfoByHeadIcon.CircleHead;
	}

	public static string GetPlayerHeadFrameName(int p1)
	{
		ConfigDataHeadFrameInfo configDataHeadFrameInfo = ConfigDataLoader.Instance.GetConfigDataHeadFrameInfo(p1);
		if (configDataHeadFrameInfo != null)
		{
			return configDataHeadFrameInfo.ResourcePath;
		}
		return string.Empty;
	}

	public static string GetHeadRarityPathByHeadIcon(long p1)
	{
		int num = HeadIconTools.GetCharRarity(p1);
		if (CharacterUtil.IsURLCollectionChr(HeadIconTools.GetHeadPortrait(p1)))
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

	public static string GetPlayerNameplate(int p1)
	{
		ConfigDataNameplateInfo configDataNameplateInfo = ConfigDataLoader.Instance.GetConfigDataNameplateInfo(p1);
		if (configDataNameplateInfo != null)
		{
			return configDataNameplateInfo.ResourcePath;
		}
		int p2 = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_DefaultNameplate);
		configDataNameplateInfo = ConfigDataLoader.Instance.GetConfigDataNameplateInfo(p2);
		if (configDataNameplateInfo == null)
		{
			return string.Empty;
		}
		return configDataNameplateInfo.ResourcePath;
	}

	public static string GetPlayerBadge(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataBadgeInfo(p1)?.ResourcePath;
	}

	public static void SetCircleRarityImgByCharId(int p1, Rarity p2, Image p3)
	{
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1) != null)
		{
			if (CharacterUtil.IsURLCollectionChr(p1))
			{
				p2++;
			}
			ConfigDataRarityInfo configDataRarityInfo = ConfigDataLoader.Instance.GetConfigDataRarityInfo((int)p2);
			if (configDataRarityInfo != null)
			{
				p3.sprite = AssetUtility.GetSprite(configDataRarityInfo.HeroCircleBg);
			}
		}
	}

	public static void SetCircleRarityImg(int p1, Image p2)
	{
		ConfigDataRarityInfo configDataRarityInfo = ConfigDataLoader.Instance.GetConfigDataRarityInfo(p1);
		if (configDataRarityInfo != null)
		{
			p2.sprite = AssetUtility.GetSprite(configDataRarityInfo.HeroCircleBg);
		}
	}

	public static string GetSpinePathByHeadIcon(long p1, long p2)
	{
		ConfigDataCharacterShowInfo characterShowInfoByHeadIcon = GetCharacterShowInfoByHeadIcon(p1, p2);
		if (characterShowInfoByHeadIcon == null)
		{
			return string.Empty;
		}
		return characterShowInfoByHeadIcon.Spine;
	}

	public static void SetPlayerHead(UserSummary p1, Image p2, Image p3, Transform p4, bool p5 = true)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			if (p1 == null || p1.UserId == projectUPlayerContext.GamePlayer._0024qkD())
			{
				bool flag = projectUPlayerContext.GamePlayer._0024MkD(PeakArenaFlag.HeadIcon);
				SetPlayerHeadIcon(projectUPlayerContext.GamePlayer._0024yjD(), p2, p3, p4, p5: false, !flag);
			}
			else
			{
				bool p6 = p5 && !p1.Online;
				SetPlayerHeadIcon(p1, p2, p3, p4, p6);
			}
		}
	}

	public static void SetPlayerHeadIcon(UserSummary p1, Image p2, Image p3, Transform p4, bool p5 = false)
	{
		SetPlayerHeadIcon(p1.HeadIcon, p2, p3, p4, p5, !p1._0024ZIb(PeakArenaFlag.HeadIcon));
	}

	public static void SetSelfPlayerHeadIcon(long p1, Image p2, Image p3, Transform p4, bool p5 = false)
	{
		bool p6 = !GameStaticVar.gamePlayer._0024MkD(PeakArenaFlag.HeadIcon);
		SetPlayerHeadIcon(p1, p2, p3, p4, p5, p6);
	}

	public static void SetPlayerHeadIcon(long p1, Image p2, Image p3, Transform p4, bool p5 = false, bool p6 = false)
	{
		if (p2 == null)
		{
			return;
		}
		string headRarityPathByHeadIcon = GetHeadRarityPathByHeadIcon(p1);
		if (p3 != null)
		{
			if (string.IsNullOrEmpty(headRarityPathByHeadIcon))
			{
				p3.enabled = false;
			}
			else
			{
				p3.enabled = true;
				p3.sprite = AssetUtility.GetSprite(headRarityPathByHeadIcon);
			}
		}
		p2.sprite = AssetUtility.GetSprite(GetHeadSmallIconNameByHeadIcon(p1));
		if (p5)
		{
			Material asset = AssetUtility.GetAsset<Material>("Assets/GameProject/RuntimeAssets/UI/Material/GrayUIMaterial.mat");
			if (p3 != null)
			{
				p3.material = asset;
			}
			p2.material = asset;
		}
		else
		{
			if (p3 != null)
			{
				p3.material = null;
			}
			p2.material = null;
		}
		SetPlayerHeadFrame(p4, HeadIconTools.GetHeadFrame(p1), p5 ? "Grey" : "Normal", p6);
	}

	public static GameObject SetSelfPlayerHeadFrame(Transform p1, int p2, string p3 = "Normal")
	{
		if (p1 == null)
		{
			return null;
		}
		bool p4 = !GameStaticVar.gamePlayer._0024MkD(PeakArenaFlag.HeadIcon);
		return SetPlayerHeadFrame(p1, p2, p3, p4);
	}

	public static GameObject SetPlayerHeadFrame(Transform p1, int p2, string p3 = "Normal", bool p4 = false)
	{
		if (p1 == null)
		{
			return null;
		}
		GameObjectUtility.DestroyChildren(p1.gameObject);
		string playerHeadFrameName = GetPlayerHeadFrameName(p2);
		ConfigDataHeadFrameInfo configDataHeadFrameInfo = ConfigDataLoader.Instance.GetConfigDataHeadFrameInfo(p2);
		if (string.IsNullOrEmpty(playerHeadFrameName))
		{
			return null;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(playerHeadFrameName);
		if (asset == null)
		{
			return null;
		}
		GameObject gameObject = GameObjectUtility.CloneGameObject(asset, p1);
		CommonUIStateController componentInChildren = gameObject.GetComponentInChildren<CommonUIStateController>();
		if (componentInChildren != null)
		{
			componentInChildren.SetToUIStateExtra(p3);
		}
		GameObject gameObject2 = GameObjectUtility.FindChildGameObject_R(gameObject, "SessionGroup");
		GameObject gameObject3 = GameObjectUtility.FindChildGameObject_R(gameObject, "TitleGroup");
		if (gameObject2 != null && gameObject3 != null && configDataHeadFrameInfo != null)
		{
			gameObject2.SetActiveSafely(p4);
			gameObject3.SetActiveSafely(p4);
		}
		return gameObject;
	}

	public static GameObject SetPlayerNameplate(Transform p1, int p2)
	{
		if (p1 == null)
		{
			return null;
		}
		GameObjectUtility.DestroyChildren(p1.gameObject);
		string playerNameplate = GetPlayerNameplate(p2);
		if (string.IsNullOrEmpty(playerNameplate))
		{
			return null;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(playerNameplate);
		if (asset == null)
		{
			return null;
		}
		return GameObjectUtility.CloneGameObject(asset, p1);
	}

	public static GameObject SetPlayerBadge(Transform p1, int p2)
	{
		if (p1 == null)
		{
			return null;
		}
		GameObjectUtility.DestroyChildren(p1.gameObject);
		string playerBadge = GetPlayerBadge(p2);
		if (string.IsNullOrEmpty(playerBadge))
		{
			return null;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(playerBadge);
		if (asset == null)
		{
			return null;
		}
		return GameObjectUtility.CloneGameObject(asset, p1);
	}

	public static GameObject SetCharacterName(Transform p1, ConfigDataCharacterShowInfo p2)
	{
		if (p1 == null)
		{
			return null;
		}
		GameObjectUtility.DestroyChildren(p1.gameObject);
		string nameImgPrefab = p2.NameImgPrefab;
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
		gameObject.transform.SetParent(p1, worldPositionStays: false);
		return gameObject;
	}

	public static void SetCharacterPropImg(Image p1, PropertiesId p2)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)p2);
		if (configDataPropertiesInfo == null)
		{
			Debug.LogError("in  SetCharacterPropImg , get conf error !");
			return;
		}
		string smallIconImage = configDataPropertiesInfo.SmallIconImage;
		if (!string.IsNullOrEmpty(smallIconImage))
		{
			p1.sprite = AssetUtility.GetSprite(smallIconImage);
		}
	}

	public static void SetRankImage(int p1, Image p2, Text p3)
	{
		if (p1 <= 3)
		{
			p2.SetActiveSafely(p2: true);
			p3.SetActiveSafely(p2: false);
			string p4 = "Assets/GameProject/RuntimeAssets/UI/UIImage/TopArenaImage_ABS/Font_JiJun.png@Font_JiJun";
			switch (p1)
			{
			case 1:
				p4 = "Assets/GameProject/RuntimeAssets/UI/UIImage/TopArenaImage_ABS/Font_GuanJun.png@Font_GuanJun";
				break;
			case 2:
				p4 = "Assets/GameProject/RuntimeAssets/UI/UIImage/TopArenaImage_ABS/Font_YaJun.png@Font_YaJun";
				break;
			}
			p2.sprite = AssetUtility.GetSprite(p4);
			p3.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaKOGrade), p1);
		}
		else
		{
			p2.SetActiveSafely(p2: false);
			p3.SetActiveSafely(p2: true);
			p3.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaKOGrade), p1);
		}
	}

	public static string GetItemFrame(Rarity p1)
	{
		string result = string.Empty;
		switch (p1)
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
	public static ItemUIInfo GetItemUIInfo(int p1, ItemType p2)
	{
		ItemUIInfo result = default;
		if (p2 == ItemType.ItemType_Character)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
			result.m_rare = (int)configDataCharacterInfo.Rarity;
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId);
			result.m_icon = configDataCharacterShowInfo.CircleHead;
			result.m_desc = ConfigDataUtils._0024Shb(configDataCharacterInfo.CharacterDescStrKey);
			result.m_name = ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey);
			result.m_rareImgStr = GetItemFrame(configDataCharacterInfo.Rarity);
			result.m_funType = ItemFunType.ItemFunType_None;
			result.m_sort = (int)(10000 + p2);
		}
		else
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
			if (configDataItemInfo == null)
			{
				result.m_name = "？？？";
			}
			else
			{
				result.m_rare = (int)configDataItemInfo.Rarity;
				result.m_icon = configDataItemInfo.ItemIcon;
				result.m_specialTagIcon = configDataItemInfo.SpecialTagIcon;
				result.m_desc = ConfigDataUtils._0024Shb(configDataItemInfo.ItemDescStrKey);
				result.m_name = ConfigDataUtils._0024Shb(configDataItemInfo.ItemNameStrKey);
				result.m_rareImgStr = GetItemFrame(configDataItemInfo.Rarity);
				result.m_funType = configDataItemInfo.FunType;
				result.m_sort = configDataItemInfo.RewardSortIndex;
				if (p2 == ItemType.ItemType_Soul)
				{
					ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(p1);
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

	public static Rarity GetItemRarity(int p1, ItemType p2)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		switch (p2)
		{
		case ItemType.ItemType_Character:
		{
			ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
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
			ConfigDataBagInfo.CharFragmentID2CharID.TryGetValue(p1, out value);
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

	public static void SetItemRarityIcon(Image p1, int p2, ItemType p3 = ItemType.ItemType_Unknow)
	{
		if (!(p1 == null))
		{
			Rarity itemRarity = GetItemRarity(p2, p3);
			p1.sprite = AssetUtility.GetSprite(GetItemFrame(itemRarity));
		}
	}

	public static string GetItemIcon(int p1, ItemType p2)
	{
		if (p2 == ItemType.ItemType_Character)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ((configDataCharacterInfo != null) ? ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId) : null);
			if (configDataCharacterShowInfo == null)
			{
				return string.Empty;
			}
			return configDataCharacterShowInfo.CircleHead;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo == null)
		{
			return string.Empty;
		}
		return configDataItemInfo.ItemIcon;
	}

	public static string GetItemName(int p1, ItemType p2)
	{
		if (p2 == ItemType.ItemType_Character)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
			if (configDataCharacterInfo == null)
			{
				return string.Empty;
			}
			return configDataCharacterInfo.Name;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo == null)
		{
			return string.Empty;
		}
		return configDataItemInfo.ItemName;
	}

	public static string GetItemDesc(int p1, ItemType p2)
	{
		if (p2 == ItemType.ItemType_Character)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
			if (configDataCharacterInfo == null)
			{
				return string.Empty;
			}
			return configDataCharacterInfo.CharacterDesc;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo == null)
		{
			return string.Empty;
		}
		return configDataItemInfo.ItemDesc;
	}

	public static int GetItemSortValue(int p1, ItemType p2)
	{
		if (p2 == ItemType.ItemType_Character)
		{
			return (int)(10000 + p2);
		}
		return ConfigDataLoader.Instance.GetConfigDataItemInfo(p1)?.RewardSortIndex ?? 0;
	}

	public static ItemFunType GetItemFunType(int p1, ItemType p2)
	{
		if (p2 == ItemType.ItemType_Character)
		{
			return ItemFunType.ItemFunType_None;
		}
		return ConfigDataLoader.Instance.GetConfigDataItemInfo(p1)?.FunType ?? ItemFunType.ItemFunType_None;
	}

	public static void SetItemIcon(Image p1, int p2, ItemType p3 = ItemType.ItemType_Unknow)
	{
		if (p1 == null)
		{
			return;
		}
		string p4 = null;
		if (p3 == ItemType.ItemType_Character)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2);
			p4 = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataCharacterInfo.CharacterShowId).Head;
		}
		else
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p2);
			if (configDataItemInfo != null)
			{
				p4 = configDataItemInfo.ItemIcon;
			}
		}
		p1.sprite = AssetUtility.GetSprite(p4);
	}

	public static List<GetPathData> GetItemPathDataList(int p1, ItemType p2)
	{
		return ConfigDataLoader.Instance.GetConfigDataItemInfo(p1)?.GetPathList;
	}

	public static void CollectItemsSprite(List<BagItem> p1, List<string> p2)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (BagItem item in p1)
		{
			string itemIcon = GetItemIcon(item.m_itemId, item.m_type);
			if (!string.IsNullOrEmpty(itemIcon))
			{
				p2.Add(itemIcon);
			}
		}
	}

	public static BagType GetBagTypeByItemType(ItemType p1)
	{
		foreach (KeyValuePair<int, ConfigDataItemType2BagType> item in ConfigDataLoader.Instance.GetAllConfigDataItemType2BagType())
		{
			if (item.Value.ItemType == p1)
			{
				return item.Value.BagType;
			}
		}
		return BagType.BagType_Item;
	}

	public static void SetCurrencyImg(Image p1, CurrencyType p2)
	{
		if (!(p1 == null))
		{
			ConfigDataCurrencyInfo configDataCurrencyInfo = ConfigDataCurrencyInfo.Type2Data.get_Item(p2);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataCurrencyInfo.ID);
			if (configDataItemInfo != null && !string.IsNullOrEmpty(configDataItemInfo.ItemIcon))
			{
				p1.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			}
		}
	}

	public static int GetInputFieldCharacterLimit(int p1)
	{
		if (p1 > 0)
		{
			if (Application.platform == RuntimePlatform.IPhonePlayer)
			{
				return p1 + 4;
			}
			return p1;
		}
		return 0;
	}

	public static string DateTimeToString(DateTime p1)
	{
		return p1.ToString("yyyy/MM/dd");
	}

	public static string DateTimeToString2(DateTime p1)
	{
		return p1.ToString("yyyy:MM:dd");
	}

	public static string DateTimeHoursString(DateTime p1)
	{
		return p1.ToString("HH:mm:ss");
	}

	public static string DateTimeMinuteString(DateTime p1)
	{
		return p1.ToString("yyyy/MM/dd HH:mm");
	}

	public static string DateTimeToStringNoYear(DateTime p1)
	{
		return p1.ToString("MM/dd");
	}

	public static void SetDailyRewardCount(Text p1, int p2, int p3)
	{
		if (p2 == 0)
		{
			p1.text = AddColorTag(p2.ToString(), new Color32(220, 10, 10, byte.MaxValue)) + "/" + p3;
		}
		else
		{
			p1.text = p2 + "/" + p3;
		}
	}

	public static void SetDailyChallengeCount(Text p1, int p2, int p3)
	{
		string text = ((p3 <= 0) ? "∞" : p3.ToString());
		if (p2 == 0)
		{
			p1.text = AddColorTag(p2.ToString(), new Color32(220, 10, 10, byte.MaxValue)) + "/" + text;
		}
		else
		{
			p1.text = p2 + "/" + p3;
		}
	}

	public static string TimeSpanToString(TimeSpan p1, bool p2 = false, StringBuilder p3 = null)
	{
		string value = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Day);
		string value2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Hour);
		string value3 = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Minute);
		string value4 = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Second);
		if (p3 == null)
		{
			p3 = new StringBuilder();
		}
		if (p1.Days > 0)
		{
			p3.Append(p1.Days.ToString());
			p3.Append(value);
			p3.Append(p1.Hours.ToString());
			p3.Append(value2);
		}
		else if (p1.Hours > 0)
		{
			p3.Append(p1.Hours.ToString());
			p3.Append(value2);
			p3.Append(p1.Minutes.ToString());
			p3.Append(value3);
		}
		else
		{
			if (p1.Minutes == 0 && p1.Seconds == 0)
			{
				p3.Append("0");
				p3.Append(value3);
				return p3.ToString();
			}
			if (p1.Minutes == 0)
			{
				if (p2)
				{
					p3.Append(p1.Seconds.ToString());
					p3.Append(value4);
				}
				else
				{
					p3.Append("1");
					p3.Append(value3);
				}
			}
			else
			{
				p3.Append(p1.Minutes.ToString());
				p3.Append(value3);
			}
		}
		return p3.ToString();
	}

	public static string RefreshDayToString(DateTime p1, DateTime p2)
	{
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Day);
		DateTime dateTime = new DateTime(p1.Year, p1.Month, p1.Day);
		DateTime dateTime2 = new DateTime(p2.Year, p2.Month, p2.Day);
		return (dateTime - dateTime2).Days + text;
	}

	public static string TimeSpanToString2(TimeSpan p1)
	{
		string value = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Day);
		string value2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Hour);
		string value3 = ConfigDataUtils._0024thb(StringTableId.StringTableId_Common_LessThan);
		StringBuilder stringBuilder = new StringBuilder();
		if (p1.Days > 0)
		{
			stringBuilder.Append(p1.Days.ToString());
			stringBuilder.Append(value);
		}
		else if (p1.Hours > 0)
		{
			stringBuilder.Append(p1.Hours.ToString());
			stringBuilder.Append(value2);
		}
		else if (p1.Minutes > 0 || p1.Seconds > 0)
		{
			stringBuilder.Append(value3);
			stringBuilder.Append("1");
			stringBuilder.Append(value2);
		}
		return stringBuilder.ToString();
	}

	public static string TimeSpanToString3(TimeSpan p1, string p2 = "")
	{
		string value = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Day);
		string value2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Hour);
		string value3 = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Minute);
		string value4 = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Second);
		StringBuilder stringBuilder = new StringBuilder();
		if (p1.Days > 0)
		{
			stringBuilder.Append(p1.Days.ToString());
			stringBuilder.Append(value);
		}
		else if (p1.Hours > 0)
		{
			stringBuilder.Append(p1.Hours.ToString());
			stringBuilder.Append(value2);
		}
		else
		{
			if (p1.Minutes <= 0 && p1.Seconds <= 0)
			{
				return p2;
			}
			stringBuilder.Append(p1.Minutes);
			stringBuilder.Append(value3);
			stringBuilder.Append(p1.Seconds);
			stringBuilder.Append(value4);
		}
		return stringBuilder.ToString();
	}

	public static string TimeSpanToString4(TimeSpan p1, string p2 = "", bool p3 = false)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (p1.Days > 0)
		{
			Append(stringBuilder, p1.Days, StringTableId.StringTableId_Time_Day, p3);
			if (p3)
			{
				stringBuilder.Append("\n");
			}
			Append(stringBuilder, p1.Hours, StringTableId.StringTableId_Time_Hour, p3);
		}
		else if (p1.Hours > 0)
		{
			Append(stringBuilder, p1.Hours, StringTableId.StringTableId_Time_Hour, p3);
			if (p3)
			{
				stringBuilder.Append("\n");
			}
			Append(stringBuilder, p1.Minutes, StringTableId.StringTableId_Time_Minute, p3);
		}
		else if (p1.Minutes > 0)
		{
			Append(stringBuilder, p1.Minutes, StringTableId.StringTableId_Time_Minute, p3);
			if (p3)
			{
				stringBuilder.Append("\n");
			}
			Append(stringBuilder, p1.Seconds, StringTableId.StringTableId_Time_Second, p3);
		}
		else
		{
			if (p1.Seconds <= 0)
			{
				return p2;
			}
			Append(stringBuilder, p1.Seconds, StringTableId.StringTableId_Time_Second, p3);
		}
		return stringBuilder.ToString();
	}

	public static string TimeSpanToString5(TimeSpan p1)
	{
		int num = Mathf.CeilToInt((float)p1.TotalSeconds / 60f / 60f);
		if (num > 24)
		{
			return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_DaysAgo), num / 24);
		}
		return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_HoursAgo), num);
	}

	public static string TimeSpanToString6(TimeSpan p1, string p2 = "", StringBuilder p3 = null)
	{
		if (p3 == null)
		{
			p3 = new StringBuilder();
		}
		if (p1.Days > 0)
		{
			Append(p3, p1.Days, StringTableId.StringTableId_Time_Day, p4: false);
		}
		else if (p1.Hours > 0)
		{
			Append(p3, p1.Hours, StringTableId.StringTableId_Time_Hour, p4: false);
		}
		else if (p1.Minutes > 0)
		{
			Append(p3, p1.Minutes, StringTableId.StringTableId_Time_Minute, p4: false);
		}
		else
		{
			if (p1.Seconds <= 0)
			{
				return p2;
			}
			Append(p3, p1.Seconds, StringTableId.StringTableId_Time_Second, p4: false);
		}
		return p3.ToString();
	}

	private static void Append(StringBuilder p1, int p2, StringTableId p3, bool p4)
	{
		p1.Append(p2);
		if (p4)
		{
			p1.Append("\n");
		}
		string text = ConfigDataUtils._0024thb(p3);
		if (p4)
		{
			for (int i = 0; i < text.Length; i++)
			{
				if (i != 0)
				{
					p1.Append("\n");
				}
				p1.Append(text.get_Chars(i));
			}
		}
		else
		{
			p1.Append(text);
		}
	}

	public static string TimeSpanToStringMS(TimeSpan p1, bool p2 = true)
	{
		string format = "{0:d2}:{1:d2}";
		if (p2)
		{
			return string.Format(format, Math.Max(0, p1.Minutes), Math.Max(0, p1.Seconds));
		}
		return string.Format(format, p1.Minutes, p1.Seconds);
	}

	public static string TimeSpanToStringHMS(TimeSpan p1, bool p2 = false)
	{
		string format = "{0:d2}:{1:d2}:{2:d2}";
		if (p2)
		{
			return string.Format(format, Math.Max(0, (int)p1.TotalHours), Math.Max(0, p1.Minutes), Math.Max(0, p1.Seconds));
		}
		return string.Format(format, (int)p1.TotalHours, p1.Minutes, p1.Seconds);
	}

	public static string TimeSpanToStringHM(TimeSpan p1)
	{
		return $"{(int)p1.TotalHours:d2}:{p1.Minutes:d2}";
	}

	public static string TimeSpanToStringDay(TimeSpan p1)
	{
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Day);
		string format = "{0}:{1}:{2}";
		if (p1.Days > 0)
		{
			return p1.Days + text;
		}
		return string.Format(format, p1.Hours, p1.Minutes, p1.Seconds);
	}

	public static string TimeSpanToStringDay2(TimeSpan p1)
	{
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Day);
		string format = "{0:d2}:{1:d2}:{2:d2}";
		if (p1.Days > 0)
		{
			return p1.Days + text;
		}
		return string.Format(format, Mathf.Max(p1.Hours, 0), Mathf.Max(p1.Minutes, 0), Mathf.Max(p1.Seconds, 0));
	}

	public static string TimeSpanToStringJustDay(TimeSpan p1, bool p2 = true)
	{
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Day);
		return (p2 ? Math.Ceiling(p1.TotalDays) : Math.Floor(p1.TotalDays)) + text;
	}

	public static string TimeSpanToStringJustHour(TimeSpan p1, bool p2 = true)
	{
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Hour);
		return (p2 ? Math.Ceiling(p1.TotalHours) : Math.Floor(p1.TotalHours)) + text;
	}

	public static string TimeSpanToStringJustMinu(TimeSpan p1, bool p2 = true)
	{
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Minute);
		return (p2 ? Math.Ceiling(p1.TotalMinutes) : Math.Floor(p1.TotalMinutes)) + text;
	}

	public static string TimeSpanToStringByMinu(TimeSpan p1)
	{
		string value = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Day);
		string value2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Hour);
		string value3 = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Minute);
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		if (p1.Days > 0)
		{
			stringBuilder.Append(p1.Days.ToString());
			stringBuilder.Append(value);
			flag = true;
		}
		if (p1.Hours > 0)
		{
			stringBuilder.Append(p1.Hours.ToString());
			stringBuilder.Append(value2);
			flag = true;
		}
		if (p1.Minutes > 0)
		{
			stringBuilder.Append(p1.Minutes);
			stringBuilder.Append(value3);
		}
		else if (!flag)
		{
			stringBuilder.Append("1");
			stringBuilder.Append(value3);
		}
		return stringBuilder.ToString();
	}

	public static string GetLimitText(string p1, int p2)
	{
		if (p1.Length <= p2)
		{
			return p1;
		}
		return p1.Substring(0, p2) + "...";
	}

	public static void SetSkinedActor(this FlatActorWrap p1, int p2, EFlatActorRootType p3, EFlatActorType p4 = EFlatActorType.None)
	{
		if (p1 == null)
		{
			return;
		}
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p2);
		if (staticActor == null)
		{
			return;
		}
		int p5 = staticActor._0024JJC();
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2);
		if (configDataCharacterInfo != null)
		{
			ConfigDataCharacterShowInfo characterShowInfo = configDataCharacterInfo.GetCharacterShowInfo(p5);
			if (characterShowInfo != null)
			{
				p1.SetActor(characterShowInfo.ID, p3, EFlatActorResourceType.CharacterShow, p4);
			}
		}
	}

	public static void SetSmallHeadIcon(Image p1, Image p2, int p3, bool p4 = true, int p5 = 0, int p6 = 0)
	{
		Sprite sprite = null;
		Sprite sprite2 = null;
		IStaticActor staticActor = null;
		Rarity rarity = Rarity.Rarity_None;
		if (p4)
		{
			staticActor = GameStaticVar.gamePlayer._0024snD(p3);
		}
		if (staticActor != null)
		{
			sprite = AssetUtility.GetSprite(GetPlayerSmallHeadIconImageName(p3, (p6 == 0) ? staticActor._0024JJC() : p6));
			rarity = ((p5 == 0) ? staticActor._0024aGC() : CharacterHelper.GetRarity(p3, p5));
		}
		else
		{
			ConfigDataCustomizedHeadInfo configDataCustomizedHeadInfo = ConfigDataLoader.Instance.GetConfigDataCustomizedHeadInfo(p3);
			ConfigDataCharacterInfo configDataCharacterInfo = ((configDataCustomizedHeadInfo == null) ? ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p3) : null);
			string p7 = ((configDataCustomizedHeadInfo != null) ? configDataCustomizedHeadInfo.ResourcePath : string.Empty);
			rarity = configDataCustomizedHeadInfo?.Rarity ?? rarity;
			if (configDataCharacterInfo != null)
			{
				ConfigDataCharacterShowInfo characterShowInfo = configDataCharacterInfo.GetCharacterShowInfo(p6);
				if (characterShowInfo != null)
				{
					p7 = characterShowInfo.CircleHead;
				}
				rarity = ((p5 == 0) ? configDataCharacterInfo.Rarity : CharacterHelper.GetRarity(p3, p5));
			}
			sprite = AssetUtility.GetSprite(p7);
		}
		if (CharacterUtil.IsURLCollectionChr(p3))
		{
			rarity++;
		}
		ConfigDataRarityInfo configDataRarityInfo = ConfigDataLoader.Instance.GetConfigDataRarityInfo((int)rarity);
		if (configDataRarityInfo != null)
		{
			sprite2 = AssetUtility.GetSprite(configDataRarityInfo.HeroCircleBg);
		}
		if (p1 != null)
		{
			if (sprite != null)
			{
				p1.enabled = true;
				p1.sprite = sprite;
			}
			else
			{
				p1.enabled = false;
			}
		}
		if (p2 != null)
		{
			if (sprite2 != null)
			{
				p2.enabled = true;
				p2.sprite = sprite2;
			}
			else
			{
				p2.enabled = false;
			}
		}
	}

	public static void SetSmallHeadIconWithoutSkin(Image p1, Image p2, int p3)
	{
		Sprite sprite = null;
		Sprite sprite2 = null;
		Rarity p4 = Rarity.Rarity_None;
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p3);
		if (configDataCharacterInfo != null)
		{
			ConfigDataCharacterShowInfo characterShowInfo = configDataCharacterInfo.GetCharacterShowInfo();
			if (characterShowInfo != null)
			{
				sprite = AssetUtility.GetSprite(characterShowInfo.CircleHead);
			}
			p4 = configDataCharacterInfo.Rarity;
		}
		ConfigDataRarityInfo configDataRarityInfo = ConfigDataLoader.Instance.GetConfigDataRarityInfo((int)p4);
		if (configDataRarityInfo != null)
		{
			sprite2 = AssetUtility.GetSprite(configDataRarityInfo.HeroCircleBg);
		}
		if (p1 != null)
		{
			if (sprite != null)
			{
				p1.enabled = true;
				p1.sprite = sprite;
			}
			else
			{
				p1.enabled = false;
			}
		}
		if (p2 != null)
		{
			if (sprite2 != null)
			{
				p2.enabled = true;
				p2.sprite = sprite2;
			}
			else
			{
				p2.enabled = false;
			}
		}
	}

	public static void SetSmallHeadIconWithCharSimpleInfo(Image p1, Image p2, CharSimpleInfo p3)
	{
		Sprite sprite = null;
		Sprite sprite2 = null;
		Rarity rarity = Rarity.Rarity_None;
		sprite = AssetUtility.GetSprite(GetPlayerSmallHeadIconImageName(p3.CharId, p3.SkinId));
		rarity = p3._0024HGb();
		ConfigDataRarityInfo configDataRarityInfo = ConfigDataLoader.Instance.GetConfigDataRarityInfo((int)rarity);
		if (configDataRarityInfo != null)
		{
			sprite2 = AssetUtility.GetSprite(configDataRarityInfo.HeroCircleBg);
		}
		if (p1 != null)
		{
			if (sprite != null)
			{
				p1.enabled = true;
				p1.sprite = sprite;
			}
			else
			{
				p1.enabled = false;
			}
		}
		if (p2 != null)
		{
			if (sprite2 != null)
			{
				p2.enabled = true;
				p2.sprite = sprite2;
			}
			else
			{
				p2.enabled = false;
			}
		}
	}

	public static void SetHeadIcon(Image p1, int p2)
	{
		Sprite sprite = null;
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p2);
		if (staticActor != null)
		{
			sprite = AssetUtility.GetSprite(GetPlayerSmallHeadIconImageName(p2, staticActor._0024JJC()));
		}
		else
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2);
			if (configDataCharacterInfo != null)
			{
				ConfigDataCharacterShowInfo characterShowInfo = configDataCharacterInfo.GetCharacterShowInfo();
				if (characterShowInfo != null)
				{
					sprite = AssetUtility.GetSprite(characterShowInfo.CircleHead);
				}
			}
		}
		if (p1 != null)
		{
			if (sprite != null)
			{
				p1.enabled = true;
				p1.sprite = sprite;
			}
			else
			{
				p1.enabled = false;
			}
		}
	}

	public static Sprite GetHeadIconWithSkin(int p1, bool p2 = true)
	{
		Sprite result = null;
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p1);
		if (staticActor != null)
		{
			result = AssetUtility.GetSprite(p2 ? GetPlayerSmallHeadIconImageName(p1, staticActor._0024JJC()) : GetPlayerHeadIconImageName(p1, staticActor._0024JJC()));
		}
		else
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
			if (configDataCharacterInfo != null)
			{
				ConfigDataCharacterShowInfo characterShowInfo = configDataCharacterInfo.GetCharacterShowInfo();
				if (characterShowInfo != null)
				{
					result = AssetUtility.GetSprite(p2 ? characterShowInfo.CircleHead : characterShowInfo.Head);
				}
			}
		}
		return result;
	}

	public static string GetChineseNumbers(int p1)
	{
		if (p1 <= 10)
		{
			return GetSingleChineseNumber(p1);
		}
		if (p1 < 20)
		{
			int p2 = p1 % 10;
			return $"{GetChineseNumbers(10)}{GetChineseNumbers(p2)}";
		}
		if (p1 < 100)
		{
			int num = p1 % 10;
			int p3 = p1 / 10;
			if (num == 0)
			{
				return $"{GetChineseNumbers(p3)}{GetChineseNumbers(10)}";
			}
			return $"{GetChineseNumbers(p3)}{GetChineseNumbers(10)}{GetChineseNumbers(num)}";
		}
		StringBuilder stringBuilder = new StringBuilder();
		do
		{
			int p4 = ((p1 > 10) ? (p1 % 10) : p1);
			p1 = ((p1 > 10) ? (p1 / 10) : 0);
			stringBuilder.Insert(0, GetSingleChineseNumber(p4));
		}
		while (p1 > 0);
		return stringBuilder.ToString();
	}

	public static string GetSingleChineseNumber(int p1)
	{
		ConfigDataNumberInfo configDataNumberInfo = ConfigDataLoader.Instance.GetConfigDataNumberInfo(p1);
		if (configDataNumberInfo != null)
		{
			return configDataNumberInfo.Simplified;
		}
		return "";
	}

	public static string GetComplexChineseNumber(int p1)
	{
		ConfigDataNumberInfo configDataNumberInfo = ConfigDataLoader.Instance.GetConfigDataNumberInfo(p1);
		if (configDataNumberInfo != null)
		{
			return configDataNumberInfo.Complex;
		}
		return "";
	}

	public static RewardItemWithTagUIController AttachRewardItemWithTagCtrl(Transform p1, bool p2, bool p3)
	{
		RewardItemWithTagUIController rewardItemWithTagUIController = AttachPrefabCtrl<RewardItemWithTagUIController>(ConstDefine.m_rewardItemWithTagResPath, p1, p3);
		rewardItemWithTagUIController.Init();
		if (p2)
		{
			rewardItemWithTagUIController.ItemCtrl.RegisterDefaultItemClick();
		}
		else
		{
			rewardItemWithTagUIController.ItemCtrl.Init();
		}
		return rewardItemWithTagUIController;
	}

	public static BagItem ConvertBagItemToRewardItem(BagItem p1, RewardItemWithTagUIController.ERewardState p2)
	{
		if (p1 is SoulItemInfo)
		{
			return new RewardSoulItemInfo(p1 as SoulItemInfo, p2);
		}
		return new RewardItem(p1, p2);
	}

	public static CommonItemIconUIController AttachCommonItemIconCtrl(Transform p1, bool p2, bool p3, Action<UIControllerBase> p4 = null)
	{
		CommonItemIconUIController commonItemIconUIController = AttachPrefabCtrl<CommonItemIconUIController>(ConstDefine.m_bagItemResPath, p1, p3);
		if (!p2)
		{
			commonItemIconUIController.Init();
			commonItemIconUIController.SetEnableItemClick(p1: false);
		}
		else if (p4 == null)
		{
			commonItemIconUIController.RegisterDefaultItemClick();
		}
		else
		{
			commonItemIconUIController.Init();
			commonItemIconUIController.RegisterItemClickEvent(p4);
		}
		return commonItemIconUIController;
	}

	public static T AttachPrefabCtrl<T>(string p1, Transform p2, bool p3) where T : UIControllerBase
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(p1), p2);
		T result = GameObjectUtility.AddControllerToGameObject<T>(gameObject);
		if (p3)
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

	public static bool CheckUILayerIsTop(string p1)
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
			if (name.StartsWith(p1))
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

	public static string GetUILayerIsTop(string p1)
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
			if (name.StartsWith(p1))
			{
				num = i;
			}
			else if (num >= 0 && !name.StartsWith("GuideUI") && !name.StartsWith("GuideGMUI") && !name.StartsWith("CommonUI") && !name.StartsWith("Loading") && !name.StartsWith("LockUI") && !name.StartsWith("TipWindowUI"))
			{
				return name;
			}
		}
		return p1;
	}

	public static bool MarginAdjustHorizontal(RectTransform p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (Singleton<SDKProxy>.Instance == null || Singleton<SDKProxy>.Instance.GetSafeAreaX() <= 0)
		{
			return false;
		}
		p1.offsetMin = new Vector2(Singleton<SDKProxy>.Instance.GetSafeAreaX(), p1.offsetMin.y);
		p1.offsetMax = new Vector2(-Singleton<SDKProxy>.Instance.GetSafeAreaX(), p1.offsetMax.y);
		return true;
	}

	public static bool MarginReverseHorizontal(RectTransform p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (Singleton<SDKProxy>.Instance == null || Singleton<SDKProxy>.Instance.GetSafeAreaX() <= 0)
		{
			return false;
		}
		int safeAreaX = Singleton<SDKProxy>.Instance.GetSafeAreaX();
		p1.offsetMin = new Vector2(p1.offsetMin.x - (float)safeAreaX, p1.offsetMin.y);
		p1.offsetMax = new Vector2(p1.offsetMax.x + (float)safeAreaX, p1.offsetMax.y);
		return true;
	}

	private static int GetXOffset()
	{
		m_xOffset = UIMarginTestTool.XOffset;
		m_offsetInit = true;
		m_xOffset = ((m_xOffset >= 0) ? m_xOffset : 0);
		return m_xOffset;
	}

	public static bool MarginAdjustHorizontal2(RectTransform p1)
	{
		return true;
	}

	public static bool MarginAdjustHorizontal3(RectTransform p1)
	{
		return true;
	}

	public static bool ReverseAdjustHorizontal2(RectTransform p1)
	{
		return true;
	}

	public static IEnumerator AddProgressBar(Image p1, float p2, float p3, int p4, float p5 = 0.15f, Action p6 = null, float p7 = 0.1f, Action p8 = null)
	{
		if ((p3 <= p2 || p3 <= 0.0001f) && p4 == 0)
		{
			p1.fillAmount = p3;
			yield return null;
		}
		p5 += (float)p4 * p7;
		float addValue = (p3 + (float)p4 - p2) / (p5 / Time.deltaTime);
		float curPercent = p2;
		bool isChangeVaue = true;
		if (p4 > 0)
		{
			while (isChangeVaue)
			{
				curPercent += addValue;
				if (curPercent > 1f && p4 > 0)
				{
					p4--;
					curPercent = 0f;
					p6?.Invoke();
				}
				else if (p4 == 0 && curPercent >= p3)
				{
					curPercent = p3;
					isChangeVaue = false;
				}
				p1.fillAmount = curPercent;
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
					curPercent = p3;
					isChangeVaue = false;
				}
				else if (addValue > 0f)
				{
					if (curPercent >= p3)
					{
						curPercent = p3;
						isChangeVaue = false;
					}
				}
				else if (addValue < 0f && curPercent < p3)
				{
					curPercent = p3;
					isChangeVaue = false;
				}
				p1.fillAmount = curPercent;
				yield return null;
			}
		}
		p1.fillAmount = p3;
		p8?.Invoke();
	}

	public static void SetSortingOrder(GameObject p1, int p2)
	{
		if (!(p1 == null))
		{
			Renderer[] componentsInChildren = p1.GetComponentsInChildren<Renderer>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].sortingOrder = p2;
			}
		}
	}

	public static void SetMatRenderQueue(GameObject p1, int p2)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (Renderer item in p1.GetComponentsInChildren<Renderer>(includeInactive: true).ToList())
		{
			Material[] materials = item.materials;
			if (materials != null && materials.Length != 0)
			{
				Material[] array = materials;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].renderQueue = p2;
				}
			}
		}
	}

	public static void SetObjRayCastFalse(GameObject p1, bool p2 = false)
	{
		Graphic[] componentsInChildren = p1.GetComponentsInChildren<Graphic>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].raycastTarget = p2;
		}
		Text[] componentsInChildren2 = p1.GetComponentsInChildren<Text>(includeInactive: true);
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			componentsInChildren2[i].raycastTarget = p2;
		}
	}

	public static void SetColliderEnable(GameObject p1, bool p2)
	{
		if (!(p1 == null))
		{
			Collider[] componentsInChildren = p1.GetComponentsInChildren<Collider>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].enabled = p2;
			}
		}
	}

	public static void SetImageAndTextActive(GameObject p1, bool p2)
	{
		if (!(p1 == null))
		{
			Graphic[] componentsInChildren = p1.GetComponentsInChildren<Graphic>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].enabled = p2;
			}
			Text[] componentsInChildren2 = p1.GetComponentsInChildren<Text>(includeInactive: true);
			for (int i = 0; i < componentsInChildren2.Length; i++)
			{
				componentsInChildren2[i].enabled = p2;
			}
		}
	}

	public static void SetItemUIInfo(int p1, GameObject p2)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		Text text = FindChildComponent<Text>(p2, "/Text", p3: false);
		Image image = FindChildComponent<Image>(p2, "/CoinIcon", p3: false);
		if ((bool)text)
		{
			text.text = BagUtilty.GetItemNum(p1, configDataItemInfo.ItemType).ToString();
		}
		if ((bool)image)
		{
			image.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		}
	}

	public static string ReplaceBreakingSpaceStr(string p1)
	{
		p1 = p1.Replace(" ", no_breaking_space);
		return p1;
	}

	public static void AdjustActorPos(GameObject p1, GameObject p2, Camera p3)
	{
		if (!(p2 == null))
		{
			Camera componentInParent = p1.GetComponentInParent<Camera>();
			if (componentInParent == null)
			{
				Debug.LogError("in the AdjustActorPos , get camera error !");
				return;
			}
			Vector3 position = componentInParent.WorldToScreenPoint(p1.transform.position);
			Vector3 vector = p3.ScreenToWorldPoint(position);
			p2.transform.position = new Vector3(vector.x, p2.transform.position.y, p2.transform.position.z);
		}
	}

	public static void UITaskLoadAllResCompleted(Type p1)
	{
		CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		FindUITaskWithType(p1)?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
	}

	public static void ShowUITaskFade<T>(out Action p1, Action p2 = null, float p3 = 0f, float p4 = 0f) where T : UITask
	{
		CommonUITask.Instance.ShowFade(p1: true);
		p1 = () =>
		{
			CommonUITask.Instance.ShowFade(p1: false);
			if (p2 != null)
			{
				p2();
			}
			FindUITaskWithType(typeof(T))?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
		};
	}

	public static void StopUITask(string p1)
	{
		UIManager.Instance.FindUITaskWithName(p1)?.Stop();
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

	public static void RefreshDropItems(int p1, List<CommonItemIconUIController> p2)
	{
		CommonLogicUtil.ConvertDropIdToBagItemBase(p1, out var p3);
		for (int i = 0; i < p2.Count; i++)
		{
			CommonItemIconUIController commonItemIconUIController = p2.get_Item(i);
			if (i < p3.Count)
			{
				commonItemIconUIController.SetActiveSafely(p2: true);
				commonItemIconUIController.SetItemInfo(p3.get_Item(i));
				commonItemIconUIController.RegisterDefaultItemClick();
			}
			else
			{
				commonItemIconUIController.SetActiveSafely(p2: false);
			}
		}
	}

	public static string GetString(this StringTableId p1)
	{
		if (ConfigDataHelper.ConfigDataLoader != null)
		{
			ConfigDataStringTable configDataStringTable = ConfigDataHelper.ConfigDataLoader.GetConfigDataStringTable((int)p1);
			if (configDataStringTable != null)
			{
				return ConfigDataUtils._0024Shb(configDataStringTable.ValueStrKey);
			}
		}
		return "";
	}

	public static string GetString(this ConfigableConstId p1)
	{
		return ConfigDataUtils._0024uhb(p1);
	}

	public static int GetInt(this ConfigableConstId p1)
	{
		return ConfigDataUtils._0024Uhb(p1);
	}

	public static string GetCurrencyType()
	{
		return "¥";
	}

	public static void OnContentLinkTextClick(string p1, string p2, GameObject p3, bool p4 = true)
	{
		if (p1.Equals("item"))
		{
			if (int.TryParse(p2, out var result) && ConfigDataLoader.Instance.GetConfigDataItemInfo(result) != null)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(result);
				CommonUITask.Instance.ShowItemDescView(configDataItemInfo.ItemType, configDataItemInfo.ID, p3);
			}
		}
		else if (p1.Equals("JewelrySuitInfo"))
		{
			if (int.TryParse(p2, out var result2) && ConfigDataLoader.Instance.GetConfigDataJewelrySuitInfo(result2) != null)
			{
				EnchantmentTipUITask.StartUITask(result2);
			}
		}
		else if (p1.Equals("skill"))
		{
			int p5 = int.Parse(p2);
			SkillTypeEnum p6 = ((ConfigDataLoader.Instance.GetConfigDataSkillInfo(p5) != null) ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
			CommonSkillDescUITask.StartUITask(p5, p6, p3, p4);
		}
		else if (p1.Equals("buff"))
		{
			CommonSkillDescUITask.StartUITaskForSingleBuff(int.Parse(p2), p3, p4);
		}
	}

	public static void GetScreenMinMax(RectTransform p1, Camera p2, out Vector2 p3, out Vector2 p4)
	{
		p1.GetWorldCorners(m_corners);
		p3 = new Vector2(float.MaxValue, float.MaxValue);
		p4 = new Vector2(float.MinValue, float.MinValue);
		for (int i = 0; i < m_corners.Length; i++)
		{
			Vector2 lhs = RectTransformUtility.WorldToScreenPoint(p2, m_corners[i]);
			p3 = Vector2.Min(lhs, p3);
			p4 = Vector2.Max(lhs, p4);
		}
	}

	public static void RefreshTipPos(RectTransform p1, RectTransform p2, float p3, bool p4, bool p5, bool p6, float p7 = 0f)
	{
		if (p1 == null)
		{
			return;
		}
		if (p2 == null)
		{
			p1.localPosition = Vector3.zero;
			return;
		}
		p1.pivot = new Vector2(0.5f, 0.5f);
		LayoutRebuilder.ForceRebuildLayoutImmediate(p1);
		Vector2 p8 = Vector2.zero;
		Vector2 p9 = Vector2.zero;
		Camera componentInParent = p2.GetComponentInParent<Camera>();
		GetScreenMinMax(p2, componentInParent, out p8, out p9);
		Vector2 localPoint = Vector2.zero;
		Vector2 localPoint2 = Vector2.zero;
		Camera componentInParent2 = p1.GetComponentInParent<Camera>();
		RectTransformUtility.ScreenPointToLocalPointInRectangle(p1.parent as RectTransform, p8, componentInParent2, out localPoint);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(p1.parent as RectTransform, p9, componentInParent2, out localPoint2);
		Vector2 anchoredPosition = Vector3.zero;
		Vector2 size = p1.rect.size;
		Vector2 vector = size / 2f;
		Vector2 size2 = (p1.parent as RectTransform).rect.size;
		Vector2 vector2 = size2 / 2f;
		vector2.x -= p7;
		vector2.y -= p7;
		if (p4)
		{
			if (p5)
			{
				if (localPoint2.y + p3 + size.y > vector2.y && localPoint.y - p3 - size.y > 0f - vector2.y)
				{
					p5 = false;
				}
			}
			else if (localPoint.y - p3 - size.y < 0f - vector2.y && localPoint2.y + p3 + size.y < vector2.y)
			{
				p5 = true;
			}
			if (p5)
			{
				anchoredPosition.y = Mathf.Min(localPoint2.y + p3 + vector.y, vector2.y - vector.y);
			}
			else
			{
				anchoredPosition.y = Mathf.Max(localPoint.y - p3 - vector.y, 0f - vector2.y + vector.y);
			}
			if (p6)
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
			if (p6)
			{
				if (localPoint2.x + p3 + size.x > vector2.x && localPoint.x - p3 - size.x > 0f - vector2.x)
				{
					p6 = false;
				}
			}
			else if (localPoint.x - p3 - size.x < 0f - vector2.x && localPoint2.x + p3 + size.x < vector2.x)
			{
				p6 = true;
			}
			if (p6)
			{
				anchoredPosition.x = Mathf.Min(localPoint2.x + p3 + vector.x, vector2.x - vector.x);
			}
			else
			{
				anchoredPosition.x = Mathf.Max(localPoint.x - p3 - vector.x, 0f - vector2.x + vector.x);
			}
			if (p5 && localPoint2.y - p3 - size.y < 0f - vector2.y && localPoint.y + p3 + size.y < vector2.y)
			{
				p5 = false;
			}
			else if (!p5 && localPoint.y + p3 + size.y > vector2.y && localPoint2.y - p3 - size.y > 0f - vector2.y)
			{
				p5 = true;
			}
			if (p5)
			{
				anchoredPosition.y = Mathf.Max(localPoint2.y - p3 - vector.y, 0f - vector2.y + vector.y);
				anchoredPosition.y = Mathf.Min(anchoredPosition.y, vector2.y - vector.y);
			}
			else
			{
				anchoredPosition.y = Mathf.Min(localPoint.y + p3 + vector.y, vector2.y - vector.y);
				anchoredPosition.y = Mathf.Max(anchoredPosition.y, 0f - vector2.y + vector.y);
			}
		}
		Vector2 vector3 = (p1.anchorMin + p1.anchorMax) / 2f;
		anchoredPosition.x = (float)((double)anchoredPosition.x - ((double)vector3.x - 0.5) * (double)size2.x);
		anchoredPosition.y = (float)((double)anchoredPosition.y - ((double)vector3.y - 0.5) * (double)size2.y);
		p1.anchoredPosition = anchoredPosition;
	}

	public static string GetPath(this Transform p1)
	{
		string text = p1.name;
		Transform parent = p1.parent;
		while (parent != null)
		{
			text = $"{parent.name}/{text}";
			parent = parent.parent;
		}
		return text;
	}

	public static T CreateUIController<T>(string p1, Transform p2) where T : UIControllerBase
	{
		GameObject asset = AssetUtility.GetAsset<GameObject>(p1);
		if (asset == null)
		{
			return null;
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset, p2, p3: false);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		return GameObjectUtility.AddControllerToGameObject<T>(gameObject);
	}

	public static void RefreshRedComp(GameObject p1)
	{
		foreach (RedPointComponent item in p1.GetComponentsInChildren<RedPointComponent>(includeInactive: true).ToList())
		{
			item._0024nPb();
		}
	}

	public static Vector3 GetCurrentTouchPosition()
	{
		return Input.mousePosition;
	}

	public static string GetOneToTenNumText(int p1)
	{
		if (p1 > 10 || p1 < 1)
		{
			Debug.LogError("数字只能1-10");
			return null;
		}
		return p1 switch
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

	public static void SetCharMoveTypeInfo(int p1, float p2, Text p3, Text p4 = null, Image p5 = null)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		if (configDataCharacterInfo == null)
		{
			return;
		}
		ConfigDataActorMoveTypeInfo configDataActorMoveTypeInfo = ConfigDataLoader.Instance.GetConfigDataActorMoveTypeInfo((int)configDataCharacterInfo.MoveType);
		if (configDataActorMoveTypeInfo != null)
		{
			if (p3 != null)
			{
				p3.text = p2.ToString();
			}
			if (p4 != null)
			{
				p4.text = configDataActorMoveTypeInfo.Name;
			}
			if (p5 != null)
			{
				p5.sprite = AssetUtility.GetSprite(configDataActorMoveTypeInfo.IconPath);
			}
		}
	}

	public static string GetMoveTypeStr(int p1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		if (configDataCharacterInfo == null)
		{
			return string.Empty;
		}
		return GetMoveTypeStr(configDataCharacterInfo.MoveType);
	}

	public static string GetMoveTypeStr(MoveType p1)
	{
		ConfigDataActorMoveTypeInfo configDataActorMoveTypeInfo = ConfigDataLoader.Instance.GetConfigDataActorMoveTypeInfo((int)p1);
		if (configDataActorMoveTypeInfo == null)
		{
			return string.Empty;
		}
		return configDataActorMoveTypeInfo.Name;
	}

	public static Color HexToColor(uint p1)
	{
		return new Color((float)((p1 >> 16) & 0xFF) / 255f, (float)((p1 >> 8) & 0xFF) / 255f, (float)(p1 & 0xFF) / 255f);
	}

	public static void SetOutlinesColor(this Text p1, string p2)
	{
		if (string.IsNullOrEmpty(p2))
		{
			return;
		}
		if (!p2.StartsWith("'#'"))
		{
			p2 = "#" + p2;
		}
		if (!ColorUtility.TryParseHtmlString(p2, out var color))
		{
			Debug.LogError("Parse color failed : " + p2);
			return;
		}
		Outline[] components = p1.GetComponents<Outline>();
		if (components != null && components.Length != 0)
		{
			Outline[] array = components;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].effectColor = color;
			}
		}
	}

	public static CharSimpleInfo GetCharSimpleInfo(CharInstanceInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return StaticActor.Builder._0024yOB(p1)?._0024pMD();
	}
}
