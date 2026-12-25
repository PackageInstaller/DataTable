using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class GuideUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GuideUILayer",
			m_layerResPath = ConstDefine.m_guideResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[5]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GuideUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuideUIController"),
			m_ctrlName = "GuideUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "GuideUILayer",
			m_attachPath = "./TouchMask",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuideMaskUIController"),
			m_ctrlName = "GuideMaskUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "GuideUILayer",
			m_attachPath = "./Tip",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuideTipUIController"),
			m_ctrlName = "GuideTipUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "GuideUILayer",
			m_attachPath = "./Hint",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuideHintUIController"),
			m_ctrlName = "GuideHintUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "GuideUILayer",
			m_attachPath = "./HelpTips",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuideGraphicUIController"),
			m_ctrlName = "GuideGraphicUIController"
		}
	};

	private GuideUIController m_mainCtrl;

	private GuideMaskUIController m_maskCtrl;

	private GuideTipUIController m_tipCtrl;

	private GuideHintUIController m_hintCtrl;

	private GuideGraphicUIController m_graphicCtrl;

	private bool m_isGuidingDrag;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static GuideUITask StartTask(UIIntent p1, Action<bool> p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(GuideUITask).Name);
		if (!(UIManager.Instance.StartUITask(p3, p2: true, p3: false, null, p2) is GuideUITask result))
		{
			Debug.LogError("start GuideUITask error! ");
			return null;
		}
		return result;
	}

	public GuideUITask(string p1)
		: base(p1)
	{
		RegisterListener();
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		m_isInTaskPool = false;
		return base.OnStart(p1, p2);
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 200);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as GuideUIController;
		if (m_mainCtrl != null)
		{
			GuideUIController mainCtrl = m_mainCtrl;
			mainCtrl.actionOnSkipBtnClicked = (Action)Delegate.Combine(mainCtrl.actionOnSkipBtnClicked, new Action(OnSkipBtnClicked));
		}
		m_maskCtrl = m_uiCtrlArray[1] as GuideMaskUIController;
		if (m_maskCtrl != null)
		{
			GuideMaskUIController maskCtrl = m_maskCtrl;
			maskCtrl.actionOnCenterPointerClick = (Action<PointerEventData>)Delegate.Combine(maskCtrl.actionOnCenterPointerClick, new Action<PointerEventData>(OnMaskCenterPointerClick));
			GuideMaskUIController maskCtrl2 = m_maskCtrl;
			maskCtrl2.actionOnCenterPointerDown = (Action<PointerEventData>)Delegate.Combine(maskCtrl2.actionOnCenterPointerDown, new Action<PointerEventData>(OnMaskCenterPointerDown));
			GuideMaskUIController maskCtrl3 = m_maskCtrl;
			maskCtrl3.actionOnCenterPointerUp = (Action<PointerEventData>)Delegate.Combine(maskCtrl3.actionOnCenterPointerUp, new Action<PointerEventData>(OnMaskCenterPointerUp));
		}
		m_tipCtrl = m_uiCtrlArray[2] as GuideTipUIController;
		m_hintCtrl = m_uiCtrlArray[3] as GuideHintUIController;
		m_graphicCtrl = m_uiCtrlArray[4] as GuideGraphicUIController;
		if (m_graphicCtrl != null)
		{
			GuideGraphicUIController graphicCtrl = m_graphicCtrl;
			graphicCtrl.actionOnEnd = (Action)Delegate.Combine(graphicCtrl.actionOnEnd, new Action(OnGraphicEnd));
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			GuideUIController mainCtrl = m_mainCtrl;
			mainCtrl.actionOnSkipBtnClicked = (Action)Delegate.Remove(mainCtrl.actionOnSkipBtnClicked, new Action(OnSkipBtnClicked));
		}
		if (m_maskCtrl != null)
		{
			GuideMaskUIController maskCtrl = m_maskCtrl;
			maskCtrl.actionOnCenterPointerClick = (Action<PointerEventData>)Delegate.Remove(maskCtrl.actionOnCenterPointerClick, new Action<PointerEventData>(OnMaskCenterPointerClick));
			GuideMaskUIController maskCtrl2 = m_maskCtrl;
			maskCtrl2.actionOnCenterPointerDown = (Action<PointerEventData>)Delegate.Remove(maskCtrl2.actionOnCenterPointerDown, new Action<PointerEventData>(OnMaskCenterPointerDown));
			GuideMaskUIController maskCtrl3 = m_maskCtrl;
			maskCtrl3.actionOnCenterPointerUp = (Action<PointerEventData>)Delegate.Remove(maskCtrl3.actionOnCenterPointerUp, new Action<PointerEventData>(OnMaskCenterPointerUp));
		}
		if (m_graphicCtrl != null)
		{
			GuideGraphicUIController graphicCtrl = m_graphicCtrl;
			graphicCtrl.actionOnEnd = (Action)Delegate.Remove(graphicCtrl.actionOnEnd, new Action(OnGraphicEnd));
		}
		UnregisterListener();
	}

	private void RegisterListener()
	{
		Singleton<EventManager>.Instance._0024Xob<int, int, int>(EventID.GuideTipShow, OnGuideTipShow);
		Singleton<EventManager>.Instance._0024wob(EventID.GuideTipHide, OnGuideTipHide);
		Singleton<EventManager>.Instance._0024Xob<int, Vector3, int>(EventID.GuideHintShow, OnGuideHintShow);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.GuideHintShowNextClick, OnGuideHintShowNextClick);
		Singleton<EventManager>.Instance._0024Xob<int, int, int>(EventID.GuideTipShowNextClick, OnGuideTipShowNextClick);
		Singleton<EventManager>.Instance._0024xob<int, List<Vector3>>(EventID.GuideHintShowByGrid, OnGuideHintShowByGrid);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.GuideHintHide, OnGuideHintHide);
		Singleton<EventManager>.Instance._0024wob(EventID.GuideHintAllHide, OnGuideHintAllHide);
		Singleton<EventManager>.Instance._0024Wob<RectTransform>(EventID.GuideTouchMaskShowByRect, OnGuideTouchMaskByRect);
		Singleton<EventManager>.Instance._0024Wob<List<Vector3>>(EventID.GuideTouchMaskShowByVertexList, OnGuideTouchMaskByVertexList);
		Singleton<EventManager>.Instance._0024Wob<Bounds>(EventID.GuideTouchMaskShowByBounds, OnGuideTouchMaskByBounds);
		Singleton<EventManager>.Instance._0024wob(EventID.GuideTouchMaskHide, OnGuideTouchMaskHide);
		Singleton<EventManager>.Instance._0024xob<GameObject, List<Vector3>>(EventID.GuideDragActorToGrid, OnGuideDragActorToGrid);
		Singleton<EventManager>.Instance._0024wob(EventID.GuideDragActorToGridEnd, OnGuideDragActorToGridEnd);
		Singleton<EventManager>.Instance._0024Wob<List<int>>(EventID.GuideGraphicShow, OnGuideGraphicShow);
		Singleton<EventManager>.Instance._0024Wob<Vector2>(EventID.GuideCenterBtnShow, OnGuideCenterBtnShow);
		Singleton<EventManager>.Instance._0024wob(EventID.GuideHideAll, OnGuideHideAll);
		Singleton<EventManager>.Instance._0024wob(EventID.GuideShowSkipBtn, OnShowSkipBtn);
	}

	private void UnregisterListener()
	{
		Singleton<EventManager>.Instance._0024aOb<int, int, int>(EventID.GuideTipShow, OnGuideTipShow);
		Singleton<EventManager>.Instance._0024Yob(EventID.GuideTipHide, OnGuideTipHide);
		Singleton<EventManager>.Instance._0024aOb<int, Vector3, int>(EventID.GuideHintShow, OnGuideHintShow);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.GuideHintShowNextClick, OnGuideHintShowNextClick);
		Singleton<EventManager>.Instance._0024aOb<int, int, int>(EventID.GuideTipShowNextClick, OnGuideTipShowNextClick);
		Singleton<EventManager>.Instance._0024Zob<int, List<Vector3>>(EventID.GuideHintShowByGrid, OnGuideHintShowByGrid);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.GuideHintHide, OnGuideHintHide);
		Singleton<EventManager>.Instance._0024Yob(EventID.GuideHintAllHide, OnGuideHintAllHide);
		Singleton<EventManager>.Instance._0024zob<RectTransform>(EventID.GuideTouchMaskShowByRect, OnGuideTouchMaskByRect);
		Singleton<EventManager>.Instance._0024zob<List<Vector3>>(EventID.GuideTouchMaskShowByVertexList, OnGuideTouchMaskByVertexList);
		Singleton<EventManager>.Instance._0024zob<Bounds>(EventID.GuideTouchMaskShowByBounds, OnGuideTouchMaskByBounds);
		Singleton<EventManager>.Instance._0024Yob(EventID.GuideTouchMaskHide, OnGuideTouchMaskHide);
		Singleton<EventManager>.Instance._0024Zob<GameObject, List<Vector3>>(EventID.GuideDragActorToGrid, OnGuideDragActorToGrid);
		Singleton<EventManager>.Instance._0024Yob(EventID.GuideDragActorToGridEnd, OnGuideDragActorToGridEnd);
		Singleton<EventManager>.Instance._0024zob<List<int>>(EventID.GuideGraphicShow, OnGuideGraphicShow);
		Singleton<EventManager>.Instance._0024zob<Vector2>(EventID.GuideCenterBtnShow, OnGuideCenterBtnShow);
		Singleton<EventManager>.Instance._0024Yob(EventID.GuideHideAll, OnGuideHideAll);
		Singleton<EventManager>.Instance._0024Yob(EventID.GuideShowSkipBtn, OnShowSkipBtn);
	}

	private void OnGuideTipShow(int p1, int p2, int p3)
	{
		m_tipCtrl.UpdateView(p1, p2, p3);
	}

	private void OnGuideTipHide()
	{
		m_tipCtrl.HideTip();
	}

	private void OnGuideHintShow(int p1, Vector3 p2, int p3)
	{
		m_hintCtrl.ShowHint(p1, p2, p3);
	}

	private void OnGuideHintShowNextClick(int p1)
	{
		m_hintCtrl.ShowHintNextClick(p1);
	}

	private void OnGuideTipShowNextClick(int p1, int p2, int p3)
	{
		m_tipCtrl.ShowTipNextClick(p1, p2, p3);
	}

	private void OnGuideHintShowByGrid(int p1, List<Vector3> p2)
	{
		m_hintCtrl.ShowHintByGrid(p1, p2);
	}

	private void OnGuideHintHide(int p1)
	{
		m_hintCtrl.HideHint(p1);
	}

	private void OnGuideHintAllHide()
	{
		m_hintCtrl.HideAllHint();
	}

	private void OnGuideTouchMaskByRect(RectTransform p1)
	{
		m_maskCtrl.SetActiveSafely(p2: true);
		m_maskCtrl.UpdateView(p1);
	}

	private void OnGuideTouchMaskByVertexList(List<Vector3> p1)
	{
		m_maskCtrl.SetActiveSafely(p2: true);
		m_maskCtrl.UpdateView(p1);
	}

	private void OnGuideTouchMaskByBounds(Bounds p1)
	{
		m_maskCtrl.SetActiveSafely(p2: true);
		m_maskCtrl.UpdateView(p1);
	}

	private void OnGuideTouchMaskHide()
	{
		m_maskCtrl.ClearButtonEvent();
		m_maskCtrl.SetActiveSafely(p2: false);
		m_hintCtrl.HideCachedHint();
		m_tipCtrl.HideTip();
	}

	private void OnGuideDragActorToGrid(GameObject p1, List<Vector3> p2)
	{
		m_maskCtrl.SetActiveSafely(p2: true);
		m_maskCtrl.UpdateView(p1.transform as RectTransform, p2: false);
		m_hintCtrl.StartDragHint(p1, p2);
		m_hintCtrl.SetDragHintActive(p1: true);
		m_isGuidingDrag = true;
	}

	private void OnGuideDragActorToGridEnd()
	{
		m_maskCtrl.SetActiveSafely(p2: false);
		m_hintCtrl.SetDragHintActive(p1: false);
		m_isGuidingDrag = false;
	}

	private void OnGuideGraphicShow(List<int> p1)
	{
		Debug.Log("GuideUITask.OnGuideGraphicShow");
		m_graphicCtrl.Show(p1);
	}

	private void OnGuideCenterBtnShow(Vector2 p1)
	{
		m_hintCtrl.ShowCachedHint(p1);
		m_tipCtrl.ShowCachedTip();
	}

	private void OnGuideHideAll()
	{
		m_graphicCtrl.Hide();
		m_hintCtrl.HideAllHint();
		m_maskCtrl.ClearView();
		m_maskCtrl.SetActiveSafely(p2: false);
		m_tipCtrl.HideTip();
		m_mainCtrl.HideSkipBtn();
	}

	private void OnShowSkipBtn()
	{
		m_mainCtrl.ShowSkipBtn();
	}

	private void OnSkipBtnClicked()
	{
		Singleton<GuideManager>.Instance.SkipCurGuide();
	}

	private void OnMaskCenterPointerClick(PointerEventData p1)
	{
		Singleton<EventManager>.Instance._0024bOb(EventID.GuideCenterBtnClicked);
	}

	private void OnMaskCenterPointerDown(PointerEventData p1)
	{
	}

	private void OnMaskCenterPointerUp(PointerEventData p1)
	{
		Singleton<EventManager>.Instance._0024bOb(EventID.GuideCenterBtnClickedUp);
	}

	private void OnMaskCenterBeginDrag(PointerEventData p1)
	{
		if (m_isGuidingDrag)
		{
			m_hintCtrl.SetDragHintActive(p1: false);
		}
	}

	private void OnMaskCenterEndDrag(PointerEventData p1)
	{
		if (m_isGuidingDrag)
		{
			m_hintCtrl.SetDragHintActive(p1: true);
		}
	}

	private void OnMaskCenterDrag(PointerEventData p1)
	{
	}

	private void OnGraphicEnd()
	{
		Singleton<EventManager>.Instance._0024bOb(EventID.GuideGraphicShowEnd);
	}

	protected override void UpdateView()
	{
	}
}
