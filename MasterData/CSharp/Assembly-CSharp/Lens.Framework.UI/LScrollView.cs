using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[ExecuteAlways]
public class LScrollView : ScrollRect
{
	public enum ViewLayout
	{
		DEFAULT,
		VERTICAL,
		HORIZONTAL
	}

	[SerializeField]
	private ViewLayout mContentLayoutMode = ViewLayout.VERTICAL;

	[SerializeField]
	[Range(0f, 1f)]
	private float mDragDamp;

	public ViewLayout ContentLayoutMode
	{
		get
		{
			return mContentLayoutMode;
		}
		set
		{
			mContentLayoutMode = value;
			UpdateContentLayout();
		}
	}

	public float DragDamp
	{
		get
		{
			return mDragDamp;
		}
		set
		{
			mDragDamp = math.clamp(value, 0f, 1f);
		}
	}

	public event Action<PointerEventData> onBeginDragEvent;

	public override void OnBeginDrag(PointerEventData eventData)
	{
		base.OnBeginDrag(eventData);
		onBeginDragEvent?.Invoke(eventData);
	}

	protected override void Start()
	{
		UpdateContentLayout();
		SetAutoScrollToTab(isEnabled: true);
		base.Start();
	}

	protected override void OnDestroy()
	{
		SetAutoScrollToTab(isEnabled: false);
		base.OnDestroy();
	}

	private void UpdateContentLayout()
	{
		if (gameObject.activeSelf)
		{
			UpdateContentLayout(this);
		}
	}

	public void ScrollTo(RectTransform child)
	{
		if (!(child == null))
		{
			float y = 0f;
			float x = 0f;
			if (vertical)
			{
				y = GetYDeltaOffset(child);
			}
			if (horizontal)
			{
				x = GetXDeltaOffset(child);
			}
			content.localPosition -= new Vector3(x, y);
			UpdateBounds();
			StopMovement();
		}
	}

	public void Scroll2TargetCell(RectTransform child)
	{
		if (!(child == null))
		{
			float y = 0f;
			float x = 0f;
			if (vertical)
			{
				y = GetYDeltaOffset(child);
			}
			if (horizontal)
			{
				x = GetXDeltaOffset(child);
			}
			content.localPosition -= new Vector3(x, y);
			StopMovement();
		}
	}

	public Transform GetItemById(int id)
	{
		if (content == null || id < 0 || id >= content.childCount)
		{
			return null;
		}
		return content.GetChild(id);
	}

	public float GetXDeltaOffset(RectTransform child)
	{
		Rect rect = viewRect.rect;
		float xMin = rect.xMin;
		float xMax = rect.xMax;
		Rect rect2 = child.rect;
		Vector3 vector = viewRect.InverseTransformPoint(child.position);
		float num = rect2.xMin + vector.x;
		float num2 = rect2.xMax + vector.x;
		if ((!(num >= xMin) || !(num2 <= xMax)) && !float.IsNaN(num) && !float.IsNaN(num2))
		{
			return GetDeltaDistance(xMin, xMax, num, num2);
		}
		return 0f;
	}

	public float GetYDeltaOffset(RectTransform child)
	{
		Rect rect = viewRect.rect;
		float yMin = rect.yMin;
		float yMax = rect.yMax;
		Rect rect2 = child.rect;
		Vector3 vector = viewRect.InverseTransformPoint(child.position);
		float num = rect2.yMin + vector.y;
		float num2 = rect2.yMax + vector.y;
		if ((!(num >= yMin) || !(num2 <= yMax)) && !float.IsNaN(num) && !float.IsNaN(num2))
		{
			return GetDeltaDistance(yMin, yMax, num, num2);
		}
		return 0f;
	}

	private float GetDeltaDistance(float viewMin, float viewMax, float childBoundaryMin, float childBoundaryMax)
	{
		float num = viewMax - viewMin;
		if (childBoundaryMax - childBoundaryMin > num)
		{
			if (!(viewMin > childBoundaryMin) || !(childBoundaryMax > viewMax))
			{
				if (!(childBoundaryMin > viewMin))
				{
					return childBoundaryMax - viewMax;
				}
				return childBoundaryMin - viewMin;
			}
			return 0f;
		}
		float num2 = childBoundaryMax - viewMax;
		if ((double)num2 < -1.0)
		{
			num2 = childBoundaryMin - viewMin;
		}
		return num2;
	}

	private void SetAutoScrollToTab(bool isEnabled)
	{
		if (!(content == null) && content.TryGetComponent<LTabGroup>(out var component))
		{
			if (isEnabled)
			{
				component.onSelectTab += OnSelectTab;
			}
			else
			{
				component.onSelectTab -= OnSelectTab;
			}
		}
	}

	private void OnSelectTab(LTabItem lTabItem)
	{
		if ((bool)lTabItem)
		{
			ScrollTo(lTabItem.transform as RectTransform);
		}
	}

	private static void UpdateContentLayout(LScrollView view)
	{
		if (view.content == null)
		{
			return;
		}
		HorizontalOrVerticalLayoutGroup component = view.content.GetComponent<HorizontalOrVerticalLayoutGroup>();
		ContentSizeFitter contentSizeFitter = view.content.GetComponent<ContentSizeFitter>();
		if (contentSizeFitter == null)
		{
			contentSizeFitter = view.content.gameObject.AddComponent<ContentSizeFitter>();
		}
		switch (view.mContentLayoutMode)
		{
		case ViewLayout.DEFAULT:
			if (component != null)
			{
				ReleaseComponent(component);
				component = null;
				contentSizeFitter.verticalFit = ContentSizeFitter.FitMode.Unconstrained;
				contentSizeFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
			}
			view.vertical = true;
			view.horizontal = true;
			break;
		case ViewLayout.VERTICAL:
			if (!(component is VerticalLayoutGroup))
			{
				ReleaseComponent(component);
				component = view.content.gameObject.AddComponent<VerticalLayoutGroup>();
				contentSizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
				contentSizeFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
			}
			view.vertical = true;
			view.horizontal = false;
			break;
		case ViewLayout.HORIZONTAL:
			if (!(component is HorizontalLayoutGroup))
			{
				ReleaseComponent(component);
				component = view.content.gameObject.AddComponent<HorizontalLayoutGroup>();
				contentSizeFitter.verticalFit = ContentSizeFitter.FitMode.Unconstrained;
				contentSizeFitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
			}
			view.vertical = false;
			view.horizontal = true;
			break;
		}
	}

	private static void ReleaseComponent(UnityEngine.Object target)
	{
		if (!(target == null))
		{
			UnityEngine.Object.Destroy(target);
		}
	}
}
