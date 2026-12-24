namespace YIUIFramework
{
	public class YIUISnapLoopScroll<TData, TItemRenderer> where TItemRenderer : UIBase
	{
		public delegate void ItemStateChanged(int index, TData data, TItemRenderer item, float centerRatio, bool isCenter);

		public delegate void FocusChanged(int index, TData data, TItemRenderer item);

		private sealed class ModWrapList : IList<TData>, ICollection<TData>, IEnumerable<TData>, IEnumerable
		{
			private readonly IList<TData> m_Src;

			public TData this[int index]
			{
				get
				{
					return m_Src[Map(index)];
				}
				set
				{
					m_Src[Map(index)] = value;
				}
			}

			public int Count => m_Src.Count;

			public bool IsReadOnly => true;

			public ModWrapList(IList<TData> src)
			{
				m_Src = src;
			}

			private int Map(int index)
			{
				int count = m_Src.Count;
				return (index % count + count) % count;
			}

			public int IndexOf(TData item)
			{
				return m_Src.IndexOf(item);
			}

			public bool Contains(TData item)
			{
				return m_Src.Contains(item);
			}

			public void CopyTo(TData[] array, int idx)
			{
				m_Src.CopyTo(array, idx);
			}

			public IEnumerator<TData> GetEnumerator()
			{
				return m_Src.GetEnumerator();
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				return m_Src.GetEnumerator();
			}

			public void Insert(int index, TData item)
			{
				throw new NotSupportedException();
			}

			public void RemoveAt(int index)
			{
				throw new NotSupportedException();
			}

			public void Add(TData item)
			{
				throw new NotSupportedException();
			}

			public void Clear()
			{
				throw new NotSupportedException();
			}

			public bool Remove(TData item)
			{
				throw new NotSupportedException();
			}
		}

		private readonly YIUILoopScroll<TData, TItemRenderer> m_Inner;

		private readonly LoopScrollRect m_Owner;

		private readonly ISnapScrollRect m_Snap;

		private IList<TData> m_RealData;

		private bool m_Loop;

		private bool m_DataInitialized;

		private int m_LastDataCount = -1;

		private bool m_LastLoop;

		private ItemStateChanged m_OnItemState;

		private FocusChanged m_OnFocusChanged;

		public YIUILoopScroll<TData, TItemRenderer> List => m_Inner;

		public SnapScrollController Controller => m_Snap?.SnapController;

		public SnapScrollSettings Settings => m_Snap?.SnapSettings;

		public int FocusIndex
		{
			get
			{
				if (m_Snap != null)
				{
					return RealIndex(m_Snap.SnapController.FocusDataIndex);
				}
				return -1;
			}
		}

		public int TotalCount => m_RealData?.Count ?? 0;

		public bool CanDrag
		{
			get
			{
				return m_Inner.CanDrag;
			}
			set
			{
				m_Inner.CanDrag = value;
			}
		}

		public bool PauseScroll
		{
			get
			{
				return m_Inner.PauseScroll;
			}
			set
			{
				m_Inner.PauseScroll = value;
			}
		}

		public YIUISnapLoopScroll(RectTransform ownerRect, YIUILoopScroll<TData, TItemRenderer>.ListItemRenderer itemRenderer, List<TItemRenderer> initialPoolItems = null)
			: this(ResolveOwner(ownerRect), itemRenderer, initialPoolItems)
		{
		}

		public YIUISnapLoopScroll(LoopScrollRect owner, YIUILoopScroll<TData, TItemRenderer>.ListItemRenderer itemRenderer, List<TItemRenderer> initialPoolItems = null)
		{
			m_Owner = owner;
			m_Snap = owner as ISnapScrollRect;
			if (m_Snap == null)
			{
				Log.LogError("YIUISnapLoopScroll 需要 owner 实现 ISnapScrollRect(请使用 SnapLoopHorizontalScrollRect / SnapLoopVerticalScrollRect)。当前: {0}", owner?.GetType().Name);
			}
			m_Inner = new YIUILoopScroll<TData, TItemRenderer>(owner, itemRenderer, initialPoolItems);
			m_Snap?.SnapController.RegisterCallbacks(OnItemStateInternal, OnFocusInternal);
		}

		private static LoopScrollRect ResolveOwner(RectTransform ownerRect)
		{
			if (ownerRect == null)
			{
				Log.LogError("YIUISnapLoopScroll ownerRect 为空");
				return null;
			}
			LoopScrollRect component = ownerRect.GetComponent<LoopScrollRect>();
			if (component == null)
			{
				Log.LogError("YIUISnapLoopScroll 在 {0} 上未找到 LoopScrollRect 组件", ownerRect.name);
			}
			return component;
		}

		public void SetDataRefresh(IList<TData> data)
		{
			SetDataRefresh(data, 0);
		}

		public void SetDataRefresh(IList<TData> data, int initialIndex, bool forceReposition = false)
		{
			SetDataRefresh(data, Settings != null && Settings.Loop, initialIndex, forceReposition);
		}

		public void SetDataRefresh(IList<TData> data, bool loop, int initialIndex = 0, bool forceReposition = false)
		{
			bool flag = loop && data != null && data.Count > 0;
			bool flag2 = IsDataUnchanged(data, flag);
			m_RealData = data;
			m_Loop = flag;
			if (m_Loop)
			{
				if (flag2)
				{
					m_Inner.UpdateDataOnly(new ModWrapList(data));
					m_Inner.RefreshCells();
					return;
				}
				m_Inner.SetDataRefresh(new ModWrapList(data));
				m_Owner.totalCount = -1;
				m_Owner.RefillCells();
			}
			else
			{
				if (flag2)
				{
					m_Inner.UpdateDataOnly(data);
					m_Inner.RefreshCells();
					if (forceReposition)
					{
						JumpToInitialIndex(initialIndex);
					}
					return;
				}
				m_Inner.SetDataRefresh(data);
				if (Settings != null && Settings.KeepAllResident && m_Owner != null)
				{
					m_Owner.UpdateBounds(updateItems: true);
				}
				JumpToInitialIndex(initialIndex);
			}
			MarkDataInitialized(data, flag);
		}

		private void JumpToInitialIndex(int initialIndex)
		{
			if (m_RealData != null && m_RealData.Count > 0 && m_Snap != null)
			{
				int realIndex = ClampRealIndex(initialIndex);
				if (!TrySnapToRealIndex(realIndex, animated: false))
				{
					RepositionToRealIndex(realIndex);
					TrySnapToRealIndex(realIndex, animated: false);
				}
			}
		}

		private bool IsDataUnchanged(IList<TData> data, bool newLoop)
		{
			if (!m_DataInitialized)
			{
				return false;
			}
			if (m_LastLoop != newLoop)
			{
				return false;
			}
			int num = data?.Count ?? 0;
			if (num != m_LastDataCount)
			{
				return false;
			}
			return num > 0;
		}

		private void MarkDataInitialized(IList<TData> data, bool newLoop)
		{
			m_DataInitialized = true;
			m_LastDataCount = data?.Count ?? 0;
			m_LastLoop = newLoop;
		}

		public void RefreshCells()
		{
			m_Inner.RefreshCells();
		}

		public void ClearCells()
		{
			m_DataInitialized = false;
			m_LastDataCount = -1;
			m_Inner.ClearCells();
		}

		public TItemRenderer GetItemByIndex(int index, bool log = true)
		{
			return m_Inner.GetItemByIndex(index, log);
		}

		public YIUISnapLoopScroll<TData, TItemRenderer> SetOnItemState(ItemStateChanged cb)
		{
			m_OnItemState = cb;
			return this;
		}

		public YIUISnapLoopScroll<TData, TItemRenderer> SetOnFocusChanged(FocusChanged cb)
		{
			m_OnFocusChanged = cb;
			return this;
		}

		public YIUISnapLoopScroll<TData, TItemRenderer> SetOnSnap(Action onBegin, Action onEnd)
		{
			m_Snap?.SnapController.SetSnapBeginEnd(onBegin, onEnd);
			return this;
		}

		public YIUISnapLoopScroll<TData, TItemRenderer> SetSnapEnable(bool enable)
		{
			if (Settings != null)
			{
				Settings.Enable = enable;
			}
			return this;
		}

		public YIUISnapLoopScroll<TData, TItemRenderer> SetDeadZone(float deadZonePixels)
		{
			if (Settings != null)
			{
				Settings.DeadZone = Mathf.Max(0f, deadZonePixels);
			}
			return this;
		}

		public YIUISnapLoopScroll<TData, TItemRenderer> SetSnapDuration(float seconds)
		{
			if (Settings != null)
			{
				Settings.SnapDuration = Mathf.Max(0.01f, seconds);
			}
			return this;
		}

		public YIUISnapLoopScroll<TData, TItemRenderer> SetSnapVelocityThreshold(float threshold)
		{
			if (Settings != null)
			{
				Settings.SnapVelocityThreshold = Mathf.Max(0f, threshold);
			}
			return this;
		}

		public YIUISnapLoopScroll<TData, TItemRenderer> SetCenterFalloff(float pixels)
		{
			if (Settings != null)
			{
				Settings.CenterFalloff = pixels;
			}
			return this;
		}

		public bool SnapToIndex(int index)
		{
			if (TotalCount <= 0 || m_Snap == null)
			{
				return false;
			}
			return TrySnapToRealIndex(ClampRealIndex(index), animated: true);
		}

		public void ScrollToSelectIndex(int index, bool animated = true)
		{
			if (TotalCount <= 0 || m_Snap == null || m_Owner == null)
			{
				return;
			}
			index = ClampRealIndex(index);
			if (FocusIndex == index)
			{
				return;
			}
			m_Snap.SnapController.CancelSnap();
			m_Snap.SnapController.SetSuppressAutoSnap(suppress: true);
			m_Inner.StopMovement();
			if (!TrySnapToRealIndex(index, animated))
			{
				RepositionToRealIndex(index);
				if (!TrySnapToRealIndex(index, animated))
				{
					m_Snap.SnapController.SetSuppressAutoSnap(suppress: false);
				}
			}
			else if (!animated)
			{
				m_Snap.SnapController.SetSuppressAutoSnap(suppress: false);
			}
		}

		public void ForceScrollToSelectIndex(int index, bool animated = false)
		{
			if (TotalCount > 0 && m_Snap != null && !(m_Owner == null))
			{
				index = ClampRealIndex(index);
				m_Snap.SnapController.CancelSnap();
				m_Snap.SnapController.SetSuppressAutoSnap(suppress: true);
				m_Inner.StopMovement();
				RepositionToRealIndex(index);
				if (!TrySnapToRealIndex(index, animated))
				{
					m_Snap.SnapController.SetSuppressAutoSnap(suppress: false);
				}
				else if (!animated)
				{
					m_Snap.SnapController.SetSuppressAutoSnap(suppress: false);
				}
			}
		}

		public void ScrollToSelectIndexContinuous(int index, float duration, Action onDone = null)
		{
			if (TotalCount <= 0 || m_Snap == null || m_Owner == null)
			{
				onDone?.Invoke();
				return;
			}
			index = ClampRealIndex(index);
			m_Snap.SnapController.CancelSnap();
			m_Snap.SnapController.SetSuppressAutoSnap(suppress: true);
			m_Inner.StopMovement();
			if (m_Loop)
			{
				RepositionToRealIndex(index);
				if (!TrySnapToRealIndex(index, animated: true))
				{
					m_Snap.SnapController.SetSuppressAutoSnap(suppress: false);
					onDone?.Invoke();
				}
			}
			else
			{
				if (FindVisibleLoopIndex(index) < 0)
				{
					m_Inner.ScrollToCellImmediately(index);
				}
				m_Snap.SnapController.StartDriveToDataIndex(index, duration, onDone);
			}
		}

		private int ClampRealIndex(int index)
		{
			return Mathf.Clamp(index, 0, TotalCount - 1);
		}

		private void RepositionToRealIndex(int realIndex)
		{
			if (m_Loop)
			{
				m_Owner.RefillCells(realIndex);
			}
			else
			{
				m_Inner.ScrollToCellImmediately(realIndex);
			}
		}

		private bool TrySnapToRealIndex(int realIndex, bool animated)
		{
			if (m_Snap == null)
			{
				return false;
			}
			int num = FindVisibleLoopIndex(realIndex);
			if (num < 0)
			{
				return false;
			}
			if (!animated)
			{
				return m_Snap.SnapController.JumpToVisibleIndex(num);
			}
			return m_Snap.SnapController.SnapToVisibleIndex(num);
		}

		private int FindVisibleLoopIndex(int realIndex)
		{
			int snapItemStart = m_Snap.SnapItemStart;
			int snapChildCount = m_Snap.SnapChildCount;
			for (int i = 0; i < snapChildCount; i++)
			{
				int num = snapItemStart + i;
				if (RealIndex(num) == realIndex)
				{
					return num;
				}
			}
			return -1;
		}

		private int RealIndex(int loopIndex)
		{
			if (m_RealData == null || m_RealData.Count == 0)
			{
				return -1;
			}
			int count = m_RealData.Count;
			if (!m_Loop)
			{
				if (loopIndex < 0 || loopIndex >= count)
				{
					return -1;
				}
				return loopIndex;
			}
			return (loopIndex % count + count) % count;
		}

		private void OnItemStateInternal(int loopIndex, float centerRatio, bool isCenter)
		{
			int num = RealIndex(loopIndex);
			if (num < 0)
			{
				return;
			}
			TItemRenderer itemByIndex = m_Inner.GetItemByIndex(loopIndex, log: false);
			if (itemByIndex != null)
			{
				if (itemByIndex is ISnapScrollItem snapScrollItem)
				{
					snapScrollItem.OnSnapStateChanged(centerRatio, isCenter);
				}
				m_OnItemState?.Invoke(num, m_RealData[num], itemByIndex, centerRatio, isCenter);
			}
		}

		private void OnFocusInternal(int loopIndex)
		{
			if (m_OnFocusChanged == null)
			{
				return;
			}
			int num = RealIndex(loopIndex);
			if (num >= 0)
			{
				TItemRenderer itemByIndex = m_Inner.GetItemByIndex(loopIndex, log: false);
				if (itemByIndex != null)
				{
					m_OnFocusChanged(num, m_RealData[num], itemByIndex);
				}
			}
		}
	}
}
