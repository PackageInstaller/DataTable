using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModulePamiLetterGroupScroll : UIModule, IUpdateSystem
{
	private const string RECT_EMPTY = "rect_empty";

	private const string RECT_MAIL = "rect_mail";

	protected BinderWrap<bool> p_rectEmpty;

	protected BinderWrap<bool> p_rectMail;

	private const string LIST_MAIL = "mailList";

	private const string RECT_SCROLL = "rect_scroll";

	private const string CURVE_LAYOUT = "curve_layout";

	protected int m_maxShowCount = 11;

	protected List<PamiLetterGroup> m_mailList = new List<PamiLetterGroup>();

	protected int m_startIndex;

	protected RectTransform p_rectScroll;

	protected LAnimCurveLayoutGroup p_animCurveLayoutGroup;

	protected LList p_mailList;

	protected TableComponent<CellPamiLetterGroup> p_cellMails;

	private const int FAVOR_SYSTEM_ID = 50;

	protected bool p_isFavorUnlocked;

	protected Vector2 p_direction = Vector2.zero;

	protected int? p_fingerId;

	protected Vector2 p_lastPosition = Vector2.zero;

	protected float p_dragSpeed;

	protected float p_totalDragDistance;

	protected float p_curOffset;

	private const float ELASTIC_MAX = 0.1f;

	protected float p_elastic;

	private float m_scrollAnimStartOffset;

	private float m_scrollTargetOffset;

	private float m_scrollAnimElapsed;

	private bool m_isAnimatingScroll;

	private int m_prevSelectedDataIndex = -1;

	private const float SCROLL_ANIM_DURATION = 0.3f;

	public List<PamiLetterGroup> letterGroupList => m_mailList;

	public GameObject mailListObj => p_mailList?.gameObject;

	public float totalDragDistance => p_totalDragDistance;

	public int startIndex => m_startIndex;

	public int maxShowCount => m_maxShowCount;

	public int totalCount => m_mailList.Count;

	public override void BindComponent()
	{
		base.BindComponent();
		p_rectEmpty = new BinderWrap<bool>("rect_empty", bind);
		p_rectMail = new BinderWrap<bool>("rect_mail", bind);
	}

	public override void Created()
	{
		p_mailList = bind.GetComponent<LList>("mailList");
		p_cellMails = AddComponent<TableComponent<CellPamiLetterGroup>>();
		p_mailList.totalCount = m_mailList.Count;
		p_mailList.ReloadData();
		LList lList = p_mailList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddToList));
		LList lList2 = p_mailList;
		lList2.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList2.onDeleteHandler, new Action<GameObject, int, bool>(OnRemoveFromList));
		p_rectScroll = bind.GetComponent<RectTransform>("rect_scroll");
		p_animCurveLayoutGroup = bind.GetComponent<LAnimCurveLayoutGroup>("curve_layout");
		p_isFavorUnlocked = StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(50);
	}

	public void AddMail(PamiLetterGroup letterGroup)
	{
		m_mailList.Insert(0, letterGroup);
		OnMailListChange(1, isReset: false);
		DoDrag(0f - p_animCurveLayoutGroup.timeDeltaProperty);
	}

	public void RefreshMails(bool isReset = false)
	{
		if (isReset)
		{
			m_startIndex = 0;
			p_curOffset = 0f;
			p_elastic = 0f;
			p_dragSpeed = 0f;
			p_totalDragDistance = 0f;
			SetChildrenInteractable(isInteractable: true);
			m_prevSelectedDataIndex = 0;
			m_isAnimatingScroll = false;
		}
		p_rectEmpty.value = m_mailList.Count == 0;
		p_rectMail.value = m_mailList.Count != 0;
		OnMailListChange(0, isReset);
		if (isReset)
		{
			p_animCurveLayoutGroup.timeShift = 0f;
		}
		if (!isReset && m_mailList.Count != 0)
		{
			int num = Math.Min(m_mailList.Count, m_startIndex + m_maxShowCount);
			for (int i = m_startIndex; i < num; i++)
			{
				int index = num - 1 - i;
				GameObject gameObject = p_mailList.transform.GetChild(index).gameObject;
				p_cellMails.GetCellByIndex(gameObject.GetInstanceID()).Refresh(m_mailList.get_Item(i), p_isFavorUnlocked);
			}
		}
	}

	private void OnMailListChange(int changeCount, bool isReset)
	{
		AdjustCount(changeCount);
		int num = Math.Min(m_mailList.Count, m_startIndex + m_maxShowCount);
		for (int i = m_startIndex; i < num; i++)
		{
			int index = num - 1 - i;
			GameObject gameObject = p_mailList.transform.GetChild(index).gameObject;
			CellPamiLetterGroup cellByIndex = p_cellMails.GetCellByIndex(gameObject.GetInstanceID());
			if (isReset || IsChanged(i, changeCount))
			{
				cellByIndex.OnHide();
				cellByIndex.Refresh(m_mailList.get_Item(i), p_isFavorUnlocked);
				cellByIndex.OnShow();
			}
		}
	}

	private bool IsChanged(int index, int changeCount)
	{
		if (index >= m_startIndex + changeCount)
		{
			return index >= m_startIndex + m_maxShowCount + changeCount;
		}
		return true;
	}

	private void AdjustCount(int changeCount)
	{
		int num = Math.Min(m_mailList.Count - m_startIndex, m_maxShowCount);
		int num2 = num - p_mailList.totalCount;
		if (num2 > 0)
		{
			p_mailList.totalCount = num;
			p_mailList.ReloadData();
		}
		if (changeCount > 0)
		{
			while (changeCount-- > Math.Max(num2, 0))
			{
				p_mailList.transform.GetChild(0).SetSiblingIndex(p_mailList.totalCount - 1);
			}
		}
		else if (changeCount < 0)
		{
			while (changeCount++ < Math.Min(num2, 0))
			{
				p_mailList.transform.GetChild(p_mailList.totalCount - 1).SetSiblingIndex(0);
			}
		}
		if (num2 < 0)
		{
			p_mailList.totalCount = num;
			p_mailList.ReloadData();
		}
	}

	private void OnAddToList(GameObject obj, int id, bool isAnim)
	{
		p_cellMails.Spawn(obj, obj.GetInstanceID()).parent = this;
	}

	private void OnRemoveFromList(GameObject obj, int id, bool isAnim)
	{
		p_cellMails.Despawn(obj.GetInstanceID());
	}

	public void SetDragParam(Vector2 direction)
	{
		p_direction = direction;
	}

	private void OnUIDragStart(Gesture gesture)
	{
		if (!p_fingerId.HasValue && (bool)p_rectScroll.gameObject)
		{
			Transform transform = gesture.go.transform;
			while ((bool)transform && transform != p_rectScroll.gameObject.transform)
			{
				transform = transform.parent;
			}
			if ((bool)transform)
			{
				p_fingerId = gesture.fingerId;
				p_lastPosition = gesture.position;
				p_totalDragDistance = 0f;
				p_dragSpeed = 0f;
			}
		}
	}

	private void OnUIDragEnd(Gesture gesture)
	{
		if (p_fingerId == gesture.fingerId)
		{
			DoGesture(gesture.position, 0f);
			p_fingerId = null;
			SetChildrenInteractable(isInteractable: true);
		}
	}

	private void DoGesture(Vector2 position, float deltaTime)
	{
		Vector2 vector = position - p_lastPosition;
		if (!(vector == Vector2.zero))
		{
			p_lastPosition = position;
			float num = Vector2.Dot(vector / p_rectScroll.rect.size.magnitude, p_direction);
			if (deltaTime > 0f)
			{
				p_dragSpeed = num / deltaTime;
			}
			p_totalDragDistance = Math.Max(p_totalDragDistance + Math.Abs(num), 1f);
			if (p_totalDragDistance > 0.01f)
			{
				SetChildrenInteractable(isInteractable: false);
			}
			DoDrag(num);
		}
	}

	private void DoDrag(float distance)
	{
		if (p_elastic * distance < 0f)
		{
			if (p_elastic > 0f)
			{
				float num = Math.Max(p_elastic + distance, 0f);
				distance += p_elastic - num;
				p_elastic = num;
			}
			else
			{
				float num2 = Math.Min(p_elastic + distance, 0f);
				distance += p_elastic - num2;
				p_elastic = num2;
			}
		}
		float minScrollOffset = GetMinScrollOffset();
		float num3 = 0f;
		p_curOffset += distance;
		if (p_curOffset < minScrollOffset)
		{
			float num4 = minScrollOffset - p_curOffset;
			p_curOffset = minScrollOffset;
			float num5 = 0.1f * p_elastic / (0.1f + p_elastic) - num4;
			p_elastic = 0.1f * num5 / (0.1f - num5);
		}
		else if (p_curOffset > num3)
		{
			float num6 = p_curOffset - num3;
			p_curOffset = num3;
			float num7 = 0.1f * p_elastic / (0.1f - p_elastic) + num6;
			p_elastic = 0.1f * num7 / (0.1f + num7);
		}
		ChangeTargetOffset(p_curOffset + p_elastic);
	}

	private float GetMinScrollOffset()
	{
		return (0f - Math.Max((float)(m_mailList.Count - m_maxShowCount) + 2.4f, 0f)) * p_animCurveLayoutGroup.timeDeltaProperty;
	}

	private void ChangeTargetOffset(float targetOffset)
	{
		int value = -(int)Math.Ceiling(targetOffset / p_animCurveLayoutGroup.timeDeltaProperty);
		value = Math.Clamp(value, 0, Math.Max(m_mailList.Count - 1, 0));
		if (value != m_startIndex)
		{
			int changeCount = m_startIndex - value;
			m_startIndex = value;
			OnMailListChange(changeCount, isReset: false);
		}
		p_animCurveLayoutGroup.timeShift = targetOffset + (float)value * p_animCurveLayoutGroup.timeDeltaProperty;
	}

	private void SetChildrenInteractable(bool isInteractable)
	{
		foreach (KeyValuePair<GameObject, CellPamiLetterGroup> cell in p_cellMails.GetCells())
		{
			cell.Value?.SetInteractable(isInteractable);
		}
	}

	public override void OnShow()
	{
		ScreenTouch.OnUI_Touch += OnUIDragStart;
		ScreenTouch.OnUI_TouchEnd += OnUIDragEnd;
	}

	public override void OnHide()
	{
		ScreenTouch.OnUI_Touch -= OnUIDragStart;
		ScreenTouch.OnUI_TouchEnd -= OnUIDragEnd;
		p_fingerId = null;
		p_dragSpeed = 0f;
		p_elastic = 0f;
		p_totalDragDistance = 0f;
		SetChildrenInteractable(isInteractable: true);
	}

	public override void Destroy()
	{
		LList lList = p_mailList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddToList));
		LList lList2 = p_mailList;
		lList2.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Remove(lList2.onDeleteHandler, new Action<GameObject, int, bool>(OnRemoveFromList));
		base.Destroy();
	}

	public void OnUpdate(float time)
	{
		if (!p_animCurveLayoutGroup)
		{
			return;
		}
		GamepadOnUpdate(time);
		if (!p_fingerId.HasValue)
		{
			if (p_elastic != 0f)
			{
				p_dragSpeed = 0f;
				p_elastic *= (float)Math.Pow(0.005, time);
				if ((double)Math.Abs(p_elastic) < 0.0001)
				{
					p_elastic = 0f;
				}
				ChangeTargetOffset(p_curOffset + p_elastic);
			}
			else if (p_dragSpeed != 0f)
			{
				p_dragSpeed *= (float)Math.Pow(0.01, time);
				if ((double)Math.Abs(p_dragSpeed) < 0.0001)
				{
					p_dragSpeed = 0f;
				}
				DoDrag(p_dragSpeed * time);
			}
		}
		else
		{
			Finger finger = ScreenTouch.instance.center.GetFinger(p_fingerId.Value);
			DoGesture(finger.position, time);
		}
	}

	private void GamepadOnUpdate(float deltaTime)
	{
		if (!m_isAnimatingScroll)
		{
			return;
		}
		if (p_fingerId.HasValue)
		{
			m_isAnimatingScroll = false;
			return;
		}
		m_scrollAnimElapsed += deltaTime;
		float num = Mathf.Clamp01(m_scrollAnimElapsed / 0.3f);
		num = num * num * (3f - 2f * num);
		p_curOffset = Mathf.Lerp(m_scrollAnimStartOffset, m_scrollTargetOffset, num);
		int num2 = m_startIndex;
		ChangeTargetOffset(p_curOffset);
		if (m_scrollAnimElapsed >= 0.3f)
		{
			p_curOffset = m_scrollTargetOffset;
			m_isAnimatingScroll = false;
			ChangeTargetOffset(p_curOffset);
		}
		if (num2 != m_startIndex)
		{
			RebuildExplicitNavigation();
		}
		SelectByDataIndex(m_prevSelectedDataIndex);
	}

	public void ScrollToAndSelect(int dataIndex)
	{
		if (m_mailList.Count != 0)
		{
			dataIndex = Mathf.Clamp(dataIndex, 0, m_mailList.Count - 1);
			if (m_isAnimatingScroll)
			{
				p_curOffset = m_scrollTargetOffset;
				m_isAnimatingScroll = false;
				ChangeTargetOffset(p_curOffset);
				RebuildExplicitNavigation();
			}
			m_prevSelectedDataIndex = dataIndex;
			float value = (float)(-(dataIndex - 2)) * p_animCurveLayoutGroup.timeDeltaProperty;
			value = Mathf.Clamp(value, GetMinScrollOffset(), 0f);
			if (!Mathf.Approximately(value, p_curOffset))
			{
				ScrollToOffset(value);
			}
			SelectByDataIndex(dataIndex);
		}
	}

	private void ScrollToOffset(float targetOffset)
	{
		m_scrollAnimStartOffset = p_curOffset;
		m_scrollTargetOffset = targetOffset;
		m_scrollAnimElapsed = 0f;
		m_isAnimatingScroll = true;
		p_elastic = 0f;
		p_dragSpeed = 0f;
	}

	private void SelectByDataIndex(int dataIndex)
	{
		Transform transform = p_mailList?.transform;
		if (transform == null || transform.childCount == 0)
		{
			return;
		}
		int num = Math.Min(m_mailList.Count, m_startIndex + m_maxShowCount) - 1 - dataIndex;
		if (num < 0 || num >= transform.childCount)
		{
			return;
		}
		Transform child = transform.GetChild(num);
		if (child.gameObject.activeInHierarchy)
		{
			LButton componentInChildren = child.GetComponentInChildren<LButton>(includeInactive: true);
			if (componentInChildren != null && componentInChildren.isActiveAndEnabled)
			{
				componentInChildren.Select();
			}
		}
	}

	private void RebuildExplicitNavigation()
	{
		Transform transform = p_mailList?.transform;
		if (transform == null)
		{
			return;
		}
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (child.gameObject.activeInHierarchy)
			{
				LButton componentInChildren = child.GetComponentInChildren<LButton>(includeInactive: true);
				if (!(componentInChildren == null) && componentInChildren.isActiveAndEnabled)
				{
					componentInChildren.navigation = new Navigation
					{
						mode = Navigation.Mode.Explicit,
						selectOnLeft = null,
						selectOnRight = null,
						selectOnUp = null,
						selectOnDown = null
					};
				}
			}
		}
	}

	public void RebuildNavAndSelect(int dataIndex)
	{
		m_prevSelectedDataIndex = dataIndex;
		RebuildExplicitNavigation();
		SelectByDataIndex(dataIndex);
	}
}
