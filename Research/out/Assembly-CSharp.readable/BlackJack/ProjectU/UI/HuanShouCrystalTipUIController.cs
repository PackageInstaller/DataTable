using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouCrystalTipUIController : UIControllerBase
{
	private Vector3 m_detailOriginPos = Vector3.zero;

	private Vector2 m_detailOriginPivot = Vector3.zero;

	private float m_detailOriginWidth;

	private Camera m_canvasCamera;

	private RectTransform m_parentTransform;

	private SBSectHuanShouCrystalInstance m_crystalIns;

	private SBSectHuanShouCrystalInstance m_compCrystalIns;

	private E_HuanShouCrystalTip m_tipMode;

	private HuanShouCrystalTipInternalUICtrl m_tipLeftCtrl;

	private HuanShouCrystalTipInternalUICtrl m_tipRightCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Root/Detail2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftPanelRoot;

	[AutoBind("./Root/Detail1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightPanelRoot;

	[AutoBind("./BG/BlackBG", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detail;

	public event Action<SBSectHuanShouCrystalInstance> EventOnRongLianButtonClick;

	public event Action<SBSectHuanShouCrystalInstance> EventOnLevelUpButtonClick;

	public event Action<SBSectHuanShouCrystalInstance> EventOnInstallButtonClick;

	public event Action<SBSectHuanShouCrystalInstance> EventOnRemoveButtonClick;

	public event Action<SBSectHuanShouCrystalInstance> EventOnLockButtonClick;

	public UIProcess GetShowOrCloseUIProcess(bool p1, E_HuanShouCrystalTip p2)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, (!p1) ? "Close" : ((p2 != E_HuanShouCrystalTip.FromTo) ? "ShowRight" : ((m_compCrystalIns == null) ? "ShowLeft" : "Show2"))));
	}

	public override void Clear()
	{
		if (m_tipLeftCtrl != null)
		{
			m_tipLeftCtrl.ClearEvent();
		}
		if (m_tipRightCtrl != null)
		{
			m_tipRightCtrl.ClearEvent();
		}
	}

	public void UpdatePanel(SBSectHuanShouCrystalInstance p1, SBSectHuanShouCrystalInstance p2, E_HuanShouCrystalTip p3, GameObject p4, bool p5)
	{
		m_crystalIns = p1;
		m_compCrystalIns = p2;
		m_tipMode = p3;
		switch (m_tipMode)
		{
		case E_HuanShouCrystalTip.Tip:
			m_tipRightCtrl.UpdatePanel(p1, p5);
			m_tipRightCtrl.SetButtonState(p1: false);
			m_tipRightCtrl.SetActiveSafely(p2: true);
			m_tipLeftCtrl.SetActiveSafely(p2: false);
			break;
		case E_HuanShouCrystalTip.ShowBtn:
			m_tipRightCtrl.UpdatePanel(p1, p5);
			m_tipRightCtrl.SetButtonState(p1: true, p2: false, p3: false, p4: true);
			m_tipRightCtrl.SetActiveSafely(p2: true);
			m_tipLeftCtrl.SetActiveSafely(p2: false);
			break;
		case E_HuanShouCrystalTip.FromTo:
			m_tipLeftCtrl.UpdatePanel(p1);
			m_tipLeftCtrl.SetButtonState(p1: true, m_compCrystalIns == null, m_compCrystalIns != null);
			m_tipLeftCtrl.SetActiveSafely(p2: true);
			m_tipRightCtrl.SetActiveSafely(p2: false);
			if (p2 != null)
			{
				m_tipRightCtrl.UpdatePanel(p2);
				m_tipRightCtrl.SetButtonState(p1: false);
				m_tipRightCtrl.SetActiveSafely(p2: true);
			}
			break;
		default:
			Debug.LogError("HuanShouCrystalTipUIController.UpdatePanel invalid tip mode");
			break;
		}
		UpdatePos(p4);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_tipLeftCtrl = GameObjectUtility.AddControllerToGameObject<HuanShouCrystalTipInternalUICtrl>(m_leftPanelRoot);
		m_tipRightCtrl = GameObjectUtility.AddControllerToGameObject<HuanShouCrystalTipInternalUICtrl>(m_rightPanelRoot);
		if (m_tipLeftCtrl != null)
		{
			m_tipLeftCtrl.EventOnInstallButtonClick += OnInstallButtonClick;
			m_tipLeftCtrl.EventOnLevelUpButtonClick += OnLevelUpButtonClick;
			m_tipLeftCtrl.EventOnRongLianButtonClick += OnRongLianButtonClick;
			m_tipLeftCtrl.EventOnRemoveButtonClick += OnRemoveButtonClick;
			m_tipLeftCtrl.EventOnLockButtonClick += OnLockButtonClick;
		}
		if (m_tipRightCtrl != null)
		{
			m_tipRightCtrl.EventOnInstallButtonClick += OnInstallButtonClick;
			m_tipRightCtrl.EventOnLevelUpButtonClick += OnLevelUpButtonClick;
			m_tipRightCtrl.EventOnRongLianButtonClick += OnRongLianButtonClick;
			m_tipRightCtrl.EventOnRemoveButtonClick += OnRemoveButtonClick;
			m_tipRightCtrl.EventOnLockButtonClick += OnLockButtonClick;
		}
		m_detailOriginPos = m_detail.transform.localPosition;
		RectTransform rectTransform = m_detail.transform as RectTransform;
		if (rectTransform != null)
		{
			m_detailOriginPivot = rectTransform.pivot;
			m_detailOriginWidth = rectTransform.rect.width;
		}
		m_canvasCamera = gameObject.GetComponentInParent<Camera>();
		m_parentTransform = transform.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
	}

	private void OnRongLianButtonClick(SBSectHuanShouCrystalInstance p1)
	{
		if (EventOnRongLianButtonClick != null)
		{
			EventOnRongLianButtonClick(p1);
		}
	}

	private void OnLevelUpButtonClick(SBSectHuanShouCrystalInstance p1)
	{
		if (EventOnLevelUpButtonClick != null)
		{
			EventOnLevelUpButtonClick(p1);
		}
	}

	private void OnInstallButtonClick(SBSectHuanShouCrystalInstance p1)
	{
		if (EventOnInstallButtonClick != null)
		{
			EventOnInstallButtonClick(p1);
		}
	}

	private void OnRemoveButtonClick(SBSectHuanShouCrystalInstance p1)
	{
		if (EventOnRemoveButtonClick != null)
		{
			EventOnRemoveButtonClick(p1);
		}
	}

	private void OnLockButtonClick(SBSectHuanShouCrystalInstance p1)
	{
		if (EventOnLockButtonClick != null)
		{
			EventOnLockButtonClick(p1);
		}
	}

	public void UpdatePos(GameObject p1)
	{
		ResetDetailTransform();
		if (!(p1 == null))
		{
			_ = p1.transform.position;
			RectTransform rectTransform = m_detail.transform as RectTransform;
			Vector3 vector = m_canvasCamera.WorldToScreenPoint(p1.transform.position);
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(m_parentTransform, vector, m_canvasCamera, out var localPoint))
			{
				rectTransform.anchoredPosition = new Vector2(localPoint.x, rectTransform.anchoredPosition.y);
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_detail.transform as RectTransform);
			float b = m_parentTransform.rect.width / 2f - rectTransform.rect.width;
			float x = Mathf.Min(Mathf.Max((0f - m_parentTransform.rect.width) / 2f, rectTransform.anchoredPosition.x), b);
			rectTransform.anchoredPosition = new Vector2(x, rectTransform.anchoredPosition.y);
		}
	}

	private void ResetDetailTransform()
	{
		RectTransform obj = m_detail.transform as RectTransform;
		m_detail.transform.localPosition = m_detailOriginPos;
		obj.pivot = m_detailOriginPivot;
		obj.SetWidth(m_detailOriginWidth);
	}
}
