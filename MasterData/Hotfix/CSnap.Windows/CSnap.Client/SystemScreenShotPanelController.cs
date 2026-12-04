using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class SystemScreenShotPanelController : APanelController
{
	private MonoSystemScreenShotPanelController monoData;

	private Queue<int> _socialMediaIDs = new Queue<int>();

	private string _currentUrl;

	protected override void OnOpen()
	{
		Signals.Get<OnSystemScreenShot>().AddListener(OnSystemScreenShot);
		Signals.Get<ShareSucceedSignal>().AddListener(OnShareSucceed);
	}

	protected override void OnClose()
	{
		Signals.Get<OnSystemScreenShot>().RemoveListener(OnSystemScreenShot);
		Signals.Get<ShareSucceedSignal>().RemoveListener(OnShareSucceed);
		if (_socialMediaIDs.Count > 0)
		{
			while (_socialMediaIDs.Count > 0)
			{
				int socialMediaId = _socialMediaIDs.Dequeue();
				ShareManager.OnSharePanelClosed(ShareDataAnalyticsType.SystemScreenCapture, "-1", saved: false, shareSucceed: true, socialMediaId);
			}
		}
		else
		{
			ShareManager.OnSharePanelClosed(ShareDataAnalyticsType.SystemScreenCapture, "-1", saved: false, shareSucceed: false, 0);
		}
	}

	protected override void OnShow()
	{
		SetFullScreenSimpleCompensation();
	}

	protected override void OnHide()
	{
	}

	private void OnSystemScreenShot(string url)
	{
		_currentUrl = url;
	}

	private void OnShareSucceed(int socialMediaID)
	{
		_socialMediaIDs.Enqueue(socialMediaID);
	}

	private void OnBtnFaceBookClick()
	{
		MonoSingleton<SystemScreenShotListener>.Instance.KeepDisplay();
		MonoSingleton<ShareManager>.Instance.Share(5, _currentUrl);
	}

	private void OnBtnInstagramClick()
	{
		MonoSingleton<SystemScreenShotListener>.Instance.KeepDisplay();
		MonoSingleton<ShareManager>.Instance.Share(4, _currentUrl);
	}

	private void OnBtnLineClick()
	{
		MonoSingleton<SystemScreenShotListener>.Instance.KeepDisplay();
		MonoSingleton<ShareManager>.Instance.Share(6, _currentUrl);
	}

	private void OnBtnCloseClick()
	{
		Close();
	}

	private Vector2 GetCanvasScreenSize(Canvas target, RectTransform canvasRect)
	{
		switch (target.renderMode)
		{
		case RenderMode.ScreenSpaceOverlay:
			return new Vector2(Screen.width, Screen.height);
		case RenderMode.ScreenSpaceCamera:
		case RenderMode.WorldSpace:
			return canvasRect.rect.size;
		default:
			return new Vector2(Screen.width, Screen.height);
		}
	}

	public void SetFullScreenSimpleCompensation()
	{
		UIBlurStatic componentInChildren = GetComponentInChildren<UIBlurStatic>();
		if (componentInChildren == null)
		{
			return;
		}
		RectTransform component = componentInChildren.GetComponent<RectTransform>();
		if (component == null)
		{
			return;
		}
		Transform parent = component.parent;
		if (!(parent == null))
		{
			Canvas canvas = MonoSingleton<UIViewManager>.Instance.GetCanvas();
			if (!(canvas == null))
			{
				RectTransform component2 = canvas.GetComponent<RectTransform>();
				Vector3 relativeScale = GetRelativeScale(parent, canvas.transform);
				Vector3 relativePosition = GetRelativePosition(parent, canvas.transform);
				Vector2 canvasScreenSize = GetCanvasScreenSize(canvas, component2);
				component.anchorMin = new Vector2(0.5f, 0.5f);
				component.anchorMax = new Vector2(0.5f, 0.5f);
				component.pivot = new Vector2(0.5f, 0.5f);
				component.sizeDelta = new Vector2(canvasScreenSize.x / relativeScale.x, canvasScreenSize.y / relativeScale.y);
				component.anchoredPosition = -relativePosition;
			}
		}
	}

	private Vector3 GetRelativeScale(Transform from, Transform to)
	{
		Vector3 vector = Vector3.one;
		Transform transform = from;
		while (transform != null && transform != to)
		{
			vector = Vector3.Scale(vector, transform.localScale);
			transform = transform.parent;
		}
		return vector;
	}

	private Vector3 GetRelativePosition(Transform from, Transform to)
	{
		Vector3 zero = Vector3.zero;
		Transform transform = from;
		while (transform != null && transform != to)
		{
			zero += transform.localPosition;
			transform = transform.parent;
		}
		return zero;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSystemScreenShotPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnFaceBook.onClick.AddListener(OnBtnFaceBookClick);
		monoData.btnInstagram.onClick.AddListener(OnBtnInstagramClick);
		monoData.btnLine.onClick.AddListener(OnBtnLineClick);
		monoData.btnClose.onClick.AddListener(OnBtnCloseClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnFaceBook.onClick.RemoveListener(OnBtnFaceBookClick);
		monoData.btnInstagram.onClick.RemoveListener(OnBtnInstagramClick);
		monoData.btnLine.onClick.RemoveListener(OnBtnLineClick);
		monoData.btnClose.onClick.RemoveListener(OnBtnCloseClick);
	}
}
