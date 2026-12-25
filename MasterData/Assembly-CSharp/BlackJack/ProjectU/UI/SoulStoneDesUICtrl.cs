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
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiState, "Show", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowSoulViewInsertMode(WeaponInfo p1, int p2, SoulItemInfo p3, CharacterDetailDataType p4)
	{
		m_uiPosState.SetToUIStateExtra("Soul");
		_ = GameManager.Instance.PlayerContext;
		IStaticActor staticActor = CustomizedCharacterUIUtility.GetStaticActor(p4, p1.CharacterId);
		KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair = staticActor._0024iNd()[p2];
		WeaponSlotStatus key = keyValuePair.Key;
		_ = keyValuePair.Value;
		rightCtrl.m_curActor = (leftCtrl.m_curActor = staticActor);
		switch (key)
		{
		case WeaponSlotStatus.CantUnlock:
		case WeaponSlotStatus.CanUnlock:
			m_soulDesLeft.SetActiveSafely(p2: true);
			leftCtrl.ShowSoulTipDesc(p3, p2: true);
			m_soulDesRight.SetActiveSafely(p2: false);
			break;
		case WeaponSlotStatus.Unlocked:
			m_soulDesLeft.SetActiveSafely(p2: true);
			leftCtrl.ShowSoulWeaponDesc(p1, p2, p4, p3);
			m_soulDesRight.SetActiveSafely(p2: false);
			break;
		case WeaponSlotStatus.Inlayed:
			if (p3 != null)
			{
				m_soulDesLeft.SetActiveSafely(p2: true);
				leftCtrl.ShowSoulViewInsertCampare(p1, p2, p4, p3);
				m_soulDesRight.SetActiveSafely(p2: true);
				rightCtrl.ShowSoulViewInsert(p1, p2, p4);
			}
			else
			{
				m_soulDesLeft.SetActiveSafely(p2: true);
				leftCtrl.ShowSoulView(p1, p2, p4, p4: true, p5: true, p6: false);
				m_soulDesRight.SetActiveSafely(p2: false);
			}
			break;
		}
	}

	public void ShowSoulViewTipInWeaponMode(WeaponInfo p1, int p2)
	{
		m_uiPosState.SetToUIStateExtra("Normal", p2: true);
		_ = GameManager.Instance.PlayerContext;
		IStaticActor staticActor = CustomizedCharacterUIUtility.GetStaticActor(CharDetailType, p1.CharacterId);
		KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair = staticActor._0024iNd()[p2];
		_ = keyValuePair.Key;
		_ = keyValuePair.Value;
		rightCtrl.m_curActor = (leftCtrl.m_curActor = staticActor);
		m_soulDesLeft.SetActiveSafely(p2: true);
		leftCtrl.ShowSoulViewInsert(p1, p2, CharDetailType);
		m_soulDesRight.SetActiveSafely(p2: false);
	}

	public void ShowSoulViewPlanInsertMode(SoulPlanInfo p1, int p2, SoulItemInfo p3)
	{
		m_uiPosState.SetToUIStateExtra("Soul");
		SoulItemInfo soulItemInfo = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024LiD<SoulItemInfo>(p1.m_soulInstanceIds[p2]);
		rightCtrl.m_curActor = (leftCtrl.m_curActor = null);
		if (soulItemInfo == null)
		{
			m_soulDesLeft.SetActiveSafely(p2: true);
			leftCtrl.ShowSoulViewWillInPlan(p1, p2, p3, p4: true);
			m_soulDesRight.SetActiveSafely(p2: false);
		}
		else if (p3 != null)
		{
			m_soulDesLeft.SetActiveSafely(p2: true);
			leftCtrl.ShowSoulViewWillInPlan(p1, p2, p3, p4: true);
			m_soulDesRight.SetActiveSafely(p2: true);
			rightCtrl.ShowSoulViewInPlan(p1, p2, soulItemInfo, p4: false);
		}
		else
		{
			m_soulDesLeft.SetActiveSafely(p2: true);
			leftCtrl.ShowSoulViewInPlan(p1, p2, soulItemInfo, p4: true);
			m_soulDesRight.SetActiveSafely(p2: false);
		}
	}

	public void ShowSoulViewPlanCompareMode(SoulPlanInfo p1, int p2, WeaponInfo p3)
	{
		m_uiPosState.SetToUIStateExtra("Soul");
		SoulItemInfo soulItemInfo = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024LiD<SoulItemInfo>(p1.m_soulInstanceIds[p2]);
		WeaponSlotStatus p4 = WeaponSlotStatus.Inlayed;
		SoulItemInfo soulItemInfoBySlotIndex = CharacterUtil.GetSoulItemInfoBySlotIndex(p3, p2, CharDetailType, ref p4);
		rightCtrl.m_curActor = (leftCtrl.m_curActor = null);
		if (soulItemInfo == null)
		{
			if (soulItemInfoBySlotIndex != null)
			{
				m_soulDesLeft.SetActiveSafely(p2: true);
				leftCtrl.ShowSoulViewInsert(p3, p2, CharDetailType);
				m_soulDesRight.SetActiveSafely(p2: false);
			}
		}
		else if (soulItemInfoBySlotIndex != null)
		{
			m_soulDesLeft.SetActiveSafely(p2: true);
			leftCtrl.ShowSoulViewInPlan(p1, p2, soulItemInfo, p4: false);
			m_soulDesRight.SetActiveSafely(p2: true);
			rightCtrl.ShowSoulViewInsert(p3, p2, CharDetailType);
		}
		else
		{
			m_soulDesLeft.SetActiveSafely(p2: true);
			leftCtrl.ShowSoulViewInPlan(p1, p2, soulItemInfo, p4: false);
			m_soulDesRight.SetActiveSafely(p2: false);
		}
	}

	public void ShowSoulViewInWeaponMode(WeaponInfo p1, int p2, CharacterDetailDataType p3, bool p4 = true)
	{
		m_uiPosState.SetToUIStateExtra("Normal");
		_ = GameManager.Instance.PlayerContext;
		IStaticActor staticActor = CustomizedCharacterUIUtility.GetStaticActor(p3, p1.CharacterId);
		rightCtrl.m_curActor = (leftCtrl.m_curActor = staticActor);
		KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair = staticActor._0024iNd()[p2];
		_ = keyValuePair.Key;
		_ = keyValuePair.Value;
		m_soulDesLeft.SetActiveSafely(p2: true);
		leftCtrl.ShowSoulView(p1, p2, p3, p4: false, p4, p4);
		m_soulDesRight.SetActiveSafely(p2: false);
	}

	public void ShowSoulViewInWeaponInstanceMode(WeaponInstanceInfo p1, int p2, GameObject p3)
	{
		m_uiPosState.SetToUIStateExtra("Normal");
		_ = GameManager.Instance.PlayerContext;
		rightCtrl.m_curActor = (leftCtrl.m_curActor = null);
		m_soulDesLeft.SetActiveSafely(p2: true);
		leftCtrl.ShowSoulView(p1, p2);
		m_soulDesRight.SetActiveSafely(p2: false);
		UpdatePos(p3);
	}

	public void ShowSoulViewCompareMerge(SoulItemInfo p1, SoulItemInfo p2)
	{
		m_uiPosState.SetToUIStateExtra("Soul");
		_ = GameManager.Instance.PlayerContext;
		rightCtrl.m_curActor = (leftCtrl.m_curActor = null);
		if (p1 != null)
		{
			m_soulDesLeft.SetActiveSafely(p2: true);
			leftCtrl.ShowSoulTipDescMergeLeft(p1, p2 != null);
		}
		else
		{
			m_soulDesLeft.SetActiveSafely(p2: false);
		}
		if (p2 != null)
		{
			m_soulDesRight.SetActiveSafely(p2: true);
			rightCtrl.ShowSoulTipDescMergeRight(p2, p1 != null);
		}
		else
		{
			m_soulDesRight.SetActiveSafely(p2: false);
		}
	}

	public void ShowSoulTipDesc(SoulItemInfo p1, GameObject p2, bool p3 = false, bool p4 = true)
	{
		if (p3)
		{
			p2 = null;
			m_uiPosState.SetToUIStateExtra("Soul", p2: true);
		}
		else
		{
			m_uiPosState.SetToUIStateExtra("Normal", p2: true);
		}
		rightCtrl.m_curActor = (leftCtrl.m_curActor = null);
		m_soulDesLeft.SetActiveSafely(p2: true);
		leftCtrl.ShowSoulTipDesc(p1, p4);
		m_soulDesRight.SetActiveSafely(p2: false);
		if (!p3)
		{
			UpdatePos(p2);
		}
	}

	public void ShowSoulViewArrangeMode(SoulItemInfo p1, GameObject p2)
	{
		m_uiPosState.SetToUIStateExtra("Soul", p2: true);
		rightCtrl.m_curActor = (leftCtrl.m_curActor = null);
		m_soulDesLeft.SetActiveSafely(p2: true);
		leftCtrl.ShowSoulTipsInArrange(p1);
		m_soulDesRight.SetActiveSafely(p2: false);
	}

	private void UpdatePos(GameObject p1)
	{
		transform.localPosition = Vector3.zero;
		if (!(p1 == null))
		{
			RectTransform rectTransform = transform.transform as RectTransform;
			Vector3 vector = m_canvasCamera.WorldToScreenPoint(p1.transform.position);
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(m_parentTransform, vector, m_canvasCamera, out var localPoint))
			{
				rectTransform.anchoredPosition = new Vector2(localPoint.x, rectTransform.anchoredPosition.y);
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(gameObject.transform as RectTransform);
			float num = p1.GetComponent<RectTransform>().rect.width * 0.5f;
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

	private void OnForgeBtnCb(SoulItemInfo p1)
	{
		if (EventOnEquiptForgeCb != null)
		{
			EventOnEquiptForgeCb(p1);
		}
	}

	private void OnRegineBtnCb(SoulItemInfo p1)
	{
		if (EventOnEquiptRefineCb != null)
		{
			EventOnEquiptRefineCb(p1);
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
