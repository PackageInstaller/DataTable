using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleBattleStack : UIModule
{
	private const string STACK_LIST = "stackList";

	private LList m_stackList;

	private TableComponent<CellPlayerStackElement> _stackList;

	private List<StackElement> _stackElementData;

	private Dictionary<int, int> _stackCellIds;

	private PlayerData m_data;

	private int m_elementMonitorId = -1;

	private readonly List<int> m_pendingEntries = new List<int>();

	private bool m_refreshing;

	private TimerComponent m_timer;

	private const string DEFERRED_REFRESH_TIMER = "DeferredRefreshStack";

	public override void BindComponent()
	{
		base.BindComponent();
	}

	public override void Created()
	{
		_stackList = AddComponent<TableComponent<CellPlayerStackElement>>();
		m_timer = AddComponent<TimerComponent>();
		m_stackList = bind.Get<LList>("stackList");
		m_stackList.onAddHandler = OnList_AddCellStack;
		m_stackList.onDeleteHandler = OnList_DeleteCellStack;
		_stackElementData = new List<StackElement>();
		_stackCellIds = new Dictionary<int, int>();
	}

	public override void OnOpen()
	{
	}

	public override void OnClose()
	{
		ClearStack();
		m_data = null;
	}

	public override void OnShow()
	{
		RefreshStack();
	}

	public override void OnHide()
	{
		m_stackList.totalCount = 0;
		m_stackList.ReloadData();
		m_pendingEntries.Clear();
		CancelDeferredRefresh();
	}

	public void InitStack(PlayerData data)
	{
		if (data != null && !data.Equals(m_data))
		{
			ClearStack();
			m_data = data;
			m_elementMonitorId = ElementMonitorManager.RegisterCheck(m_data.entityId, OnElementCheck, OnElementAdded, OnElementRemoved);
		}
	}

	public void ClearStack()
	{
		if (m_data != null && m_elementMonitorId >= 0)
		{
			ElementMonitorManager.UnRegisterCheck(m_data.entityId, m_elementMonitorId);
			m_elementMonitorId = -1;
		}
		if (_stackElementData != null)
		{
			foreach (StackElement stackElementDatum in _stackElementData)
			{
				if (stackElementDatum != null)
				{
					ElementMonitorManager.UnregisterStackPointListener(m_data.entityId, stackElementDatum.uniqueId);
				}
			}
			_stackElementData.Clear();
		}
		if (_stackCellIds != null)
		{
			_stackCellIds.Clear();
		}
		m_pendingEntries.Clear();
		CancelDeferredRefresh();
		if (m_stackList != null)
		{
			m_stackList.totalCount = 0;
			m_stackList.ReloadData();
		}
	}

	private bool OnElementCheck(ElementSnapshot snapshot)
	{
		return snapshot.type == EElementType.StackElement;
	}

	private void OnElementAdded(ElementSnapshot snapshot)
	{
		BaseElement baseElement = m_data?.elementProperty.GetExistByUniqueId(snapshot.uniqueId);
		if (baseElement != null)
		{
			OnAddElement(baseElement);
		}
	}

	private void OnElementRemoved(ElementSnapshot snapshot)
	{
		BaseElement baseElement = m_data?.elementProperty.GetExistByUniqueId(snapshot.uniqueId) ?? _stackElementData.Find((StackElement e) => e.uniqueId == snapshot.uniqueId);
		if (baseElement == null || CheckIsStackElement(baseElement))
		{
			OnRemoveStack(snapshot, baseElement as StackElement);
		}
	}

	private void OnAddElement(BaseElement element)
	{
		if (CheckIsStackElement(element) && element is StackElement stackElement)
		{
			_stackElementData.Add(stackElement);
			ElementMonitorManager.RegisterStackPointListener(m_data.entityId, stackElement.uniqueId, OnStackPointChange, OnStackPointBurst);
			AddStackPoint(stackElement);
		}
	}

	private void AddStackPoint(StackElement element)
	{
		AddPendingEntry(element.elementId);
		RefreshStack();
	}

	private void OnRemoveStack(ElementSnapshot snapshot, StackElement element)
	{
		ulong uniqueId = ((snapshot.uniqueId != 0L) ? snapshot.uniqueId : (element?.uniqueId ?? 0));
		int elementId = ((snapshot.elementId != 0) ? snapshot.elementId : (element?.elementId ?? 0));
		if (m_data != null && uniqueId != 0L)
		{
			ElementMonitorManager.UnregisterStackPointListener(m_data.entityId, uniqueId);
		}
		_stackElementData.RemoveAll((StackElement e) => e.uniqueId == 0L || (uniqueId != 0L && e.uniqueId == uniqueId));
		if (elementId != 0 && _stackElementData.Exists((StackElement e) => e.elementId == elementId))
		{
			RefreshStack();
		}
		else
		{
			TryPlayConsumeThenRefresh(elementId, isBurst: true);
		}
	}

	private void OnStackPointChange(StackElement element, int oldValue, int newValue)
	{
		int num = newValue - oldValue;
		if (num != 0)
		{
			PlayStackPointAnim(element, newValue, num, isBurst: false);
		}
	}

	private void OnStackPointBurst(StackElement element, int oldValue, int newValue)
	{
		int num = newValue - oldValue;
		if (num < 0)
		{
			PlayStackPointAnim(element, newValue, num, isBurst: true);
		}
	}

	private void PlayStackPointAnim(StackElement element, int newValue, int changeCount, bool isBurst)
	{
		int num = ((element != null && element.elementId != 0) ? element.elementId : 0);
		if (num == 0 || !_stackCellIds.TryGetValue(num, out var value) || !_stackList.TryGetCell(value, out var cell))
		{
			if (changeCount < 0)
			{
				TryPlayConsumeThenRefresh(num, isBurst);
			}
			else
			{
				RefreshStack();
			}
		}
		else if (changeCount > 0)
		{
			if (cell.isConsumeAnimPlaying)
			{
				AddPendingEntry(num);
			}
			else
			{
				cell.PlayBallUp(newValue, changeCount);
			}
		}
		else
		{
			cell.PlayBallDown(Math.Max(newValue, 0), changeCount, isBurst);
		}
	}

	private void TryPlayConsumeThenRefresh(int elementId, bool isBurst)
	{
		if (elementId != 0 && _stackCellIds.TryGetValue(elementId, out var value) && _stackList.TryGetCell(value, out var cell) && cell.displayCount > 0)
		{
			if (!cell.isConsumeAnimPlaying)
			{
				int num = ((cell.realCount > 0) ? cell.realCount : cell.displayCount);
				cell.PlayBallDown(0, -num, isBurst);
			}
		}
		else
		{
			RefreshStack();
		}
	}

	private bool HasConsumeAnimPlaying()
	{
		if (m_stackList == null)
		{
			return false;
		}
		for (int i = 0; i < m_stackList.totalCount; i++)
		{
			if (_stackList.TryGetCell(i, out var cell) && cell.isConsumeAnimPlaying)
			{
				return true;
			}
		}
		return false;
	}

	private bool HasMergeAnimPlaying()
	{
		if (m_stackList == null)
		{
			return false;
		}
		for (int i = 0; i < m_stackList.totalCount; i++)
		{
			if (_stackList.TryGetCell(i, out var cell) && cell.isMergeAnimPlaying)
			{
				return true;
			}
		}
		return false;
	}

	private bool HasBlockingBallAnim()
	{
		if (!HasConsumeAnimPlaying())
		{
			return HasMergeAnimPlaying();
		}
		return true;
	}

	public bool RefreshStack()
	{
		if (m_stackList == null)
		{
			return false;
		}
		if (m_refreshing)
		{
			ScheduleDeferredRefresh();
			return false;
		}
		m_refreshing = true;
		try
		{
			return RefreshStackInternal();
		}
		finally
		{
			m_refreshing = false;
		}
	}

	private void ScheduleDeferredRefresh()
	{
		if (m_timer != null && !m_timer.FindTimer("DeferredRefreshStack"))
		{
			m_timer.AddTimerOnce("DeferredRefreshStack", (float _) =>
			{
				RefreshStack();
			}, 0f);
		}
	}

	private void CancelDeferredRefresh()
	{
		m_timer?.RemoveTimer("DeferredRefreshStack");
	}

	private bool RefreshStackInternal()
	{
		_stackElementData.RemoveAll((StackElement e) => e.uniqueId == 0);
		_stackElementData.Sort(StackElementSort);
		m_pendingEntries.RemoveAll((int id) => !_stackElementData.Exists((StackElement e) => e.elementId == id));
		int count = _stackElementData.Count;
		int num = m_stackList.totalCount;
		bool flag = count < num;
		if (!flag)
		{
			int num2 = Math.Min(num, count);
			for (int num3 = 0; num3 < num2; num3++)
			{
				if (!_stackCellIds.TryGetValue(_stackElementData.get_Item(num3).elementId, out var value) || value != num3)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			if (HasBlockingBallAnim())
			{
				return false;
			}
			_stackCellIds.Clear();
			m_stackList.totalCount = 0;
			m_stackList.ReloadData();
			num = 0;
		}
		if (count > num)
		{
			if (num == 0)
			{
				m_stackList.totalCount = count;
				m_stackList.ReloadData();
			}
			else
			{
				for (int num4 = num; num4 < count; num4++)
				{
					m_stackList.AddItemByIndex(num4);
				}
			}
		}
		else
		{
			for (int num5 = 0; num5 < count; num5++)
			{
				if (_stackList.TryGetCell(num5, out var cell) && !HasPendingElement(_stackElementData.get_Item(num5).elementId))
				{
					SyncCellBalls(cell, _stackElementData.get_Item(num5));
				}
			}
		}
		TryPlayPendingEntries();
		return true;
	}

	public void RefreshStackAfterCellAnim()
	{
		if (m_stackList == null)
		{
			return;
		}
		_stackElementData.RemoveAll((StackElement e) => e.uniqueId == 0);
		m_pendingEntries.RemoveAll((int id) => !_stackElementData.Exists((StackElement e) => e.elementId == id));
		if (!NeedsStructuralOrSyncRefresh())
		{
			TryPlayPendingEntries();
		}
		else
		{
			RefreshStack();
		}
	}

	private bool NeedsStructuralOrSyncRefresh()
	{
		int count = _stackElementData.Count;
		int totalCount = m_stackList.totalCount;
		if (count != totalCount)
		{
			return true;
		}
		for (int i = 0; i < count - 1; i++)
		{
			if (StackElementSort(_stackElementData.get_Item(i), _stackElementData.get_Item(i + 1)) > 0)
			{
				return true;
			}
		}
		for (int j = 0; j < count; j++)
		{
			StackElement stackElement = _stackElementData.get_Item(j);
			if (!_stackCellIds.TryGetValue(stackElement.elementId, out var value) || value != j)
			{
				return true;
			}
			if (!_stackList.TryGetCell(j, out var cell))
			{
				return true;
			}
			if (!HasPendingElement(stackElement.elementId) && !cell.isConsumeAnimPlaying && (!cell.isMergeAnimPlaying || stackElement.stackPoint < 5))
			{
				int num = ((stackElement.stackPoint >= 5) ? 1 : stackElement.stackPoint);
				if (stackElement.stackPoint != cell.realCount || cell.displayCount != num)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void TryPlayPendingEntries()
	{
		for (int num = m_pendingEntries.Count - 1; num >= 0; num--)
		{
			int elementId = m_pendingEntries.get_Item(num);
			StackElement stackElement = _stackElementData.Find((StackElement e) => e.elementId == elementId);
			int value;
			CellPlayerStackElement cell;
			if (stackElement == null)
			{
				m_pendingEntries.RemoveAt(num);
			}
			else if (_stackCellIds.TryGetValue(elementId, out value) && _stackList.TryGetCell(value, out cell) && !cell.isConsumeAnimPlaying)
			{
				m_pendingEntries.RemoveAt(num);
				cell.PrepareForEntryAnim();
				int num2 = stackElement.stackPoint - cell.realCount;
				if (num2 > 0)
				{
					cell.PlayBallUp(stackElement.stackPoint, num2);
				}
				else
				{
					SyncCellBalls(cell, stackElement);
				}
			}
		}
	}

	private void AddPendingEntry(int elementId)
	{
		if (!m_pendingEntries.Contains(elementId))
		{
			m_pendingEntries.Add(elementId);
		}
	}

	private bool HasPendingElement(int elementId)
	{
		return m_pendingEntries.Contains(elementId);
	}

	private void OnList_AddCellStack(GameObject go, int index, bool isAnim)
	{
		CellPlayerStackElement cellPlayerStackElement = _stackList.Spawn(go, index);
		StackElement stackElement = _stackElementData.get_Item(index);
		TDBattleDamagetext data = TDBaseTable<TDBattleDamagetextTable, TDBattleDamagetext, int>.GetData(stackElement.elementId);
		if (cellPlayerStackElement.GetElement() != data.element)
		{
			cellPlayerStackElement.SetStackElement(data.element);
		}
		if (!HasPendingElement(stackElement.elementId))
		{
			SyncCellBalls(cellPlayerStackElement, stackElement);
		}
		if (_stackCellIds.ContainsKey(stackElement.elementId))
		{
			_stackCellIds.set_Item(stackElement.elementId, index);
		}
		else
		{
			_stackCellIds.Add(stackElement.elementId, index);
		}
		TryPlayPendingEntries();
	}

	private static void SyncCellBalls(CellPlayerStackElement cell, StackElement stackElement)
	{
		if (!cell.isConsumeAnimPlaying)
		{
			int num = ((stackElement.stackPoint >= 5) ? 1 : stackElement.stackPoint);
			if ((stackElement.stackPoint != cell.realCount || cell.displayCount != num) && (!cell.isMergeAnimPlaying || stackElement.stackPoint < 5))
			{
				int animCount = ((stackElement.stackPoint >= 5) ? stackElement.stackPoint : 0);
				cell.ShowStackBall(stackElement.stackPoint, animCount);
			}
		}
	}

	private void OnList_DeleteCellStack(GameObject go, int index, bool isAnim)
	{
		_stackList.Despawn(index);
	}

	private static int StackElementSort(StackElement a, StackElement b)
	{
		if (b.stackPoint != a.stackPoint)
		{
			return b.stackPoint.CompareTo(a.stackPoint);
		}
		return a.beginLocalTime.CompareTo(b.beginLocalTime);
	}

	private bool CheckIsStackElement(BaseElement element)
	{
		if (element != null)
		{
			return element.elementType == EElementType.StackElement;
		}
		return false;
	}
}
