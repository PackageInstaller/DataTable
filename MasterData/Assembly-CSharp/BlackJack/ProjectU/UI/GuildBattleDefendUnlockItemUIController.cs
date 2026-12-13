using System;
using System.Collections.Generic;
using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleDefendUnlockItemUIController : UIControllerBase
{
	private bool m_isHighScore;

	private bool m_isBreak;

	private bool m_isSelected;

	private bool m_canCheckFormation;

	private int m_challengeTime;

	private bool m_isFighting;

	private ulong m_guildId;

	public List<GuildBattleDefendHeroIconUIController> m_heroIconList = new List<GuildBattleDefendHeroIconUIController>();

	public List<GuildBattleDefendCrystalUIController> m_crystalList = new List<GuildBattleDefendCrystalUIController>();

	private const string m_lowScoreState = "LowScore";

	private const string m_highScoreState = "HighScore";

	private const string m_selectedState = "Selected";

	private const string m_unSelectedState = "None";

	private const string m_breakDownState = "Break";

	private const string m_fightingState = "InBattle";

	private const string m_challengeState = "Challenge";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_scoreStateCtrl;

	[AutoBind("./SelectedSwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	[AutoBind("./TagGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_fightStateCtrl;

	[AutoBind("./SecoreGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	[AutoBind("./TagGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_challengeTimeText;

	[AutoBind("./TagGroup/ReplayButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_playBackButton;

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

	public bool CanCheckFormation => m_canCheckFormation;

	public event Action EventOnPlayBackButtonClick;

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
		guildBattleDefendHeroIconUIController.gameObject.SetActiveSafely(_1: false);
		m_crystalList.Clear();
		m_crystalList.Add(GameObjectUtility.AddControllerToGameObject<GuildBattleDefendCrystalUIController>(m_progressGroup1));
		m_crystalList.Add(GameObjectUtility.AddControllerToGameObject<GuildBattleDefendCrystalUIController>(m_progressGroup2));
		m_crystalList.Add(GameObjectUtility.AddControllerToGameObject<GuildBattleDefendCrystalUIController>(m_progressGroup3));
	}

	public void Init()
	{
		EventOnPlayBackButtonClick = null;
		m_playBackButton.AddClickListener(OnPlayButtonClick);
	}

	public void UpdateItem(int _1, ulong _1, GuildBattleDefFormationSimpleInfo _1, bool _1 = false)
	{
		GuildBattleAttackIndexInfo guildBattleAttackIndexInfo = GuildBattleUtil.GetGuildBattleAttackIndexInfo(_1);
		ConfigDataGuildBattleDefFormationIndexInfo configDataGuildBattleDefFormationIndexInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattleDefFormationIndexInfo(_1);
		m_guildId = _1;
		m_isHighScore = configDataGuildBattleDefFormationIndexInfo != null && configDataGuildBattleDefFormationIndexInfo.Distance >= ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_GuildBattleDefendHighScore);
		m_isBreak = _1 < guildBattleAttackIndexInfo.AttackIdx;
		m_isSelected = _1 == guildBattleAttackIndexInfo.AttackIdx;
		m_canCheckFormation = guildBattleAttackIndexInfo.AttackTimes > 0;
		m_challengeTime = guildBattleAttackIndexInfo.AttackTimes;
		m_isFighting = !string.IsNullOrEmpty(guildBattleAttackIndexInfo.AttackUserId);
		UpdateItemState(_1);
		m_scoreText.text = ((configDataGuildBattleDefFormationIndexInfo != null) ? configDataGuildBattleDefFormationIndexInfo.Distance.ToString() : "0");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ChallengeTip));
		stringBuilder.AppendFormat(ConfigDataUtils._0024KGb(StringTableId.StringTableId_TimeTip), "<color=#B1532FFF>{0}</color>");
		m_challengeTimeText.text = string.Format(stringBuilder.ToString(), m_isSelected ? m_challengeTime.ToString() : "0");
		m_playBackButton.SetActiveSafely(GuildBattleUtil.GetLastBattleReportId(_1) != 0L && !m_isBreak && !m_isFighting);
		if (_1 != null)
		{
			for (int i = 0; i < m_heroIconList.Count; i++)
			{
				if (_1.CharacterIds.Count > i && _1.CharacterIds.get_Item(i) != 0)
				{
					m_heroIconList.get_Item(i).UpdateHeroIcon(_1.CharacterIds.get_Item(i));
				}
				else
				{
					m_heroIconList.get_Item(i).UpdateEmptyIcon();
				}
				if (m_isBreak)
				{
					m_heroIconList.get_Item(i).SetIconBlack(_1: true);
				}
				else if (_1.Index != guildBattleAttackIndexInfo.AttackIdx)
				{
					m_heroIconList.get_Item(i).SetIconBlack(_1: false);
				}
				else if (_1.CharacterIds.Count > i && m_canCheckFormation)
				{
					m_heroIconList.get_Item(i).SetIconBlack(guildBattleAttackIndexInfo.AttackCharacterKilledSet.Contains(_1.CharacterIds.get_Item(i)));
				}
				else
				{
					m_heroIconList.get_Item(i).UpdateUnknownIcon();
				}
			}
			for (int j = 0; j < m_crystalList.Count; j++)
			{
				if (m_isBreak)
				{
					m_crystalList.get_Item(j).UpdateItem(0, _1: true);
				}
				else if (_1.Index != guildBattleAttackIndexInfo.AttackIdx)
				{
					m_crystalList.get_Item(j).UpdateItem(0, _1: false);
				}
				else if (j < guildBattleAttackIndexInfo.AttackCrystalLostHpPercentList.Count && m_canCheckFormation)
				{
					m_crystalList.get_Item(j).UpdateItem(guildBattleAttackIndexInfo.AttackCrystalLostHpPercentList.get_Item(j), _1: false);
				}
				else
				{
					m_crystalList.get_Item(j).SetUnknown();
				}
			}
		}
		else
		{
			for (int k = 0; k < m_heroIconList.Count; k++)
			{
				m_heroIconList.get_Item(k).UpdateUnknownIcon();
			}
			for (int l = 0; l < m_crystalList.Count; l++)
			{
				m_crystalList.get_Item(l).SetUnknown();
			}
		}
	}

	public void ShowBreakAni()
	{
		if (m_isBreak)
		{
			string arg = (m_isHighScore ? "HighScore" : "LowScore");
			string arg2 = (m_isBreak ? "Break" : string.Empty);
			m_scoreStateCtrl.SetToUIStateExtra($"{arg}{arg2}");
		}
	}

	private void OnPlayButtonClick()
	{
		if (!m_isBreak && EventOnPlayBackButtonClick != null)
		{
			EventOnPlayBackButtonClick();
		}
	}

	private void UpdateItemState(bool _1 = false)
	{
		CommonUIStateController fightStateCtrl = m_fightStateCtrl;
		string text;
		if (m_isBreak)
		{
			text = "None";
		}
		else if (m_isFighting)
		{
			text = "InBattle";
		}
		else
		{
			text = ((m_challengeTime > 0) ? "Challenge" : "None");
		}
		fightStateCtrl.SetToUIStateExtra(text);
		string arg = (m_isHighScore ? "HighScore" : "LowScore");
		string arg2 = ((m_isBreak && !_1) ? "Break" : string.Empty);
		m_scoreStateCtrl.SetToUIStateExtra($"{arg}{arg2}");
		m_selectStateCtrl.SetToUIStateExtra(m_isSelected ? "Selected" : "None");
	}
}
