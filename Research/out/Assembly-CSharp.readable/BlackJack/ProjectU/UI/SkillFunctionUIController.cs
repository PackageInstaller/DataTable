using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SkillFunctionUIController : UIControllerBase
{
	private enum SkillState
	{
		Normal,
		Reinforce
	}

	private bool m_isGiant;

	private BattleActorInfo m_actorInfo;

	private int m_parentSkillId;

	private RectTransform m_parentTransform;

	private Camera m_canvasCamera;

	private SkillState m_skillState;

	private readonly Dictionary<int, SkillUIController> m_skills = new Dictionary<int, SkillUIController>();

	private BattleSkillDescItemUIController m_skillDetailUIController;

	private CommonReinforceSkillDescUIController m_reinforceSkillDetailUICtrl;

	public BattleSkillDescItemUIController m_linkSKillDetailUI;

	public BuffDescItemUIController m_linkBuffDetailUI;

	public bool m_isLinkSkillOpen;

	public bool m_isLinkBuffOpen;

	private bool m_reinforceSkillOpen;

	private SkillReinforceUICtrl m_reinforceCtrl;

	private const int TempSkillIndex = 101;

	[AutoBind("./ConfirmButtonRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_confirmButtonRoot;

	[AutoBind("./ConfirmButtonRoot/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_skillConfirmButton;

	[AutoBind("./ConfirmButtonRoot/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_skillCancelButton;

	[AutoBind("./SecCancelButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_selectTargetCancelButton;

	[AutoBind("./SkillRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_skillUIController;

	[AutoBind("./SkillRoot/SkipButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_skipButton;

	[AutoBind("./SkillRoot/ReturnButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_returnButton;

	[AutoBind("./SkillRoot/SkillGroup/SkillGroup_1", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_skillGroup1;

	[AutoBind("./SkillRoot/SkillGroup/SkillGroup_2", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_skillGroup2;

	[AutoBind("./SkillRoot/SkillGroup/SkillGroup_3", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_skillGroup3;

	[AutoBind("./SkillRoot/SkillGroup/SkillGroup_4", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_skillGroup4;

	[AutoBind("./SkillRoot/SkillGroup/SkillGroup_5", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_skillGroup5;

	[AutoBind("./SkillRoot/SkillGroup/SkillGroup_6", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_skillGroup6;

	[AutoBind("./SkillRoot/NewSkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_tempGroupParent;

	[AutoBind("./SkillRoot/NewSkillGroup/SkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_tempGroup;

	[AutoBind("./SkillRoot/NewSkillGroup/NumberGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_tempSkillNumberGroup;

	[AutoBind("./SkillRoot/NewSkillGroup/NumberGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_tempSkillUseCntTxt;

	[AutoBind("./SkillRoot/HouyuanGroup", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_reinforceGroup;

	[AutoBind("./SkillRoot/SkillState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_skillStateCtrl;

	[AutoBind("./SkillDetailRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_skillDetailRoot;

	[AutoBind("./SkillDetailRoot/MainRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_skillDetailMainRoot;

	[AutoBind("./SkillDetailRoot/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_skillTipBgBtn;

	[AutoBind("./SkillDetailRoot/MainRoot/SkillDetailRoot1/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_skillLinkTipBgBtn;

	[AutoBind("./SkillDetailRoot/MainRoot/BuffDetailRoot/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_buffLinkTipBgBtn;

	[AutoBind("./SkillDetailRoot/MainRoot/SkillDetailRoot1/MainRoot", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_linkSkillDetailObj;

	[AutoBind("./SkillDetailRoot/MainRoot/BuffDetailRoot", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_linkBuffDetailObj;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_skillConfirmButton", OnClickComfirmButton);
		SetButtonClickListener("m_skillCancelButton", OnClickCancelButton);
		SetButtonClickListener("m_selectTargetCancelButton", OnClickSecCancelButton);
		SetButtonClickListener("m_skipButton", OnClickSkipButton);
		SetButtonClickListener("m_returnButton", OnClickReturnButton);
		m_parentTransform = transform.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
		m_canvasCamera = transform.GetComponentInParent<Camera>();
		m_skillDetailMainRoot.SetActiveSafely(p2: true);
		PrefabControllerCreater.CreateAllControllers(m_skillDetailMainRoot);
		m_skillDetailUIController = m_skillDetailMainRoot.GetComponent<BattleSkillDescItemUIController>();
		m_skillDetailUIController.ActionOnContentClick = OnSkillLinkTextClick;
		ImmediateHideAllButtonComponent();
		SetButtonClickListener("m_skillTipBgBtn", OnSKillTipBgBtnClick);
		m_skillLinkTipBgBtn.SetActiveSafely(p2: false);
		m_buffLinkTipBgBtn.SetActiveSafely(p2: false);
		m_linkSKillDetailUI = GameObjectUtility.AddControllerToGameObject<BattleSkillDescItemUIController>(m_linkSkillDetailObj);
		m_linkBuffDetailUI = GameObjectUtility.AddControllerToGameObject<BuffDescItemUIController>(m_linkBuffDetailObj);
		if (ReinforceHelper._0024sVb())
		{
			BindResContainer();
			m_reinforceGroup.SetActiveSafely(p2: true);
			m_reinforceCtrl = m_reinforceGroup.AddPrefabController<SkillReinforceUICtrl>();
			m_reinforceCtrl.SetButtonClickListener("m_clickBtn", OnReinforceClick);
			GameObject p = GameObjectInstanteUtil.Instantiate(GetAssetInContainer<GameObject>("YuanXiPanelPrefab"), m_skillDetailRoot);
			m_reinforceSkillDetailUICtrl = p.AddPrefabController<CommonReinforceSkillDescUIController>();
		}
	}

	public override void Clear()
	{
		base.Clear();
		foreach (KeyValuePair<int, SkillUIController> skill in m_skills)
		{
			skill.Value.Clear();
		}
		m_skills.Clear();
	}

	public void ShowOrHideSkillButtonInfo(bool p1, BattleActorInfo p2, int p3 = 0, bool p4 = false)
	{
		m_skillDetailUIController.Close();
		if (m_reinforceSkillDetailUICtrl != null)
		{
			m_reinforceSkillDetailUICtrl.ShowOrHidePanel(p1: false, null, p3: true);
		}
		m_confirmButtonRoot.SetActiveSafely(p2: false);
		m_selectTargetCancelButton.SetActiveSafely(p2: false);
		if (p2 == null || !p1)
		{
			m_skillUIController.SetActiveSafely(p2: false);
			m_actorInfo = null;
		}
		else if (p2 != m_actorInfo || p3 != m_parentSkillId || p4)
		{
			m_skipButton.SetActiveSafely(p3 == 0);
			m_returnButton.SetActiveSafely(p3 != 0);
			m_skillUIController.SetToUIStateExtra("Show", p4);
			m_actorInfo = p2;
			m_parentSkillId = p3;
			UpdateSkillInfo(m_actorInfo, m_parentSkillId);
		}
	}

	public void ShowExtraSkillButtonInfo(BattleActorInfo p1)
	{
		m_skillDetailUIController.Close();
		if (m_reinforceSkillDetailUICtrl != null)
		{
			m_reinforceSkillDetailUICtrl.ShowOrHidePanel(p1: false, null, p3: true);
		}
		m_confirmButtonRoot.SetActiveSafely(p2: false);
		m_selectTargetCancelButton.SetActiveSafely(p2: false);
		if (p1 == null)
		{
			m_skillUIController.SetActiveSafely(p2: false);
			m_actorInfo = null;
		}
		else if (p1 != m_actorInfo)
		{
			m_skipButton.SetActiveSafely(p2: true);
			m_returnButton.SetActiveSafely(p2: false);
			m_skillUIController.SetToUIStateExtra("Show");
			m_actorInfo = p1;
			m_parentSkillId = 0;
			UpdateExtraSkillInfo(m_actorInfo);
		}
	}

	public void ShowOrHideActorStandbyButton(BattleActorInfo p1, bool p2)
	{
		ImmediateHideAllButtonComponent();
		if (!p2 || p1 == null)
		{
			m_actorInfo = null;
			return;
		}
		m_parentSkillId = 0;
		m_skipButton.SetActiveSafely(p2: true);
		m_returnButton.SetActiveSafely(p2: false);
		m_skillUIController.SetActiveSafely(p2: true);
		bool p3 = m_actorInfo != null && m_actorInfo.ActorId != p1.ActorId;
		m_skillUIController.SetToUIStateExtra("Show", p2: false, p3);
		m_actorInfo = p1;
		foreach (KeyValuePair<int, SkillUIController> skill in m_skills)
		{
			if (skill.Value != null)
			{
				skill.Value.Clean();
			}
		}
		m_skillDetailUIController.Close();
		UpdateReinforceUI(p1: true, p2: false);
		if (m_reinforceSkillDetailUICtrl != null)
		{
			m_reinforceSkillDetailUICtrl.ShowOrHidePanel(p1: false, null, p3: true);
		}
	}

	public void EnableOrDisableSkillButtons(bool p1)
	{
		m_skipButton.enabled = p1;
		foreach (KeyValuePair<int, SkillUIController> skill in m_skills)
		{
			if (skill.Value != null)
			{
				skill.Value.ButtonInteration = p1;
			}
		}
	}

	public void ShowOrHideConfirmAndCancelButton(bool p1)
	{
		m_actorInfo = null;
		ImmediateHideAllButtonComponent();
		m_confirmButtonRoot.gameObject.SetActive(p1);
	}

	public void ShowOrHideSelectTargetCancelButton(bool p1)
	{
		m_actorInfo = null;
		ImmediateHideAllButtonComponent();
		m_selectTargetCancelButton.gameObject.SetActive(p1);
	}

	public void HideAllButton()
	{
		m_actorInfo = null;
		ImmediateHideAllButtonComponent();
	}

	public void OnSkillLongPressBegin(SkillWrap p1, bool p2, Vector2 p3)
	{
		if (p1.ReinforceItem != null && m_reinforceSkillDetailUICtrl != null)
		{
			m_skillDetailMainRoot.SetActiveSafely(p2: false);
			m_skillDetailRoot.SetActiveSafely(p2: true);
			m_reinforceSkillOpen = true;
			m_reinforceSkillDetailUICtrl.ShowSkillDesc(p1.SkillId, p1.ReinforceItem.m_charId, p1.ReinforceItem.m_skinId, p1.ReinforceItem.m_star, null, p1.Skill);
			m_reinforceSkillDetailUICtrl.AdjustPosByParent(p3);
			return;
		}
		m_reinforceSkillOpen = false;
		if (!(m_skillDetailUIController == null))
		{
			m_skillDetailRoot.SetActiveSafely(p2: true);
			m_skillDetailUIController.UpdateSkillInfo(p1.SkillType, p1.SkillId, p1.Skill, p2, p3);
			m_isGiant = p2;
		}
	}

	private void UpdateSkillInfo(BattleActorInfo p1, int p2)
	{
		foreach (KeyValuePair<int, SkillUIController> skill in m_skills)
		{
			if (skill.Value != null)
			{
				skill.Value.Clean();
			}
		}
		m_tempGroupParent.SetActiveSafely(p2: false);
		m_skillState = SkillState.Normal;
		int num = 0;
		if (p2 != 0 && p1._0024fub(p2))
		{
			UpdateReinforceUI(p1: true, p2: false);
			SkillWrap skillWrap = p1.PositiveSkills.Find((SkillWrap skillWrap2) => skillWrap2.SkillId == p2);
			if (skillWrap == null)
			{
				return;
			}
			{
				foreach (SkillWrap childSkill in skillWrap.ChildSkillList)
				{
					if (num >= 3)
					{
						break;
					}
					ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(childSkill.SkillId);
					if (configDataSkillInfo != null && configDataSkillInfo.IsDisplayOnUI)
					{
						InitSkillUIController(childSkill, num++);
					}
				}
				return;
			}
		}
		foreach (SkillWrap positiveSkill in p1.PositiveSkills)
		{
			if (num >= 3)
			{
				break;
			}
			if (p1.NormalSkillId != positiveSkill.SkillId)
			{
				ConfigDataSkillInfo configDataSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataSkillInfo(positiveSkill.SkillId);
				if (configDataSkillInfo2 != null && configDataSkillInfo2.IsDisplayOnUI)
				{
					InitSkillUIController(positiveSkill, num++);
				}
			}
		}
		foreach (SkillWrap passiveSkill in p1.PassiveSkills)
		{
			if (num >= 3)
			{
				break;
			}
			InitSkillUIController(passiveSkill, num++, p3: true, p4: false);
		}
		if (p1.TempSkillWrap != null && ((p1.TempSkillWrap.SkillType == SkillTypeEnum.PositiveSkill && p1.m_tempSkillUseCnt != 0) || p1.TempSkillWrap.SkillType == SkillTypeEnum.PassiveSkill))
		{
			InitSkillUIController(p1.TempSkillWrap, 101, p3: true, p4: false);
			m_tempGroupParent.SetActiveSafely(p2: true);
			m_tempSkillUseCntTxt.text = p1.m_tempSkillUseCnt.ToString();
			m_tempSkillNumberGroup.SetActiveSafely(p1.m_tempSkillUseCnt > 0);
		}
		if (ReinforceHelper._0024sVb())
		{
			List<SkillWrap> list = Singleton<BattleManager>.Instance.ReinforceSkills(BattleStaticVar.ActiveTeamControllerId);
			num = ((num < 3) ? 3 : num);
			if (list != null)
			{
				foreach (SkillWrap item in list)
				{
					InitSkillUIController(item, num++, p3: false);
				}
			}
		}
		UpdateReinforceUI(p1: true, p2: true);
	}

	private void UpdateExtraSkillInfo(BattleActorInfo p1)
	{
		m_skillState = SkillState.Normal;
		UpdateReinforceUI(p1: true, p2: false);
		foreach (KeyValuePair<int, SkillUIController> skill in m_skills)
		{
			if (skill.Value != null)
			{
				skill.Value.Clean();
			}
		}
		int num = 0;
		foreach (int item in p1.BattleActor._0024EGC())
		{
			if (num >= 3)
			{
				break;
			}
			if (p1.NormalSkillId != item)
			{
				ActorSkillBase actorSkillBase = p1.BattleActor._0024SIC(item);
				if (actorSkillBase != null)
				{
					SkillWrap p2 = new SkillWrap(item, actorSkillBase);
					InitSkillUIController(p2, num++, p3: true, p4: false);
				}
			}
		}
	}

	private void OnClickSkillButton(SkillWrap p1)
	{
		if (p1.SkillType == SkillTypeEnum.PassiveSkill)
		{
			OnSkillLongPressBeginCallBack(p1);
		}
		else
		{
			Singleton<EventManager>.Instance._0024cOb(EventID.SkillFunctionUISkillButtonClick, p1.SkillId, p1.SkillType);
		}
	}

	private void OnSkillLongPressBeginCallBack(SkillWrap p1)
	{
		if (!(m_skillDetailUIController == null) && RectTransformUtility.ScreenPointToLocalPointInRectangle(m_parentTransform, Input.mousePosition, m_canvasCamera, out var localPoint))
		{
			OnSkillLongPressBegin(p1, m_actorInfo.CharacterInfo.IsGiantism, localPoint);
		}
	}

	private void OnClickComfirmButton(UIControllerBase p1 = null)
	{
		Singleton<EventManager>.Instance._0024bOb(EventID.SkillFunctionUISkillConfirmButtonClick);
	}

	private void OnClickCancelButton(UIControllerBase p1 = null)
	{
		Singleton<EventManager>.Instance._0024bOb(EventID.SkillFunctionUISkillCancleButtonClick);
	}

	private void OnClickSecCancelButton(UIControllerBase p1 = null)
	{
		Singleton<EventManager>.Instance._0024bOb(EventID.SkillFunctionUISkillPreCancelButtonClick);
	}

	private void OnClickSkipButton(UIControllerBase p1 = null)
	{
		Singleton<EventManager>.Instance._0024bOb(EventID.SkillFunctionUISkipButtonClick);
	}

	private void OnClickReturnButton(UIControllerBase p1 = null)
	{
		Singleton<EventManager>.Instance._0024bOb(EventID.SkillFunctionUIReturnButtonClick);
	}

	private void OnSKillTipBgBtnClick(UIControllerBase p1)
	{
		if (m_reinforceSkillOpen)
		{
			m_reinforceSkillOpen = false;
			m_reinforceSkillDetailUICtrl.ShowOrHidePanel(p1: false);
			m_skillDetailRoot.SetActiveSafely(p2: false);
		}
		else if (m_isLinkSkillOpen)
		{
			m_isLinkSkillOpen = false;
			m_linkSKillDetailUI.Close();
		}
		else if (m_isLinkBuffOpen)
		{
			m_isLinkBuffOpen = false;
			m_linkBuffDetailUI.Close();
		}
		else if (!(m_skillDetailUIController == null))
		{
			m_skillDetailRoot.SetActiveSafely(p2: false);
			m_skillDetailUIController.Close();
		}
	}

	private void OnSKillLinkTipBgBtnClick(UIControllerBase p1)
	{
		if (!(m_linkSKillDetailUI == null))
		{
			m_linkSKillDetailUI.Close();
		}
	}

	private void OnBuffLinkTipBgBtnClick(UIControllerBase p1)
	{
		if (!(m_linkBuffDetailUI == null))
		{
			m_linkBuffDetailUI.Close();
		}
	}

	private void OnSkillLinkTextClick(string p1, int p2)
	{
		if (p1.Equals("skill"))
		{
			if (m_isLinkBuffOpen)
			{
				m_isLinkBuffOpen = false;
				m_linkBuffDetailUI.Close();
			}
			if (m_linkSKillDetailUI != null)
			{
				SkillTypeEnum skillTypeEnum = ((ConfigDataLoader.Instance.GetConfigDataSkillInfo(p2) != null) ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
				m_isLinkSkillOpen = true;
				ISkill skill = null;
				if (m_actorInfo != null)
				{
					skill = ((skillTypeEnum != SkillTypeEnum.PositiveSkill) ? ((ISkill)m_actorInfo._0024zub(p2)) : ((ISkill)m_actorInfo._0024xub(p2)));
				}
				if (skill != null)
				{
					m_linkSKillDetailUI.UpdateSkillInfo(skillTypeEnum, p2, skill, m_isGiant);
				}
				else
				{
					m_linkSKillDetailUI.UpdateSkillInfoWithId(p2, skillTypeEnum, m_isGiant);
				}
			}
		}
		else if (p1.Equals("buff"))
		{
			if (m_isLinkSkillOpen)
			{
				m_isLinkSkillOpen = false;
				m_linkSKillDetailUI.Close();
			}
			if (m_linkBuffDetailUI != null)
			{
				m_isLinkBuffOpen = true;
				m_linkBuffDetailUI.UpdateAndShow(p2);
			}
		}
	}

	private void InitSkillUIController(SkillWrap p1, int p2, bool p3 = true, bool p4 = true)
	{
		if (!m_skills.TryGetValue(p2, out var value))
		{
			value = GetSkillUIController<SkillUIController>("SkillUIPrefab", p2);
		}
		if (p3)
		{
			value.transform.SetAsFirstSibling();
		}
		value.Initialize(p1, m_actorInfo.BattleActor, p4);
		value.EventOnSkillButtonClick += OnClickSkillButton;
		value.EventOnSkillButtonLongPressBegin += OnSkillLongPressBeginCallBack;
		m_skills.set_Item(p2, value);
	}

	private void ImmediateHideAllButtonComponent()
	{
		m_skillDetailUIController.Close();
		if (m_reinforceSkillDetailUICtrl != null)
		{
			m_reinforceSkillDetailUICtrl.ShowOrHidePanel(p1: false, null, p3: true);
		}
		m_confirmButtonRoot.SetActiveSafely(p2: false);
		m_selectTargetCancelButton.SetActiveSafely(p2: false);
		m_skillUIController.SetActiveSafely(p2: false);
	}

	private T GetSkillUIController<T>(string p1, int p2) where T : UIControllerBase
	{
		GameObject asset = base.gameObject.GetComponent<PrefabResourceContainer>().GetAsset<GameObject>(p1);
		if (asset == null)
		{
			Debug.LogError("对象获取失败: " + p1);
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset);
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.transform.SetParent(GetSkillParent(p2), worldPositionStays: false);
		gameObject.transform.localPosition = Vector3.zero;
		return gameObject.GetComponent<T>();
	}

	private Transform GetSkillParent(int p1)
	{
		return p1 switch
		{
			0 => m_skillGroup1, 
			1 => m_skillGroup2, 
			2 => m_skillGroup3, 
			3 => m_skillGroup6, 
			4 => m_skillGroup5, 
			5 => m_skillGroup4, 
			101 => m_tempGroup, 
			_ => m_skillUIController.transform, 
		};
	}

	private void OnReinforceClick(UIControllerBase p1)
	{
		if (ReinforceHelper._0024sVb())
		{
			m_skillState = ((m_skillState == SkillState.Normal) ? SkillState.Reinforce : SkillState.Normal);
			UpdateReinforceUI(p1: false, p2: true);
		}
	}

	private void UpdateReinforceUI(bool p1, bool p2)
	{
		if (ReinforceHelper._0024sVb())
		{
			if (m_actorInfo == null || !m_actorInfo.BattleActor._0024AJC() || m_actorInfo.BattleActor.Master != null)
			{
				p2 = false;
			}
			string p3 = ((m_skillState == SkillState.Normal) ? "Hero" : "Houyuan");
			m_skillStateCtrl.SetToUIStateExtra(p3, p1);
			m_reinforceCtrl.UpdateView(p3, p1);
			List<SkillWrap> p4 = Singleton<BattleManager>.Instance.ReinforceSkills(BattleStaticVar.ActiveTeamControllerId);
			m_reinforceCtrl.SetActiveSafely(!p4.IsNullOrEmpty() & p2);
		}
	}
}
