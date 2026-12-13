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

	public static GuideUITask StartTask(UIIntent _1, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(GuideUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) is GuideUITask result))
		{
			Debug.LogError("start GuideUITask error! ");
			return null;
		}
		return result;
	}

	public GuideUITask(string _1)
		: base(_1)
	{
		RegisterListener();
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		m_isInTaskPool = false;
		return base.OnStart(_1, _1);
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
		Singleton<EventManager>.Instance._0024RNb<int, int, int>(EventID.GuideTipShow, OnGuideTipShow);
		Singleton<EventManager>.Instance._0024qNb(EventID.GuideTipHide, OnGuideTipHide);
		Singleton<EventManager>.Instance._0024RNb<int, Vector3, int>(EventID.GuideHintShow, OnGuideHintShow);
		Singleton<EventManager>.Instance._0024QNb<int>(EventID.GuideHintShowNextClick, OnGuideHintShowNextClick);
		Singleton<EventManager>.Instance._0024RNb<int, int, int>(EventID.GuideTipShowNextClick, OnGuideTipShowNextClick);
		Singleton<EventManager>.Instance._0024rNb<int, List<Vector3>>(EventID.GuideHintShowByGrid, OnGuideHintShowByGrid);
		Singleton<EventManager>.Instance._0024QNb<int>(EventID.GuideHintHide, OnGuideHintHide);
		Singleton<EventManager>.Instance._0024qNb(EventID.GuideHintAllHide, OnGuideHintAllHide);
		Singleton<EventManager>.Instance._0024QNb<RectTransform>(EventID.GuideTouchMaskShowByRect, OnGuideTouchMaskByRect);
		Singleton<EventManager>.Instance._0024QNb<List<Vector3>>(EventID.GuideTouchMaskShowByVertexList, OnGuideTouchMaskByVertexList);
		Singleton<EventManager>.Instance._0024QNb<Bounds>(EventID.GuideTouchMaskShowByBounds, OnGuideTouchMaskByBounds);
		Singleton<EventManager>.Instance._0024qNb(EventID.GuideTouchMaskHide, OnGuideTouchMaskHide);
		Singleton<EventManager>.Instance._0024rNb<GameObject, List<Vector3>>(EventID.GuideDragActorToGrid, OnGuideDragActorToGrid);
		Singleton<EventManager>.Instance._0024qNb(EventID.GuideDragActorToGridEnd, OnGuideDragActorToGridEnd);
		Singleton<EventManager>.Instance._0024QNb<List<int>>(EventID.GuideGraphicShow, OnGuideGraphicShow);
		Singleton<EventManager>.Instance._0024QNb<Vector2>(EventID.GuideCenterBtnShow, OnGuideCenterBtnShow);
		Singleton<EventManager>.Instance._0024qNb(EventID.GuideHideAll, OnGuideHideAll);
		Singleton<EventManager>.Instance._0024qNb(EventID.GuideShowSkipBtn, OnShowSkipBtn);
	}

	private void UnregisterListener()
	{
		Singleton<EventManager>.Instance._0024uNb<int, int, int>(EventID.GuideTipShow, OnGuideTipShow);
		Singleton<EventManager>.Instance._0024SNb(EventID.GuideTipHide, OnGuideTipHide);
		Singleton<EventManager>.Instance._0024uNb<int, Vector3, int>(EventID.GuideHintShow, OnGuideHintShow);
		Singleton<EventManager>.Instance._0024tNb<int>(EventID.GuideHintShowNextClick, OnGuideHintShowNextClick);
		Singleton<EventManager>.Instance._0024uNb<int, int, int>(EventID.GuideTipShowNextClick, OnGuideTipShowNextClick);
		Singleton<EventManager>.Instance._0024TNb<int, List<Vector3>>(EventID.GuideHintShowByGrid, OnGuideHintShowByGrid);
		Singleton<EventManager>.Instance._0024tNb<int>(EventID.GuideHintHide, OnGuideHintHide);
		Singleton<EventManager>.Instance._0024SNb(EventID.GuideHintAllHide, OnGuideHintAllHide);
		Singleton<EventManager>.Instance._0024tNb<RectTransform>(EventID.GuideTouchMaskShowByRect, OnGuideTouchMaskByRect);
		Singleton<EventManager>.Instance._0024tNb<List<Vector3>>(EventID.GuideTouchMaskShowByVertexList, OnGuideTouchMaskByVertexList);
		Singleton<EventManager>.Instance._0024tNb<Bounds>(EventID.GuideTouchMaskShowByBounds, OnGuideTouchMaskByBounds);
		Singleton<EventManager>.Instance._0024SNb(EventID.GuideTouchMaskHide, OnGuideTouchMaskHide);
		Singleton<EventManager>.Instance._0024TNb<GameObject, List<Vector3>>(EventID.GuideDragActorToGrid, OnGuideDragActorToGrid);
		Singleton<EventManager>.Instance._0024SNb(EventID.GuideDragActorToGridEnd, OnGuideDragActorToGridEnd);
		Singleton<EventManager>.Instance._0024tNb<List<int>>(EventID.GuideGraphicShow, OnGuideGraphicShow);
		Singleton<EventManager>.Instance._0024tNb<Vector2>(EventID.GuideCenterBtnShow, OnGuideCenterBtnShow);
		Singleton<EventManager>.Instance._0024SNb(EventID.GuideHideAll, OnGuideHideAll);
		Singleton<EventManager>.Instance._0024SNb(EventID.GuideShowSkipBtn, OnShowSkipBtn);
	}

	private void OnGuideTipShow(int _1, int _1, int _1)
	{
		m_tipCtrl.UpdateView(_1, _1, _1);
	}

	private void OnGuideTipHide()
	{
		m_tipCtrl.HideTip();
	}

	private void OnGuideHintShow(int _1, Vector3 _1, int _1)
	{
		m_hintCtrl.ShowHint(_1, _1, _1);
	}

	private void OnGuideHintShowNextClick(int _1)
	{
		m_hintCtrl.ShowHintNextClick(_1);
	}

	private void OnGuideTipShowNextClick(int _1, int _1, int _1)
	{
		m_tipCtrl.ShowTipNextClick(_1, _1, _1);
	}

	private void OnGuideHintShowByGrid(int _1, List<Vector3> _1)
	{
		m_hintCtrl.ShowHintByGrid(_1, _1);
	}

	private void OnGuideHintHide(int _1)
	{
		m_hintCtrl.HideHint(_1);
	}

	private void OnGuideHintAllHide()
	{
		m_hintCtrl.HideAllHint();
	}

	private void OnGuideTouchMaskByRect(RectTransform _1)
	{
		m_maskCtrl.SetActiveSafely(_1: true);
		m_maskCtrl.UpdateView(_1);
	}

	private void OnGuideTouchMaskByVertexList(List<Vector3> _1)
	{
		m_maskCtrl.SetActiveSafely(_1: true);
		m_maskCtrl.UpdateView(_1);
	}

	private void OnGuideTouchMaskByBounds(Bounds _1)
	{
		m_maskCtrl.SetActiveSafely(_1: true);
		m_maskCtrl.UpdateView(_1);
	}

	private void OnGuideTouchMaskHide()
	{
		m_maskCtrl.ClearButtonEvent();
		m_maskCtrl.SetActiveSafely(_1: false);
		m_hintCtrl.HideCachedHint();
		m_tipCtrl.HideTip();
	}

	private void OnGuideDragActorToGrid(GameObject _1, List<Vector3> _1)
	{
		m_maskCtrl.SetActiveSafely(_1: true);
		m_maskCtrl.UpdateView(_1.transform as RectTransform, _1: false);
		m_hintCtrl.StartDragHint(_1, _1);
		m_hintCtrl.SetDragHintActive(_1: true);
		m_isGuidingDrag = true;
	}

	private void OnGuideDragActorToGridEnd()
	{
		m_maskCtrl.SetActiveSafely(_1: false);
		m_hintCtrl.SetDragHintActive(_1: false);
		m_isGuidingDrag = false;
	}

	private void OnGuideGraphicShow(List<int> _1)
	{
		Debug.Log("GuideUITask.OnGuideGraphicShow");
		m_graphicCtrl.Show(_1);
	}

	private void OnGuideCenterBtnShow(Vector2 _1)
	{
		m_hintCtrl.ShowCachedHint(_1);
		m_tipCtrl.ShowCachedTip();
	}

	private void OnGuideHideAll()
	{
		m_graphicCtrl.Hide();
		m_hintCtrl.HideAllHint();
		m_maskCtrl.ClearView();
		m_maskCtrl.SetActiveSafely(_1: false);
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

	private void OnMaskCenterPointerClick(PointerEventData _1)
	{
		Singleton<EventManager>.Instance._0024vNb(EventID.GuideCenterBtnClicked);
	}

	private void OnMaskCenterPointerDown(PointerEventData _1)
	{
	}

	private void OnMaskCenterPointerUp(PointerEventData _1)
	{
		Singleton<EventManager>.Instance._0024vNb(EventID.GuideCenterBtnClickedUp);
	}

	private void OnMaskCenterBeginDrag(PointerEventData _1)
	{
		if (m_isGuidingDrag)
		{
			m_hintCtrl.SetDragHintActive(_1: false);
		}
	}

	private void OnMaskCenterEndDrag(PointerEventData _1)
	{
		if (m_isGuidingDrag)
		{
			m_hintCtrl.SetDragHintActive(_1: true);
		}
	}

	private void OnMaskCenterDrag(PointerEventData _1)
	{
	}

	private void OnGraphicEnd()
	{
		Singleton<EventManager>.Instance._0024vNb(EventID.GuideGraphicShowEnd);
	}

	protected override void UpdateView()
	{
	}
}
