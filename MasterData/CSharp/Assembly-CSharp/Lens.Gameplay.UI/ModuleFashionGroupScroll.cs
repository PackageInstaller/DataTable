using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Tools;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleFashionGroupScroll : UIModule, IUpdateSystem
{
	private const string RECT_EMPTY = "rect_empty";

	private const string RECT_MAIL = "rect_mail";

	protected BinderWrap<bool> p_rectEmpty;

	protected BinderWrap<bool> p_rectMail;

	private const string LIST_MAIL = "fashionList";

	private const string RECT_SCROLL = "rect_scroll";

	private const string CURVE_LAYOUT = "curve_layout";

	protected int m_maxShowCount = 4;

	protected List<int> m_mailList = new List<int>();

	protected int m_startIndex;

	protected RectTransform p_rectScroll;

	protected LAnimCurveLayoutGroup p_animCurveLayoutGroup;

	protected LList p_mailList;

	protected TableComponent<ShopPetStageItem> p_cellMails;

	protected Vector2 p_direction = Vector2.zero;

	protected int? p_fingerId;

	protected Vector2 p_lastPosition = Vector2.zero;

	protected float p_dragSpeed;

	protected float p_totalDragDistance;

	protected float p_curOffset;

	private const float ELASTIC_MAX = 0.1f;

	protected float p_elastic;

	public List<int> letterGroupList => m_mailList;

	public float totalDragDistance => p_totalDragDistance;

	public override void BindComponent()
	{
		base.BindComponent();
		p_rectEmpty = new BinderWrap<bool>("rect_empty", bind);
		p_rectMail = new BinderWrap<bool>("rect_mail", bind);
	}

	public override void Created()
	{
		p_mailList = bind.GetComponent<LList>("fashionList");
		p_cellMails = AddComponent<TableComponent<ShopPetStageItem>>();
		p_mailList.totalCount = m_mailList.Count;
		p_mailList.ReloadData();
		LList lList = p_mailList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddToList));
		LList lList2 = p_mailList;
		lList2.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList2.onDeleteHandler, new Action<GameObject, int, bool>(OnRemoveFromList));
		p_rectScroll = bind.GetComponent<RectTransform>("rect_scroll");
		p_animCurveLayoutGroup = bind.GetComponent<LAnimCurveLayoutGroup>("curve_layout");
	}

	public void AddMail(int petId)
	{
		m_mailList.Insert(0, petId);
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
			p_animCurveLayoutGroup.timeShift = 0f;
			SetChildrenInteractable(isInteractable: true);
		}
		p_rectEmpty.value = m_mailList.Count == 0;
		p_rectMail.value = m_mailList.Count != 0;
		OnMailListChange(0, isReset);
		if (m_mailList.Count != 0)
		{
			int num = Math.Min(m_mailList.Count, m_startIndex + m_maxShowCount);
			for (int i = m_startIndex; i < num; i++)
			{
				int index = num - 1 - i;
				GameObject gameObject = p_mailList.transform.GetChild(index).gameObject;
				p_cellMails.GetCellByIndex(gameObject.GetInstanceID()).InitData(m_mailList.get_Item(i));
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
			ShopPetStageItem cellByIndex = p_cellMails.GetCellByIndex(gameObject.GetInstanceID());
			if (isReset || IsChanged(i, changeCount))
			{
				cellByIndex.OnHide();
				cellByIndex.InitData(m_mailList.get_Item(i));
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
		float num3 = (0f - Math.Max((float)(m_mailList.Count - m_maxShowCount) + 2.4f, 0f)) * p_animCurveLayoutGroup.timeDeltaProperty;
		float num4 = 0f;
		p_curOffset += distance;
		if (p_curOffset < num3)
		{
			float num5 = num3 - p_curOffset;
			p_curOffset = num3;
			float num6 = 0.1f * p_elastic / (0.1f + p_elastic) - num5;
			p_elastic = 0.1f * num6 / (0.1f - num6);
		}
		else if (p_curOffset > num4)
		{
			float num7 = p_curOffset - num4;
			p_curOffset = num4;
			float num8 = 0.1f * p_elastic / (0.1f - p_elastic) + num7;
			p_elastic = 0.1f * num8 / (0.1f + num8);
		}
		ChangeTargetOffset(p_curOffset + p_elastic);
	}

	private void ChangeTargetOffset(float targetOffset)
	{
		int value = -(int)Math.Ceiling(targetOffset / p_animCurveLayoutGroup.timeDeltaProperty);
		value = Math.Clamp(value, 0, Math.Max(m_mailList.Count - 1, 0));
		p_animCurveLayoutGroup.timeShift = targetOffset + (float)value * p_animCurveLayoutGroup.timeDeltaProperty;
		if (value != m_startIndex)
		{
			int changeCount = m_startIndex - value;
			m_startIndex = value;
			OnMailListChange(changeCount, isReset: false);
		}
	}

	private void SetChildrenInteractable(bool isInteractable)
	{
		foreach (KeyValuePair<GameObject, ShopPetStageItem> cell in p_cellMails.GetCells())
		{
			_ = cell;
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
}
