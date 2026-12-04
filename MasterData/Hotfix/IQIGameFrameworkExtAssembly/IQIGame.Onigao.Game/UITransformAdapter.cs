using System;
using UnityEngine;

namespace IQIGame.Onigao.Game;

public class UITransformAdapter : MonoBehaviour
{
	public enum UIAdapterType
	{
		[Tooltip("裁剪，缩放")]
		Cull,
		[Tooltip("拉伸")]
		Stretch,
		[Tooltip("视频裁剪适配")]
		MovieCull
	}

	[SerializeField]
	private bool m_adaptOnAwake = true;

	public UIAdapterType adapterType = UIAdapterType.Stretch;

	[Tooltip("在最终的大小上进行大小的偏移")]
	[SerializeField]
	private Vector2 sizeOffset = Vector2.zero;

	[HideInInspector]
	[SerializeField]
	private bool onlyWidth;

	private RectTransform rectTransform;

	private void Awake()
	{
		rectTransform = transform as RectTransform;
		if (rectTransform != null)
		{
			Vector2 vector = Vector2.one * 0.5f;
			rectTransform.anchorMin = vector;
			rectTransform.anchorMax = vector;
			rectTransform.anchoredPosition = Vector2.zero;
		}
		if (m_adaptOnAwake)
		{
			AdaptBgUI();
		}
		AddListeners();
	}

	[ContextMenu("AdaptBgUI")]
	public void AdaptBgUI()
	{
		if (!(rectTransform != null) || !(ManagerCenter.UI != null))
		{
			return;
		}
		Vector2 sizeDelta;
		switch (adapterType)
		{
		case UIAdapterType.Cull:
			sizeDelta = ManagerCenter.UI.BackgroundCullSize;
			break;
		case UIAdapterType.Stretch:
			sizeDelta = rectTransform.sizeDelta;
			if (onlyWidth)
			{
				sizeDelta.x = ManagerCenter.UI.BackgroundStretchSize.x;
			}
			else
			{
				sizeDelta = ManagerCenter.UI.BackgroundStretchSize;
			}
			break;
		case UIAdapterType.MovieCull:
			sizeDelta = ManagerCenter.UI.MovieCullSize;
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		sizeDelta += sizeOffset;
		rectTransform.sizeDelta = sizeDelta;
	}

	private void AddListeners()
	{
		if ((bool)ManagerCenter.UI)
		{
			ManagerCenter.UI.onScreenSizeChanged += OnScreenSizeChanged;
		}
	}

	private void OnScreenSizeChanged()
	{
		AdaptBgUI();
	}

	private void RemoveListeners()
	{
		UIManager uI = ManagerCenter.UI;
		if (uI != null)
		{
			uI.onScreenSizeChanged -= OnScreenSizeChanged;
		}
	}

	protected virtual void OnDestroy()
	{
		RemoveListeners();
	}
}
