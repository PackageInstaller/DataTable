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
		m_skillDetailMainRoot.SetActiveSafely(_1: true);
		PrefabControllerCreater.CreateAllControllers(m_skillDetailMainRoot);
		m_skillDetailUIController = m_skillDetailMainRoot.GetComponent<BattleSkillDescItemUIController>();
		m_skillDetailUIController.ActionOnContentClick = OnSkillLinkTextClick;
		ImmediateHideAllButtonComponent();
		SetButtonClickListener("m_skillTipBgBtn", OnSKillTipBgBtnClick);
		m_skillLinkTipBgBtn.SetActiveSafely(_1: false);
		m_buffLinkTipBgBtn.SetActiveSafely(_1: false);
		m_linkSKillDetailUI = GameObjectUtility.AddControllerToGameObject<BattleSkillDescItemUIController>(m_linkSkillDetailObj);
		m_linkBuffDetailUI = GameObjectUtility.AddControllerToGameObject<BuffDescItemUIController>(m_linkBuffDetailObj);
		if (ReinforceHelper._0024Kvb())
		{
			BindResContainer();
			m_reinforceGroup.SetActiveSafely(_1: true);
			m_reinforceCtrl = m_reinforceGroup.AddPrefabController<SkillReinforceUICtrl>();
			m_reinforceCtrl.SetButtonClickListener("m_clickBtn", OnReinforceClick);
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(GetAssetInContainer<GameObject>("YuanXiPanelPrefab"), m_skillDetailRoot);
			m_reinforceSkillDetailUICtrl = gameObject.AddPrefabController<CommonReinforceSkillDescUIController>();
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

	public void ShowOrHideSkillButtonInfo(bool _1, BattleActorInfo _1, int _1 = 0, bool _1 = false)
	{
		m_skillDetailUIController.Close();
		if (m_reinforceSkillDetailUICtrl != null)
		{
			m_reinforceSkillDetailUICtrl.ShowOrHidePanel(_1: false, null, _1: true);
		}
		m_confirmButtonRoot.SetActiveSafely(_1: false);
		m_selectTargetCancelButton.SetActiveSafely(_1: false);
		if (_1 == null || !_1)
		{
			m_skillUIController.SetActiveSafely(_1: false);
			m_actorInfo = null;
		}
		else if (_1 != m_actorInfo || _1 != m_parentSkillId || _1)
		{
			m_skipButton.SetActiveSafely(_1 == 0);
			m_returnButton.SetActiveSafely(_1 != 0);
			m_skillUIController.SetToUIStateExtra("Show", _1);
			m_actorInfo = _1;
			m_parentSkillId = _1;
			UpdateSkillInfo(m_actorInfo, m_parentSkillId);
		}
	}

	public void ShowExtraSkillButtonInfo(BattleActorInfo _1)
	{
		m_skillDetailUIController.Close();
		if (m_reinforceSkillDetailUICtrl != null)
		{
			m_reinforceSkillDetailUICtrl.ShowOrHidePanel(_1: false, null, _1: true);
		}
		m_confirmButtonRoot.SetActiveSafely(_1: false);
		m_selectTargetCancelButton.SetActiveSafely(_1: false);
		if (_1 == null)
		{
			m_skillUIController.SetActiveSafely(_1: false);
			m_actorInfo = null;
		}
		else if (_1 != m_actorInfo)
		{
			m_skipButton.SetActiveSafely(_1: true);
			m_returnButton.SetActiveSafely(_1: false);
			m_skillUIController.SetToUIStateExtra("Show");
			m_actorInfo = _1;
			m_parentSkillId = 0;
			UpdateExtraSkillInfo(m_actorInfo);
		}
	}

	public void ShowOrHideActorStandbyButton(BattleActorInfo _1, bool _1)
	{
		ImmediateHideAllButtonComponent();
		if (!_1 || _1 == null)
		{
			m_actorInfo = null;
			return;
		}
		m_parentSkillId = 0;
		m_skipButton.SetActiveSafely(_1: true);
		m_returnButton.SetActiveSafely(_1: false);
		m_skillUIController.SetActiveSafely(_1: true);
		bool flag = m_actorInfo != null && m_actorInfo.ActorId != _1.ActorId;
		m_skillUIController.SetToUIStateExtra("Show", _1: false, flag);
		m_actorInfo = _1;
		foreach (KeyValuePair<int, SkillUIController> skill in m_skills)
		{
			if (skill.Value != null)
			{
				skill.Value.Clean();
			}
		}
		m_skillDetailUIController.Close();
		UpdateReinforceUI(true, false);
		if (m_reinforceSkillDetailUICtrl != null)
		{
			m_reinforceSkillDetailUICtrl.ShowOrHidePanel(_1: false, null, _1: true);
		}
	}

	public void EnableOrDisableSkillButtons(bool _1)
	{
		m_skipButton.enabled = _1;
		foreach (KeyValuePair<int, SkillUIController> skill in m_skills)
		{
			if (skill.Value != null)
			{
				skill.Value.ButtonInteration = _1;
			}
		}
	}

	public void ShowOrHideConfirmAndCancelButton(bool _1)
	{
		m_actorInfo = null;
		ImmediateHideAllButtonComponent();
		m_confirmButtonRoot.gameObject.SetActive(_1);
	}

	public void ShowOrHideSelectTargetCancelButton(bool _1)
	{
		m_actorInfo = null;
		ImmediateHideAllButtonComponent();
		m_selectTargetCancelButton.gameObject.SetActive(_1);
	}

	public void HideAllButton()
	{
		m_actorInfo = null;
		ImmediateHideAllButtonComponent();
	}

	public void OnSkillLongPressBegin(SkillWrap _1, bool _1, Vector2 _1)
	{
		if (_1.ReinforceItem != null && m_reinforceSkillDetailUICtrl != null)
		{
			m_skillDetailMainRoot.SetActiveSafely(_1: false);
			m_skillDetailRoot.SetActiveSafely(_1: true);
			m_reinforceSkillOpen = true;
			m_reinforceSkillDetailUICtrl.ShowSkillDesc(_1.SkillId, _1.ReinforceItem.m_charId, _1.ReinforceItem.m_skinId, _1.ReinforceItem.m_star, null, _1.Skill);
			m_reinforceSkillDetailUICtrl.AdjustPosByParent(_1);
			return;
		}
		m_reinforceSkillOpen = false;
		if (!(m_skillDetailUIController == null))
		{
			m_skillDetailRoot.SetActiveSafely(_1: true);
			m_skillDetailUIController.UpdateSkillInfo(_1.SkillType, _1.SkillId, _1.Skill, _1, _1);
			m_isGiant = _1;
		}
	}

	private void UpdateSkillInfo(BattleActorInfo _1, int _1)
	{
		foreach (KeyValuePair<int, SkillUIController> skill in m_skills)
		{
			if (skill.Value != null)
			{
				skill.Value.Clean();
			}
		}
		m_tempGroupParent.SetActiveSafely(_1: false);
		m_skillState = SkillState.Normal;
		int num = 0;
		if (_1 != 0 && _1._0024Xtb(_1))
		{
			UpdateReinforceUI(true, false);
			SkillWrap skillWrap = _1.PositiveSkills.Find((SkillWrap skillWrap2) => skillWrap2.SkillId == _1);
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
		foreach (SkillWrap positiveSkill in _1.PositiveSkills)
		{
			if (num >= 3)
			{
				break;
			}
			if (_1.NormalSkillId != positiveSkill.SkillId)
			{
				ConfigDataSkillInfo configDataSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataSkillInfo(positiveSkill.SkillId);
				if (configDataSkillInfo2 != null && configDataSkillInfo2.IsDisplayOnUI)
				{
					InitSkillUIController(positiveSkill, num++);
				}
			}
		}
		foreach (SkillWrap passiveSkill in _1.PassiveSkills)
		{
			if (num >= 3)
			{
				break;
			}
			InitSkillUIController(passiveSkill, num++, true, false);
		}
		if (_1.TempSkillWrap != null && ((_1.TempSkillWrap.SkillType == SkillTypeEnum.PositiveSkill && _1.m_tempSkillUseCnt != 0) || _1.TempSkillWrap.SkillType == SkillTypeEnum.PassiveSkill))
		{
			InitSkillUIController(_1.TempSkillWrap, 101, true, false);
			m_tempGroupParent.SetActiveSafely(_1: true);
			m_tempSkillUseCntTxt.text = _1.m_tempSkillUseCnt.ToString();
			m_tempSkillNumberGroup.SetActiveSafely(_1.m_tempSkillUseCnt > 0);
		}
		if (ReinforceHelper._0024Kvb())
		{
			List<SkillWrap> list = Singleton<BattleManager>.Instance.ReinforceSkills(BattleStaticVar.ActiveTeamControllerId);
			num = ((num < 3) ? 3 : num);
			if (list != null)
			{
				foreach (SkillWrap item in list)
				{
					InitSkillUIController(item, num++, _1: false);
				}
			}
		}
		UpdateReinforceUI(true, true);
	}

	private void UpdateExtraSkillInfo(BattleActorInfo _1)
	{
		m_skillState = SkillState.Normal;
		UpdateReinforceUI(true, false);
		foreach (KeyValuePair<int, SkillUIController> skill in m_skills)
		{
			if (skill.Value != null)
			{
				skill.Value.Clean();
			}
		}
		int num = 0;
		foreach (int item in _1.BattleActor._0024jFC())
		{
			if (num >= 3)
			{
				break;
			}
			if (_1.NormalSkillId != item)
			{
				ActorSkillBase actorSkillBase = _1.BattleActor._0024WHC(item);
				if (actorSkillBase != null)
				{
					SkillWrap skillWrap = new SkillWrap(item, actorSkillBase);
					InitSkillUIController(skillWrap, num++, true, false);
				}
			}
		}
	}

	private void OnClickSkillButton(SkillWrap _1)
	{
		if (_1.SkillType == SkillTypeEnum.PassiveSkill)
		{
			OnSkillLongPressBeginCallBack(_1);
		}
		else
		{
			Singleton<EventManager>.Instance._0024wNb(EventID.SkillFunctionUISkillButtonClick, _1.SkillId, _1.SkillType);
		}
	}

	private void OnSkillLongPressBeginCallBack(SkillWrap _1)
	{
		if (!(m_skillDetailUIController == null) && RectTransformUtility.ScreenPointToLocalPointInRectangle(m_parentTransform, Input.mousePosition, m_canvasCamera, out var localPoint))
		{
			OnSkillLongPressBegin(_1, m_actorInfo.CharacterInfo.IsGiantism, localPoint);
		}
	}

	private void OnClickComfirmButton(UIControllerBase _1 = null)
	{
		Singleton<EventManager>.Instance._0024vNb(EventID.SkillFunctionUISkillConfirmButtonClick);
	}

	private void OnClickCancelButton(UIControllerBase _1 = null)
	{
		Singleton<EventManager>.Instance._0024vNb(EventID.SkillFunctionUISkillCancleButtonClick);
	}

	private void OnClickSecCancelButton(UIControllerBase _1 = null)
	{
		Singleton<EventManager>.Instance._0024vNb(EventID.SkillFunctionUISkillPreCancelButtonClick);
	}

	private void OnClickSkipButton(UIControllerBase _1 = null)
	{
		Singleton<EventManager>.Instance._0024vNb(EventID.SkillFunctionUISkipButtonClick);
	}

	private void OnClickReturnButton(UIControllerBase _1 = null)
	{
		Singleton<EventManager>.Instance._0024vNb(EventID.SkillFunctionUIReturnButtonClick);
	}

	private void OnSKillTipBgBtnClick(UIControllerBase _1)
	{
		if (m_reinforceSkillOpen)
		{
			m_reinforceSkillOpen = false;
			m_reinforceSkillDetailUICtrl.ShowOrHidePanel(_1: false, null, _1: false);
			m_skillDetailRoot.SetActiveSafely(_1: false);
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
			m_skillDetailRoot.SetActiveSafely(_1: false);
			m_skillDetailUIController.Close();
		}
	}

	private void OnSKillLinkTipBgBtnClick(UIControllerBase _1)
	{
		if (!(m_linkSKillDetailUI == null))
		{
			m_linkSKillDetailUI.Close();
		}
	}

	private void OnBuffLinkTipBgBtnClick(UIControllerBase _1)
	{
		if (!(m_linkBuffDetailUI == null))
		{
			m_linkBuffDetailUI.Close();
		}
	}

	private void OnSkillLinkTextClick(string _1, int _1)
	{
		if (_1.Equals("skill"))
		{
			if (m_isLinkBuffOpen)
			{
				m_isLinkBuffOpen = false;
				m_linkBuffDetailUI.Close();
			}
			if (m_linkSKillDetailUI != null)
			{
				SkillTypeEnum skillTypeEnum = ((ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1) != null) ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
				m_isLinkSkillOpen = true;
				ISkill skill = null;
				if (m_actorInfo != null)
				{
					skill = ((skillTypeEnum != SkillTypeEnum.PositiveSkill) ? ((ISkill)m_actorInfo._0024RTb(_1)) : ((ISkill)m_actorInfo._0024PTb(_1)));
				}
				if (skill != null)
				{
					m_linkSKillDetailUI.UpdateSkillInfo(skillTypeEnum, _1, skill, m_isGiant);
				}
				else
				{
					m_linkSKillDetailUI.UpdateSkillInfoWithId(_1, skillTypeEnum, m_isGiant);
				}
			}
		}
		else if (_1.Equals("buff"))
		{
			if (m_isLinkSkillOpen)
			{
				m_isLinkSkillOpen = false;
				m_linkSKillDetailUI.Close();
			}
			if (m_linkBuffDetailUI != null)
			{
				m_isLinkBuffOpen = true;
				m_linkBuffDetailUI.UpdateAndShow(_1);
			}
		}
	}

	private void InitSkillUIController(SkillWrap _1, int _1, bool _1 = true, bool _1 = true)
	{
		if (!m_skills.TryGetValue(_1, out var value))
		{
			value = GetSkillUIController<SkillUIController>("SkillUIPrefab", _1);
		}
		if (_1)
		{
			value.transform.SetAsFirstSibling();
		}
		value.Initialize(_1, m_actorInfo.BattleActor, _1);
		value.EventOnSkillButtonClick += OnClickSkillButton;
		value.EventOnSkillButtonLongPressBegin += OnSkillLongPressBeginCallBack;
		m_skills.set_Item(_1, value);
	}

	private void ImmediateHideAllButtonComponent()
	{
		m_skillDetailUIController.Close();
		if (m_reinforceSkillDetailUICtrl != null)
		{
			m_reinforceSkillDetailUICtrl.ShowOrHidePanel(_1: false, null, _1: true);
		}
		m_confirmButtonRoot.SetActiveSafely(_1: false);
		m_selectTargetCancelButton.SetActiveSafely(_1: false);
		m_skillUIController.SetActiveSafely(_1: false);
	}

	private T GetSkillUIController<T>(string _1, int _1) where T : UIControllerBase
	{
		GameObject asset = base.gameObject.GetComponent<PrefabResourceContainer>().GetAsset<GameObject>(_1);
		if (asset == null)
		{
			Debug.LogError("对象获取失败: " + _1);
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset);
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.transform.SetParent(GetSkillParent(_1), worldPositionStays: false);
		gameObject.transform.localPosition = Vector3.zero;
		return gameObject.GetComponent<T>();
	}

	private Transform GetSkillParent(int _1)
	{
		return _1 switch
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

	private void OnReinforceClick(UIControllerBase _1)
	{
		if (ReinforceHelper._0024Kvb())
		{
			m_skillState = ((m_skillState == SkillState.Normal) ? SkillState.Reinforce : SkillState.Normal);
			UpdateReinforceUI(false, true);
		}
	}

	private void UpdateReinforceUI(bool _1, bool _1)
	{
		if (ReinforceHelper._0024Kvb())
		{
			if (m_actorInfo == null || !m_actorInfo.BattleActor._0024EIC() || m_actorInfo.BattleActor.Master != null)
			{
				_1 = false;
			}
			string text = ((m_skillState == SkillState.Normal) ? "Hero" : "Houyuan");
			m_skillStateCtrl.SetToUIStateExtra(text, _1);
			m_reinforceCtrl.UpdateView(text, _1);
			List<SkillWrap> list = Singleton<BattleManager>.Instance.ReinforceSkills(BattleStaticVar.ActiveTeamControllerId);
			m_reinforceCtrl.SetActiveSafely(!list.IsNullOrEmpty() & _1);
		}
	}
}
