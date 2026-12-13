using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SoulStoneDesUICtrl : UIControllerBase
{
	private Camera m_canvasCamera;

	private RectTransform m_parentTransform;

	public ClickPenetrator m_ClickPenetrator;

	private SoulStonePropDesUICtrl leftCtrl;

	private SoulStonePropDesUICtrl rightCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_uiState;

	[AutoBind("./PosState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_uiPosState;

	[AutoBind("./SoulDescInfoLeftPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soulDesLeft;

	[AutoBind("./SoulDescInfoRightPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soulDesRight;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_BackButton;

	public CharacterDetailDataType CharDetailType { get; set; }

	public EquipSeparatorType EquipType { get; set; }

	public event Action<SoulItemInfo> EventOnEquiptForgeCb;

	public event Action<SoulItemInfo> EventOnEquiptRefineCb;

	public event Action EventOnChangeCb;

	public event Action EventOnUnLoadCb;

	public event Action EventOnInsertCb;

	public UIProcess CreateShowUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiState, "Show", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowSoulViewInsertMode(WeaponInfo _1, int _1, SoulItemInfo _1, CharacterDetailDataType _1)
	{
		m_uiPosState.SetToUIStateExtra("Soul");
		_ = GameManager.Instance.PlayerContext;
		IStaticActor staticActor = CustomizedCharacterUIUtility.GetStaticActor(_1, _1.CharacterId);
		KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair = staticActor._0024Did()[_1];
		WeaponSlotStatus key = keyValuePair.Key;
		_ = keyValuePair.Value;
		rightCtrl.m_curActor = (leftCtrl.m_curActor = staticActor);
		switch (key)
		{
		case WeaponSlotStatus.CantUnlock:
		case WeaponSlotStatus.CanUnlock:
			m_soulDesLeft.SetActiveSafely(_1: true);
			leftCtrl.ShowSoulTipDesc(_1, true, true);
			m_soulDesRight.SetActiveSafely(_1: false);
			break;
		case WeaponSlotStatus.Unlocked:
			m_soulDesLeft.SetActiveSafely(_1: true);
			leftCtrl.ShowSoulWeaponDesc(_1, _1, _1, _1);
			m_soulDesRight.SetActiveSafely(_1: false);
			break;
		case WeaponSlotStatus.Inlayed:
			if (_1 != null)
			{
				m_soulDesLeft.SetActiveSafely(_1: true);
				leftCtrl.ShowSoulViewInsertCampare(_1, _1, _1, _1);
				m_soulDesRight.SetActiveSafely(_1: true);
				rightCtrl.ShowSoulViewInsert(_1, _1, _1);
			}
			else
			{
				m_soulDesLeft.SetActiveSafely(_1: true);
				leftCtrl.ShowSoulView(_1, _1, _1, true, true, false);
				m_soulDesRight.SetActiveSafely(_1: false);
			}
			break;
		}
	}

	public void ShowSoulViewTipInWeaponMode(WeaponInfo _1, int _1)
	{
		m_uiPosState.SetToUIStateExtra("Normal", true);
		_ = GameManager.Instance.PlayerContext;
		IStaticActor staticActor = CustomizedCharacterUIUtility.GetStaticActor(CharDetailType, _1.CharacterId);
		KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair = staticActor._0024Did()[_1];
		_ = keyValuePair.Key;
		_ = keyValuePair.Value;
		rightCtrl.m_curActor = (leftCtrl.m_curActor = staticActor);
		m_soulDesLeft.SetActiveSafely(_1: true);
		leftCtrl.ShowSoulViewInsert(_1, _1, CharDetailType);
		m_soulDesRight.SetActiveSafely(_1: false);
	}

	public void ShowSoulViewPlanInsertMode(SoulPlanInfo _1, int _1, SoulItemInfo _1)
	{
		m_uiPosState.SetToUIStateExtra("Soul");
		SoulItemInfo soulItemInfo = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024lcD<SoulItemInfo>(_1.m_soulInstanceIds[_1]);
		rightCtrl.m_curActor = (leftCtrl.m_curActor = null);
		if (soulItemInfo == null)
		{
			m_soulDesLeft.SetActiveSafely(_1: true);
			leftCtrl.ShowSoulViewWillInPlan(_1, _1, _1, _1: true);
			m_soulDesRight.SetActiveSafely(_1: false);
		}
		else if (_1 != null)
		{
			m_soulDesLeft.SetActiveSafely(_1: true);
			leftCtrl.ShowSoulViewWillInPlan(_1, _1, _1, _1: true);
			m_soulDesRight.SetActiveSafely(_1: true);
			rightCtrl.ShowSoulViewInPlan(_1, _1, soulItemInfo, _1: false);
		}
		else
		{
			m_soulDesLeft.SetActiveSafely(_1: true);
			leftCtrl.ShowSoulViewInPlan(_1, _1, soulItemInfo, _1: true);
			m_soulDesRight.SetActiveSafely(_1: false);
		}
	}

	public void ShowSoulViewPlanCompareMode(SoulPlanInfo _1, int _1, WeaponInfo _1)
	{
		m_uiPosState.SetToUIStateExtra("Soul");
		SoulItemInfo soulItemInfo = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024lcD<SoulItemInfo>(_1.m_soulInstanceIds[_1]);
		WeaponSlotStatus _2 = WeaponSlotStatus.Inlayed;
		SoulItemInfo soulItemInfoBySlotIndex = CharacterUtil.GetSoulItemInfoBySlotIndex(_1, _1, CharDetailType, ref _2);
		rightCtrl.m_curActor = (leftCtrl.m_curActor = null);
		if (soulItemInfo == null)
		{
			if (soulItemInfoBySlotIndex != null)
			{
				m_soulDesLeft.SetActiveSafely(_1: true);
				leftCtrl.ShowSoulViewInsert(_1, _1, CharDetailType);
				m_soulDesRight.SetActiveSafely(_1: false);
			}
		}
		else if (soulItemInfoBySlotIndex != null)
		{
			m_soulDesLeft.SetActiveSafely(_1: true);
			leftCtrl.ShowSoulViewInPlan(_1, _1, soulItemInfo, _1: false);
			m_soulDesRight.SetActiveSafely(_1: true);
			rightCtrl.ShowSoulViewInsert(_1, _1, CharDetailType);
		}
		else
		{
			m_soulDesLeft.SetActiveSafely(_1: true);
			leftCtrl.ShowSoulViewInPlan(_1, _1, soulItemInfo, _1: false);
			m_soulDesRight.SetActiveSafely(_1: false);
		}
	}

	public void ShowSoulViewInWeaponMode(WeaponInfo _1, int _1, CharacterDetailDataType _1, bool _1 = true)
	{
		m_uiPosState.SetToUIStateExtra("Normal");
		_ = GameManager.Instance.PlayerContext;
		IStaticActor staticActor = CustomizedCharacterUIUtility.GetStaticActor(_1, _1.CharacterId);
		rightCtrl.m_curActor = (leftCtrl.m_curActor = staticActor);
		KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair = staticActor._0024Did()[_1];
		_ = keyValuePair.Key;
		_ = keyValuePair.Value;
		m_soulDesLeft.SetActiveSafely(_1: true);
		leftCtrl.ShowSoulView(_1, _1, _1, _1: false, _1, _1);
		m_soulDesRight.SetActiveSafely(_1: false);
	}

	public void ShowSoulViewInWeaponInstanceMode(WeaponInstanceInfo _1, int _1, GameObject _1)
	{
		m_uiPosState.SetToUIStateExtra("Normal");
		_ = GameManager.Instance.PlayerContext;
		rightCtrl.m_curActor = (leftCtrl.m_curActor = null);
		m_soulDesLeft.SetActiveSafely(_1: true);
		leftCtrl.ShowSoulView(_1, _1);
		m_soulDesRight.SetActiveSafely(_1: false);
		UpdatePos(_1);
	}

	public void ShowSoulViewCompareMerge(SoulItemInfo _1, SoulItemInfo _1)
	{
		m_uiPosState.SetToUIStateExtra("Soul");
		_ = GameManager.Instance.PlayerContext;
		rightCtrl.m_curActor = (leftCtrl.m_curActor = null);
		if (_1 != null)
		{
			m_soulDesLeft.SetActiveSafely(_1: true);
			leftCtrl.ShowSoulTipDescMergeLeft(_1, _1 != null);
		}
		else
		{
			m_soulDesLeft.SetActiveSafely(_1: false);
		}
		if (_1 != null)
		{
			m_soulDesRight.SetActiveSafely(_1: true);
			rightCtrl.ShowSoulTipDescMergeRight(_1, _1 != null);
		}
		else
		{
			m_soulDesRight.SetActiveSafely(_1: false);
		}
	}

	public void ShowSoulTipDesc(SoulItemInfo _1, GameObject _1, bool _1 = false, bool _1 = true)
	{
		if (_1)
		{
			_1 = null;
			m_uiPosState.SetToUIStateExtra("Soul", true);
		}
		else
		{
			m_uiPosState.SetToUIStateExtra("Normal", true);
		}
		rightCtrl.m_curActor = (leftCtrl.m_curActor = null);
		m_soulDesLeft.SetActiveSafely(_1: true);
		leftCtrl.ShowSoulTipDesc(_1, _1);
		m_soulDesRight.SetActiveSafely(_1: false);
		if (!_1)
		{
			UpdatePos(_1);
		}
	}

	public void ShowSoulViewArrangeMode(SoulItemInfo _1, GameObject _1)
	{
		m_uiPosState.SetToUIStateExtra("Soul", true);
		rightCtrl.m_curActor = (leftCtrl.m_curActor = null);
		m_soulDesLeft.SetActiveSafely(_1: true);
		leftCtrl.ShowSoulTipsInArrange(_1);
		m_soulDesRight.SetActiveSafely(_1: false);
	}

	private void UpdatePos(GameObject _1)
	{
		transform.localPosition = Vector3.zero;
		if (!(_1 == null))
		{
			RectTransform rectTransform = transform.transform as RectTransform;
			Vector3 vector = m_canvasCamera.WorldToScreenPoint(_1.transform.position);
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(m_parentTransform, vector, m_canvasCamera, out var localPoint))
			{
				rectTransform.anchoredPosition = new Vector2(localPoint.x, rectTransform.anchoredPosition.y);
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(gameObject.transform as RectTransform);
			float num = _1.GetComponent<RectTransform>().rect.width * 0.5f;
			float num2 = rectTransform.rect.width / 2f + num;
			if (vector.x > (float)Screen.width / 2f)
			{
				num2 = 0f - num2;
			}
			rectTransform.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x + num2, rectTransform.anchoredPosition.y);
			float min = m_parentTransform.rect.xMin + rectTransform.pivot.x * rectTransform.rect.width;
			float max = m_parentTransform.rect.xMax - (1f - rectTransform.pivot.x) * rectTransform.rect.width;
			rectTransform.anchoredPosition = new Vector2(Mathf.Clamp(rectTransform.anchoredPosition.x, min, max), rectTransform.anchoredPosition.y);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_canvasCamera = gameObject.GetComponentInParent<Camera>();
		m_parentTransform = transform.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
		leftCtrl = GameObjectUtility.AddControllerToGameObject<SoulStonePropDesUICtrl>(m_soulDesLeft);
		rightCtrl = GameObjectUtility.AddControllerToGameObject<SoulStonePropDesUICtrl>(m_soulDesRight);
		leftCtrl.EventOnChangeCb = OnChangeBtnCb;
		leftCtrl.EventOnForgeCb = OnForgeBtnCb;
		leftCtrl.EventOnRefineCb = OnRegineBtnCb;
		leftCtrl.EventOnSoulUnloadCb = OnSoulUnLoadBtnCb;
		leftCtrl.EventOnSoulInsertCb = OnSoulInsertBtnCb;
		rightCtrl.EventOnSoulUnloadCb = OnSoulUnLoadBtnCb;
		m_ClickPenetrator = m_BackButton.gameObject.AddComponent<ClickPenetrator>();
	}

	private void OnForgeBtnCb(SoulItemInfo _1)
	{
		if (EventOnEquiptForgeCb != null)
		{
			EventOnEquiptForgeCb(_1);
		}
	}

	private void OnRegineBtnCb(SoulItemInfo _1)
	{
		if (EventOnEquiptRefineCb != null)
		{
			EventOnEquiptRefineCb(_1);
		}
	}

	private void OnChangeBtnCb()
	{
		if (EventOnChangeCb != null)
		{
			EventOnChangeCb();
		}
	}

	private void OnSoulUnLoadBtnCb()
	{
		if (EventOnUnLoadCb != null)
		{
			EventOnUnLoadCb();
		}
	}

	private void OnSoulInsertBtnCb()
	{
		if (EventOnInsertCb != null)
		{
			EventOnInsertCb();
		}
	}
}
