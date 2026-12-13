using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DesitnyUISkillController : UIControllerBase
{
	public UITask mBelongTask;

	public ConfigDataCharacterStargazingStepInfo m_stepCfg;

	public CharacterStargazingStepInfo m_centerStep;

	public List<DesitnyUICenterSkillItem> m_centerSkillItems = new List<DesitnyUICenterSkillItem>(6);

	public List<DesitnyUICenterStarNode> m_centerStarNodes = new List<DesitnyUICenterStarNode>(4);

	public List<ButtonEx> m_skillitemList = new List<ButtonEx>();

	public CommonItemIconUIController m_totalrwdItem;

	public DestinyTotalRwdPanel m_totalRwdPanel;

	public IStaticActor m_staticActor;

	public EquipSeparatorType m_equipSeparatorType;

	public static string maxStateName = "Max";

	public static string consumeStateName = "Consume";

	public static string inactiveStateName = "Inactivated";

	public static string canunlockName = "CanUnlock";

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_ExplainButton;

	[AutoBind("./SwitchButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_charSwitchButton;

	[AutoBind("./TitleImage/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTotalLevel;

	[AutoBind("./StarDetaillPanel/StarGroupNew/HuiXiangButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_huiXiangButton;

	[AutoBind("./Char", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroWrap;

	[AutoBind("./Char/CharImg", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActor m_staticHeroWrap;

	[AutoBind("./StarGroupNew", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_starStateCtrl;

	[AutoBind("./StarGroupNew/Group1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skillitem0;

	[AutoBind("./StarGroupNew/Group2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skillitem1;

	[AutoBind("./StarGroupNew/Group3", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skillitem2;

	[AutoBind("./StarGroupNew/Group4", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skillitem3;

	[AutoBind("./StarGroupNew/Group5", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skillitem4;

	[AutoBind("./StarGroupNew/Group6", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skillitem5;

	[AutoBind("./StarGroupNew/CenterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_totalrwdbtn;

	[AutoBind("./StarGroupNew/CenterGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_totalrwdimg;

	[AutoBind("./StarGroupNew/CenterGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_totalrwdnumtxt;

	[AutoBind("./StarGroupNew/CenterGroup/BarImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressimg;

	[AutoBind("./StarGroupNew/CenterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_totalgroupstate;

	[AutoBind("./StarGroupNew/CenterGroup/ImageLock1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_centerskillstate;

	[AutoBind("./StarGroupNew/CenterGroup/SelectedImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCenterSel;

	[AutoBind("./StarGroupNew/CenterGroup/IconGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgCenterStep;

	[AutoBind("./StarGroupNew/CenterGroup/IconGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCenterStepName;

	[AutoBind("./StarGroupNew/CenterGroup/IconGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCenterStepLevel;

	[AutoBind("./StarGroupNew/CenterGroup/EdgeTextImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgCenterStepPrg;

	[AutoBind("./StarDetaillPanel/StarGroupNew/ButtonSwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateUpgradeState;

	[AutoBind("./StarDetaillPanel/StarNameGroupNew/Level", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelstate;

	[AutoBind("./StarDetaillPanel/StarNameGroupNew/Level/LevelGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_curLv;

	[AutoBind("./StarDetaillPanel/StarNameGroupNew/Level/LevelGroup/DenominatorText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_maxLv;

	[AutoBind("./StarDetaillPanel/StarNameGroupNew/StarNumGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiNameState;

	[AutoBind("./StarDetaillPanel/StarNameGroupNew/CarryGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goTitleCarry;

	[AutoBind("./StarDetaillPanel/TipsGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCenterTips;

	[AutoBind("./StarDetaillPanel/ResultGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_resPropGrp;

	[AutoBind("./StarDetaillPanel/ResultGroup/Before", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_curProp;

	[AutoBind("./StarDetaillPanel/ResultGroup/After", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nextProp;

	[AutoBind("./StarDetaillPanel/ImpactGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_centerPropGrp;

	[AutoBind("./StarDetaillPanel/ImpactGroup/InfoGroup/IconGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgCenterStepProp;

	[AutoBind("./StarDetaillPanel/ImpactGroup/InfoGroup/IconGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCenterStepPropName;

	[AutoBind("./StarDetaillPanel/ImpactGroup/InfoGroup/TextGroup/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCenterStepProp;

	[AutoBind("./StarDetaillPanel/StarGroupNew", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starupgo;

	[AutoBind("./StarDetaillPanel/EffectGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_starsfxstate;

	[AutoBind("./ZongDengXingButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnZongDengXingButton;

	[AutoBind("./ZongDengXingButton/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValueTotalLv;

	[AutoBind("./AstrologyRewardUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goShowRwdPanel;

	[AutoBind("./ZongDengXingButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goTotalRwdRedMark;

	[AutoBind("./PanelTitleSwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_PanelTitleSwitchState;

	[AutoBind("./AstrologyChangePanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCenterPanel;

	[AutoBind("./AstrologyChangePanel/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnCenterPanelClose;

	[AutoBind("./AstrologyChangePanel/CenterIconGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgCenterSkill;

	[AutoBind("./AstrologyChangePanel/SideIcon1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCenterSkill1;

	[AutoBind("./AstrologyChangePanel/SideIcon2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCenterSkill2;

	[AutoBind("./AstrologyChangePanel/SideIcon3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCenterSkill3;

	[AutoBind("./AstrologyChangePanel/SideIcon4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCenterSkill4;

	[AutoBind("./AstrologyChangePanel/SideIcon5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCenterSkill5;

	[AutoBind("./AstrologyChangePanel/SideIcon6", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCenterSkill6;

	[AutoBind("./StarAttributeGroup/TitleGroup/InfoButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnCenterBigInfo;

	[AutoBind("./StarAttributeGroup/TitleGroup/AmountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCenterBigLv;

	[AutoBind("./StarAttributeGroup/InfoGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCenterBigNode1;

	[AutoBind("./StarAttributeGroup/InfoGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCenterBigNode2;

	[AutoBind("./StarAttributeGroup/InfoGroup3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCenterBigNode3;

	[AutoBind("./StarAttributeGroup/InfoGroup4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goCenterBigNode4;

	[AutoBind("./GongXiuButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_gongXiuButton;

	[AutoBind("./GongXiuButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_gongXiuRedmark;

	public int m_chrID { get; set; }

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_skillitemList.Add(m_skillitem0);
		m_skillitemList.Add(m_skillitem1);
		m_skillitemList.Add(m_skillitem2);
		m_skillitemList.Add(m_skillitem3);
		m_skillitemList.Add(m_skillitem4);
		m_skillitemList.Add(m_skillitem5);
		int num = 0;
		foreach (ButtonEx skillitem in m_skillitemList)
		{
			if (skillitem != null)
			{
				GameObjectUtility.AddControllerToGameObject<DesitnyUISkillItemCtrl>(skillitem.gameObject);
				int selidx = num;
				skillitem.OnClick.AddListener(() =>
				{
					SelectSkillItem(selidx, _1: true);
				});
			}
			num++;
		}
		m_heroWrap.Init(m_staticHeroWrap);
		GameObjectUtility.AddControllerToGameObject<DSPropertyUICtrl>(m_curProp);
		GameObjectUtility.AddControllerToGameObject<DSPropertyUICtrl>(m_nextProp);
		DSUpgradeUICtrl dSUpgradeUICtrl = GameObjectUtility.AddControllerToGameObject<DSUpgradeUICtrl>(m_starupgo);
		dSUpgradeUICtrl.OnStarUpProcess = OnStarUp;
		dSUpgradeUICtrl.OnStarOpenProcess = OnStarOpen;
		dSUpgradeUICtrl.mBelongCtrl = this;
		m_totalRwdPanel = GameObjectUtility.AddControllerToGameObject<DestinyTotalRwdPanel>(m_goShowRwdPanel);
		m_totalRwdPanel.SetActiveSafely(_1: false);
		m_totalRwdPanel.onClose = OnTotalGetClose;
		m_totalrwdbtn.OnClick.AddListener(() =>
		{
			PickCenterSkill();
		});
		m_btnZongDengXingButton.onClick.AddListener(OnShowTotalRwd);
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.transform.SetParent(m_totalrwdimg.transform, worldPositionStays: false);
		m_totalrwdItem = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
		m_progressimg.SetActiveSafely(_1: false);
		m_centerSkillItems.Add(GameObjectUtility.AddControllerToGameObject<DesitnyUICenterSkillItem>(m_goCenterSkill1));
		m_centerSkillItems.Add(GameObjectUtility.AddControllerToGameObject<DesitnyUICenterSkillItem>(m_goCenterSkill2));
		m_centerSkillItems.Add(GameObjectUtility.AddControllerToGameObject<DesitnyUICenterSkillItem>(m_goCenterSkill3));
		m_centerSkillItems.Add(GameObjectUtility.AddControllerToGameObject<DesitnyUICenterSkillItem>(m_goCenterSkill4));
		m_centerSkillItems.Add(GameObjectUtility.AddControllerToGameObject<DesitnyUICenterSkillItem>(m_goCenterSkill5));
		m_centerSkillItems.Add(GameObjectUtility.AddControllerToGameObject<DesitnyUICenterSkillItem>(m_goCenterSkill6));
		m_centerStarNodes.Add(GameObjectUtility.AddControllerToGameObject<DesitnyUICenterStarNode>(m_goCenterBigNode1));
		m_centerStarNodes.Add(GameObjectUtility.AddControllerToGameObject<DesitnyUICenterStarNode>(m_goCenterBigNode2));
		m_centerStarNodes.Add(GameObjectUtility.AddControllerToGameObject<DesitnyUICenterStarNode>(m_goCenterBigNode3));
		m_centerStarNodes.Add(GameObjectUtility.AddControllerToGameObject<DesitnyUICenterStarNode>(m_goCenterBigNode4));
		m_btnCenterPanelClose.AddClickListener(OnCloseCenter);
	}

	public override void Clear()
	{
		base.Clear();
	}

	public void OnInitialized()
	{
	}

	public UIProcess CreateShowUIProcess()
	{
		if (m_commonUIState != null)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_commonUIState, "Show", false, true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
		}
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			gameObject.SetActive(value: true);
			action(obj: true);
		});
	}

	public UIProcess CreateHideUIProcess()
	{
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			gameObject.SetActive(value: false);
			action(obj: true);
		});
	}

	public void OnTotalGetClose()
	{
		UpdateTotalRwd(m_chrID);
	}

	public void OnCloseCenter()
	{
		m_stateCenterPanel.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			m_stateCenterPanel.SetToUIStateExtra("Empty", true);
		});
		m_btnZongDengXingButton.SetActiveSafely(_1: true);
		UpdateCenterSkillState();
		PickCenterSkill(_1: false);
	}

	public void PickCenterSkill(bool _1 = true)
	{
		if (m_centerStep != null)
		{
			ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(m_centerStep.StepId);
			UpdateUpGrade(6, configDataCharacterStargazingStepInfo, m_centerStep.Level);
		}
		else
		{
			UpdateUpGrade(6, null, -1);
		}
		m_goCenterSel.SetActiveSafely(_1: true);
		for (int i = 0; i < m_skillitemList.Count; i++)
		{
			m_skillitemList.get_Item(i).GetComponent<DesitnyUISkillItemCtrl>().SetSelect(_1: false);
		}
		UpdateOneGradeBtn();
	}

	public void OpenCenterStep()
	{
		m_stateCenterPanel.SetToUIStateExtra("Show");
		for (int i = 0; i < m_centerSkillItems.Count; i++)
		{
			m_centerSkillItems.get_Item(i).Select(false, false);
		}
		int num = m_staticActor._0024JjC();
		IEnumerable<CharacterStargazingStepInfo> enumerable = m_staticActor._0024ijC();
		int num2 = 0;
		foreach (CharacterStargazingStepInfo item in enumerable)
		{
			if (num2 < m_centerSkillItems.Count)
			{
				m_centerSkillItems.get_Item(num2).Show(m_chrID, item);
				m_centerSkillItems.get_Item(num2).OnSelAction = OnSelCenterSkill;
				m_centerSkillItems.get_Item(num2).OnCarryAction = OnCarryCenterSkill;
				if (num == item.StepId)
				{
					m_centerSkillItems.get_Item(num2).Select(true, false);
					UpdateUpGrade(7, ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(item.StepId), item.Level);
				}
				else
				{
					m_centerSkillItems.get_Item(num2).Select(false, false);
				}
			}
			num2++;
		}
		m_btnZongDengXingButton.SetActiveSafely(_1: false);
		UpdateTotalBigStarAttr();
		UpdateOneGradeBtn();
		m_imgCenterSkill.SetSpriteSafely(AssetUtility.GetSprite(ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(num).Icon));
	}

	public void UpdateCarryCenterStep()
	{
		m_staticActor = GetStaticActor();
		int num = m_staticActor._0024JjC();
		for (int i = 0; i < m_centerSkillItems.Count; i++)
		{
			if (m_stepCfg != null && m_centerSkillItems.get_Item(i).m_stepInfo.StepId == m_stepCfg.ID)
			{
				m_centerSkillItems.get_Item(i).Select(_1: true, m_centerSkillItems.get_Item(i).m_stepInfo.StepId != num);
			}
			else
			{
				m_centerSkillItems.get_Item(i).Select(false, false);
			}
		}
		m_imgCenterSkill.SetSpriteSafely(AssetUtility.GetSprite(ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(num).Icon));
	}

	public void OnCenterStepChange(int _1)
	{
		m_staticActor = GetStaticActor();
		int num = m_staticActor._0024JjC();
		for (int i = 0; i < m_centerSkillItems.Count; i++)
		{
			if (m_centerSkillItems.get_Item(i).m_stepInfo.StepId == _1)
			{
				m_centerSkillItems.get_Item(i).Show(m_chrID, m_centerSkillItems.get_Item(i).m_stepInfo);
				m_centerSkillItems.get_Item(i).Select(_1: true, _1 != num);
				m_centerSkillItems.get_Item(i).OnUpgrade();
				UpdateUpGrade(7, ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(_1), m_centerSkillItems.get_Item(i).m_stepInfo.Level);
				break;
			}
		}
		UpdateTotalBigStarAttr();
		UpdateOneGradeBtn();
	}

	public void UpdateTotalBigStarAttr()
	{
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(m_chrID);
		if (configDataCharacterStargazingInfo == null)
		{
			return;
		}
		m_staticActor = GetStaticActor();
		int num = 0;
		if (configDataCharacterStargazingInfo.StepKey.Count > 6)
		{
			m_centerStarNodes.get_Item(num).SetActiveSafely(_1: true);
			int num2 = configDataCharacterStargazingInfo.StepKey.Last();
			CharacterStargazingStepInfo characterStargazingStepInfo = m_staticActor._0024HjC(num2);
			m_centerStarNodes.get_Item(num).Show(m_staticActor._0024rgd(num2, characterStargazingStepInfo.Level));
			num++;
		}
		if (configDataCharacterStargazingInfo == null || configDataCharacterStargazingInfo.StarLevelTemplateInfo == null || configDataCharacterStargazingInfo.StarLevelTemplateInfo.Count <= 0)
		{
			return;
		}
		int num3 = m_staticActor._0024kjC();
		int level = configDataCharacterStargazingInfo.StarLevelTemplateInfo.Last().Level;
		m_txtCenterBigLv.SetTextSafely($"{num3}/{level}");
		for (int i = num; i < m_centerStarNodes.Count; i++)
		{
			int num4 = i - num;
			if (num4 < configDataCharacterStargazingInfo.StarLevelTemplateInfo.Count)
			{
				m_centerStarNodes.get_Item(i).SetActiveSafely(_1: true);
				m_centerStarNodes.get_Item(i).Show(num3, configDataCharacterStargazingInfo.StarLevelTemplateInfo.get_Item(num4));
			}
			else
			{
				m_centerStarNodes.get_Item(i).SetActiveSafely(_1: false);
			}
		}
	}

	public void OnSelCenterSkill(DesitnyUICenterSkillItem _1)
	{
		int num = m_staticActor._0024JjC();
		for (int i = 0; i < m_centerSkillItems.Count; i++)
		{
			m_centerSkillItems.get_Item(i).Select(m_centerSkillItems.get_Item(i) == _1, num != m_centerSkillItems.get_Item(i).m_stepInfo.StepId);
		}
		UpdateUpGrade(7, ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(_1.m_stepInfo.StepId), _1.m_stepInfo.Level);
		UpdateOneGradeBtn();
	}

	public void OnCarryCenterSkill(DesitnyUICenterSkillItem _1)
	{
		int stepId = _1.m_stepInfo.StepId;
		if (m_equipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			OnChangeCarrySkillNormal(stepId);
		}
		else
		{
			OnChangeCarrySkillEquipSeparator(stepId);
		}
	}

	public void OnShowTotalRwd()
	{
		m_totalRwdPanel.Show(m_staticActor);
	}

	public void StartShow(int _1, StaticActor _1 = null, EquipSeparatorType _1 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		ShowCharacterSkill(_1, _1, _1);
		m_imgCenterStepPrg.fillAmount = 0f;
		m_centerskillstate.SetToUIStateExtra("Original");
		m_stateCenterPanel.SetToUIStateExtra("Empty", true);
		m_starStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			UpdateCenterSkillState();
		});
		UpdateRedPoint();
	}

	public void UpdateCenterSkillState()
	{
		m_centerskillstate.SetToUIStateExtra("Original");
		m_imgCenterStepPrg.fillAmount = 0f;
		if (m_centerStep == null)
		{
			return;
		}
		if (m_centerStep.Level > 0)
		{
			m_staticActor = GetStaticActor();
			if (m_staticActor._0024JjC() > 0)
			{
				m_centerskillstate.SetToUIStateExtra("Open");
				CharacterStargazingStepInfo characterStargazingStepInfo = m_staticActor._0024jjC();
				if (characterStargazingStepInfo != null)
				{
					ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(characterStargazingStepInfo.StepId);
					if (configDataCharacterStargazingStepInfo != null)
					{
						m_imgCenterStep.SetSpriteSafely(AssetUtility.GetSprite(configDataCharacterStargazingStepInfo.Icon));
						m_txtCenterStepName.SetTextSafely(ConfigDataUtils._0024kGb(configDataCharacterStargazingStepInfo.NameStrKey));
						m_txtCenterStepLevel.SetTextSafely($"{characterStargazingStepInfo.Level}/{configDataCharacterStargazingStepInfo.LevelNum}");
					}
				}
			}
			else
			{
				m_centerskillstate.SetToUIStateExtra("Normal_1");
			}
			ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(m_chrID);
			if (configDataCharacterStargazingInfo != null && configDataCharacterStargazingInfo.StarLevelTemplateInfo != null && configDataCharacterStargazingInfo.StarLevelTemplateInfo.Count > 0)
			{
				int num = m_staticActor._0024kjC();
				int level = configDataCharacterStargazingInfo.StarLevelTemplateInfo.Last().Level;
				m_imgCenterStepPrg.fillAmount = (float)num / (float)level;
			}
		}
		else if (m_centerStep.Level == 0)
		{
			m_centerskillstate.SetToUIStateExtra("Hold");
		}
	}

	public void ShowCharacterSkill(int _1, StaticActor _1 = null, EquipSeparatorType _1 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		m_chrID = _1;
		if (_1 != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			m_staticActor = _1;
		}
		else
		{
			m_staticActor = GameStaticVar.gamePlayer._0024ahD(_1);
		}
		m_equipSeparatorType = _1;
		m_centerStep = null;
		m_totalRwdPanel.SetActiveSafely(_1: false);
		m_heroWrap.SetActor(_1, EFlatActorRootType.Desitiny);
		m_goCenterSel.SetActiveSafely(_1: false);
		if (DestinyUIUtility.GetStarGazingInfoCfgByCharID(_1) != null)
		{
			IEnumerable<CharacterStargazingStepInfo> enumerable = m_staticActor._0024hjC();
			int num = 0;
			foreach (CharacterStargazingStepInfo item in enumerable)
			{
				ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(item.StepId);
				if (configDataCharacterStargazingStepInfo == null)
				{
					DebugUtility._0024Pdb("UnValid StarGazStep:" + item.StepId);
					break;
				}
				if (num >= m_skillitemList.Count)
				{
					m_centerStep = item;
					break;
				}
				m_skillitemList.get_Item(num).GetComponent<DesitnyUISkillItemCtrl>().Show(configDataCharacterStargazingStepInfo, item.Level);
				num++;
			}
			for (int i = num; i < m_skillitemList.Count; i++)
			{
				m_skillitemList.get_Item(num).GetComponent<DesitnyUISkillItemCtrl>().Show(null, -1);
			}
			UpdateTotalRwd(m_chrID);
		}
		else
		{
			DebugUtility._0024Pdb("InValid Stargazing Data Config ID:" + _1);
		}
		int _2 = 0;
		if (!PlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_FetterBigStar, out _2))
		{
			m_centerStep = null;
		}
		if (m_centerStep != null && m_centerStep.Level >= 0)
		{
			PickCenterSkill(_1: false);
			m_totalrwdbtn.interactable = true;
		}
		else
		{
			SelectSkillItem(0);
			m_totalrwdbtn.interactable = false;
		}
	}

	public void UpdateTotalRwd(int _1)
	{
		if (m_chrID != _1)
		{
			return;
		}
		m_totalgroupstate.SetToUIStateExtra("Locked2");
		m_txtTotalLevel.text = m_staticActor._0024tgd().ToString();
		bool flag = false;
		int num = 0;
		ConfigDataCharacterStargazingLevelRewardInfo configDataCharacterStargazingLevelRewardInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingLevelRewardInfo(m_chrID);
		if (configDataCharacterStargazingLevelRewardInfo != null)
		{
			for (int i = 0; i < configDataCharacterStargazingLevelRewardInfo.RewardInfo.Count && m_staticActor._0024Ugd(configDataCharacterStargazingLevelRewardInfo.RewardInfo.get_Item(i).TotalLevel); i++)
			{
			}
			for (int j = 0; j < configDataCharacterStargazingLevelRewardInfo.RewardInfo.Count; j++)
			{
				if (!m_staticActor._0024Ugd(configDataCharacterStargazingLevelRewardInfo.RewardInfo.get_Item(j).TotalLevel) && configDataCharacterStargazingLevelRewardInfo.RewardInfo.get_Item(j).TotalLevel <= m_staticActor._0024Tgd())
				{
					flag = true;
					break;
				}
			}
		}
		m_txtValueTotalLv.text = m_staticActor._0024Tgd().ToString();
		m_totalrwdItem.SetNoItemInfo();
		CommonLogicUtil.ConvertDropIdToBagItemBase(num, out var _2);
		if (_2.Count > 0)
		{
			m_totalrwdItem.SetItemInfo(_2.get_Item(0));
		}
		if (m_goTotalRwdRedMark != null)
		{
			m_goTotalRwdRedMark.SetActiveSafely(flag);
		}
	}

	public void OnLevelUpAck(int _1, int _1, int _1)
	{
		if (m_chrID != _1)
		{
			return;
		}
		m_staticActor = GetStaticActor();
		if (m_staticActor == null)
		{
			return;
		}
		m_starsfxstate.SetToUIStateExtra("Both");
		for (int i = 0; i < m_skillitemList.Count; i++)
		{
			DesitnyUISkillItemCtrl component = m_skillitemList.get_Item(i).GetComponent<DesitnyUISkillItemCtrl>();
			if (component.StepInfo != null && component.StepInfo.ID == _1)
			{
				component.Show(component.StepInfo, m_staticActor._0024Rgd(_1), _1: true);
				if (m_stepCfg != null && m_stepCfg.ID == _1)
				{
					UpdateResultInfo(i, component);
				}
			}
		}
		if (m_centerStep != null && m_centerStep.StepId == _1)
		{
			PickCenterSkill(_1: false);
			m_centerskillstate.SetToUIStateExtra("Normal", _1: false, _1: true, delegate
			{
				UpdateCenterSkillState();
			});
		}
		UpdateTotalRwd(m_chrID);
		UpdateOneGradeBtn();
	}

	public void UpdateRedPoint()
	{
		bool flag = DestinyUIUtility.UpdateAchieveRedPointState(m_chrID, _1: false);
		m_gongXiuRedmark.SetActiveSafely(flag);
	}

	private void UpdateOneGradeBtn()
	{
		if (m_equipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			int  = 0;
			CharacterStargazingStepInfo curCharacterStargazingStepInfo = GetCurCharacterStargazingStepInfo();
			bool flag = GameStaticVar.gamePlayer._0024piD(m_chrID, m_stepCfg.ID, curCharacterStargazingStepInfo.Level + 1, out );
			m_huiXiangButton.SetActiveSafely(flag ||  == 3002);
		}
	}

	public CharacterStargazingStepInfo GetCurCharacterStargazingStepInfo()
	{
		IEnumerable<CharacterStargazingStepInfo> source = m_staticActor._0024hjC();
		IEnumerable<CharacterStargazingStepInfo> source2 = m_staticActor._0024ijC();
		CharacterStargazingStepInfo characterStargazingStepInfo = source.FirstOrDefault((CharacterStargazingStepInfo characterStargazingStepInfo2) => characterStargazingStepInfo2.StepId == m_stepCfg.ID);
		if (characterStargazingStepInfo == null)
		{
			characterStargazingStepInfo = source2.FirstOrDefault((CharacterStargazingStepInfo characterStargazingStepInfo2) => characterStargazingStepInfo2.StepId == m_stepCfg.ID);
		}
		return characterStargazingStepInfo;
	}

	private void OnChangeCarrySkillNormal(int _1)
	{
		DestinyCharacterSelectBigStarNetTask destinyCharacterSelectBigStarNetTask = new DestinyCharacterSelectBigStarNetTask(m_chrID, _1);
		destinyCharacterSelectBigStarNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is DestinyCharacterSelectBigStarNetTask destinyCharacterSelectBigStarNetTask2))
			{
				Debug.LogError("DestinyCharacterSelectBigStarNetTask == null");
			}
			else if (destinyCharacterSelectBigStarNetTask2.IsNetworkError)
			{
				Debug.LogError("DestinyCharacterSelectBigStarNetTask.IsNetworkError");
			}
			else if (destinyCharacterSelectBigStarNetTask2.Result == 0)
			{
				UpdateCarryCenterStep();
				m_goTitleCarry.SetActiveSafely(_1: true);
			}
		};
		destinyCharacterSelectBigStarNetTask.Start();
	}

	private void OnChangeCarrySkillEquipSeparator(int _1)
	{
		new EquipSeparatorBigStarSelectReqNetTask(m_equipSeparatorType, m_staticActor._0024QeC(), _1).Send((EquipSeparatorBigStarSelectReqNetTask equipSeparatorBigStarSelectReqNetTask) =>
		{
			if (equipSeparatorBigStarSelectReqNetTask.Result == 0)
			{
				Singleton<EquipSeparatorDataManager>.Instance.UpdateActor(m_staticActor._0024QeC());
				UpdateCarryCenterStep();
				m_goTitleCarry.SetActiveSafely(_1: true);
			}
		});
	}

	private void SelectSkillItem(int _1, bool _1 = false)
	{
		if (_1 < 0 || _1 >= m_skillitemList.Count)
		{
			return;
		}
		DesitnyUISkillItemCtrl component = m_skillitemList.get_Item(_1).GetComponent<DesitnyUISkillItemCtrl>();
		if (component.StepInfo == null)
		{
			DebugUtility._0024Pdb("Invalid StepInfo");
			return;
		}
		for (int i = 0; i < m_skillitemList.Count; i++)
		{
			m_skillitemList.get_Item(i).GetComponent<DesitnyUISkillItemCtrl>().SetSelect(i == _1);
		}
		m_goCenterSel.SetActiveSafely(_1: false);
		int iD = component.StepInfo.ID;
		if (component.IsLocked && component.CanUnLock && _1)
		{
			DestinyCharacterStarGazingLevelUpNetTask destinyCharacterStarGazingLevelUpNetTask = new DestinyCharacterStarGazingLevelUpNetTask(m_chrID, iD);
			destinyCharacterStarGazingLevelUpNetTask.EventOnGetStargazingLevelUpAck = OnLevelUpAck;
			destinyCharacterStarGazingLevelUpNetTask.Start();
		}
		UpdateResultInfo(_1, component);
	}

	private void UpdateResultInfo(int _1, DesitnyUISkillItemCtrl _1)
	{
		UpdateUpGrade(_1, _1.StepInfo, _1.Level);
		UpdateOneGradeBtn();
	}

	private void UpdateUpGrade(int _1, ConfigDataCharacterStargazingStepInfo _1, int _1)
	{
		m_goCenterTips.SetActiveSafely(_1: false);
		m_stepCfg = _1;
		if (m_staticActor == null)
		{
			return;
		}
		ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo = null;
		ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo2 = null;
		if (_1 == null || _1 < 0)
		{
			m_levelstate.SetToUIStateExtra("Normal");
			m_starupgo.GetComponent<DSUpgradeUICtrl>().ShowState((_1 == 0) ? canunlockName : inactiveStateName);
			m_curLv.text = "0";
			if (_1 != null)
			{
				m_maxLv.text = _1.LevelNum.ToString();
			}
			if (_1 == 6)
			{
				m_goCenterTips.SetActiveSafely(_1: true);
			}
		}
		else if (_1 >= _1.LevelNum)
		{
			m_levelstate.SetToUIStateExtra("Max");
			configDataCharacterStargazingLevelInfo = m_staticActor._0024rgd(_1.ID, _1.LevelNum);
		}
		else
		{
			m_levelstate.SetToUIStateExtra("Normal");
			m_curLv.text = _1.ToString();
			m_maxLv.text = _1.LevelNum.ToString();
			configDataCharacterStargazingLevelInfo = m_staticActor._0024rgd(_1.ID, _1);
			configDataCharacterStargazingLevelInfo2 = m_staticActor._0024rgd(_1.ID, _1 + 1);
		}
		if (configDataCharacterStargazingLevelInfo != null)
		{
			m_curProp.GetComponent<DSPropertyUICtrl>().ShowProperty(configDataCharacterStargazingLevelInfo, m_stepCfg.StepType == StargazingStepType.StargazingStepType_BigStar);
		}
		else if (_1 != null && _1 < 0)
		{
			m_curProp.GetComponent<DSPropertyUICtrl>().SetPropActive(_1: false, _1.CharacterLevel);
		}
		else
		{
			m_curProp.GetComponent<DSPropertyUICtrl>().SetPropActive(false);
		}
		m_resPropGrp.SetActiveSafely(_1: true);
		m_centerPropGrp.SetActiveSafely(_1: false);
		if (m_equipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			if (configDataCharacterStargazingLevelInfo2 != null)
			{
				m_nextProp.SetActiveSafely(_1: true);
				m_nextProp.GetComponent<DSPropertyUICtrl>().ShowProperty(configDataCharacterStargazingLevelInfo2, m_stepCfg.StepType == StargazingStepType.StargazingStepType_BigStar);
				m_starupgo.GetComponent<DSUpgradeUICtrl>().SetActiveSafely(_1: true);
				m_starupgo.GetComponent<DSUpgradeUICtrl>().UpdateUpgradeInfo(m_chrID, _1.ID);
			}
			else if (_1 <= 6)
			{
				m_nextProp.SetActiveSafely(_1: false);
				if (_1 <= 5)
				{
					m_starupgo.SetActiveSafely(_1: false);
				}
				else
				{
					m_starupgo.SetActiveSafely(_1: true);
					m_starupgo.GetComponent<DSUpgradeUICtrl>().UpdateUpgradeInfo(m_chrID, _1.ID);
					ShowCenterStepProp(m_staticActor._0024JjC());
				}
			}
			else
			{
				ShowCenterStepProp(_1.ID);
				m_starupgo.SetActiveSafely(_1: false);
			}
		}
		else
		{
			m_nextProp.SetActiveSafely(_1: false);
			m_starupgo.SetActiveSafely(_1: false);
			if (configDataCharacterStargazingLevelInfo2 == null)
			{
				if (_1 <= 6)
				{
					m_nextProp.SetActiveSafely(_1: false);
					if (_1 > 5)
					{
						ShowCenterStepProp(m_staticActor._0024JjC());
					}
				}
				else
				{
					ShowCenterStepProp(_1.ID);
				}
			}
		}
		if (_1 <= 6)
		{
			m_uiNameState.SetToUIStateExtra((_1 + 1).ToString());
			if (_1 <= 5)
			{
				Transform transform = m_uiNameState.transform.Find("Text" + (_1 + 1));
				if (transform != null)
				{
					Text component = transform.GetComponent<Text>();
					if (component != null)
					{
						component.text = ConfigDataUtils._0024kGb(_1.NameStrKey);
					}
				}
			}
			else
			{
				SetTitleText("7", _1);
			}
			m_PanelTitleSwitchState.SetToUIStateExtra("PanelTitle");
			m_goTitleCarry.SetActiveSafely(_1: false);
		}
		else
		{
			m_uiNameState.SetToUIStateExtra(_1.Comment);
			SetTitleText(_1.Comment, _1);
			m_PanelTitleSwitchState.SetToUIStateExtra("PanelTitle2");
			m_goTitleCarry.SetActiveSafely(_1.ID == m_staticActor._0024JjC());
		}
	}

	public void SetTitleText(string _1, ConfigDataCharacterStargazingStepInfo _1)
	{
		string text = ConfigDataUtils._0024kGb(_1.NameStrKey);
		Transform transform = m_uiNameState.transform.Find("Text" + _1);
		if (transform != null)
		{
			Text component = transform.GetComponent<Text>();
			if (component != null && text.Length > 0)
			{
				component.text = text.Substring(0, 1);
			}
		}
		transform = m_uiNameState.transform.Find("Text" + _1 + "_1");
		if (transform != null)
		{
			Text component2 = transform.GetComponent<Text>();
			if (component2 != null && text.Length > 1)
			{
				component2.text = text.Substring(1, 1);
			}
		}
	}

	public void ShowCenterStepProp(int _1)
	{
		if (m_staticActor == null)
		{
			return;
		}
		CharacterStargazingStepInfo characterStargazingStepInfo = m_staticActor._0024IjC(_1);
		if (characterStargazingStepInfo == null)
		{
			return;
		}
		m_resPropGrp.SetActiveSafely(_1: false);
		m_centerPropGrp.SetActiveSafely(_1: true);
		ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(characterStargazingStepInfo.StepId);
		if (configDataCharacterStargazingStepInfo == null)
		{
			return;
		}
		m_imgCenterStepProp.SetSpriteSafely(AssetUtility.GetSprite(configDataCharacterStargazingStepInfo.Icon));
		m_txtCenterStepPropName.SetTextSafely(ConfigDataUtils._0024kGb(configDataCharacterStargazingStepInfo.NameStrKey));
		if (characterStargazingStepInfo.Level == 0)
		{
			m_txtCenterStepProp.SetTextSafely(ConfigDataUtils._0024KGb(StringTableId.StringTableId_NotUnlocked));
			return;
		}
		ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo = m_staticActor._0024rgd(configDataCharacterStargazingStepInfo.ID, characterStargazingStepInfo.Level);
		if (configDataCharacterStargazingLevelInfo != null)
		{
			m_txtCenterStepProp.SetTextSafely(ConfigDataUtils._0024kGb(configDataCharacterStargazingLevelInfo.Descript2StrKey));
		}
	}

	public void OnStarUp()
	{
		AudioPlayUtility.PlaySoundIndependently("UI_LieXing_ButtonClick");
		if (m_stepCfg == null)
		{
			return;
		}
		if (m_stepCfg.StepType == StargazingStepType.StargazingStepType_BigStar)
		{
			int stepID = m_stepCfg.ID;
			DestinyCharacterBigStarGazingLevelUpNetTask destinyCharacterBigStarGazingLevelUpNetTask = new DestinyCharacterBigStarGazingLevelUpNetTask(m_chrID, m_stepCfg.ID);
			destinyCharacterBigStarGazingLevelUpNetTask.EventOnStop += (Task task) =>
			{
				if (!(task is DestinyCharacterBigStarGazingLevelUpNetTask destinyCharacterBigStarGazingLevelUpNetTask2))
				{
					Debug.LogError("DestinyCharacterBigStarGazingLevelUpNetTask == null");
				}
				else if (destinyCharacterBigStarGazingLevelUpNetTask2.IsNetworkError)
				{
					Debug.LogError("DestinyCharacterBigStarGazingLevelUpNetTask.IsNetworkError");
				}
				else if (destinyCharacterBigStarGazingLevelUpNetTask2.Result == 0)
				{
					OnCenterStepChange(stepID);
				}
			};
			destinyCharacterBigStarGazingLevelUpNetTask.Start();
		}
		else
		{
			DestinyCharacterStarGazingLevelUpNetTask destinyCharacterStarGazingLevelUpNetTask = new DestinyCharacterStarGazingLevelUpNetTask(m_chrID, m_stepCfg.ID);
			destinyCharacterStarGazingLevelUpNetTask.EventOnGetStargazingLevelUpAck = OnLevelUpAck;
			destinyCharacterStarGazingLevelUpNetTask.Start();
		}
	}

	public void OnStarOpen()
	{
		OpenCenterStep();
	}

	public void RefreshUpgradeMat()
	{
		DSUpgradeUICtrl component = m_starupgo.GetComponent<DSUpgradeUICtrl>();
		if (component.isActiveAndEnabled)
		{
			component.RefreshMatCount();
			UpdateOneGradeBtn();
		}
	}

	private IStaticActor GetStaticActor()
	{
		if (m_equipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return GameStaticVar.gamePlayer._0024ahD(m_chrID);
		}
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024QMD(m_equipSeparatorType, m_chrID);
		if (staticActor == null)
		{
			return GameStaticVar.gamePlayer._0024ahD(m_chrID);
		}
		return staticActor;
	}
}
