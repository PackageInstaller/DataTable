using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CommonReinforceSkillDescUIController : UIControllerBase
{
	private RectTransform m_parentRectTransform;

	private int m_skillId;

	private int m_charId;

	private int m_skinId;

	private int m_star;

	private GameObject m_outParent;

	private ReinforceSkillDescInternalUIController m_mainSkillDescCtrl;

	private BufDescInternalUIController m_bufDescCtrl;

	private PopWindowPositionAdjustComponent m_posAdjustComp;

	private PointDescComponent m_postDescCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_rectTransform;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Main", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detail;

	[AutoBind("./Main", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillDescPanelLeft;

	[AutoBind("./BuffDescPanel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_buffDescPanel;

	[AutoBind("./Main/TopActorInfo/ActorSign", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_actorSign;

	[AutoBind("./Main/TopActorInfo/ActorIcon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_charIcon;

	[AutoBind("./Main/TopActorInfo/NameRoot/Name", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./Main/TopActorInfo/StarGroup/5", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_star5;

	[AutoBind("./Main/TopActorInfo/StarGroup/6", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_star6;

	[AutoBind("./Main/TopActorInfo/Dummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_propertyDummy;

	[AutoBind("./Main/Button", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_buttonGroup;

	[AutoBind("./Main/Button/Confirm", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_equipBtn;

	[AutoBind("./Main/Button/Cancel", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_removeBtn;

	[AutoBind("./Main/Button/Text", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_notLearnedGo;

	[AutoBind("./Main/DescScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_checkGameObject;

	[AutoBind("./BuffDescPanel/DescScrollView/Viewport/Content/DescText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_buffDescText;

	public event Action EventOnClose;

	public event Action<bool> EventOnEquipOrRemoveSkill;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_postDescCtrl = GameObjectUtility.AddControllerToGameObject<PointDescComponent>(gameObject);
		m_postDescCtrl.SetGameObject(gameObject, p2: true, null, m_checkGameObject);
		m_postDescCtrl.EventOnClose += OnPointDescCloseClick;
		m_equipBtn.onClick.AddListener(OnEquipBtnCb);
		m_removeBtn.onClick.AddListener(OnRemoveBtnCb);
		m_mainSkillDescCtrl = GameObjectUtility.AddControllerToGameObject<ReinforceSkillDescInternalUIController>(m_skillDescPanelLeft);
		m_mainSkillDescCtrl.EventOnLinkCb = OnEventMainLinkCb;
		m_mainSkillDescCtrl.EventOnBufLinkCb = OnEventBufLinkCb;
		m_bufDescCtrl = GameObjectUtility.AddControllerToGameObject<BufDescInternalUIController>(m_buffDescPanel);
		m_bufDescCtrl.m_descText = m_buffDescText;
		m_bufDescCtrl.SetActiveSafely(p2: false);
	}

	public void SetNeedExecuteEvent(bool p1)
	{
		gameObject.GetComponent<PointDescComponent>().IsNeedExcuteEvent = p1;
	}

	public void AdjustPosition()
	{
		if (m_posAdjustComp == null)
		{
			m_posAdjustComp = m_detail.GetOrAddComponent<PopWindowPositionAdjustComponent>();
			m_posAdjustComp.Init(new Vector2(0.5f, 0.5f));
		}
		m_posAdjustComp.AdjustPositionByCamera(m_detail.gameObject);
	}

	public void AdjustPosByParent(Vector2 p1)
	{
		if (m_parentRectTransform == null)
		{
			m_parentRectTransform = transform.parent as RectTransform;
		}
		if (!(m_parentRectTransform == null))
		{
			RectTransform rectTransform = GetComponentInParent<Canvas>()?.GetComponent<RectTransform>();
			float num = m_parentRectTransform.rect.yMax;
			if (rectTransform != null)
			{
				p1 = m_parentRectTransform.InverseTransformPoint(rectTransform.TransformPoint(p1));
				num = m_parentRectTransform.InverseTransformPoint(rectTransform.TransformPoint(new Vector2(0f, rectTransform.rect.yMax))).y;
			}
			float num2 = num - p1.y - m_rectTransform.sizeDelta.y;
			if (num2 < 0f)
			{
				p1.y += num2;
			}
			p1.y += m_rectTransform.rect.height / 2f;
			p1.x -= m_rectTransform.rect.width / 2f;
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectTransform);
			m_rectTransform.anchoredPosition = p1;
		}
	}

	public void ShowSkillDesc(int p1, int p2, int p3, int p4, GameObject p5, ISkill p6 = null)
	{
		m_skillId = p1;
		m_charId = p2;
		m_outParent = p5;
		m_skinId = p3;
		m_star = p4;
		m_mainSkillDescCtrl.ShowSkillDesc(p1, p6);
		m_mainSkillDescCtrl.SetActiveSafely(p2: true);
		m_bufDescCtrl.SetActiveSafely(p2: false);
		ShowOrHidePanel(p1: true);
		gameObject.SetActiveSafely(p2: true);
		ShowEquipOrRemoveBtn(p1: false, p2: false);
		UpdateCharInfo();
		UpdateDetailPos();
	}

	public void ShowEquipBtnGroup(bool p1)
	{
		ShowEquipOrRemoveBtn(!p1, p1);
	}

	public void ShowNotLearnedGroup(bool p1)
	{
		m_notLearnedGo.SetActiveSafely(!p1);
	}

	public void DisablePointClose(bool p1)
	{
		m_postDescCtrl.ShowReturnBgImage(!p1);
	}

	private void UpdateCharInfo()
	{
		m_charIcon.sprite = AssetUtility.GetSprite(UIUtility.GetPlayerHeadIconImageName(m_charId, m_skinId));
		ActorSignCareerCtrl.SetInfo(m_charId, m_propertyDummy.transform);
		int num = ReinforceHelper._0024TVb(m_charId, m_skillId);
		num = ((m_star > num) ? m_star : num);
		m_star5.SetActiveSafely(num > 4);
		m_star6.SetActiveSafely(num > 5);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_charId);
		m_nameText.SetTextSafely(configDataCharacterInfo.Name);
		m_actorSign.sprite = AssetUtility.GetSprite(ReinforceHelper._0024vVb(configDataCharacterInfo.ActorSign, 2));
	}

	private void ShowEquipOrRemoveBtn(bool p1, bool p2)
	{
		m_equipBtn.SetActiveSafely(p1);
		m_removeBtn.SetActiveSafely(p2);
	}

	private void OnEventMainLinkCb(string p1)
	{
		if (int.TryParse(p1, out var _))
		{
			m_bufDescCtrl.SetActiveSafely(p2: false);
			UpdateDetailPos();
		}
	}

	private void OnEventBufLinkCb(string p1)
	{
		if (int.TryParse(p1, out var result))
		{
			m_bufDescCtrl.ShowView(result);
			UpdateDetailPos();
		}
	}

	private void UpdateDetailPos()
	{
		if (m_bufDescCtrl.gameObject.activeSelf && m_skillDescPanelLeft.activeSelf)
		{
			AdjustLinkPanelPos(m_bufDescCtrl.gameObject);
		}
		if (m_posAdjustComp != null)
		{
			m_posAdjustComp.AdjustPositionByCamera(m_detail.gameObject);
		}
	}

	private void AdjustLinkPanelPos(GameObject p1)
	{
		Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
		Transform transform = m_skillDescPanelLeft.transform;
		Vector3 vector = uiSceneGroup1Camera.WorldToScreenPoint(transform.position);
		float num = (float)uiSceneGroup1Camera.pixelWidth / 2f;
		RectTransform rectTransform = p1.transform as RectTransform;
		float num2 = Mathf.Abs(rectTransform.anchoredPosition.x);
		if (vector.x - 3f > num)
		{
			Vector2 anchoredPosition = rectTransform.anchoredPosition;
			anchoredPosition.x = 0f - num2;
			rectTransform.anchoredPosition = anchoredPosition;
		}
		else
		{
			Vector2 anchoredPosition2 = rectTransform.anchoredPosition;
			anchoredPosition2.x = num2;
			rectTransform.anchoredPosition = anchoredPosition2;
		}
	}

	public void ShowOrHidePanel(bool p1, Action p2 = null, bool p3 = false)
	{
		m_mainState.SetToUIStateExtra(p1 ? "show" : "close", p3, p3: false, (bool flag) =>
		{
			if (flag)
			{
				p2?.Invoke();
				gameObject.SetActiveSafely(p1);
			}
		});
	}

	private void OnEquipBtnCb()
	{
		if (EventOnEquipOrRemoveSkill != null)
		{
			EventOnEquipOrRemoveSkill(obj: true);
		}
	}

	private void OnRemoveBtnCb()
	{
		if (EventOnEquipOrRemoveSkill != null)
		{
			EventOnEquipOrRemoveSkill(obj: false);
		}
	}

	private void OnPointDescCloseClick()
	{
		if (m_bufDescCtrl.gameObject.activeSelf)
		{
			m_bufDescCtrl.SetActiveSafely(p2: false);
			return;
		}
		if (EventOnClose != null)
		{
			EventOnClose();
		}
		ShowOrHidePanel(p1: false);
	}
}
