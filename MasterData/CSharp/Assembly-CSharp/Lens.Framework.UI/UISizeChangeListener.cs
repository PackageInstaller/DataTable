using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lens.Framework.UI;

public class UISizeChangeListener : UIBehaviour
{
	public enum ENeedSyncSizeType
	{
		HorizontalAndVertical,
		Horizontal,
		Vertical
	}

	protected Action<float, float> mOnSizeChangeFunc;

	protected RectTransform rect;

	[Tooltip("需要和该物体同步size的对象")]
	public RectTransform SyncSizeRect;

	public ENeedSyncSizeType NeedSyncSizeType;

	protected override void Awake()
	{
		base.Awake();
		rect = transform.GetComponent<RectTransform>();
	}

	public void RegisterOnSizeChangeFunc(Action<float, float> func)
	{
		mOnSizeChangeFunc = func;
	}

	public void UnregisterOnSizeChangeFunc()
	{
		mOnSizeChangeFunc = null;
	}

	public void SyncSize()
	{
		if (rect == null)
		{
			rect = transform.GetComponent<RectTransform>();
		}
		if (rect == null)
		{
			return;
		}
		if (SyncSizeRect != null)
		{
			Vector2 sizeDelta = SyncSizeRect.sizeDelta;
			switch (NeedSyncSizeType)
			{
			case ENeedSyncSizeType.Horizontal:
				sizeDelta.x = rect.sizeDelta.x;
				break;
			case ENeedSyncSizeType.Vertical:
				sizeDelta.y = rect.sizeDelta.y;
				break;
			case ENeedSyncSizeType.HorizontalAndVertical:
				sizeDelta = rect.sizeDelta;
				break;
			}
			if (SyncSizeRect.sizeDelta != sizeDelta)
			{
				SyncSizeRect.sizeDelta = sizeDelta;
			}
		}
		mOnSizeChangeFunc?.Invoke(rect.sizeDelta.x, rect.sizeDelta.y);
	}

	protected override void OnRectTransformDimensionsChange()
	{
		base.OnRectTransformDimensionsChange();
		SyncSize();
	}
}
