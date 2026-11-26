using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Azur.Perf;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LList", 12)]
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class LList : UIBehaviour, IUnbindable
{
	public enum HideMode
	{
		SetActive,
		Position,
		Scale,
		Alpha
	}

	private class ItemOriginalState
	{
		public bool cached;

		public Vector3 anchoredPosition;

		public Vector3 localPosition;

		public Vector3 localScale;

		public float alpha;

		public bool interactable;

		public bool blocksRaycasts;

		public bool hasCanvasGroup;
	}

	public object bindList;

	public Action<GameObject, int, bool> onAddHandler;

	public Action<GameObject, int, bool> onDeleteHandler;

	public Action<GameObject, int, bool> onRefreshHandler;

	public Action onLoadCompleteHandler;

	[SerializeField]
	private int m_totalCount;

	public LuaTable luaTable;

	public Dictionary<int, UIModule> tableComponent;

	[SerializeField]
	private int m_ConstraintCount = 1;

	private List<int> m_animatingItemList = new List<int>();

	private Action m_CellOnUsedAnimated;

	[SerializeField]
	private int m_itemsPerFrame;

	[SerializeField]
	private float m_frameDelay = 0.016f;

	[SerializeField]
	private FrameLoadComponent firstFrameLoader;

	[SerializeField]
	private FrameLoadComponent refreshFrameLoader;

	private FrameLoadComponent curFrameLoader;

	[SerializeField]
	[Tooltip("忽略节点,List得子节点,不列入子cell,必须放到第0个节点")]
	private GameObject ignoreNode;

	private int m_CleanupCountdownTimerId;

	[Header("隐藏方式配置")]
	[SerializeField]
	private HideMode m_hideMode;

	[SerializeField]
	[Tooltip("隐藏时的位置，仅在 Position 模式下生效（RectTransform.anchoredPosition）")]
	private Vector3 m_hiddenPosition = new Vector3(100000f, 100000f, 0f);

	[SerializeField]
	[Tooltip("隐藏时的缩放，仅在 Scale 模式下生效（Transform.localScale）")]
	private Vector3 m_hiddenScale = Vector3.zero;

	[SerializeField]
	[Range(0f, 1f)]
	[Tooltip("隐藏时的透明度，仅在 Alpha 模式下生效（需要 CanvasGroup）")]
	private float m_hiddenAlpha;

	[Header("缓存清理配置")]
	[SerializeField]
	[Tooltip("是否需要清理缓存")]
	private bool m_needClearCache = true;

	[SerializeField]
	[Tooltip("缓存的最大节点数量 (隐藏+显示)")]
	private int m_cacheMaxCount;

	[SerializeField]
	[Tooltip("节点隐藏后多久尝试清理（秒）")]
	private float m_cleanupDelay = 60f;

	private bool m_isFrameLoading;

	private int m_currentLoadIndex;

	private int m_targetTotalCount;

	private bool m_isReloadMode;

	private Coroutine m_frameLoadCoroutine;

	private bool m_isLoaded;

	private readonly Dictionary<GameObject, ItemOriginalState> m_itemStates = new Dictionary<GameObject, ItemOriginalState>();

	[SerializeField]
	public GameObject prefab;

	[SerializeField]
	public GameObject[] addPrefabs;

	[SerializeField]
	public string CsModuleName;

	private LuaFunction cacheFuncGetItemClsByMapId;

	private LuaFunction cacheFuncToBind;

	private LuaFunction cacheFuncUnBind;

	public GetCellReuseIdentifierDelegate getCellReuseIdentifierDelegate;

	private Dictionary<string, GameObject> m_CellMap;

	protected Dictionary<string, LinkedList<GameObject>> m_reusableCells;

	protected List<GameObject> m_usingCells = new List<GameObject>();

	public bool hasIgnoreNode => ignoreNode != null;

	public bool isLoaded => m_isLoaded;

	public int totalCount
	{
		get
		{
			return m_totalCount;
		}
		set
		{
			m_totalCount = value;
			UpdateCurrent(m_totalCount);
		}
	}

	public int itemsPerFrame
	{
		get
		{
			return m_itemsPerFrame;
		}
		set
		{
			m_itemsPerFrame = value;
		}
	}

	public bool IsRefreshType { get; set; }

	public float frameDelay
	{
		get
		{
			return m_frameDelay;
		}
		set
		{
			m_frameDelay = value;
		}
	}

	public FrameLoadComponent FirstFrameLoader
	{
		get
		{
			if (firstFrameLoader == null)
			{
				firstFrameLoader = new FrameLoadComponent();
				firstFrameLoader.enabled = m_itemsPerFrame > 0;
				firstFrameLoader.perCount = m_itemsPerFrame;
				firstFrameLoader.perInterval = m_frameDelay;
			}
			return firstFrameLoader;
		}
	}

	public FrameLoadComponent RefreshFrameLoader
	{
		get
		{
			if (refreshFrameLoader == null)
			{
				refreshFrameLoader = new FrameLoadComponent();
			}
			return refreshFrameLoader;
		}
	}

	public void SetNeedClearCache(bool isNeedClearCache)
	{
		m_needClearCache = isNeedClearCache;
	}

	private bool ValidateIgnoreNode()
	{
		if (ignoreNode == null)
		{
			return true;
		}
		if (transform.childCount == 0)
		{
			return false;
		}
		return transform.GetChild(0).gameObject == ignoreNode;
	}

	private void OnlyBind(GameObject obj, int id)
	{
		if (luaTable != null)
		{
			UIBinding component = obj.GetComponent<UIBinding>();
			if (cacheFuncToBind == null)
			{
				cacheFuncToBind = luaTable.Get<LuaFunction>("toBind");
			}
			cacheFuncToBind.Action(luaTable, id + 1, component);
		}
	}

	private void OnAdd(GameObject obj, int id, bool isAnim)
	{
		if (luaTable == null)
		{
			return;
		}
		UIBinding component = obj.GetComponent<UIBinding>();
		if (cacheFuncToBind == null)
		{
			cacheFuncToBind = luaTable.Get<LuaFunction>("toBind");
		}
		cacheFuncToBind.Action(luaTable, id + 1, component);
		LTableViewCell component2 = obj.GetComponent<LTableViewCell>();
		if ((component2 != null) & isAnim)
		{
			m_animatingItemList.Add(component2.id);
			if (m_CellOnUsedAnimated == null)
			{
				m_CellOnUsedAnimated = CellOnUsedAnimated;
			}
			bool start = false;
			component2.Used(m_animatingItemList.Count, m_ConstraintCount, start, m_CellOnUsedAnimated);
		}
	}

	private void CellOnUsedAnimated()
	{
		if (m_animatingItemList.Count > 0)
		{
			m_animatingItemList.RemoveAt(0);
		}
	}

	private void OnDelete(GameObject obj, int id, bool isAnim)
	{
		UIBinding component = obj.GetComponent<UIBinding>();
		if (luaTable != null)
		{
			if (cacheFuncUnBind == null)
			{
				cacheFuncUnBind = luaTable.Get<LuaFunction>("unBind");
			}
			cacheFuncUnBind.Action(luaTable, id + 1, component);
			LTableViewCell component2 = obj.GetComponent<LTableViewCell>();
			if (component2 != null && m_animatingItemList.Contains(component2.id))
			{
				m_animatingItemList.Remove(component2.id);
			}
		}
	}

	public void UpdateCurrent(int curTotal)
	{
	}

	private void PreloadInstancesWithoutBind()
	{
		int num = ((ignoreNode != null) ? 1 : 0);
		int num2 = transform.childCount - num;
		if (addPrefabs != null && addPrefabs.Length != 0)
		{
			int count = m_usingCells.Count;
			for (int i = 0; i < count; i++)
			{
				RemoveItemInternal(i);
			}
			for (int j = 0; j < m_targetTotalCount; j++)
			{
				GameObject gameObject = InstantiateNextItem(j);
				gameObject.transform.SetSiblingIndex(j + num);
				m_usingCells.Add(gameObject);
				CacheItemState(gameObject);
				ApplyHide(gameObject);
			}
			return;
		}
		for (int k = 0; k < m_targetTotalCount; k++)
		{
			GameObject result;
			if (k >= num2)
			{
				result = AzurAssets.Instantiate(prefab, isAsync: false, transform).Result;
				result.name = prefab.gameObject.name;
				CacheItemState(result);
				ApplyHide(result);
				continue;
			}
			result = transform.GetChild(k + num).gameObject;
			if (!result.activeSelf)
			{
				result.SetActive(value: true);
			}
			RestoreItemState(result);
			CacheItemState(result);
			ApplyHide(result);
		}
	}

	private void PrepareItemsForReload(bool isAnim)
	{
		int num = ((ignoreNode != null) ? 1 : 0);
		if (addPrefabs != null && addPrefabs.Length != 0)
		{
			int count = m_usingCells.Count;
			for (int i = 0; i < count; i++)
			{
				RemoveItemInternal(i, isAnim);
			}
			return;
		}
		int num2 = transform.childCount - num;
		for (int j = 0; j < num2; j++)
		{
			GameObject obj = transform.GetChild(j + num).gameObject;
			CacheItemState(obj);
			ApplyHide(obj);
		}
	}

	private void FrameLoad(int loaded)
	{
		if (base.gameObject == null)
		{
			firstFrameLoader?.Destroy();
			refreshFrameLoader?.Destroy();
			return;
		}
		CanvasUpdateRegistry.instance.MarkScrollActive();
		int num = transform.childCount - ((ignoreNode != null) ? 1 : 0);
		bool isReloadMode = m_isReloadMode;
		GameObject gameObject;
		if (addPrefabs != null && addPrefabs.Length != 0)
		{
			gameObject = InstantiateNextItem(loaded);
			gameObject.transform.SetSiblingIndex(loaded + ((ignoreNode != null) ? 1 : 0));
			m_usingCells.Add(gameObject);
		}
		else if (loaded >= num)
		{
			gameObject = AzurAssets.Instantiate(prefab, isAsync: false, transform).Result;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			if (!gameObject.activeSelf)
			{
				gameObject.SetActive(value: true);
			}
			CacheItemState(gameObject);
		}
		else
		{
			gameObject = transform.GetChild(loaded + ((ignoreNode != null) ? 1 : 0)).gameObject;
			if (!gameObject.activeSelf)
			{
				gameObject.SetActive(value: true);
			}
			RestoreItemState(gameObject);
		}
		OnAdd(gameObject, loaded, isReloadMode);
		onAddHandler?.Invoke(gameObject, loaded, isReloadMode);
		curFrameLoader?.PlayItemAnim(gameObject);
	}

	private void FrameBindOnly(int loaded)
	{
		if (base.gameObject == null)
		{
			firstFrameLoader?.Destroy();
			refreshFrameLoader?.Destroy();
			return;
		}
		CanvasUpdateRegistry.instance.MarkScrollActive();
		int num = ((ignoreNode != null) ? 1 : 0);
		int num2 = transform.childCount - num;
		bool isReloadMode = m_isReloadMode;
		if (loaded >= num2)
		{
			MJLog.LogError("LList FrameBindOnly loaded index {0} >= objsLens {1}", loaded, num2, ELogModule.Guide);
			return;
		}
		GameObject gameObject = transform.GetChild(loaded + num).gameObject;
		if (!gameObject.activeSelf)
		{
			gameObject.SetActive(value: true);
		}
		RestoreItemState(gameObject);
		OnAdd(gameObject, loaded, isReloadMode);
		onAddHandler?.Invoke(gameObject, loaded, isReloadMode);
		curFrameLoader?.PlayItemAnim(gameObject);
	}

	private void OnFrameLoadComplete()
	{
		if (base.gameObject == null)
		{
			firstFrameLoader?.Destroy();
			refreshFrameLoader?.Destroy();
			return;
		}
		bool flag = false;
		bool isReloadMode = m_isReloadMode;
		int num = transform.childCount - ((ignoreNode != null) ? 1 : 0);
		for (int i = m_targetTotalCount; i < num; i++)
		{
			GameObject gameObject = transform.GetChild(i + ((ignoreNode != null) ? 1 : 0)).gameObject;
			CacheItemState(gameObject);
			ApplyHide(gameObject);
			if (addPrefabs == null || addPrefabs.Length == 0)
			{
				OnDelete(gameObject, i, isReloadMode);
				onDeleteHandler?.Invoke(gameObject, i, isReloadMode);
			}
			flag = true;
		}
		if (flag)
		{
			TriggerCleanupCheck();
		}
		m_isFrameLoading = false;
		m_frameLoadCoroutine = null;
		m_isLoaded = true;
		onLoadCompleteHandler?.Invoke();
	}

	public void StopFrameLoading()
	{
		curFrameLoader?.Destroy();
		curFrameLoader = null;
		if (m_frameLoadCoroutine != null)
		{
			StopCoroutine(m_frameLoadCoroutine);
			m_frameLoadCoroutine = null;
		}
		m_isFrameLoading = false;
	}

	public bool IsFrameLoading()
	{
		return m_isFrameLoading;
	}

	public float GetLoadProgress()
	{
		if (m_targetTotalCount <= 0)
		{
			return 1f;
		}
		return Mathf.Clamp01((float)m_currentLoadIndex / (float)m_targetTotalCount);
	}

	public void ReloadData(bool isReload = false, bool hideOldItemsBeforeReload = true)
	{
		StopFrameLoading();
		m_targetTotalCount = totalCount;
		m_isReloadMode = isReload;
		m_isLoaded = false;
		curFrameLoader = (IsRefreshType ? RefreshFrameLoader : FirstFrameLoader);
		bool flag = curFrameLoader.CheckAndInitial(m_totalCount, useCorutine: true);
		if (flag | hideOldItemsBeforeReload)
		{
			PrepareItemsForReload(!flag && isReload);
		}
		if (flag)
		{
			m_isFrameLoading = true;
			if (curFrameLoader.syncInstantiate && !IsRefreshType)
			{
				PreloadInstancesWithoutBind();
				curFrameLoader.LoadAsync(totalCount, FrameBindOnly, OnFrameLoadComplete);
			}
			else
			{
				curFrameLoader.LoadAsync(totalCount, FrameLoad, OnFrameLoadComplete);
			}
		}
		else
		{
			ReloadDataSync(isReload);
			m_isLoaded = true;
			onLoadCompleteHandler?.Invoke();
		}
	}

	private void CacheItemState(GameObject obj)
	{
		if (obj == null || (m_itemStates.TryGetValue(obj, out var value) && value.cached))
		{
			return;
		}
		value = new ItemOriginalState();
		m_itemStates.set_Item(obj, value);
		switch (m_hideMode)
		{
		case HideMode.Position:
		{
			RectTransform component2 = obj.GetComponent<RectTransform>();
			if (component2 != null)
			{
				value.anchoredPosition = component2.anchoredPosition;
				value.localPosition = component2.localPosition;
			}
			else
			{
				value.localPosition = obj.transform.localPosition;
			}
			break;
		}
		case HideMode.Scale:
			value.localScale = obj.transform.localScale;
			break;
		case HideMode.Alpha:
		{
			CanvasGroup component = obj.GetComponent<CanvasGroup>();
			if (component != null)
			{
				value.alpha = component.alpha;
				value.interactable = component.interactable;
				value.blocksRaycasts = component.blocksRaycasts;
				value.hasCanvasGroup = true;
			}
			else
			{
				value.alpha = 1f;
				value.interactable = true;
				value.blocksRaycasts = true;
				value.hasCanvasGroup = false;
			}
			break;
		}
		}
		value.cached = true;
	}

	private void RestoreItemState(GameObject obj)
	{
		if (obj == null)
		{
			return;
		}
		FrameLoadComponent.CompleteItemTweens(obj);
		if (!m_itemStates.TryGetValue(obj, out var value) || !value.cached)
		{
			CacheItemState(obj);
			return;
		}
		switch (m_hideMode)
		{
		case HideMode.SetActive:
			obj.SetActive(value: true);
			break;
		case HideMode.Position:
		{
			RectTransform component = obj.GetComponent<RectTransform>();
			if (component != null)
			{
				component.anchoredPosition = new Vector2(value.anchoredPosition.x, value.anchoredPosition.y);
			}
			else
			{
				obj.transform.localPosition = value.localPosition;
			}
			break;
		}
		case HideMode.Scale:
			if (obj.transform.localScale != value.localScale)
			{
				obj.transform.localScale = value.localScale;
			}
			break;
		case HideMode.Alpha:
		{
			CanvasGroup canvasGroup = obj.GetComponent<CanvasGroup>();
			if (canvasGroup == null)
			{
				canvasGroup = obj.AddComponent<CanvasGroup>();
			}
			canvasGroup.alpha = value.alpha;
			canvasGroup.interactable = value.interactable;
			canvasGroup.blocksRaycasts = value.blocksRaycasts;
			break;
		}
		}
	}

	private void ApplyHide(GameObject obj)
	{
		if (obj == null)
		{
			return;
		}
		FrameLoadComponent.CompleteItemTweens(obj);
		switch (m_hideMode)
		{
		case HideMode.SetActive:
			if (obj.activeSelf)
			{
				obj.SetActive(value: false);
			}
			break;
		case HideMode.Position:
		{
			RectTransform component = obj.GetComponent<RectTransform>();
			if (component != null)
			{
				component.anchoredPosition = new Vector2(m_hiddenPosition.x, m_hiddenPosition.y);
			}
			else
			{
				obj.transform.localPosition = m_hiddenPosition;
			}
			break;
		}
		case HideMode.Scale:
			if (obj.transform.localScale != m_hiddenScale)
			{
				obj.transform.localScale = m_hiddenScale;
			}
			break;
		case HideMode.Alpha:
		{
			CanvasGroup canvasGroup = obj.GetComponent<CanvasGroup>();
			if (canvasGroup == null)
			{
				canvasGroup = obj.AddComponent<CanvasGroup>();
			}
			canvasGroup.alpha = m_hiddenAlpha;
			canvasGroup.interactable = false;
			canvasGroup.blocksRaycasts = false;
			break;
		}
		}
	}

	private void ReloadDataSync(bool isReload = false)
	{
		CanvasUpdateRegistry.instance.MarkScrollActive();
		int num = ((ignoreNode != null) ? 1 : 0);
		int num2 = transform.childCount - num;
		bool isAnim = isReload;
		if (addPrefabs != null && addPrefabs.Length != 0)
		{
			int count = m_usingCells.Count;
			for (int i = 0; i < count; i++)
			{
				RemoveItemInternal(i, isAnim);
			}
			for (int j = 0; j < totalCount; j++)
			{
				AddItemInternal(j, num2, isAnim);
			}
			TriggerCleanupCheck();
			return;
		}
		for (int k = 0; k < totalCount; k++)
		{
			AddItemInternal(k, num2, isAnim);
		}
		bool flag = false;
		for (int l = totalCount; l < num2; l++)
		{
			RemoveItemInternal(l, isAnim);
			flag = true;
		}
		if (flag)
		{
			TriggerCleanupCheck();
		}
	}

	public bool AddItemByIndex(int index, bool isAnim = false)
	{
		if (index > m_totalCount)
		{
			MJLog.LogError("index:{0} is out of range, please check index", index);
			return false;
		}
		if (index < 0)
		{
			MJLog.LogError("index:{0} is small than 0, please check index", index);
			return false;
		}
		int num = ((ignoreNode != null) ? 1 : 0);
		int curCount = transform.childCount - num;
		GameObject gameObject = AddItemInternal(m_totalCount, curCount, isAnim);
		if (gameObject != null)
		{
			gameObject.transform.SetSiblingIndex(index + num);
			m_totalCount++;
			CanvasUpdateRegistry.instance.MarkScrollActive();
			return true;
		}
		return false;
	}

	private GameObject AddItemInternal(int index, int curCount, bool isAnim = false)
	{
		GameObject gameObject;
		if (addPrefabs != null && addPrefabs.Length != 0)
		{
			int num = ((ignoreNode != null) ? 1 : 0);
			gameObject = InstantiateNextItem(index);
			gameObject.transform.SetSiblingIndex(index + num);
			m_usingCells.Add(gameObject);
		}
		else if (index >= curCount)
		{
			gameObject = UnityEngine.Object.Instantiate(prefab, transform, worldPositionStays: false);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			if (!gameObject.activeSelf)
			{
				gameObject.SetActive(value: true);
			}
			CacheItemState(gameObject);
		}
		else
		{
			int num2 = ((ignoreNode != null) ? 1 : 0);
			if (!(transform.GetChild(index + num2) != null))
			{
				MJLog.LogError("index:{0} is invalid,please check index", index);
				return null;
			}
			gameObject = transform.GetChild(index + num2).gameObject;
			if (!gameObject.activeSelf)
			{
				gameObject.SetActive(value: true);
			}
			RestoreItemState(gameObject);
		}
		OnAdd(gameObject, index, isAnim);
		onAddHandler?.Invoke(gameObject, index, isAnim);
		return gameObject;
	}

	public bool RemoveItemByIndex(int index)
	{
		if (index >= m_totalCount)
		{
			MJLog.LogError("index:{0} is out of range, please check index", index);
			return false;
		}
		if (index < 0)
		{
			MJLog.LogError("index:{0} is small than 0, please check index", index);
			return false;
		}
		GameObject gameObject = RemoveItemInternal(index);
		if (gameObject == null)
		{
			return false;
		}
		gameObject.transform.SetAsLastSibling();
		m_totalCount--;
		TriggerCleanupCheck();
		return true;
	}

	private GameObject RemoveItemInternal(int index, bool isAnim = false)
	{
		int num = ((ignoreNode != null) ? 1 : 0);
		Transform child = transform.GetChild(index + num);
		if (child != null)
		{
			GameObject gameObject = child.gameObject;
			if (addPrefabs != null && addPrefabs.Length != 0)
			{
				if (!m_reusableCells.ContainsKey(gameObject.name))
				{
					m_reusableCells.Add(gameObject.name, new LinkedList<GameObject>());
				}
				m_reusableCells.get_Item(gameObject.name).AddLast(gameObject);
				m_usingCells.Remove(gameObject);
			}
			CacheItemState(gameObject);
			ApplyHide(gameObject);
			OnDelete(gameObject, index, isAnim);
			onDeleteHandler?.Invoke(gameObject, index, isAnim);
			return gameObject;
		}
		MJLog.LogError("index:{0} is invalid, please check index", index);
		return null;
	}

	public Transform GetItemByIndex(int index)
	{
		int num = ((ignoreNode != null) ? 1 : 0);
		Transform child = transform.GetChild(index + num);
		if (child == null)
		{
			MJLog.LogError("index:{0} is invalid, please check index", index);
			return null;
		}
		return child;
	}

	public void RefreshItemByIndex(int index, bool isAnim = false)
	{
		Transform itemByIndex = GetItemByIndex(index);
		if (!(itemByIndex == null))
		{
			onRefreshHandler?.Invoke(itemByIndex.gameObject, index, isAnim);
		}
	}

	public void SetTableComponent(bool bAdd, int index, UIModule uiModule = null)
	{
		if (tableComponent == null)
		{
			tableComponent = new Dictionary<int, UIModule>();
		}
		if (bAdd)
		{
			if (tableComponent.ContainsKey(index))
			{
				tableComponent.set_Item(index, uiModule);
			}
			else
			{
				tableComponent.Add(index, uiModule);
			}
		}
		else
		{
			tableComponent.Remove(index);
		}
	}

	public bool CheckIsLuaTable()
	{
		return tableComponent == null;
	}

	public UIModule GetCSharpItemById(int id)
	{
		if (tableComponent != null && tableComponent.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public LuaTable GetItemById(int id)
	{
		if (luaTable == null)
		{
			return null;
		}
		if (cacheFuncGetItemClsByMapId == null)
		{
			cacheFuncGetItemClsByMapId = luaTable.Get<LuaFunction>("getItemClsByMapId");
		}
		return cacheFuncGetItemClsByMapId.Func<LuaTable, int, LuaTable>(luaTable, id + 1);
	}

	public void setIsFrame(bool bFrame)
	{
		if (!bFrame)
		{
			m_itemsPerFrame = 0;
		}
		else
		{
			m_itemsPerFrame = 1;
		}
	}

	private string getCellReuseIdentifier(int id)
	{
		if (id == 0)
		{
			return prefab.name;
		}
		if (addPrefabs.Length > id - 1 && id > 0)
		{
			return addPrefabs[id - 1].name;
		}
		return prefab.name;
	}

	private string getCellRealName(int itemIdx)
	{
		string text = prefab.name;
		if (getCellReuseIdentifierDelegate != null)
		{
			text = getCellReuseIdentifierDelegate(itemIdx);
			if (string.IsNullOrEmpty(text))
			{
				text = prefab.name;
			}
		}
		return text;
	}

	private GameObject InstantiateNextItem(int itemIdx)
	{
		GameObject gameObject = null;
		string cellRealName = getCellRealName(itemIdx);
		gameObject = GetReusableCell(cellRealName);
		if (gameObject == null)
		{
			if (!m_CellMap.TryGetValue(cellRealName, out var value))
			{
				Debug.LogError("找不到对应的Cell,请检查CellPrefab是否存在");
				return null;
			}
			gameObject = UnityEngine.Object.Instantiate(value.gameObject, transform, worldPositionStays: false);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.name = value.gameObject.name;
			if (!gameObject.activeSelf)
			{
				gameObject.SetActive(value: true);
			}
			CacheItemState(gameObject);
		}
		else
		{
			if (!gameObject.activeSelf)
			{
				gameObject.SetActive(value: true);
			}
			RestoreItemState(gameObject);
		}
		return gameObject;
	}

	public GameObject GetReusableCell(string name)
	{
		if (name == null)
		{
			name = "";
		}
		if (m_reusableCells == null)
		{
			return null;
		}
		if (!m_reusableCells.TryGetValue(name, out var value))
		{
			return null;
		}
		if (value.Count == 0)
		{
			return null;
		}
		GameObject value2 = value.First.Value;
		value.RemoveFirst();
		return value2;
	}

	protected override void Awake()
	{
		base.Awake();
		m_CellMap = new Dictionary<string, GameObject>();
		if (m_needClearCache && !MemoryCachePolicy.cleanupListCache)
		{
			m_needClearCache = false;
		}
		if (prefab != null)
		{
			m_CellMap.Add(prefab.name, prefab);
		}
		if (addPrefabs != null)
		{
			GameObject[] array = addPrefabs;
			foreach (GameObject gameObject in array)
			{
				if (!m_CellMap.ContainsKey(gameObject.name))
				{
					m_CellMap.Add(gameObject.name, gameObject);
				}
			}
		}
		getCellReuseIdentifierDelegate = (GetCellReuseIdentifierDelegate)Delegate.Combine(getCellReuseIdentifierDelegate, new GetCellReuseIdentifierDelegate(getCellReuseIdentifier));
		m_reusableCells = new Dictionary<string, LinkedList<GameObject>>();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		TimerMgr.instance.Stop(m_CleanupCountdownTimerId);
		m_CleanupCountdownTimerId = 0;
		ClearBindings();
		getCellReuseIdentifierDelegate = (GetCellReuseIdentifierDelegate)Delegate.Remove(getCellReuseIdentifierDelegate, new GetCellReuseIdentifierDelegate(getCellReuseIdentifier));
	}

	public void ClearBindings()
	{
		StopFrameLoading();
		cacheFuncGetItemClsByMapId?.Dispose();
		cacheFuncToBind?.Dispose();
		cacheFuncUnBind?.Dispose();
		cacheFuncGetItemClsByMapId = null;
		cacheFuncToBind = null;
		cacheFuncUnBind = null;
		luaTable?.Dispose();
		luaTable = null;
		firstFrameLoader?.Destroy();
		refreshFrameLoader?.Destroy();
		onAddHandler = null;
		onDeleteHandler = null;
		onRefreshHandler = null;
		onLoadCompleteHandler = null;
		ReleaseAllTableComponentModules();
	}

	private void ReleaseAllTableComponentModules()
	{
		if (tableComponent == null || tableComponent.Count == 0)
		{
			return;
		}
		List<UIModule> list = new List<UIModule>(tableComponent.Count);
		foreach (KeyValuePair<int, UIModule> item in tableComponent)
		{
			UIModule value = item.Value;
			if (value != null)
			{
				list.Add(value);
			}
		}
		tableComponent.Clear();
		foreach (UIModule item2 in list)
		{
			if (item2.gameObject == null)
			{
				continue;
			}
			EUIStatus status = item2.status;
			if (status != EUIStatus.Closed && status != EUIStatus.None)
			{
				if (status != EUIStatus.Hide)
				{
					UIEntityRegistry.RunBevSystem(item2, EUIStatus.Hide);
				}
				UIEntityRegistry.RunBevSystem(item2, EUIStatus.Closed);
			}
			UIEntityRegistry.ReleaseAndRemoveEntity(item2);
		}
	}

	private void TriggerCleanupCheck()
	{
		if (m_needClearCache)
		{
			TimerMgr.instance.Stop(m_CleanupCountdownTimerId);
			m_CleanupCountdownTimerId = TimerMgr.instance.Once((float d) =>
			{
				TryCleanupHiddenNodes();
			}, m_cleanupDelay);
		}
	}

	private void TryCleanupHiddenNodes()
	{
		if (this == null || transform == null)
		{
			return;
		}
		int num = ((ignoreNode != null) ? 1 : 0);
		int num2 = transform.childCount - num;
		int num3 = Math.Max(totalCount, m_cacheMaxCount);
		for (int num4 = num2 - 1; num4 >= num3; num4--)
		{
			GameObject gameObject = transform.GetChild(num4 + num).gameObject;
			if (!(gameObject == prefab))
			{
				m_itemStates.Remove(gameObject);
				UnityEngine.Object.Destroy(gameObject);
			}
		}
	}
}
