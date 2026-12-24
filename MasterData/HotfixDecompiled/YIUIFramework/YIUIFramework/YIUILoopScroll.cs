namespace YIUIFramework
{
	public class YIUILoopScroll<TData, TItemRenderer> : LoopScrollPrefabSource, LoopScrollDataSource where TItemRenderer : UIBase
	{
		public delegate void ListItemRenderer(int index, TData data, TItemRenderer item, bool select);

		public delegate void ListItemRelease(int index, TItemRenderer item);

		public delegate void OnClickItemEvent(int index, TData data, TItemRenderer item, bool select);

		private ListItemRenderer m_ItemRenderer;

		private ListItemRelease m_ItemRelease;

		private UIBindVo m_BindVo;

		private IList<TData> m_Data;

		private LoopScrollRect m_Owner;

		private ObjCache<int, TItemRenderer> m_UIBasePool;

		private Dictionary<Transform, TItemRenderer> m_ItemTransformDic = new Dictionary<Transform, TItemRenderer>();

		private Dictionary<Transform, int> m_ItemTransformIndexDic = new Dictionary<Transform, int>();

		private bool m_OnClickInit;

		private string m_ItemClickEventName;

		private OnClickItemEvent m_OnClickItemEvent;

		private Queue<int> m_OnClickItemQueue = new Queue<int>();

		private HashSet<int> m_OnClickItemHashSet = new HashSet<int>();

		private int m_MaxClickCount = 1;

		private bool m_RepetitionCancel = true;

		private bool m_AutoCancelLast = true;

		public int ItemCount => m_Owner.totalCount;

		public bool CanDrag
		{
			get
			{
				return m_Owner.canDrag;
			}
			set
			{
				m_Owner.canDrag = value;
			}
		}

		public bool PauseScroll
		{
			get
			{
				return m_Owner.pauseScroll;
			}
			set
			{
				m_Owner.pauseScroll = value;
			}
		}

		public int TotalCount => m_Owner.totalCount;

		public RectTransform Content => m_Owner.content;

		public RectTransform CacheRect => m_Owner.u_CacheRect;

		public int StartLine => m_Owner.u_StartLine;

		public int CurrentLines => m_Owner.u_CurrentLines;

		public int TotalLines => m_Owner.u_TotalLines;

		public int EndLine => Mathf.Min(StartLine + CurrentLines, TotalLines);

		public int ContentConstraintCount => m_Owner.u_ContentConstraintCount;

		public float ContentSpacing => m_Owner.u_ContentSpacing;

		public int ItemStart => m_Owner.u_ItemStart;

		public int ItemEnd => m_Owner.u_ItemEnd;

		public YIUILoopScroll(LoopScrollRect owner, ListItemRenderer itemRenderer, List<TItemRenderer> initialPoolItems = null)
		{
			UIBindVo? bindVoByType = UIBindHelper.GetBindVoByType<TItemRenderer>();
			if (!bindVoByType.HasValue)
			{
				return;
			}
			m_ItemTransformDic.Clear();
			m_ItemTransformIndexDic.Clear();
			m_BindVo = bindVoByType.Value;
			m_ItemRenderer = itemRenderer;
			m_UIBasePool = new ObjCache<int, TItemRenderer>(OnCreateItemRenderer);
			m_Owner = owner;
			m_Owner.prefabSource = this;
			m_Owner.dataSource = this;
			InitCacheParent();
			InitClearContent();
			if (initialPoolItems == null || initialPoolItems.Count <= 0)
			{
				return;
			}
			foreach (TItemRenderer initialPoolItem in initialPoolItems)
			{
				if (initialPoolItem != null && initialPoolItem.OwnerRectTransform != null)
				{
					m_UIBasePool.Put(initialPoolItem);
					if (!m_ItemTransformDic.ContainsKey(initialPoolItem.OwnerRectTransform))
					{
						AddItemRendererByDic(initialPoolItem.OwnerRectTransform, initialPoolItem);
					}
				}
			}
		}

		private void InitCacheParent()
		{
			if (m_Owner.u_CacheRect != null)
			{
				m_Owner.u_CacheRect.gameObject.SetActive(value: false);
				return;
			}
			GameObject gameObject = new GameObject("Cache");
			RectTransform orAddComponent = gameObject.GetOrAddComponent<RectTransform>();
			m_Owner.u_CacheRect = orAddComponent;
			orAddComponent.SetParent(m_Owner.transform, worldPositionStays: false);
			gameObject.SetActive(value: false);
		}

		private void InitClearContent()
		{
			while (Content.childCount > 0)
			{
				Transform child = Content.GetChild(Content.childCount - 1);
				child.SetParent(null, worldPositionStays: false);
				UnityEngine.Object.Destroy(child.gameObject);
			}
		}

		private TItemRenderer GetItemRendererByDic(Transform tsf)
		{
			if (m_ItemTransformDic.TryGetValue(tsf, out var value))
			{
				return value;
			}
			UnityEngine.Debug.LogError(tsf.name + " 没找到这个关联对象 请检查错误");
			return null;
		}

		private void AddItemRendererByDic(Transform tsf, TItemRenderer item)
		{
			if (!m_ItemTransformDic.ContainsKey(tsf))
			{
				m_ItemTransformDic.Add(tsf, item);
			}
		}

		private int GetItemIndex(Transform tsf)
		{
			if (m_ItemTransformIndexDic.TryGetValue(tsf, out var value))
			{
				return value;
			}
			return -1;
		}

		private void ResetItemIndex(Transform tsf, int index)
		{
			if (!m_ItemTransformIndexDic.ContainsKey(tsf))
			{
				m_ItemTransformIndexDic.Add(tsf, index);
			}
			else
			{
				m_ItemTransformIndexDic[tsf] = index;
			}
		}

		private TItemRenderer OnCreateItemRenderer(int idx)
		{
			TItemRenderer val = YIUIFactory.Instantiate<TItemRenderer>(m_BindVo, m_Owner.content);
			AddItemRendererByDic(val.OwnerRectTransform, val);
			return AddOnClickEvent(val);
		}

		public GameObject GetObject(int index)
		{
			return m_UIBasePool.Get(index).OwnerGameObject;
		}

		public void ReturnObject(Transform transform)
		{
			TItemRenderer itemRendererByDic = GetItemRendererByDic(transform);
			if (itemRendererByDic != null)
			{
				ReleaseData(transform);
				m_UIBasePool.Put(itemRendererByDic);
				transform.SetParent(m_Owner.u_CacheRect, worldPositionStays: false);
			}
		}

		public void ProvideData(Transform transform, int index)
		{
			TItemRenderer itemRendererByDic = GetItemRendererByDic(transform);
			if (itemRendererByDic != null)
			{
				ResetItemIndex(transform, index);
				bool flag = m_OnClickItemHashSet.Contains(index);
				if (m_Data == null)
				{
					UnityEngine.Debug.LogError("当前没有设定数据 m_Data == null");
				}
				else
				{
					m_ItemRenderer?.Invoke(index, m_Data[index], itemRendererByDic, flag);
				}
			}
		}

		public void ReleaseData(Transform transform)
		{
			if (m_ItemRelease != null)
			{
				TItemRenderer itemRendererByDic = GetItemRendererByDic(transform);
				int itemIndex = GetItemIndex(transform);
				if (itemRendererByDic != null && itemIndex >= 0)
				{
					m_ItemRelease(itemIndex, itemRendererByDic);
				}
			}
			ResetItemIndex(transform, -1);
		}

		public void AddItemReleaseListener(ListItemRelease listener)
		{
			m_ItemRelease = listener;
		}

		private void SetAnimEventOverride(int idx, TItemRenderer uiBase, UIAnimationAdapter.UIAnimEvent uIAnimEvent)
		{
			YIUIMultipleElementAnimEvent component = m_Owner.GetComponent<YIUIMultipleElementAnimEvent>();
			if ((bool)component && component.MultipleElementAnimEventSetting.ContainsKey(uIAnimEvent))
			{
				YIUIMultipleElementAnimEventSetting yIUIMultipleElementAnimEventSetting = component.MultipleElementAnimEventSetting[uIAnimEvent];
				int delayFrame = yIUIMultipleElementAnimEventSetting.DelayFrame + idx * yIUIMultipleElementAnimEventSetting.IntervalFrame;
				uiBase.SetAnimEventOverrideDelayFrame(uIAnimEvent, delayFrame);
			}
		}

		public virtual void SetDataRefresh(IList<TData> data)
		{
			m_Data = data;
			m_Owner.totalCount = data.Count;
			RefillCells();
		}

		public void UpdateDataOnly(IList<TData> data)
		{
			m_Data = data;
			m_Owner.totalCount = data?.Count ?? 0;
		}

		public void SetDataRefresh(IList<TData> data, int index)
		{
			SetDefaultSelect(index);
			SetDataRefresh(data);
		}

		public void SetDataRefresh(IList<TData> data, List<int> index)
		{
			SetDefaultSelect(index);
			SetDataRefresh(data);
		}

		public async ETTask PlayElementAnimEvent(UIAnimationAdapter.UIAnimEvent uIAnimEvent, bool useVisibleIndex = false)
		{
			YIUIMultipleElementAnimEvent component = m_Owner.GetComponent<YIUIMultipleElementAnimEvent>();
			if (!component || !component.MultipleElementAnimEventSetting.ContainsKey(uIAnimEvent))
			{
				return;
			}
			List<ETTask> v;
			using (VGame.Core.Pool.ListPool<ETTask>.Get(out v))
			{
				for (int i = ItemStart; i < ItemEnd; i++)
				{
					TItemRenderer itemByIndex = GetItemByIndex(i, log: false);
					if (itemByIndex != null && !(itemByIndex.OwnerGameObject == null) && itemByIndex.OwnerGameObject.activeInHierarchy && !(itemByIndex.OwnerRectTransform.parent != Content) && GetItemIndex(itemByIndex) == i)
					{
						SetAnimEventOverride(useVisibleIndex ? (i - ItemStart) : i, itemByIndex, uIAnimEvent);
						v.Add(itemByIndex.PlayAllAnimEvent(uIAnimEvent));
					}
				}
				await ETTaskHelper.WaitAll(v);
			}
		}

		public int GetItemIndex(TItemRenderer item)
		{
			return GetItemIndex(item.OwnerRectTransform);
		}

		public TItemRenderer GetItemByIndex(int index, bool log = true)
		{
			if (index < ItemStart || index >= ItemEnd)
			{
				return null;
			}
			int num = index - ItemStart;
			if (num < 0 || num >= Content.childCount)
			{
				if (log)
				{
					UnityEngine.Debug.LogError($"索引错误 请检查 index:{index} Start:{ItemStart} childIndex:{num} childCount:{Content.childCount}");
				}
				return null;
			}
			Transform child = Content.GetChild(num);
			return GetItemRendererByDic(child);
		}

		public bool IsSelect(TItemRenderer item)
		{
			return m_OnClickItemHashSet.Contains(GetItemIndex(item));
		}

		public List<TData> GetShowData()
		{
			List<TData> list = new List<TData>();
			for (int i = ItemStart; i < ItemEnd; i++)
			{
				list.Add(m_Data[i]);
			}
			return list;
		}

		public List<int> GetSelectIndex()
		{
			return m_OnClickItemQueue.ToList();
		}

		public List<TItemRenderer> GetSelectItem()
		{
			List<TItemRenderer> list = new List<TItemRenderer>();
			foreach (int item in GetSelectIndex())
			{
				TItemRenderer itemByIndex = GetItemByIndex(item);
				if (itemByIndex != null)
				{
					list.Add(itemByIndex);
				}
			}
			return list;
		}

		public List<TData> GetSelectData()
		{
			List<TData> list = new List<TData>();
			foreach (int item in GetSelectIndex())
			{
				list.Add(m_Data[item]);
			}
			return list;
		}

		public void RemoveSelectIndexRefresh(int index)
		{
			RemoveSelectIndex(index);
			RefreshCells();
		}

		public void RefillCells(int startItem = 0, float contentOffset = 0f)
		{
			m_Owner.RefillCells(startItem, contentOffset);
		}

		public void RefillCellsFromEnd(int endItem = 0, float contentOffset = 0f)
		{
			m_Owner.RefillCellsFromEnd(endItem, contentOffset);
		}

		public void RefreshCells()
		{
			m_Owner.RefreshCells();
		}

		public void ClearCells()
		{
			m_Owner.ClearCells();
		}

		public int GetFirstItem(out float offset)
		{
			return m_Owner.GetFirstItem(out offset);
		}

		public int GetLastItem(out float offset)
		{
			return m_Owner.GetLastItem(out offset);
		}

		private int GetValidIndex(int index)
		{
			return Mathf.Clamp(index, 0, TotalCount - 1);
		}

		public void ScrollToCell(int index, float speed, float offset = 0f, LoopScrollRectBase.ScrollMode mode = LoopScrollRectBase.ScrollMode.ToStart, LoopScrollRectBase.ScrollCurve curve = LoopScrollRectBase.ScrollCurve.Linear)
		{
			if (TotalCount > 0)
			{
				m_Owner.ScrollToCell(GetValidIndex(index), speed, offset, mode, curve);
			}
		}

		public void ScrollToCellWithinTime(int index, float time, float offset = 0f, LoopScrollRectBase.ScrollMode mode = LoopScrollRectBase.ScrollMode.ToStart, Action action = null)
		{
			if (TotalCount > 0)
			{
				m_Owner.ScrollToCellWithinTime(GetValidIndex(index), time, offset, mode, action);
			}
		}

		public void ScrollToCellImmediately(int index)
		{
			if (TotalCount > 0)
			{
				m_Owner.ScrollToCellImmediately(index);
			}
		}

		public void StopMovement()
		{
			m_Owner.StopMovement();
		}

		public float GetCurVerticalPercent()
		{
			return m_Owner.verticalNormalizedPosition;
		}

		public float GetCurHorizontalPercent()
		{
			return m_Owner.horizontalNormalizedPosition;
		}

		public LoopScrollRect GetScrollRect()
		{
			return m_Owner;
		}

		public YIUILoopScroll<TData, TItemRenderer> SetOnClickInfo(string itemClickEventName, OnClickItemEvent onClickItemEvent)
		{
			if (m_OnClickInit)
			{
				UnityEngine.Debug.LogError("OnClick 相关只能初始化一次 且不能修改");
				return this;
			}
			if (string.IsNullOrEmpty(itemClickEventName))
			{
				UnityEngine.Debug.LogError("必须有事件名称");
				return this;
			}
			if (onClickItemEvent == null)
			{
				UnityEngine.Debug.LogError("必须有点击事件");
				return this;
			}
			m_MaxClickCount = Mathf.Max(1, m_Owner.u_MaxClickCount);
			m_ItemClickEventName = itemClickEventName;
			m_OnClickItemEvent = onClickItemEvent;
			m_RepetitionCancel = m_Owner.u_RepetitionCancel;
			m_OnClickInit = true;
			m_AutoCancelLast = m_Owner.u_AutoCancelLast;
			m_OnClickItemQueue.Clear();
			m_OnClickItemHashSet.Clear();
			return this;
		}

		public void ClearSelect(bool reset = true)
		{
			if (reset)
			{
				int count = m_OnClickItemHashSet.Count;
				for (int i = 0; i < count; i++)
				{
					OnClickItemQueuePeek();
				}
			}
			m_OnClickItemQueue.Clear();
			m_OnClickItemHashSet.Clear();
		}

		public void ChangeAutoCancelLast(bool autoCancelLast)
		{
			m_AutoCancelLast = autoCancelLast;
		}

		public void ChangeRepetitionCancel(bool repetitionCancel)
		{
			m_RepetitionCancel = repetitionCancel;
		}

		public void ChangeMaxClickCount(int count, bool reset = true)
		{
			ClearSelect(reset);
			m_MaxClickCount = Mathf.Max(1, count);
		}

		public void OnClickItem(TItemRenderer item)
		{
			int itemIndex = GetItemIndex(item);
			if (itemIndex < 0)
			{
				UnityEngine.Debug.LogError("无法选中一个不在显示中的对象");
				return;
			}
			bool flag = OnClickItemQueueEnqueue(itemIndex);
			OnClickItem(itemIndex, item, flag);
		}

		public void OnClickItem(int index)
		{
			if (index < 0 || index >= m_Data.Count)
			{
				UnityEngine.Debug.LogError($"索引越界{index}  0 - {m_Data.Count}");
				return;
			}
			TItemRenderer itemByIndex = GetItemByIndex(index, log: false);
			bool flag = OnClickItemQueueEnqueue(index);
			if (itemByIndex != null)
			{
				OnClickItem(index, itemByIndex, flag);
			}
		}

		private bool OnClickItemQueueEnqueue(int index)
		{
			if (m_OnClickItemHashSet.Contains(index))
			{
				if (m_RepetitionCancel)
				{
					RemoveSelectIndex(index);
					return false;
				}
				return true;
			}
			if (m_OnClickItemQueue.Count >= m_MaxClickCount)
			{
				if (!m_AutoCancelLast)
				{
					return false;
				}
				OnClickItemQueuePeek();
			}
			OnClickItemHashSetAdd(index);
			m_OnClickItemQueue.Enqueue(index);
			return true;
		}

		private void SetDefaultSelect(int index)
		{
			OnClickItemQueueEnqueue(index);
		}

		private void SetDefaultSelect(List<int> indexs)
		{
			foreach (int index in indexs)
			{
				SetDefaultSelect(index);
			}
		}

		private void OnClickItem(int index, TItemRenderer item, bool select)
		{
			m_OnClickItemEvent?.Invoke(index, m_Data[index], item, select);
		}

		private TItemRenderer AddOnClickEvent(TItemRenderer uiBase)
		{
			if (!m_OnClickInit)
			{
				return uiBase;
			}
			UIBindEventTable eventTable = uiBase.m_EventTable;
			if (eventTable == null)
			{
				UnityEngine.Debug.LogError("目标item 没有 event表 请检查");
				return uiBase;
			}
			UIEventP0 uIEventP = eventTable.FindEvent<UIEventP0>(m_ItemClickEventName);
			if (uIEventP == null)
			{
				UnityEngine.Debug.LogError("当前监听的事件未找到 请检查 " + typeof(TItemRenderer).Name + " 中是否有这个事件 " + m_ItemClickEventName);
			}
			else
			{
				uIEventP.Add(() =>
				{
					OnClickItem(uiBase);
				});
			}
			return uiBase;
		}

		private void OnClickItemQueuePeek()
		{
			int num = m_OnClickItemQueue.Dequeue();
			OnClickItemHashSetRemove(num);
			if (num >= ItemStart && num < ItemEnd)
			{
				TItemRenderer itemByIndex = GetItemByIndex(num);
				if (itemByIndex != null)
				{
					OnClickItem(num, itemByIndex, select: false);
				}
			}
		}

		private void OnClickItemHashSetAdd(int index)
		{
			m_OnClickItemHashSet.Add(index);
		}

		private void OnClickItemHashSetRemove(int index)
		{
			m_OnClickItemHashSet.Remove(index);
		}

		private void RemoveSelectIndex(int index)
		{
			List<int> list = m_OnClickItemQueue.ToList();
			list.Remove(index);
			m_OnClickItemQueue = new Queue<int>(list);
			OnClickItemHashSetRemove(index);
		}

		public void SetDefaultSelectItem(int index)
		{
			if (index < 0 || index >= m_Data.Count)
			{
				UnityEngine.Debug.LogError($"索引越界{index}  0 - {m_Data.Count}");
			}
			else
			{
				SetDefaultSelect(index);
			}
		}

		public void SetDefaultSelectItems(List<int> indexs)
		{
			if (indexs != null && indexs.Count != 0)
			{
				SetDefaultSelect(indexs);
			}
		}
	}
}
