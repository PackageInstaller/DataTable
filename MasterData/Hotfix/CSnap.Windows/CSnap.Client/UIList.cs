using System;
using System.Collections.Generic;
using CSnap.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

[DisallowMultipleComponent]
[AddComponentMenu("UI/UIList")]
[ExecuteInEditMode]
public class UIList : UIComponentBase, ILayoutElement
{
	public enum Arrangement
	{
		Horizontal,
		Vertical,
		CellSnap,
		HorizontalAutoCellSize,
		VerticalAutoCellSize,
		HorizontalExpand,
		VerticalExpandd
	}

	public enum Sorting
	{
		None,
		Alphabetic,
		Horizontal,
		Vertical,
		Custom
	}

	public enum Alignment
	{
		LeftCorner,
		RightCorner,
		MidTop
	}

	public delegate void OnLoopSetData(GameObject gobj, int index);

	public GameObject TemplateItem;

	public GameObject[] MultiTemplateItem;

	[HideInInspector]
	private List<GameObject> listIdleItem;

	public Arrangement arrangement;

	public bool isHorizontalCenter;

	public bool isVerticalCenter;

	public bool PerLineReverse;

	public bool PerColReverse;

	public int SpaceWidth;

	public int SpaceHeight;

	public Sorting sorting;

	public int maxPerLine;

	public float cellWidth = 200f;

	public float cellHeight = 200f;

	public bool hideInactive = true;

	public Comparison<RectTransform> onCustomSort;

	public bool RepositionAllChildren;

	public bool IsLayoutElement;

	public bool RepositionWithLayoutElement;

	protected bool mReposition = true;

	protected bool mInitDone;

	public Alignment alignment;

	private static Vector2[] alignmentPivot = new Vector2[3]
	{
		new Vector2(0f, 1f),
		new Vector2(1f, 1f),
		new Vector2(0.5f, 1f)
	};

	public RectTransform rectTrans;

	public bool needUpdate;

	private Vector2 m_TotalMinSize = Vector2.zero;

	private Vector2 m_TotalPreferredSize = Vector2.zero;

	private Vector2 m_TotalFlexibleSize = Vector2.zero;

	private int uid;

	[NonSerialized]
	[HideInInspector]
	public List<RectTransform> listItem = new List<RectTransform>();

	public UILoopScrollRect parentLoopScrollRect;

	public bool IsLoopMode;

	[NonSerialized]
	public int LoopModeCount;

	public OnLoopSetData onLoopSetData;

	public bool repositionNow
	{
		set
		{
			if (value)
			{
				mReposition = true;
				enabled = true;
			}
		}
	}

	public bool horizontalScroll
	{
		get
		{
			if (arrangement != Arrangement.Vertical)
			{
				return arrangement == Arrangement.VerticalAutoCellSize;
			}
			return true;
		}
	}

	public bool verticalScroll
	{
		get
		{
			if (arrangement != Arrangement.Horizontal)
			{
				return arrangement == Arrangement.HorizontalAutoCellSize;
			}
			return true;
		}
	}

	public virtual float minWidth => 0f;

	public virtual float preferredWidth { get; set; }

	public virtual float flexibleWidth => -1f;

	public virtual float minHeight => 0f;

	public virtual float preferredHeight { get; set; }

	public virtual float flexibleHeight => -1f;

	public virtual int layoutPriority => 0;

	public List<RectTransform> GetChildList()
	{
		Transform transform = base.transform;
		List<RectTransform> list = new List<RectTransform>();
		for (int i = 0; i < transform.childCount; i++)
		{
			RectTransform rectTransform = transform.GetChild(i) as RectTransform;
			if (!hideInactive || ((bool)rectTransform && rectTransform.gameObject.activeSelf))
			{
				list.Add(rectTransform);
			}
		}
		if (sorting != Sorting.None && arrangement != Arrangement.CellSnap)
		{
			if (sorting == Sorting.Alphabetic)
			{
				list.Sort(SortByName);
			}
			else if (sorting == Sorting.Horizontal)
			{
				list.Sort(SortHorizontal);
			}
			else if (sorting == Sorting.Vertical)
			{
				list.Sort(SortVertical);
			}
			else if (onCustomSort != null)
			{
				list.Sort(onCustomSort);
			}
			else
			{
				Sort(list);
			}
		}
		return list;
	}

	protected override void Awake()
	{
		rectTrans = transform as RectTransform;
		if (TemplateItem != null)
		{
			TemplateItem.SetActive(value: false);
		}
		if (MultiTemplateItem != null)
		{
			int i = 0;
			for (int num = MultiTemplateItem.Length; i < num; i++)
			{
				MultiTemplateItem[i].SetActive(value: false);
			}
		}
		if (IsLoopMode && Application.isPlaying)
		{
			UILoopScrollRect componentInParent = gameObject.GetComponentInParent<UILoopScrollRect>();
			if ((bool)componentInParent)
			{
				componentInParent.uilist = this;
				parentLoopScrollRect = componentInParent;
			}
		}
	}

	protected override void Start()
	{
		if (mReposition)
		{
			Reposition();
		}
	}

	public void Update()
	{
		if (mReposition || needUpdate)
		{
			Reposition();
			LayoutRebuilder.MarkLayoutForRebuild(rectTrans);
		}
		if (!IsLayoutElement)
		{
			enabled = false;
		}
		if (listIdleItem != null)
		{
			for (int i = 0; i < listIdleItem.Count; i++)
			{
				listIdleItem.get_Item(i).SetActive(value: false);
			}
		}
	}

	public static int SortByName(Transform a, Transform b)
	{
		return string.Compare(a.name, b.name);
	}

	public static int SortHorizontal(Transform a, Transform b)
	{
		return a.localPosition.x.CompareTo(b.localPosition.x);
	}

	public static int SortVertical(Transform a, Transform b)
	{
		return b.localPosition.y.CompareTo(a.localPosition.y);
	}

	protected virtual void Sort(List<RectTransform> list)
	{
	}

	[ContextMenu("Execute")]
	public virtual void Reposition()
	{
		List<RectTransform> list = null;
		if (RepositionAllChildren)
		{
			list = GetChildList();
		}
		else if (hideInactive)
		{
			list = new List<RectTransform>();
			for (int i = 0; i < listItem.Count; i++)
			{
				if (listItem.get_Item(i).gameObject.activeSelf)
				{
					list.Add(listItem.get_Item(i));
				}
			}
		}
		else
		{
			list = listItem;
		}
		ResetPosition(list);
	}

	protected virtual void ResetPosition(List<RectTransform> list)
	{
		if (rectTrans == null)
		{
			return;
		}
		mReposition = false;
		if (arrangement == Arrangement.CellSnap)
		{
			return;
		}
		Vector2 anchoredPosition = Vector2.zero;
		if (arrangement == Arrangement.HorizontalAutoCellSize || arrangement == Arrangement.VerticalAutoCellSize)
		{
			float num = 0f;
			float num2 = 0f;
			float b = 0f;
			float b2 = 0f;
			int i = 0;
			for (int count = list.Count; i < count; i++)
			{
				RectTransform rectTransform = list.get_Item(i);
				Vector2 anchorMin = (rectTransform.anchorMax = alignmentPivot[(int)alignment]);
				rectTransform.anchorMin = anchorMin;
				rectTransform.pivot = alignmentPivot[(int)alignment];
				rectTransform.anchoredPosition = anchoredPosition;
				Vector2 vector2 = rectTransform.sizeDelta;
				if (RepositionWithLayoutElement && rectTransform.GetComponent<ILayoutElement>() != null)
				{
					vector2 = new Vector2(LayoutUtility.GetPreferredWidth(rectTransform), LayoutUtility.GetPreferredHeight(rectTransform));
				}
				if (arrangement == Arrangement.HorizontalAutoCellSize)
				{
					num2 = Mathf.Max(vector2.y, num2);
					b = Mathf.Max(anchoredPosition.x + vector2.x, b);
					b2 = Mathf.Max(anchoredPosition.y * -1f + num2, b2);
					if (maxPerLine > 0 && (i + 1) % maxPerLine == 0)
					{
						if (i + 1 == count)
						{
							break;
						}
						anchoredPosition.x = 0f;
						anchoredPosition.y = anchoredPosition.y - num2 - (float)SpaceHeight;
						num2 = vector2.y;
					}
					else
					{
						anchoredPosition.x = anchoredPosition.x + vector2.x + (float)SpaceWidth;
					}
					if (maxPerLine > 0 && (i + 2) % maxPerLine == 0)
					{
						num2 = 0f;
					}
				}
				else
				{
					if (arrangement != Arrangement.VerticalAutoCellSize)
					{
						continue;
					}
					num = Mathf.Max(vector2.x, num);
					b = Mathf.Max(anchoredPosition.x + num, b);
					b2 = Mathf.Max(anchoredPosition.y * -1f + vector2.y, b2);
					if (maxPerLine > 0 && (i + 1) % maxPerLine == 0)
					{
						if (i + 1 == count)
						{
							break;
						}
						anchoredPosition.y = 0f;
						anchoredPosition.x = anchoredPosition.x + num + (float)SpaceWidth;
						num = vector2.x;
					}
					else
					{
						anchoredPosition.y = anchoredPosition.y - vector2.y - (float)SpaceHeight;
					}
					if (maxPerLine > 0 && (i + 2) % maxPerLine == 0)
					{
						num = 0f;
					}
				}
			}
			preferredWidth = b;
			preferredHeight = b2;
			rectTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, preferredWidth);
			rectTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, preferredHeight);
		}
		else if (arrangement == Arrangement.HorizontalExpand || arrangement == Arrangement.VerticalExpandd)
		{
			int num3 = 0;
			if (arrangement == Arrangement.HorizontalExpand)
			{
				num3 = 0;
			}
			else if (arrangement == Arrangement.VerticalExpandd)
			{
				num3 = 1;
			}
			float num4 = 0f;
			float num5 = 0f;
			float num6 = 0f;
			float a = 0f;
			float a2 = 0f;
			float a3 = 0f;
			float num7 = ((num3 == 0) ? SpaceWidth : SpaceHeight);
			for (int j = 0; j < list.Count; j++)
			{
				if (maxPerLine > 0 && j % maxPerLine == 0)
				{
					a = Mathf.Max(a, num4);
					a2 = Mathf.Max(a2, num5);
					a3 = Mathf.Max(a3, num6);
					num4 = 0f;
					num5 = 0f;
					num6 = 0f;
				}
				RectTransform rectTransform2 = list.get_Item(j);
				float min;
				float preferred;
				float flexible;
				if (rectTransform2.GetComponent<ILayoutElement>() != null)
				{
					GetChildSizes(rectTransform2, num3, out min, out preferred, out flexible);
				}
				else
				{
					min = (preferred = rectTransform2.sizeDelta.get_Item(num3));
					flexible = 1f;
				}
				float num8 = rectTransform2.localScale.get_Item(num3);
				min *= num8;
				preferred *= num8;
				flexible *= num8;
				num4 += min + num7;
				num5 += preferred + num7;
				num6 += flexible;
			}
			a = Mathf.Max(a, num4);
			a2 = Mathf.Max(a2, num5);
			a3 = Mathf.Max(a3, num6);
			if (list.Count > 0)
			{
				a -= num7;
				a2 -= num7;
			}
			a2 = Mathf.Max(a, a2);
			m_TotalMinSize.set_Item(num3, a);
			m_TotalPreferredSize.set_Item(num3, a2);
			m_TotalFlexibleSize.set_Item(num3, a3);
			float num9 = ((num3 == 0) ? rectTrans.rect.width : rectTrans.rect.height);
			float num10 = 0f;
			float num11 = num9 - GetTotalPreferredSize(num3);
			if (num11 > 0f)
			{
				num10 = num11 / GetTotalFlexibleSize(num3);
			}
			float t = 0f;
			if (GetTotalMinSize(num3) != GetTotalPreferredSize(num3))
			{
				t = Mathf.Clamp01((num9 - GetTotalMinSize(num3)) / (GetTotalPreferredSize(num3) - GetTotalMinSize(num3)));
			}
			float num12 = 0f;
			float num13 = 0f;
			float b3 = 0f;
			float b4 = 0f;
			float num14 = 0f;
			int k = 0;
			for (int count2 = list.Count; k < count2; k++)
			{
				RectTransform rectTransform3 = list.get_Item(k);
				Vector2 anchorMin = (rectTransform3.anchorMax = alignmentPivot[(int)alignment]);
				rectTransform3.anchorMin = anchorMin;
				rectTransform3.pivot = alignmentPivot[(int)alignment];
				rectTransform3.anchoredPosition = anchoredPosition;
				Vector2 sizeDelta = rectTransform3.sizeDelta;
				float value = sizeDelta.get_Item(num3);
				if (rectTransform3.GetComponent<ILayoutElement>() != null)
				{
					GetChildSizes(rectTransform3, num3, out var min2, out var preferred2, out var flexible2);
					float num15 = rectTransform3.localScale.get_Item(num3);
					float num16 = Mathf.Lerp(min2, preferred2, t);
					num16 += flexible2 * num10;
					num14 += num16 * num15 + num7;
					value = num16;
				}
				else
				{
					num14 = sizeDelta.get_Item(num3);
				}
				Vector2 sizeDelta2 = rectTransform3.sizeDelta;
				sizeDelta2.set_Item(num3, value);
				rectTransform3.sizeDelta = sizeDelta2;
				if (arrangement == Arrangement.HorizontalExpand)
				{
					num13 = Mathf.Max(sizeDelta.y, num13);
					b3 = Mathf.Max(anchoredPosition.x + sizeDelta.x, b3);
					b4 = Mathf.Max(anchoredPosition.y * -1f + num13, b4);
					if (maxPerLine > 0 && (k + 1) % maxPerLine == 0)
					{
						if (k + 1 == count2)
						{
							break;
						}
						num14 = (anchoredPosition.x = 0f);
						anchoredPosition.y = anchoredPosition.y - num13 - (float)SpaceHeight;
						num13 = sizeDelta.y;
					}
					else
					{
						anchoredPosition.x = num14;
					}
					if (maxPerLine > 0 && (k + 2) % maxPerLine == 0)
					{
						num13 = 0f;
					}
				}
				else
				{
					if (arrangement != Arrangement.VerticalExpandd)
					{
						continue;
					}
					num12 = Mathf.Max(sizeDelta.x, num12);
					b3 = Mathf.Max(anchoredPosition.x + num12, b3);
					b4 = Mathf.Max(anchoredPosition.y * -1f + sizeDelta.y, b4);
					if (maxPerLine > 0 && (k + 1) % maxPerLine == 0)
					{
						if (k + 1 == count2)
						{
							break;
						}
						num14 = (anchoredPosition.y = 0f);
						anchoredPosition.x = anchoredPosition.x + num12 + (float)SpaceWidth;
						num12 = sizeDelta.x;
					}
					else
					{
						anchoredPosition.y = 0f - num14;
					}
					if (maxPerLine > 0 && (k + 2) % maxPerLine == 0)
					{
						num12 = 0f;
					}
				}
			}
			preferredWidth = b3;
			preferredHeight = b4;
			if (arrangement == Arrangement.HorizontalExpand)
			{
				rectTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, preferredHeight);
			}
			else if (arrangement == Arrangement.VerticalExpandd)
			{
				rectTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, preferredWidth);
			}
		}
		else
		{
			int num17 = 0;
			int num18 = 0;
			int num19 = 0;
			int num20 = 0;
			float num21 = 0f;
			float num22 = 0f;
			if (arrangement == Arrangement.Horizontal && isVerticalCenter)
			{
				int num23 = (list.Count + maxPerLine - 1) / maxPerLine;
				float num24 = (cellHeight + (float)SpaceHeight) * (float)num23 - parentLoopScrollRect.viewport.rect.height;
				if (num24 < 0f)
				{
					num22 = num24 / 2f;
				}
			}
			if (arrangement == Arrangement.Vertical && isHorizontalCenter)
			{
				int num25 = (list.Count + maxPerLine - 1) / maxPerLine;
				float num26 = parentLoopScrollRect.viewport.rect.width - (cellWidth + (float)SpaceWidth) * (float)num25;
				if (num26 > 0f)
				{
					num21 = num26 / 2f;
				}
			}
			int l = 0;
			for (int count3 = list.Count; l < count3; l++)
			{
				RectTransform rectTransform4 = list.get_Item(l);
				if (arrangement == Arrangement.CellSnap)
				{
					Vector2 anchoredPosition2 = rectTransform4.anchoredPosition;
					if (cellWidth > 0f)
					{
						anchoredPosition.x = Mathf.Round(anchoredPosition2.x / cellWidth) * cellWidth;
					}
					if (cellHeight > 0f)
					{
						anchoredPosition.y = Mathf.Round(anchoredPosition2.y / cellHeight) * cellHeight;
					}
				}
				else if (arrangement == Arrangement.Horizontal)
				{
					Vector2 anchorMin = (rectTransform4.anchorMax = new Vector2(0f, 1f));
					rectTransform4.anchorMin = anchorMin;
					rectTransform4.pivot = new Vector2(0f, 1f);
					anchoredPosition = new Vector2((cellWidth + (float)SpaceWidth) * (float)num17, (0f - (cellHeight + (float)SpaceHeight)) * (float)num18);
					if (isHorizontalCenter)
					{
						num21 = 0f;
						num21 = (((num18 + 1) * maxPerLine <= count3) ? (parentLoopScrollRect.viewport.rect.width - (cellWidth + (float)SpaceWidth) * (float)maxPerLine) : (parentLoopScrollRect.viewport.rect.width - (cellWidth + (float)SpaceWidth) * (float)(count3 - num18 * maxPerLine)));
						num21 /= 2f;
					}
				}
				else if (arrangement == Arrangement.Vertical)
				{
					Vector2 anchorMin = (rectTransform4.anchorMax = new Vector2(0f, 1f));
					rectTransform4.anchorMin = anchorMin;
					rectTransform4.pivot = new Vector2(0f, 1f);
					anchoredPosition = new Vector2((cellWidth + (float)SpaceWidth) * (float)num18, (0f - (cellHeight + (float)SpaceHeight)) * (float)num17);
					if (isVerticalCenter)
					{
						num22 = 0f;
						num22 = (((num18 + 1) * maxPerLine <= count3) ? ((cellHeight + (float)SpaceHeight) * (float)maxPerLine - parentLoopScrollRect.viewport.rect.height) : ((cellHeight + (float)SpaceHeight) * (float)(count3 - num18 * maxPerLine) - parentLoopScrollRect.viewport.rect.height));
						num22 /= 2f;
					}
				}
				anchoredPosition = (rectTransform4.anchoredPosition = new Vector2(anchoredPosition.x + num21, anchoredPosition.y + num22));
				num19 = Mathf.Max(num19, num17);
				num20 = Mathf.Max(num20, num18);
				if (++num17 >= maxPerLine && maxPerLine > 0)
				{
					num17 = 0;
					num18++;
				}
			}
			if (arrangement == Arrangement.Vertical)
			{
				int num27 = num20;
				num20 = num19;
				num19 = num27;
			}
			if (list.Count == 0)
			{
				preferredWidth = 0f;
				preferredHeight = 0f;
				rectTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, preferredWidth);
				rectTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, preferredHeight);
			}
			else
			{
				preferredWidth = (float)(num19 + 1) * cellWidth + (float)(num19 * SpaceWidth);
				preferredHeight = (float)(num20 + 1) * cellHeight + (float)(num20 * SpaceHeight);
				rectTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, preferredWidth);
				rectTrans.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, preferredHeight);
			}
		}
		if (PerLineReverse)
		{
			int m = 0;
			for (int count4 = list.Count; m < count4; m++)
			{
				RectTransform rectTransform5 = list.get_Item(m);
				Vector2 anchoredPosition3 = rectTransform5.anchoredPosition;
				if (arrangement == Arrangement.Horizontal)
				{
					float num28 = anchoredPosition3.y - rectTrans.sizeDelta.y / 2f;
					num28 = num28 * -1f + rectTrans.sizeDelta.y / 2f - rectTrans.sizeDelta.y * 2f + cellHeight;
					rectTransform5.anchoredPosition = new Vector2(anchoredPosition3.x, num28);
				}
				else if (arrangement == Arrangement.Vertical)
				{
					float num29 = anchoredPosition3.x - rectTrans.sizeDelta.x / 2f;
					num29 = num29 * -1f + rectTrans.sizeDelta.x / 2f - cellWidth;
					rectTransform5.anchoredPosition = new Vector2(num29, anchoredPosition3.y);
				}
				else if (arrangement == Arrangement.HorizontalAutoCellSize)
				{
					float num30 = anchoredPosition3.y - rectTrans.sizeDelta.y / 2f;
					num30 = num30 * -1f + rectTrans.sizeDelta.y / 2f - rectTrans.sizeDelta.y * 2f + rectTransform5.sizeDelta.y;
					rectTransform5.anchoredPosition = new Vector2(anchoredPosition3.x, num30);
				}
				else if (arrangement == Arrangement.VerticalAutoCellSize)
				{
					float num31 = anchoredPosition3.x - rectTrans.sizeDelta.x / 2f;
					num31 = num31 * -1f + rectTrans.sizeDelta.x / 2f - rectTransform5.sizeDelta.x;
					rectTransform5.anchoredPosition = new Vector2(num31, anchoredPosition3.y);
				}
			}
		}
		if (!PerColReverse)
		{
			return;
		}
		int n = 0;
		for (int count5 = list.Count; n < count5; n++)
		{
			RectTransform rectTransform6 = list.get_Item(n);
			Vector2 anchoredPosition4 = rectTransform6.anchoredPosition;
			if (arrangement == Arrangement.Horizontal)
			{
				float num32 = anchoredPosition4.x - rectTrans.sizeDelta.x / 2f;
				num32 = num32 * -1f + rectTrans.sizeDelta.x / 2f - cellWidth;
				rectTransform6.anchoredPosition = new Vector2(num32, anchoredPosition4.y);
			}
			else if (arrangement == Arrangement.Vertical)
			{
				float num33 = anchoredPosition4.y - rectTrans.sizeDelta.y / 2f;
				num33 = num33 * -1f + rectTrans.sizeDelta.y / 2f - rectTrans.sizeDelta.y * 2f + cellHeight;
				rectTransform6.anchoredPosition = new Vector2(anchoredPosition4.x, num33);
			}
			else if (arrangement == Arrangement.HorizontalAutoCellSize)
			{
				float num34 = anchoredPosition4.x - rectTrans.sizeDelta.x / 2f;
				num34 = num34 * -1f + rectTrans.sizeDelta.x / 2f - rectTransform6.sizeDelta.x;
				rectTransform6.anchoredPosition = new Vector2(num34, anchoredPosition4.y);
			}
			else if (arrangement == Arrangement.VerticalAutoCellSize)
			{
				float num35 = anchoredPosition4.y - rectTrans.sizeDelta.y / 2f;
				num35 = num35 * -1f + rectTrans.sizeDelta.y / 2f - rectTrans.sizeDelta.y * 2f + rectTransform6.sizeDelta.y;
				rectTransform6.anchoredPosition = new Vector2(anchoredPosition4.x, num35);
			}
		}
	}

	protected float GetTotalMinSize(int axis)
	{
		return m_TotalMinSize.get_Item(axis);
	}

	protected float GetTotalPreferredSize(int axis)
	{
		return m_TotalPreferredSize.get_Item(axis);
	}

	protected float GetTotalFlexibleSize(int axis)
	{
		return m_TotalFlexibleSize.get_Item(axis);
	}

	private void GetChildSizes(RectTransform child, int axis, out float min, out float preferred, out float flexible)
	{
		min = LayoutUtility.GetMinSize(child, axis);
		preferred = LayoutUtility.GetPreferredSize(child, axis);
		flexible = LayoutUtility.GetFlexibleSize(child, axis);
		flexible = Mathf.Max(flexible, 1f);
	}

	public GameObject AddListItem(bool checkOverFlow = false)
	{
		if (TemplateItem == null)
		{
			return null;
		}
		if (checkOverFlow)
		{
			uid = ++uid % 8999;
		}
		else
		{
			uid++;
		}
		if (TemplateItem.activeSelf)
		{
			TemplateItem.SetActive(value: false);
		}
		GameObject gameObject = getIdleItem();
		if (gameObject == null)
		{
			gameObject = UnityEngine.Object.Instantiate(TemplateItem);
		}
		gameObject.transform.SetParent(transform, worldPositionStays: false);
		gameObject.name = TemplateItem.name + IntToStringCache.ToStringCached(uid + 1000);
		gameObject.SetActive(value: true);
		listItem.Add(gameObject.transform as RectTransform);
		repositionNow = true;
		return gameObject;
	}

	public GameObject AddListItemFront()
	{
		if (TemplateItem == null)
		{
			return null;
		}
		uid++;
		if (TemplateItem.activeSelf)
		{
			TemplateItem.SetActive(value: false);
		}
		GameObject gameObject = getIdleItem();
		if (gameObject == null)
		{
			gameObject = UnityEngine.Object.Instantiate(TemplateItem);
		}
		gameObject.transform.SetParent(transform, worldPositionStays: false);
		gameObject.name = TemplateItem.name + IntToStringCache.ToStringCached(uid + 1000);
		gameObject.SetActive(value: true);
		listItem.Insert(0, gameObject.transform as RectTransform);
		repositionNow = true;
		return gameObject;
	}

	public void IdleItem(GameObject gameObject)
	{
		if (gameObject == null)
		{
			return;
		}
		int i = 0;
		for (int count = listItem.Count; i < count; i++)
		{
			if (listItem.get_Item(i).gameObject == gameObject)
			{
				gameObject.SetActive(value: false);
				if (listIdleItem == null)
				{
					listIdleItem = new List<GameObject>();
				}
				enabled = true;
				listIdleItem.Add(gameObject);
				listItem.RemoveAt(i);
				repositionNow = true;
				break;
			}
		}
	}

	public void IdleItemByIndex(int index)
	{
		if (index < 0 || index >= listItem.Count)
		{
			return;
		}
		if (listItem.get_Item(index) != null && listItem.get_Item(index).gameObject != null)
		{
			listItem.get_Item(index).gameObject.SetActive(value: false);
			if (listIdleItem == null)
			{
				listIdleItem = new List<GameObject>();
			}
			enabled = true;
			listIdleItem.Add(listItem.get_Item(index).gameObject);
		}
		listItem.RemoveAt(index);
		repositionNow = true;
	}

	public void IdleAll()
	{
		int i = 0;
		for (int count = listItem.Count; i < count; i++)
		{
			if (listIdleItem == null)
			{
				listIdleItem = new List<GameObject>();
			}
			enabled = true;
			listItem.get_Item(i).gameObject.SetActive(value: false);
			listIdleItem.Add(listItem.get_Item(i).gameObject);
		}
		listItem.Clear();
		repositionNow = true;
	}

	public void RemoveItem(GameObject gameObject)
	{
		int i = 0;
		for (int count = listItem.Count; i < count; i++)
		{
			if (listItem.get_Item(i).gameObject == gameObject)
			{
				UnityEngine.Object.DestroyImmediate(gameObject);
				listItem.RemoveAt(i);
				repositionNow = true;
				break;
			}
		}
	}

	public void RemoveItemByIndex(int index)
	{
		if (index >= 0 && index < listItem.Count)
		{
			if (listItem.get_Item(index) != null && listItem.get_Item(index).gameObject != null)
			{
				UnityEngine.Object.DestroyImmediate(listItem.get_Item(index).gameObject);
			}
			listItem.RemoveAt(index);
			repositionNow = true;
		}
	}

	public void RemoveAll()
	{
		int i = 0;
		for (int count = listItem.Count; i < count; i++)
		{
			UnityEngine.Object.DestroyImmediate(listItem.get_Item(i).gameObject);
		}
		listItem.Clear();
		repositionNow = true;
	}

	public void RemoveOverCount(int count)
	{
		int count2 = listItem.Count;
		if (count2 <= count)
		{
			return;
		}
		for (int num = count2 - 1; num >= 0; num--)
		{
			if (num >= count)
			{
				RemoveItemByIndex(num);
			}
		}
	}

	public GameObject GetItemByIndex(int index)
	{
		if (index < 0 || index >= listItem.Count)
		{
			return null;
		}
		return listItem.get_Item(index).gameObject;
	}

	public int GetItemCount()
	{
		return listItem.Count;
	}

	public GameObject GetMultiTemplateItem(string name)
	{
		if (MultiTemplateItem == null)
		{
			return null;
		}
		int i = 0;
		for (int num = MultiTemplateItem.Length; i < num; i++)
		{
			if (MultiTemplateItem[i].name == name)
			{
				return MultiTemplateItem[i];
			}
		}
		return null;
	}

	public GameObject AddMultiItem(string templateName)
	{
		GameObject multiTemplateItem = GetMultiTemplateItem(templateName);
		if (multiTemplateItem == null)
		{
			return null;
		}
		uid++;
		if (multiTemplateItem.activeSelf)
		{
			multiTemplateItem.SetActive(value: false);
		}
		GameObject gameObject = getIdleItem(templateName);
		if (gameObject == null)
		{
			gameObject = UnityEngine.Object.Instantiate(multiTemplateItem);
		}
		gameObject.transform.SetParent(transform, worldPositionStays: false);
		gameObject.name = $"{multiTemplateItem.name}_{uid + 1000}";
		gameObject.SetActive(value: true);
		listItem.Add(gameObject.transform as RectTransform);
		repositionNow = true;
		return gameObject;
	}

	public GameObject AddMultiItemFront(string templateName)
	{
		GameObject multiTemplateItem = GetMultiTemplateItem(templateName);
		if (multiTemplateItem == null)
		{
			return null;
		}
		uid++;
		if (multiTemplateItem.activeSelf)
		{
			multiTemplateItem.SetActive(value: false);
		}
		GameObject gameObject = getIdleItem(templateName);
		if (gameObject == null)
		{
			gameObject = UnityEngine.Object.Instantiate(multiTemplateItem);
		}
		gameObject.transform.SetParent(transform, worldPositionStays: false);
		gameObject.name = $"{multiTemplateItem.name}_{uid + 1000}";
		gameObject.SetActive(value: true);
		listItem.Insert(0, gameObject.transform as RectTransform);
		repositionNow = true;
		return gameObject;
	}

	private GameObject getIdleItem()
	{
		if (listIdleItem == null || listIdleItem.Count == 0)
		{
			return null;
		}
		GameObject result = listIdleItem.get_Item(0);
		listIdleItem.RemoveAt(0);
		return result;
	}

	private GameObject getIdleItem(string templateName)
	{
		if (listIdleItem == null)
		{
			return null;
		}
		int i = 0;
		for (int count = listIdleItem.Count; i < count; i++)
		{
			GameObject gameObject = listIdleItem.get_Item(i);
			string text = gameObject.name;
			if (text.IndexOf(templateName) == 0 && text.get_Chars(templateName.Length) == '_')
			{
				listIdleItem.RemoveAt(i);
				return gameObject;
			}
		}
		return null;
	}

	public virtual void CalculateLayoutInputHorizontal()
	{
	}

	public virtual void CalculateLayoutInputVertical()
	{
	}

	public void SetListReposition(bool immediately)
	{
		repositionNow = true;
		if (immediately)
		{
			Reposition();
			Update();
		}
	}
}
