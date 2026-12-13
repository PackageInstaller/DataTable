using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class GuideMaskUIController : UIControllerBase
{
	private Camera m_MainCamera;

	[AutoBind("./Top", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_topRectTrans;

	[AutoBind("./Bottom", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_bottomRectTrans;

	[AutoBind("./Left", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_leftRectTrans;

	[AutoBind("./Right", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_rightRectTrans;

	[AutoBind("./Center", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_centerRectTrans;

	[AutoBind("./Center", AutoBindAttribute.InitState.NotInit, false)]
	private GuideMaskCenterButton m_centerBtn;

	public Action<PointerEventData> actionOnCenterPointerClick;

	public Action<PointerEventData> actionOnCenterPointerDown;

	public Action<PointerEventData> actionOnCenterPointerUp;

	public Camera MainCamera
	{
		get
		{
			if (m_MainCamera == null || !m_MainCamera.isActiveAndEnabled)
			{
				m_MainCamera = Camera.main;
			}
			return m_MainCamera;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_centerBtn.actionOnPointerClick = OnPointerClick;
		m_centerBtn.actionOnPointerDown = OnPointerDown;
		m_centerBtn.actionOnPointerUp = OnPointerUp;
	}

	public void ClearView()
	{
		m_centerBtn.RegisterButton(null);
		m_centerBtn.SetActiveSafely(_1: false);
	}

	public void UpdateView(RectTransform _1, bool _1 = true)
	{
		Vector2 _2 = Vector2.zero;
		Vector2 _3 = Vector2.zero;
		if (_1 != null)
		{
			GuideUIUtility.GetScreenMinMax(_1, SceneManager.Instance.m_uiSceneGroup1Camera, out _2, out _3);
		}
		UpdateViewInternal(_2, _3);
		if (_1)
		{
			m_centerBtn.SetActiveSafely(_1: true);
			m_centerBtn.RegisterButton((_1 != null) ? _1.gameObject : null);
		}
		else
		{
			m_centerBtn.SetActiveSafely(_1: false);
		}
	}

	public void UpdateView(List<Vector3> _1)
	{
		Camera mainCamera = MainCamera;
		if (!(mainCamera == null))
		{
			GuideUIUtility.GetScreenMinMax(_1, mainCamera, out var _2, out var _3);
			UpdateViewInternal(_2, _3);
			m_centerBtn.SetActiveSafely(_1: true);
			m_centerBtn.RegisterButton(null);
		}
	}

	public void UpdateView(Bounds _1)
	{
		Camera mainCamera = MainCamera;
		if (!(mainCamera == null))
		{
			GuideUIUtility.GetScreenMinMax(_1, mainCamera, out var _2, out var _3);
			UpdateViewInternal(_2, _3);
			m_centerBtn.SetActiveSafely(_1: true);
			m_centerBtn.RegisterButton(null);
		}
	}

	public void ClearButtonEvent()
	{
		m_centerBtn.RegisterButton(null);
	}

	private void UpdateViewInternal(Vector2 _1, Vector2 _1)
	{
		Vector2 screenRate = GuideUIUtility.GetScreenRate(_1);
		Vector2 screenRate2 = GuideUIUtility.GetScreenRate(_1);
		SetAnchor(m_topRectTrans, 0f, 1f, screenRate2.y, 1f);
		SetAnchor(m_bottomRectTrans, 0f, 1f, 0f, screenRate.y);
		SetAnchor(m_leftRectTrans, screenRate2.x, 1f, 0f, 1f);
		SetAnchor(m_rightRectTrans, 0f, screenRate.x, 0f, 1f);
		SetAnchor(m_centerRectTrans, screenRate.x, screenRate2.x, screenRate.y, screenRate2.y);
		Singleton<EventManager>.Instance._0024sNb(EventID.GuideCenterBtnShow, (_1 + _1) / 2f);
	}

	private void SetAnchor(RectTransform _1, float _1, float _1, float _1, float _1)
	{
		_1.anchorMin = new Vector2(_1, _1);
		_1.anchorMax = new Vector2(_1, _1);
		_1.offsetMin = Vector2.zero;
		_1.offsetMax = Vector2.zero;
	}

	private void OnPointerClick(PointerEventData _1)
	{
		if (actionOnCenterPointerClick != null)
		{
			actionOnCenterPointerClick(_1);
		}
	}

	private void OnPointerDown(PointerEventData _1)
	{
		if (actionOnCenterPointerDown != null)
		{
			actionOnCenterPointerDown(_1);
		}
	}

	private void OnPointerUp(PointerEventData _1)
	{
		if (actionOnCenterPointerUp != null)
		{
			actionOnCenterPointerUp(_1);
		}
	}
}
