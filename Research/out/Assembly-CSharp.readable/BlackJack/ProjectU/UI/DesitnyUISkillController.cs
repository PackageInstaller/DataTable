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
					SelectSkillItem(selidx, p2: true);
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
		m_totalRwdPanel.SetActiveSafely(p2: false);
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
		m_progressimg.SetActiveSafely(p2: false);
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
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_commonUIState, "Show", p3: false, p4: true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
		}
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> p1) =>
		{
			gameObject.SetActive(value: true);
			p1(obj: true);
		});
	}

	public UIProcess CreateHideUIProcess()
	{
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> p1) =>
		{
			gameObject.SetActive(value: false);
			p1(obj: true);
		});
	}

	public void OnTotalGetClose()
	{
		UpdateTotalRwd(m_chrID);
	}

	public void OnCloseCenter()
	{
		m_stateCenterPanel.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			m_stateCenterPanel.SetToUIStateExtra("Empty", p2: true);
		});
		m_btnZongDengXingButton.SetActiveSafely(p2: true);
		UpdateCenterSkillState();
		PickCenterSkill(p1: false);
	}

	public void PickCenterSkill(bool p1 = true)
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
		m_goCenterSel.SetActiveSafely(p2: true);
		for (int i = 0; i < m_skillitemList.Count; i++)
		{
			m_skillitemList.get_Item(i).GetComponent<DesitnyUISkillItemCtrl>().SetSelect(p1: false);
		}
		UpdateOneGradeBtn();
	}

	public void OpenCenterStep()
	{
		m_stateCenterPanel.SetToUIStateExtra("Show");
		for (int i = 0; i < m_centerSkillItems.Count; i++)
		{
			m_centerSkillItems.get_Item(i).Select(p1: false);
		}
		int num = m_staticActor._0024EOC();
		IEnumerable<CharacterStargazingStepInfo> enumerable = m_staticActor._0024dOC();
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
					m_centerSkillItems.get_Item(num2).Select(p1: true);
					UpdateUpGrade(7, ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(item.StepId), item.Level);
				}
				else
				{
					m_centerSkillItems.get_Item(num2).Select(p1: false);
				}
			}
			num2++;
		}
		m_btnZongDengXingButton.SetActiveSafely(p2: false);
		UpdateTotalBigStarAttr();
		UpdateOneGradeBtn();
		m_imgCenterSkill.SetSpriteSafely(AssetUtility.GetSprite(ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(num).Icon));
	}

	public void UpdateCarryCenterStep()
	{
		m_staticActor = GetStaticActor();
		int num = m_staticActor._0024EOC();
		for (int i = 0; i < m_centerSkillItems.Count; i++)
		{
			if (m_stepCfg != null && m_centerSkillItems.get_Item(i).m_stepInfo.StepId == m_stepCfg.ID)
			{
				m_centerSkillItems.get_Item(i).Select(p1: true, m_centerSkillItems.get_Item(i).m_stepInfo.StepId != num);
			}
			else
			{
				m_centerSkillItems.get_Item(i).Select(p1: false);
			}
		}
		m_imgCenterSkill.SetSpriteSafely(AssetUtility.GetSprite(ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(num).Icon));
	}

	public void OnCenterStepChange(int p1)
	{
		m_staticActor = GetStaticActor();
		int num = m_staticActor._0024EOC();
		for (int i = 0; i < m_centerSkillItems.Count; i++)
		{
			if (m_centerSkillItems.get_Item(i).m_stepInfo.StepId == p1)
			{
				m_centerSkillItems.get_Item(i).Show(m_chrID, m_centerSkillItems.get_Item(i).m_stepInfo);
				m_centerSkillItems.get_Item(i).Select(p1: true, p1 != num);
				m_centerSkillItems.get_Item(i).OnUpgrade();
				UpdateUpGrade(7, ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(p1), m_centerSkillItems.get_Item(i).m_stepInfo.Level);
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
			m_centerStarNodes.get_Item(num).SetActiveSafely(p2: true);
			int p = configDataCharacterStargazingInfo.StepKey.Last();
			CharacterStargazingStepInfo characterStargazingStepInfo = m_staticActor._0024COC(p);
			m_centerStarNodes.get_Item(num).Show(m_staticActor._0024VLd(p, characterStargazingStepInfo.Level));
			num++;
		}
		if (configDataCharacterStargazingInfo == null || configDataCharacterStargazingInfo.StarLevelTemplateInfo == null || configDataCharacterStargazingInfo.StarLevelTemplateInfo.Count <= 0)
		{
			return;
		}
		int num2 = m_staticActor._0024fOC();
		int level = configDataCharacterStargazingInfo.StarLevelTemplateInfo.Last().Level;
		m_txtCenterBigLv.SetTextSafely($"{num2}/{level}");
		for (int i = num; i < m_centerStarNodes.Count; i++)
		{
			int num3 = i - num;
			if (num3 < configDataCharacterStargazingInfo.StarLevelTemplateInfo.Count)
			{
				m_centerStarNodes.get_Item(i).SetActiveSafely(p2: true);
				m_centerStarNodes.get_Item(i).Show(num2, configDataCharacterStargazingInfo.StarLevelTemplateInfo.get_Item(num3));
			}
			else
			{
				m_centerStarNodes.get_Item(i).SetActiveSafely(p2: false);
			}
		}
	}

	public void OnSelCenterSkill(DesitnyUICenterSkillItem p1)
	{
		int num = m_staticActor._0024EOC();
		for (int i = 0; i < m_centerSkillItems.Count; i++)
		{
			m_centerSkillItems.get_Item(i).Select(m_centerSkillItems.get_Item(i) == p1, num != m_centerSkillItems.get_Item(i).m_stepInfo.StepId);
		}
		UpdateUpGrade(7, ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(p1.m_stepInfo.StepId), p1.m_stepInfo.Level);
		UpdateOneGradeBtn();
	}

	public void OnCarryCenterSkill(DesitnyUICenterSkillItem p1)
	{
		int stepId = p1.m_stepInfo.StepId;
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

	public void StartShow(int p1, StaticActor p2 = null, EquipSeparatorType p3 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		ShowCharacterSkill(p1, p2, p3);
		m_imgCenterStepPrg.fillAmount = 0f;
		m_centerskillstate.SetToUIStateExtra("Original");
		m_stateCenterPanel.SetToUIStateExtra("Empty", p2: true);
		m_starStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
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
			if (m_staticActor._0024EOC() > 0)
			{
				m_centerskillstate.SetToUIStateExtra("Open");
				CharacterStargazingStepInfo characterStargazingStepInfo = m_staticActor._0024eOC();
				if (characterStargazingStepInfo != null)
				{
					ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(characterStargazingStepInfo.StepId);
					if (configDataCharacterStargazingStepInfo != null)
					{
						m_imgCenterStep.SetSpriteSafely(AssetUtility.GetSprite(configDataCharacterStargazingStepInfo.Icon));
						m_txtCenterStepName.SetTextSafely(ConfigDataUtils._0024Shb(configDataCharacterStargazingStepInfo.NameStrKey));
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
				int num = m_staticActor._0024fOC();
				int level = configDataCharacterStargazingInfo.StarLevelTemplateInfo.Last().Level;
				m_imgCenterStepPrg.fillAmount = (float)num / (float)level;
			}
		}
		else if (m_centerStep.Level == 0)
		{
			m_centerskillstate.SetToUIStateExtra("Hold");
		}
	}

	public void ShowCharacterSkill(int p1, StaticActor p2 = null, EquipSeparatorType p3 = EquipSeparatorType.EquipSeparatorType_Unknow)
	{
		m_chrID = p1;
		if (p3 != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			m_staticActor = p2;
		}
		else
		{
			m_staticActor = GameStaticVar.gamePlayer._0024snD(p1);
		}
		m_equipSeparatorType = p3;
		m_centerStep = null;
		m_totalRwdPanel.SetActiveSafely(p2: false);
		m_heroWrap.SetActor(p1, EFlatActorRootType.Desitiny);
		m_goCenterSel.SetActiveSafely(p2: false);
		if (DestinyUIUtility.GetStarGazingInfoCfgByCharID(p1) != null)
		{
			IEnumerable<CharacterStargazingStepInfo> enumerable = m_staticActor._0024cOC();
			int num = 0;
			foreach (CharacterStargazingStepInfo item in enumerable)
			{
				ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(item.StepId);
				if (configDataCharacterStargazingStepInfo == null)
				{
					DebugUtility._0024WDb("UnValid StarGazStep:" + item.StepId);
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
			DebugUtility._0024WDb("InValid Stargazing Data Config ID:" + p1);
		}
		int p4 = 0;
		if (!PlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_FetterBigStar, out p4))
		{
			m_centerStep = null;
		}
		if (m_centerStep != null && m_centerStep.Level >= 0)
		{
			PickCenterSkill(p1: false);
			m_totalrwdbtn.interactable = true;
		}
		else
		{
			SelectSkillItem(0);
			m_totalrwdbtn.interactable = false;
		}
	}

	public void UpdateTotalRwd(int p1)
	{
		if (m_chrID != p1)
		{
			return;
		}
		m_totalgroupstate.SetToUIStateExtra("Locked2");
		m_txtTotalLevel.text = m_staticActor._0024XLd().ToString();
		bool p2 = false;
		int p3 = 0;
		ConfigDataCharacterStargazingLevelRewardInfo configDataCharacterStargazingLevelRewardInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingLevelRewardInfo(m_chrID);
		if (configDataCharacterStargazingLevelRewardInfo != null)
		{
			for (int i = 0; i < configDataCharacterStargazingLevelRewardInfo.RewardInfo.Count && m_staticActor._0024zLd(configDataCharacterStargazingLevelRewardInfo.RewardInfo.get_Item(i).TotalLevel); i++)
			{
			}
			for (int j = 0; j < configDataCharacterStargazingLevelRewardInfo.RewardInfo.Count; j++)
			{
				if (!m_staticActor._0024zLd(configDataCharacterStargazingLevelRewardInfo.RewardInfo.get_Item(j).TotalLevel) && configDataCharacterStargazingLevelRewardInfo.RewardInfo.get_Item(j).TotalLevel <= m_staticActor._0024yLd())
				{
					p2 = true;
					break;
				}
			}
		}
		m_txtValueTotalLv.text = m_staticActor._0024yLd().ToString();
		m_totalrwdItem.SetNoItemInfo();
		CommonLogicUtil.ConvertDropIdToBagItemBase(p3, out var p4);
		if (p4.Count > 0)
		{
			m_totalrwdItem.SetItemInfo(p4.get_Item(0));
		}
		if (m_goTotalRwdRedMark != null)
		{
			m_goTotalRwdRedMark.SetActiveSafely(p2);
		}
	}

	public void OnLevelUpAck(int p1, int p2, int p3)
	{
		if (m_chrID != p2)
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
			if (component.StepInfo != null && component.StepInfo.ID == p3)
			{
				component.Show(component.StepInfo, m_staticActor._0024wLd(p3), p3: true);
				if (m_stepCfg != null && m_stepCfg.ID == p3)
				{
					UpdateResultInfo(i, component);
				}
			}
		}
		if (m_centerStep != null && m_centerStep.StepId == p3)
		{
			PickCenterSkill(p1: false);
			m_centerskillstate.SetToUIStateExtra("Normal", p2: false, p3: true, (bool flag) =>
			{
				UpdateCenterSkillState();
			});
		}
		UpdateTotalRwd(m_chrID);
		UpdateOneGradeBtn();
	}

	public void UpdateRedPoint()
	{
		bool p = DestinyUIUtility.UpdateAchieveRedPointState(m_chrID, p2: false);
		m_gongXiuRedmark.SetActiveSafely(p);
	}

	private void UpdateOneGradeBtn()
	{
		if (m_equipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			int p = 0;
			CharacterStargazingStepInfo curCharacterStargazingStepInfo = GetCurCharacterStargazingStepInfo();
			bool flag = GameStaticVar.gamePlayer._0024hOD(m_chrID, m_stepCfg.ID, curCharacterStargazingStepInfo.Level + 1, out p);
			m_huiXiangButton.SetActiveSafely(flag || p == 3002);
		}
	}

	public CharacterStargazingStepInfo GetCurCharacterStargazingStepInfo()
	{
		IEnumerable<CharacterStargazingStepInfo> source = m_staticActor._0024cOC();
		IEnumerable<CharacterStargazingStepInfo> source2 = m_staticActor._0024dOC();
		CharacterStargazingStepInfo characterStargazingStepInfo = source.FirstOrDefault((CharacterStargazingStepInfo p1) => p1.StepId == m_stepCfg.ID);
		if (characterStargazingStepInfo == null)
		{
			characterStargazingStepInfo = source2.FirstOrDefault((CharacterStargazingStepInfo p1) => p1.StepId == m_stepCfg.ID);
		}
		return characterStargazingStepInfo;
	}

	private void OnChangeCarrySkillNormal(int p1)
	{
		DestinyCharacterSelectBigStarNetTask destinyCharacterSelectBigStarNetTask = new DestinyCharacterSelectBigStarNetTask(m_chrID, p1);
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
				m_goTitleCarry.SetActiveSafely(p2: true);
			}
		};
		destinyCharacterSelectBigStarNetTask.Start();
	}

	private void OnChangeCarrySkillEquipSeparator(int p1)
	{
		new EquipSeparatorBigStarSelectReqNetTask(m_equipSeparatorType, m_staticActor._0024IJC(), p1).Send((EquipSeparatorBigStarSelectReqNetTask equipSeparatorBigStarSelectReqNetTask) =>
		{
			if (equipSeparatorBigStarSelectReqNetTask.Result == 0)
			{
				Singleton<EquipSeparatorDataManager>.Instance.UpdateActor(m_staticActor._0024IJC());
				UpdateCarryCenterStep();
				m_goTitleCarry.SetActiveSafely(p2: true);
			}
		});
	}

	private void SelectSkillItem(int p1, bool p2 = false)
	{
		if (p1 < 0 || p1 >= m_skillitemList.Count)
		{
			return;
		}
		DesitnyUISkillItemCtrl component = m_skillitemList.get_Item(p1).GetComponent<DesitnyUISkillItemCtrl>();
		if (component.StepInfo == null)
		{
			DebugUtility._0024WDb("Invalid StepInfo");
			return;
		}
		for (int i = 0; i < m_skillitemList.Count; i++)
		{
			m_skillitemList.get_Item(i).GetComponent<DesitnyUISkillItemCtrl>().SetSelect(i == p1);
		}
		m_goCenterSel.SetActiveSafely(p2: false);
		int iD = component.StepInfo.ID;
		if (component.IsLocked && component.CanUnLock && p2)
		{
			DestinyCharacterStarGazingLevelUpNetTask destinyCharacterStarGazingLevelUpNetTask = new DestinyCharacterStarGazingLevelUpNetTask(m_chrID, iD);
			destinyCharacterStarGazingLevelUpNetTask.EventOnGetStargazingLevelUpAck = OnLevelUpAck;
			destinyCharacterStarGazingLevelUpNetTask.Start();
		}
		UpdateResultInfo(p1, component);
	}

	private void UpdateResultInfo(int p1, DesitnyUISkillItemCtrl p2)
	{
		UpdateUpGrade(p1, p2.StepInfo, p2.Level);
		UpdateOneGradeBtn();
	}

	private void UpdateUpGrade(int p1, ConfigDataCharacterStargazingStepInfo p2, int p3)
	{
		m_goCenterTips.SetActiveSafely(p2: false);
		m_stepCfg = p2;
		if (m_staticActor == null)
		{
			return;
		}
		ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo = null;
		ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo2 = null;
		if (p2 == null || p3 < 0)
		{
			m_levelstate.SetToUIStateExtra("Normal");
			m_starupgo.GetComponent<DSUpgradeUICtrl>().ShowState((p3 == 0) ? canunlockName : inactiveStateName);
			m_curLv.text = "0";
			if (p2 != null)
			{
				m_maxLv.text = p2.LevelNum.ToString();
			}
			if (p1 == 6)
			{
				m_goCenterTips.SetActiveSafely(p2: true);
			}
		}
		else if (p3 >= p2.LevelNum)
		{
			m_levelstate.SetToUIStateExtra("Max");
			configDataCharacterStargazingLevelInfo = m_staticActor._0024VLd(p2.ID, p2.LevelNum);
		}
		else
		{
			m_levelstate.SetToUIStateExtra("Normal");
			m_curLv.text = p3.ToString();
			m_maxLv.text = p2.LevelNum.ToString();
			configDataCharacterStargazingLevelInfo = m_staticActor._0024VLd(p2.ID, p3);
			configDataCharacterStargazingLevelInfo2 = m_staticActor._0024VLd(p2.ID, p3 + 1);
		}
		if (configDataCharacterStargazingLevelInfo != null)
		{
			m_curProp.GetComponent<DSPropertyUICtrl>().ShowProperty(configDataCharacterStargazingLevelInfo, m_stepCfg.StepType == StargazingStepType.StargazingStepType_BigStar);
		}
		else if (p2 != null && p3 < 0)
		{
			m_curProp.GetComponent<DSPropertyUICtrl>().SetPropActive(p1: false, p2.CharacterLevel);
		}
		else
		{
			m_curProp.GetComponent<DSPropertyUICtrl>().SetPropActive(p1: false);
		}
		m_resPropGrp.SetActiveSafely(p2: true);
		m_centerPropGrp.SetActiveSafely(p2: false);
		if (m_equipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			if (configDataCharacterStargazingLevelInfo2 != null)
			{
				m_nextProp.SetActiveSafely(p2: true);
				m_nextProp.GetComponent<DSPropertyUICtrl>().ShowProperty(configDataCharacterStargazingLevelInfo2, m_stepCfg.StepType == StargazingStepType.StargazingStepType_BigStar);
				m_starupgo.GetComponent<DSUpgradeUICtrl>().SetActiveSafely(p2: true);
				m_starupgo.GetComponent<DSUpgradeUICtrl>().UpdateUpgradeInfo(m_chrID, p2.ID);
			}
			else if (p1 <= 6)
			{
				m_nextProp.SetActiveSafely(p2: false);
				if (p1 <= 5)
				{
					m_starupgo.SetActiveSafely(p2: false);
				}
				else
				{
					m_starupgo.SetActiveSafely(p2: true);
					m_starupgo.GetComponent<DSUpgradeUICtrl>().UpdateUpgradeInfo(m_chrID, p2.ID);
					ShowCenterStepProp(m_staticActor._0024EOC());
				}
			}
			else
			{
				ShowCenterStepProp(p2.ID);
				m_starupgo.SetActiveSafely(p2: false);
			}
		}
		else
		{
			m_nextProp.SetActiveSafely(p2: false);
			m_starupgo.SetActiveSafely(p2: false);
			if (configDataCharacterStargazingLevelInfo2 == null)
			{
				if (p1 <= 6)
				{
					m_nextProp.SetActiveSafely(p2: false);
					if (p1 > 5)
					{
						ShowCenterStepProp(m_staticActor._0024EOC());
					}
				}
				else
				{
					ShowCenterStepProp(p2.ID);
				}
			}
		}
		if (p1 <= 6)
		{
			m_uiNameState.SetToUIStateExtra((p1 + 1).ToString());
			if (p1 <= 5)
			{
				Transform transform = m_uiNameState.transform.Find("Text" + (p1 + 1));
				if (transform != null)
				{
					Text component = transform.GetComponent<Text>();
					if (component != null)
					{
						component.text = ConfigDataUtils._0024Shb(p2.NameStrKey);
					}
				}
			}
			else
			{
				SetTitleText("7", p2);
			}
			m_PanelTitleSwitchState.SetToUIStateExtra("PanelTitle");
			m_goTitleCarry.SetActiveSafely(p2: false);
		}
		else
		{
			m_uiNameState.SetToUIStateExtra(p2.Comment);
			SetTitleText(p2.Comment, p2);
			m_PanelTitleSwitchState.SetToUIStateExtra("PanelTitle2");
			m_goTitleCarry.SetActiveSafely(p2.ID == m_staticActor._0024EOC());
		}
	}

	public void SetTitleText(string p1, ConfigDataCharacterStargazingStepInfo p2)
	{
		string text = ConfigDataUtils._0024Shb(p2.NameStrKey);
		Transform transform = m_uiNameState.transform.Find("Text" + p1);
		if (transform != null)
		{
			Text component = transform.GetComponent<Text>();
			if (component != null && text.Length > 0)
			{
				component.text = text.Substring(0, 1);
			}
		}
		transform = m_uiNameState.transform.Find("Text" + p1 + "_1");
		if (transform != null)
		{
			Text component2 = transform.GetComponent<Text>();
			if (component2 != null && text.Length > 1)
			{
				component2.text = text.Substring(1, 1);
			}
		}
	}

	public void ShowCenterStepProp(int p1)
	{
		if (m_staticActor == null)
		{
			return;
		}
		CharacterStargazingStepInfo characterStargazingStepInfo = m_staticActor._0024DOC(p1);
		if (characterStargazingStepInfo == null)
		{
			return;
		}
		m_resPropGrp.SetActiveSafely(p2: false);
		m_centerPropGrp.SetActiveSafely(p2: true);
		ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(characterStargazingStepInfo.StepId);
		if (configDataCharacterStargazingStepInfo == null)
		{
			return;
		}
		m_imgCenterStepProp.SetSpriteSafely(AssetUtility.GetSprite(configDataCharacterStargazingStepInfo.Icon));
		m_txtCenterStepPropName.SetTextSafely(ConfigDataUtils._0024Shb(configDataCharacterStargazingStepInfo.NameStrKey));
		if (characterStargazingStepInfo.Level == 0)
		{
			m_txtCenterStepProp.SetTextSafely(ConfigDataUtils._0024thb(StringTableId.StringTableId_NotUnlocked));
			return;
		}
		ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo = m_staticActor._0024VLd(configDataCharacterStargazingStepInfo.ID, characterStargazingStepInfo.Level);
		if (configDataCharacterStargazingLevelInfo != null)
		{
			m_txtCenterStepProp.SetTextSafely(ConfigDataUtils._0024Shb(configDataCharacterStargazingLevelInfo.Descript2StrKey));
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
			destinyCharacterBigStarGazingLevelUpNetTask.EventOnStop += (Task p1) =>
			{
				if (!(p1 is DestinyCharacterBigStarGazingLevelUpNetTask destinyCharacterBigStarGazingLevelUpNetTask2))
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
			return GameStaticVar.gamePlayer._0024snD(m_chrID);
		}
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024ItD(m_equipSeparatorType, m_chrID);
		if (staticActor == null)
		{
			return GameStaticVar.gamePlayer._0024snD(m_chrID);
		}
		return staticActor;
	}
}
