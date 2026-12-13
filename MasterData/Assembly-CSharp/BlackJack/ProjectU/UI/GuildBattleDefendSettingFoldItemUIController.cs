using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleDefendSettingFoldItemUIController : UIControllerBase
{
	private bool m_isManagerMode;

	private bool m_canEditFormation;

	private bool m_isSelect;

	private bool m_isSet;

	private bool m_isHighScore;

	private bool m_isBroken;

	private GuildBattleDefFormationSimpleInfo m_formationInfo;

	private const string m_foldUnsetState = "Unsetted";

	private const string m_foldSetState = "PlayerInfo";

	private const string m_selectState = "Selected";

	private const string m_unselectState = "None";

	private const string m_highScoreState = "HighScore";

	private const string m_lowScoreState = "LowScore";

	private const string m_breakState = "Broken";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./ScoreSwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_scoreCtrl;

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectCtrl;

	[AutoBind("./NameGroup/PlayerNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_PlayerNameText;

	[AutoBind("./NameGroup/SecoreGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_ScoreText;

	[AutoBind("./NameGroup/SecoreGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_ScoreButton;

	[AutoBind("./NameGroup/PowerNumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_CombatCapabilityText;

	[AutoBind("./DeployButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_deployButtonStateCtrl;

	[AutoBind("./DeployButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_deployButton;

	[AutoBind("./OrderUpButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_upButton;

	[AutoBind("./OrderDownButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_downButton;

	public event Action EventOnDeployButtonClick;

	public event Action<bool> EventOnSwapButtonClick;

	public void Init()
	{
		EventOnDeployButtonClick = null;
		EventOnSwapButtonClick = null;
		m_upButton.OnClick.AddListener(OnUpButtonClick);
		m_downButton.onClick.AddListener(OnDownButtonClick);
		m_deployButton.onClick.AddListener(OnDeployButtonClick);
		m_ScoreButton.onClick.AddListener(OnScoreIconClick);
	}

	public void UpdateItem(int _1, GuildBattleDefFormationSimpleInfo _1, bool _1, bool _1, bool _1)
	{
		ConfigDataGuildBattleDefFormationIndexInfo configDataGuildBattleDefFormationIndexInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattleDefFormationIndexInfo(_1);
		GuildBattleAttackIndexInfo guildBattleAttackIndexInfo = GuildBattleUtil.GetGuildBattleAttackIndexInfo(0uL);
		if (guildBattleAttackIndexInfo != null)
		{
			m_formationInfo = _1;
			m_canEditFormation = _1;
			m_isSelect = _1;
			m_isManagerMode = _1;
			m_isBroken = _1 != null && guildBattleAttackIndexInfo.AttackIdx > _1;
			m_isHighScore = configDataGuildBattleDefFormationIndexInfo != null && configDataGuildBattleDefFormationIndexInfo.Distance >= ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_GuildBattleDefendHighScore);
			UpdateItemState();
			m_ScoreText.text = ((configDataGuildBattleDefFormationIndexInfo != null) ? configDataGuildBattleDefFormationIndexInfo.Distance.ToString() : "0");
			if (_1 != null)
			{
				m_PlayerNameText.text = _1.DeployerSummary.Name;
				m_CombatCapabilityText.text = _1.BattlePower.ToString();
			}
		}
	}

	private void UpdateItemState()
	{
		m_isSet = m_formationInfo != null;
		string arg = (m_isSet ? "PlayerInfo" : "Unsetted");
		string arg2 = (m_isBroken ? "Broken" : string.Empty);
		m_stateCtrl.SetToUIStateExtra($"{arg}{arg2}");
		m_selectCtrl.SetToUIStateExtra(m_isSelect ? "Selected" : "None");
		m_scoreCtrl.SetToUIStateExtra(m_isHighScore ? "HighScore" : "LowScore");
		UpdateButtonGroup();
	}

	private void UpdateButtonGroup()
	{
		m_deployButtonStateCtrl.SetToUIStateExtra(GuildBattleDefendSettingItemUIController.CanDeployFormation ? "Normal" : "Grey");
		m_deployButton.SetActiveSafely(m_canEditFormation && !m_isManagerMode && !m_isSet);
		m_upButton.SetActiveSafely(m_canEditFormation && m_isManagerMode);
		m_downButton.SetActiveSafely(m_canEditFormation && m_isManagerMode);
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

	private void OnDeployButtonClick()
	{
		if (EventOnDeployButtonClick != null)
		{
			EventOnDeployButtonClick();
		}
	}

	private void OnScoreIconClick()
	{
		GuildBattleUtil.ShowDistanceDesc(m_ScoreButton.gameObject);
	}
}
