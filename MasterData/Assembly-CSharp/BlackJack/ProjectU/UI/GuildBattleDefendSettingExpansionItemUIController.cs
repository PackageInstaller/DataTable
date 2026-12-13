using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleDefendSettingExpansionItemUIController : UIControllerBase
{
	private bool m_selfFormation;

	private bool m_isManagerMode;

	private bool m_canEditFormation;

	private bool m_isHighScore;

	private bool m_isBroken;

	private GuildBattleAttackIndexInfo m_attackInfo;

	private GuildBattleDefFormationSimpleInfo m_formationInfo;

	public List<GuildBattleDefendHeroIconUIController> m_heroIconList = new List<GuildBattleDefendHeroIconUIController>();

	public List<GuildBattleDefendCrystalUIController> m_crystalList = new List<GuildBattleDefendCrystalUIController>();

	private const string m_lowScoreState = "LowScore";

	private const string m_highScoreState = "HighScore";

	private const string m_breakState = "Broken";

	private const string m_selfFormationBtnState = "3Buttons";

	private const string m_otherFormationBtnState = "SimulateButton";

	private const string m_replayBtnState = "ReplayButton";

	private const string m_manageState = "OrderButton";

	private const string m_defendCountState = "DenfenseGroup";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buttonStateCtrl;

	[AutoBind("./NameGroup/PlayerNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_PlayerNameText;

	[AutoBind("./SecoreGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_ScoreText;

	[AutoBind("./SecoreGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_scoreButton;

	[AutoBind("./ButtonGroup/ChallengeGroup/Text3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_challengeTimeText;

	[AutoBind("./ButtonGroup/DefenseGroup/Text3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_defendTimeText;

	[AutoBind("./NameGroup/PowerNumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_CombatCapabilityText;

	[AutoBind("./ButtonGroup/EditButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_editButton;

	[AutoBind("./ButtonGroup/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelButton;

	[AutoBind("./ButtonGroup/DeleteButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelButton2;

	[AutoBind("./ButtonGroup/SimulateButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_simulationButton;

	[AutoBind("./OrderUpButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_upButton;

	[AutoBind("./OrderDownButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_downButton;

	[AutoBind("./HeroGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroIconRoot1;

	[AutoBind("./HeroGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroIconRoot2;

	[AutoBind("./HeroGroup3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroIconRoot3;

	[AutoBind("./ProgressGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_progressGroup1;

	[AutoBind("./ProgressGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_progressGroup2;

	[AutoBind("./ProgressGroup3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_progressGroup3;

	[AutoBind("./HeroGroup1/HeroItem1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroIconItem;

	[AutoBind("./ReplayButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_replayButton;

	public event Action EventOnEditButtonClick;

	public event Action EventOnCancelButtonClick;

	public event Action EventOnSimulationButtonClick;

	public event Action EventOnReplayButtonClick;

	public event Action<bool> EventOnSwapButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GuildBattleDefendHeroIconUIController guildBattleDefendHeroIconUIController = GameObjectUtility.AddControllerToGameObject<GuildBattleDefendHeroIconUIController>(m_heroIconItem);
		for (int i = 0; i < 3; i++)
		{
			m_heroIconList.Add(GameObjectInstanteUtil.Instantiate(m_heroIconItem, m_heroIconRoot1.transform).GetComponent<GuildBattleDefendHeroIconUIController>());
		}
		for (int j = 0; j < 3; j++)
		{
			m_heroIconList.Add(GameObjectInstanteUtil.Instantiate(m_heroIconItem, m_heroIconRoot2.transform).GetComponent<GuildBattleDefendHeroIconUIController>());
		}
		for (int k = 0; k < 3; k++)
		{
			m_heroIconList.Add(GameObjectInstanteUtil.Instantiate(m_heroIconItem, m_heroIconRoot3.transform).GetComponent<GuildBattleDefendHeroIconUIController>());
		}
		guildBattleDefendHeroIconUIController.SetActiveSafely(_1: false);
		m_crystalList.Clear();
		m_crystalList.Add(GameObjectUtility.AddControllerToGameObject<GuildBattleDefendCrystalUIController>(m_progressGroup1));
		m_crystalList.Add(GameObjectUtility.AddControllerToGameObject<GuildBattleDefendCrystalUIController>(m_progressGroup2));
		m_crystalList.Add(GameObjectUtility.AddControllerToGameObject<GuildBattleDefendCrystalUIController>(m_progressGroup3));
	}

	public void Init()
	{
		EventOnReplayButtonClick = null;
		EventOnEditButtonClick = null;
		EventOnCancelButtonClick = null;
		EventOnSimulationButtonClick = null;
		EventOnSwapButtonClick = null;
		m_upButton.OnClick.AddListener(OnUpButtonClick);
		m_downButton.onClick.AddListener(OnDownButtonClick);
		m_editButton.onClick.AddListener(OnEditButtonClick);
		m_cancelButton.onClick.AddListener(OnCancelButtonClick);
		m_cancelButton2.onClick.AddListener(OnCancelButtonClick);
		m_simulationButton.onClick.AddListener(OnSimulationButtonClick);
		m_replayButton.onClick.AddListener(OnReplayButtonClick);
		m_scoreButton.onClick.AddListener(OnScoreIconClick);
	}

	public void UpdateItem(int _1, GuildBattleDefFormationSimpleInfo _1, bool _1, bool _1, bool _1)
	{
		m_formationInfo = _1;
		ConfigDataGuildBattleDefFormationIndexInfo configDataGuildBattleDefFormationIndexInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattleDefFormationIndexInfo(_1);
		m_attackInfo = GuildBattleUtil.GetGuildBattleAttackIndexInfo(0uL);
		if (m_attackInfo == null)
		{
			return;
		}
		m_selfFormation = _1;
		m_canEditFormation = _1;
		m_isManagerMode = _1;
		m_isBroken = _1 != null && m_attackInfo.AttackIdx > _1;
		m_isHighScore = configDataGuildBattleDefFormationIndexInfo != null && configDataGuildBattleDefFormationIndexInfo.Distance >= ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_GuildBattleDefendHighScore);
		UpdateItemState();
		m_ScoreText.text = ((configDataGuildBattleDefFormationIndexInfo != null) ? configDataGuildBattleDefFormationIndexInfo.Distance.ToString() : "0");
		int num = ((!m_canEditFormation && m_attackInfo.AttackIdx == _1) ? m_attackInfo.AttackTimes : 0);
		if (m_challengeTimeText != null)
		{
			m_challengeTimeText.text = num.ToString();
		}
		if (m_defendTimeText != null)
		{
			m_defendTimeText.text = ((_1 != null) ? _1.DefendTimes.ToString() : "0");
		}
		m_PlayerNameText.text = _1.DeployerSummary.Name;
		m_CombatCapabilityText.text = _1.BattlePower.ToString();
		if (_1 == null)
		{
			return;
		}
		for (int i = 0; i < m_heroIconList.Count; i++)
		{
			if (_1.CharacterIds.Count > i && _1.CharacterIds.get_Item(i) != 0)
			{
				m_heroIconList.get_Item(i).UpdateHeroIcon(_1.CharacterIds.get_Item(i), m_selfFormation);
			}
			else
			{
				m_heroIconList.get_Item(i).UpdateEmptyIcon();
			}
			if (m_isBroken)
			{
				m_heroIconList.get_Item(i).SetIconBlack(_1: true);
			}
			else if (_1.Index != m_attackInfo.AttackIdx)
			{
				m_heroIconList.get_Item(i).SetIconBlack(_1: false);
			}
			else if (_1.CharacterIds.Count > i)
			{
				m_heroIconList.get_Item(i).SetIconBlack(m_attackInfo.AttackCharacterKilledSet.Contains(_1.CharacterIds.get_Item(i)));
			}
		}
		for (int j = 0; j < m_crystalList.Count; j++)
		{
			if (m_isBroken)
			{
				m_crystalList.get_Item(j).UpdateItem(0, _1: true);
			}
			else if (_1.Index != m_attackInfo.AttackIdx)
			{
				m_crystalList.get_Item(j).UpdateItem(0, _1: false);
			}
			else if (j < m_attackInfo.AttackCrystalLostHpPercentList.Count)
			{
				m_crystalList.get_Item(j).UpdateItem(m_attackInfo.AttackCrystalLostHpPercentList.get_Item(j), _1: false);
			}
		}
	}

	private void UpdateItemState()
	{
		UpdateButtonGroup();
		string arg = (m_isHighScore ? "HighScore" : "LowScore");
		string arg2 = (m_isBroken ? "Broken" : string.Empty);
		m_stateCtrl.SetToUIStateExtra($"{arg}{arg2}");
	}

	private void UpdateButtonGroup()
	{
		CommonUIStateController buttonStateCtrl = m_buttonStateCtrl;
		string text;
		if (m_canEditFormation)
		{
			if (m_isManagerMode)
			{
				text = "OrderButton";
			}
			else
			{
				text = (m_selfFormation ? "3Buttons" : "SimulateButton");
			}
		}
		else if (m_attackInfo != null && m_attackInfo.AttackTimes > 0 && m_attackInfo.AttackIdx == m_formationInfo.Index)
		{
			text = "ReplayButton";
		}
		else
		{
			text = (m_isBroken ? "DenfenseGroup" : "Empty");
		}
		buttonStateCtrl.SetToUIStateExtra(text);
		m_replayButton.SetActiveSafely(!m_canEditFormation && !m_isManagerMode && GuildBattleUtil.GetLastBattleReportId(0uL) != 0L && m_attackInfo != null && m_formationInfo.Index == m_attackInfo.AttackIdx);
	}

	private void OnUpButtonClick()
	{
		if (EventOnSwapButtonClick != null)
		{
			EventOnSwapButtonClick(obj: true);
		}
	}

	private void OnDownButtonClick()
	{
		if (EventOnSwapButtonClick != null)
		{
			EventOnSwapButtonClick(obj: false);
		}
	}

	private void OnEditButtonClick()
	{
		if (EventOnEditButtonClick != null)
		{
			EventOnEditButtonClick();
		}
	}

	private void OnCancelButtonClick()
	{
		if (EventOnCancelButtonClick != null)
		{
			EventOnCancelButtonClick();
		}
	}

	private void OnSimulationButtonClick()
	{
		if (EventOnSimulationButtonClick != null)
		{
			EventOnSimulationButtonClick();
		}
	}

	private void OnReplayButtonClick()
	{
		if (EventOnReplayButtonClick != null)
		{
			EventOnReplayButtonClick();
		}
	}

	private void OnScoreIconClick()
	{
		GuildBattleUtil.ShowDistanceDesc(m_scoreButton.gameObject);
	}
}
