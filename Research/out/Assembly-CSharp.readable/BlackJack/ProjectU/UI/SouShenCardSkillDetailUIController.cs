using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenCardSkillDetailUIController : UIControllerBase
{
	private Vector3 m_bindPos;

	private int m_skillId;

	private SkillTypeEnum m_skillType;

	private bool m_showCost;

	private SouShenSkillDescInternalUIControllder m_mainSkillDescCtrl;

	private SouShenSkillDescInternalUIControllder m_rightSkillDescCtrl;

	private BufDescInternalUIController m_bufDescCtrl;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detail;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_quitBtn;

	[AutoBind("./Detail/SkillDescPanelLeft", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillDescPanelLeft;

	[AutoBind("./Detail/SkillDescPanelRight", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillDescPanelRight;

	[AutoBind("./Detail/BuffDescPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buffDescPanel;

	[AutoBind("./Detail/SkillDescPanelLeft/SkillNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/SkillDescPanelLeft/CostGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_costGroup;

	[AutoBind("./Detail/SkillDescPanelLeft/InfoGroup/Type/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_typeText;

	[AutoBind("./Detail/SkillDescPanelLeft/InfoGroup/ClamDown/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cdText;

	[AutoBind("./Detail/SkillDescPanelLeft/InfoGroup/Range/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillSelectRangeText;

	[AutoBind("./Detail/SkillDescPanelLeft/InfoGroup/Scope/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillRangeText;

	[AutoBind("./Detail/SkillDescPanelLeft/DescScrollView/Viewport/DescGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_skillDesc;

	[AutoBind("./Detail/SkillDescPanelLeft/ButtonGroup/CarryButton", AutoBindAttribute.InitState.Inactive, false)]
	protected ButtonEx m_equiptBtn;

	[AutoBind("./Detail/SkillDescPanelLeft/ButtonGroup/RemoveButton", AutoBindAttribute.InitState.Inactive, false)]
	protected ButtonEx m_removeBtn;

	[AutoBind("./Detail/SkillDescPanelLeft/ButtonGroup/Learned", AutoBindAttribute.InitState.Inactive, false)]
	protected GameObject m_learned;

	[AutoBind("./Detail/SkillDescPanelLeft/ButtonGroup/LearnCondition", AutoBindAttribute.InitState.Inactive, false)]
	protected GameObject m_learnCondition;

	[AutoBind("./Detail/SkillDescPanelLeft/ButtonGroup/LearnGroup", AutoBindAttribute.InitState.Inactive, false)]
	protected GameObject m_learnGroup;

	[AutoBind("./Detail/SkillDescPanelLeft/ButtonGroup/LearnCondition/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_learnConditionText;

	[AutoBind("./Detail/SkillDescPanelLeft/ButtonGroup/LearnGroup/EnergyGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_learnEnengyText;

	[AutoBind("./Detail/SkillDescPanelLeft/ButtonGroup/LearnGroup/LearnButton", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_learnBtn;

	[AutoBind("./Detail/SkillDescPanelRight/ButtonGroup/CarryButton", AutoBindAttribute.InitState.Inactive, false)]
	private Button m_carry2Button;

	[AutoBind("./Detail/SkillDescPanelRight/ButtonGroup/RemoveButton", AutoBindAttribute.InitState.Inactive, false)]
	private Button m_remove2Button;

	[AutoBind("./Detail/SkillDescPanelRight/ButtonGroup/Learned", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_learned2;

	public event Action EventOnClose;

	public event Action EventOnEquiptOrRemoveSkill;

	public event Action EventOnLearnSkill;

	public void ShowSkillDesc(int p1, SkillTypeEnum p2, bool p3 = true)
	{
		m_showCost = p3;
		m_skillId = p1;
		m_skillType = p2;
		m_mainSkillDescCtrl.ShowSkillDesc(p1, p2, m_showCost);
		m_mainSkillDescCtrl.SetActiveSafely(p2: true);
		m_rightSkillDescCtrl.SetActiveSafely(p2: false);
		m_bufDescCtrl.SetActiveSafely(p2: false);
		ShowOrHidePanel(p1: true);
		gameObject.SetActiveSafely(p2: true);
		ShowEquiptOrRemobeBtn(p1: false, p2: false);
		InitLearnGroup();
		m_quitBtn.enabled = false;
		UpdateDetailPos();
	}

	public void ShowSingleBufDesc(int p1)
	{
		ShowOrHidePanel(p1: true);
		m_mainSkillDescCtrl.SetActiveSafely(p2: false);
		m_rightSkillDescCtrl.SetActiveSafely(p2: false);
		m_bufDescCtrl.ShowView(p1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		PointDescComponent pointDescComponent = GameObjectUtility.AddControllerToGameObject<PointDescComponent>(gameObject);
		pointDescComponent.SetGameObject(gameObject, p2: true, null, m_detail);
		pointDescComponent.EventOnClose += () =>
		{
			if (EventOnClose != null)
			{
				EventOnClose();
			}
			ShowOrHidePanel(p1: false);
		};
		m_equiptBtn.onClick.AddListener(OnEquiptBtnCb);
		m_removeBtn.onClick.AddListener(OnRemoveBtnCb);
		m_learnBtn.onClick.AddListener(OnLearnCb);
		m_mainSkillDescCtrl = GameObjectUtility.AddControllerToGameObject<SouShenSkillDescInternalUIControllder>(m_skillDescPanelLeft);
		m_mainSkillDescCtrl.EventOnLinkCb = OnEventMainLinkCb;
		m_mainSkillDescCtrl.EventOnBufLinkCb = OnEventBufLinkCb;
		m_rightSkillDescCtrl = GameObjectUtility.AddControllerToGameObject<SouShenSkillDescInternalUIControllder>(m_skillDescPanelRight);
		m_bufDescCtrl = GameObjectUtility.AddControllerToGameObject<BufDescInternalUIController>(m_buffDescPanel);
		m_bufDescCtrl.SetActiveSafely(p2: false);
		m_carry2Button.SetActiveSafely(p2: false);
		m_bindPos = m_detail.transform.position;
	}

	public void SetNeedExcuteEvent(bool p1)
	{
		gameObject.GetComponent<PointDescComponent>().IsNeedExcuteEvent = p1;
	}

	public void ShowEquiptBtnGroup(bool p1)
	{
		ShowEquiptOrRemobeBtn(!p1, p1);
	}

	private void ShowEquiptOrRemobeBtn(bool p1, bool p2)
	{
		m_equiptBtn.SetActiveSafely(p1);
		m_removeBtn.SetActiveSafely(p2);
	}

	private void ShowLearnGroup(SkillStatus p1, int p2, string p3)
	{
		InitLearnGroup();
		switch (p1)
		{
		case SkillStatus.Learned:
			m_learned.SetActiveSafely(p2: true);
			break;
		case SkillStatus.Unlocked:
			m_learnGroup.SetActiveSafely(p2: true);
			m_learnEnengyText.text = p2.ToString();
			break;
		case SkillStatus.Locked:
			m_learnCondition.SetActiveSafely(p2: true);
			m_learnConditionText.text = p3;
			break;
		}
	}

	private void InitLearnGroup()
	{
		m_learnGroup.SetActiveSafely(p2: false);
		m_learned.SetActiveSafely(p2: false);
		m_learnCondition.SetActiveSafely(p2: false);
	}

	private void OnEventMainLinkCb(string p1)
	{
		if (int.TryParse(p1, out var result))
		{
			m_rightSkillDescCtrl.ShowSkillDesc(result, SkillTypeEnum.PositiveSkill, m_showCost);
			m_bufDescCtrl.SetActiveSafely(p2: false);
			UpdateDetailPos();
		}
	}

	private void OnEventBufLinkCb(string p1)
	{
		if (int.TryParse(p1, out var result))
		{
			m_rightSkillDescCtrl.SetActiveSafely(p2: false);
			m_bufDescCtrl.ShowView(result);
			UpdateDetailPos();
		}
	}

	private void UpdateDetailPos()
	{
		if (m_rightSkillDescCtrl.gameObject.activeSelf)
		{
			AdjustPosWhenActive(m_rightSkillDescCtrl.gameObject);
		}
		else if (m_bufDescCtrl.gameObject.activeSelf)
		{
			if (m_skillDescPanelLeft.activeSelf)
			{
				AdjustPosWhenActive(m_bufDescCtrl.gameObject);
			}
			else
			{
				m_detail.transform.localPosition = Vector3.zero;
			}
		}
		else
		{
			m_detail.transform.localPosition = Vector3.zero;
		}
	}

	private void AdjustPosWhenActive(GameObject p1)
	{
		Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
		RectTransform rectTransform = CommonUITask.Instance.m_mainCtrl.transform as RectTransform;
		Vector2 vector = UIUtility.WorldToLocalPosition(m_detail.transform.position, uiSceneGroup1Camera, rectTransform, uiSceneGroup1Camera);
		_ = m_detail.transform;
		RectTransform rectTransform2 = p1.transform as RectTransform;
		if (!(rectTransform2 == null) && (double)(Math.Abs(vector.x) + rectTransform2.rect.width) > (double)rectTransform.rect.width * 0.5)
		{
			int num = (int)((double)rectTransform.rect.width * 0.5 - (double)rectTransform2.rect.width) + 60;
			m_detail.transform.localPosition = new Vector3((vector.x > 0f) ? (-num) : num, 0f, 0f);
		}
	}

	private void ShowOrHidePanel(bool p1)
	{
		gameObject.SetActiveSafely(p1);
	}

	private void OnEquiptBtnCb()
	{
		if (EventOnEquiptOrRemoveSkill != null)
		{
			EventOnEquiptOrRemoveSkill();
		}
	}

	private void OnRemoveBtnCb()
	{
		if (EventOnEquiptOrRemoveSkill != null)
		{
			EventOnEquiptOrRemoveSkill();
		}
	}

	private void OnLearnCb()
	{
		if (EventOnLearnSkill != null)
		{
			EventOnLearnSkill();
		}
	}
}
