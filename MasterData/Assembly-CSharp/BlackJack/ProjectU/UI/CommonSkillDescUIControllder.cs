using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CommonSkillDescUIControllder : UIControllerBase
{
	private Vector3 m_bindPos;

	private int m_skillId;

	private SkillTypeEnum m_skillType;

	private GameObject m_outParent;

	private SkillDescInternalUIControllder m_mainSkillDescCtrl;

	private SkillDescInternalUIControllder m_rightSkillDescCtrl;

	private BufDescInternalUIController m_bufDescCtrl;

	private PopWindowPositionAdjustComponent m_posAdjustComp;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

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

	public void AdjustPosition()
	{
		if (m_posAdjustComp == null)
		{
			m_posAdjustComp = m_detail.GetOrAddComponent<PopWindowPositionAdjustComponent>();
			m_posAdjustComp.Init(new Vector2(0.5f, 0.5f));
		}
		m_posAdjustComp.AdjustPositionByCamera(m_detail.gameObject);
		m_quitBtn.transform.position = m_detail.transform.position;
	}

	public void ShowSkillDesc(int _1, SkillTypeEnum _1, bool _1 = true, bool _1 = false)
	{
		m_skillId = _1;
		m_skillType = _1;
		m_mainSkillDescCtrl.ShowSkillDesc(_1, _1, _1);
		m_mainSkillDescCtrl.SetActiveSafely(_1: true);
		m_rightSkillDescCtrl.SetActiveSafely(_1: false);
		m_bufDescCtrl.SetActiveSafely(_1: false);
		ShowOrHidePanel(true);
		gameObject.SetActiveSafely(_1: true);
		ShowEquiptOrRemobeBtn(false, false);
		InitLearnGroup();
		m_quitBtn.enabled = false;
		UpdateDetailPos(_1);
	}

	public static void ShowSkillDescByInfoTool(SkillUIInfo _1, GameObject _1, Text _1, Text _1, Image _1 = null, GameObject _1 = null)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1 != null)
		{
			UIUtility.SetGameObjectChildrenActive(_1, _1.m_skillCost);
		}
		if (_1 != null)
		{
			_1.text = _1.m_name;
		}
		if (_1 != null)
		{
			if (_1 is UnderscoreLinkText)
			{
				string desc = _1.m_desc;
				((UnderscoreLinkText)_1).SetContentText(desc);
			}
			else
			{
				_1.text = UnderscoreLinkText.ReplaceLink(_1.m_desc);
			}
		}
		if (_1 != null)
		{
			_1.sprite = AssetUtility.GetSprite(_1.m_icon);
		}
		if (_1 != null)
		{
			_1.SetActiveSafely(_1.m_skillCost != 0);
		}
	}

	public static void ShowSkillDescByInfoTool(SkillUIInfo _1, Text _1, Text _1, Text _1, Text _1)
	{
		if (_1 != null)
		{
			if (_1 != null)
			{
				_1.text = _1.m_cdValue;
			}
			if (_1 != null)
			{
				_1.text = _1.m_typeValue;
			}
			if (_1 != null)
			{
				_1.text = _1.m_rangeValue;
			}
			if (_1 != null)
			{
				_1.text = _1.m_selectRangleValue;
			}
		}
	}

	public void ShowSingleBufDesc(int _1, GameObject _1 = null)
	{
		ShowOrHidePanel(true);
		m_outParent = _1;
		m_mainSkillDescCtrl.SetActiveSafely(_1: false);
		m_rightSkillDescCtrl.SetActiveSafely(_1: false);
		m_bufDescCtrl.ShowView(_1);
		if (m_outParent != null)
		{
			AdjustPosWhenActive(m_bufDescCtrl.gameObject, m_outParent.transform as RectTransform);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		PointDescComponent pointDescComponent = GameObjectUtility.AddControllerToGameObject<PointDescComponent>(gameObject);
		pointDescComponent.SetGameObject(gameObject, _1: true, null, m_detail);
		pointDescComponent.EventOnClose += () =>
		{
			if (EventOnClose != null)
			{
				EventOnClose();
			}
			ShowOrHidePanel(false);
		};
		m_equiptBtn.onClick.AddListener(OnEquiptBtnCb);
		m_removeBtn.onClick.AddListener(OnRemoveBtnCb);
		m_learnBtn.onClick.AddListener(OnLearnCb);
		m_mainSkillDescCtrl = GameObjectUtility.AddControllerToGameObject<SkillDescInternalUIControllder>(m_skillDescPanelLeft);
		m_mainSkillDescCtrl.EventOnLinkCb = OnEventMainLinkCb;
		m_mainSkillDescCtrl.EventOnBufLinkCb = OnEventBufLinkCb;
		m_rightSkillDescCtrl = GameObjectUtility.AddControllerToGameObject<SkillDescInternalUIControllder>(m_skillDescPanelRight);
		m_bufDescCtrl = GameObjectUtility.AddControllerToGameObject<BufDescInternalUIController>(m_buffDescPanel);
		m_bufDescCtrl.SetActiveSafely(_1: false);
		m_carry2Button.SetActiveSafely(_1: false);
		m_bindPos = m_detail.transform.position;
	}

	public void SetNeedExcuteEvent(bool _1)
	{
		gameObject.GetComponent<PointDescComponent>().IsNeedExcuteEvent = _1;
	}

	private void OnQuitBtnCb()
	{
	}

	public void ShowEquiptBtnGroup(bool _1)
	{
		ShowEquiptOrRemobeBtn(!_1, _1);
	}

	private void ShowEquiptOrRemobeBtn(bool _1, bool _1)
	{
		m_equiptBtn.SetActiveSafely(_1);
		m_removeBtn.SetActiveSafely(_1);
	}

	private void ShowLearnGroup(SkillStatus _1, int _1, string _1)
	{
		InitLearnGroup();
		switch (_1)
		{
		case SkillStatus.Learned:
			m_learned.SetActiveSafely(_1: true);
			break;
		case SkillStatus.Unlocked:
			m_learnGroup.SetActiveSafely(_1: true);
			m_learnEnengyText.text = _1.ToString();
			break;
		case SkillStatus.Locked:
			m_learnCondition.SetActiveSafely(_1: true);
			m_learnConditionText.text = _1;
			break;
		}
	}

	private void InitLearnGroup()
	{
		m_learnGroup.SetActiveSafely(_1: false);
		m_learned.SetActiveSafely(_1: false);
		m_learnCondition.SetActiveSafely(_1: false);
	}

	private void OnEventMainLinkCb(string _1)
	{
		if (int.TryParse(_1, out var result))
		{
			m_rightSkillDescCtrl.ShowSkillDesc(result, SkillTypeEnum.PositiveSkill);
			m_bufDescCtrl.SetActiveSafely(_1: false);
			UpdateDetailPos();
		}
	}

	private void OnEventBufLinkCb(string _1)
	{
		if (int.TryParse(_1, out var result))
		{
			m_rightSkillDescCtrl.SetActiveSafely(_1: false);
			m_bufDescCtrl.ShowView(result);
			UpdateDetailPos();
		}
	}

	private void UpdateDetailPos(bool _1 = true)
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
		else if (_1)
		{
			m_detail.transform.localPosition = Vector3.zero;
		}
		if (m_posAdjustComp != null)
		{
			m_posAdjustComp.AdjustPositionByCamera(m_detail.gameObject);
		}
	}

	private void AdjustPosWhenActive(GameObject _1, RectTransform _1 = null)
	{
		Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
		RectTransform rectTransform = _1 ?? (CommonUITask.Instance.m_mainCtrl.transform as RectTransform);
		Vector2 vector = UIUtility.WorldToLocalPosition(m_detail.transform.position, uiSceneGroup1Camera, rectTransform, uiSceneGroup1Camera);
		_ = m_detail.transform;
		RectTransform rectTransform2 = _1.transform as RectTransform;
		if (!(rectTransform2 == null) && (double)(Math.Abs(vector.x) + rectTransform2.rect.width) > (double)rectTransform.rect.width * 0.5)
		{
			int num = (int)((double)rectTransform.rect.width * 0.5 - (double)rectTransform2.rect.width) + 60;
			m_detail.transform.localPosition = new Vector3((vector.x > 0f) ? (-num) : num, 0f, 0f);
		}
	}

	public void ShowOrHidePanel(bool _1, Action _1 = null)
	{
		m_mainState.SetToUIStateExtra(_1 ? "Show" : "Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag)
			{
				_1?.Invoke();
				gameObject.SetActiveSafely(_1);
			}
		});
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
