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
		m_centerBtn.SetActiveSafely(p2: false);
	}

	public void UpdateView(RectTransform p1, bool p2 = true)
	{
		Vector2 p3 = Vector2.zero;
		Vector2 p4 = Vector2.zero;
		if (p1 != null)
		{
			GuideUIUtility.GetScreenMinMax(p1, SceneManager.Instance.m_uiSceneGroup1Camera, out p3, out p4);
		}
		UpdateViewInternal(p3, p4);
		if (p2)
		{
			m_centerBtn.SetActiveSafely(p2: true);
			m_centerBtn.RegisterButton((p1 != null) ? p1.gameObject : null);
		}
		else
		{
			m_centerBtn.SetActiveSafely(p2: false);
		}
	}

	public void UpdateView(List<Vector3> p1)
	{
		Camera mainCamera = MainCamera;
		if (!(mainCamera == null))
		{
			GuideUIUtility.GetScreenMinMax(p1, mainCamera, out var p2, out var p3);
			UpdateViewInternal(p2, p3);
			m_centerBtn.SetActiveSafely(p2: true);
			m_centerBtn.RegisterButton(null);
		}
	}

	public void UpdateView(Bounds p1)
	{
		Camera mainCamera = MainCamera;
		if (!(mainCamera == null))
		{
			GuideUIUtility.GetScreenMinMax(p1, mainCamera, out var p2, out var p3);
			UpdateViewInternal(p2, p3);
			m_centerBtn.SetActiveSafely(p2: true);
			m_centerBtn.RegisterButton(null);
		}
	}

	public void ClearButtonEvent()
	{
		m_centerBtn.RegisterButton(null);
	}

	private void UpdateViewInternal(Vector2 p1, Vector2 p2)
	{
		Vector2 screenRate = GuideUIUtility.GetScreenRate(p1);
		Vector2 screenRate2 = GuideUIUtility.GetScreenRate(p2);
		SetAnchor(m_topRectTrans, 0f, 1f, screenRate2.y, 1f);
		SetAnchor(m_bottomRectTrans, 0f, 1f, 0f, screenRate.y);
		SetAnchor(m_leftRectTrans, screenRate2.x, 1f, 0f, 1f);
		SetAnchor(m_rightRectTrans, 0f, screenRate.x, 0f, 1f);
		SetAnchor(m_centerRectTrans, screenRate.x, screenRate2.x, screenRate.y, screenRate2.y);
		Singleton<EventManager>.Instance._0024BOb(EventID.GuideCenterBtnShow, (p1 + p2) / 2f);
	}

	private void SetAnchor(RectTransform p1, float p2, float p3, float p4, float p5)
	{
		p1.anchorMin = new Vector2(p2, p4);
		p1.anchorMax = new Vector2(p3, p5);
		p1.offsetMin = Vector2.zero;
		p1.offsetMax = Vector2.zero;
	}

	private void OnPointerClick(PointerEventData p1)
	{
		if (actionOnCenterPointerClick != null)
		{
			actionOnCenterPointerClick(p1);
		}
	}

	private void OnPointerDown(PointerEventData p1)
	{
		if (actionOnCenterPointerDown != null)
		{
			actionOnCenterPointerDown(p1);
		}
	}

	private void OnPointerUp(PointerEventData p1)
	{
		if (actionOnCenterPointerUp != null)
		{
			actionOnCenterPointerUp(p1);
		}
	}
}
