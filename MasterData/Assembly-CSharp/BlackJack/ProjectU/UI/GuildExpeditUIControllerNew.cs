using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildExpeditUIControllerNew : UIControllerBase
{
	private GuildExpeditPlayerPanel m_playerPanel;

	private GuildExpeditDropItemGroup m_bossItemPreview;

	private GuildExpeditUnderBattle m_underBattle;

	private GuildExpeditUnderTeam m_underTeam;

	private GuildExpeditFightInfoPanel m_fightInfoPanel;

	private ConfigDataGuildExpeditionBossInfo m_bossInfo;

	private ILBExpeditionBossBase m_lbBoss;

	private Color m_weakColor = new Color(158f / 255f, 139f / 255f, 81f / 255f, 1f);

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CanvasGroup m_canvasGroup;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Char", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroWrap;

	[AutoBind("./Char/CharImg", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActor m_staticHeroWrap;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./ExplainButto", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainButton;

	[AutoBind("./DetailButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bossItemBtn;

	[AutoBind("./DropDetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bossItemGroup;

	[AutoBind("./BossDetailGroup/PowerValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bossBattle;

	[AutoBind("./BossDetailGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bossNametxt;

	[AutoBind("./BossDetailGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bossValuetxt;

	[AutoBind("./PrepareGroup/TimeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_combatStage;

	[AutoBind("./PrepareGroup/TimeGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_combatTimeTxt;

	[AutoBind("./PrepareGroup/UnionPowerGroup/TargetPowerValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bossBattleTarget;

	[AutoBind("./PrepareGroup/UnionPowerGroup/CountPowerValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_teamBattle;

	[AutoBind("./PrepareGroup/UnionPowerGroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_bossSlider;

	[AutoBind("./PrepareGroup/UnionPowerGroup/WatchButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_fightInfoWatchBtn;

	[AutoBind("./PrepareGroup/BGImages/TitleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_stateTxt;

	[AutoBind("./GoToBattleDetailUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fightInfoGroup;

	[AutoBind("./PrepareGroup/PlayerGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerGroup;

	[AutoBind("./UnderGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_underGroup;

	[AutoBind("./UnderGroup/BattleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_underBattleGroup;

	[AutoBind("./UnderGroup/MyTeamGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_underTeamGroup;

	[AutoBind("./CompletePanel", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_complete;

	public event Action<int> EventOnGetBossRewardClick;

	public event Action EventOnCloseBtnClick;

	public event Action EventOnExplainBtnClick;

	public event Action<ConfigDataGuildExpeditionBossInfo> EventOnTeamBtnClick;

	public event Action<GuildMemberInfo> EventOnItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backButton.onClick.AddListener(OnBackBtnClick);
		m_explainButton.onClick.AddListener(OnExplainBtnClick);
		m_bossItemBtn.onClick.AddListener(OnBossItemPreviewBtnClick);
		m_bossItemPreview = m_bossItemGroup.AddComponent<GuildExpeditDropItemGroup>();
		m_underBattle = m_underBattleGroup.AddComponent<GuildExpeditUnderBattle>();
		m_underTeam = m_underTeamGroup.AddComponent<GuildExpeditUnderTeam>();
		m_underBattle.EventOnRewardBtnClick += OnRewardBtnClick;
		m_underTeam.EventOnBattleBtnClick += OnTeamBtnClick;
		m_fightInfoWatchBtn.onClick.AddListener(OnFightInfoBtnClick);
		m_fightInfoPanel = m_fightInfoGroup.AddComponent<GuildExpeditFightInfoPanel>();
		m_complete.gameObject.AddComponent<GuildExpeditCompletePanel>();
		m_playerPanel = m_playerGroup.gameObject.AddComponent<GuildExpeditPlayerPanel>();
		m_playerPanel.EventOnItemClick += OnPlayerItemClick;
		m_heroWrap.Init(m_staticHeroWrap);
	}

	public void UpdateBossInfo(ConfigDataGuildExpeditionBossInfo _1)
	{
		if (m_bossInfo != _1 && _1 != null)
		{
			m_heroWrap.SetActor(_1.Spine, EFlatActorRootType.GuildExpeditUI, EFlatActorResourceType.Picture);
			m_heroWrap.SetNormalColor();
		}
		m_bossInfo = _1;
		GuildUIUtil.SetCanvasGroupState(m_canvasGroup, true, true);
		m_stateCtrl.SetToUIStateExtra("Show");
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (_1 != null && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null && projectUPlayerContext.GamePlayer._0024HSd() != null)
		{
			ILBExpeditionBossBase iLBExpeditionBossBase = projectUPlayerContext.GamePlayer._0024HSd()._0024vwc()?._0024Ewc(_1.ID);
			GuildExpeditBossState expeditBossState = GuildUIUtilExpedit.GetExpeditBossState(_1.ID);
			m_lbBoss = iLBExpeditionBossBase;
			m_combatStage.SetActiveSafely(expeditBossState == GuildExpeditBossState.waitFight);
			m_stateTxt.text = expeditBossState switch
			{
				GuildExpeditBossState.fighting => ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildExpeditUnderway), 
				GuildExpeditBossState.waitFight => ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildExpeditPrepared), 
				_ => ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildExpeditEnd), 
			};
			UpdateTime();
			InvokeRepeating("UpdateTime", 0f, 1f);
			string text = ConfigDataUtils._0024kGb(_1.NameStrKey);
			m_bossBattle.text = _1.Fight.ToString();
			m_bossNametxt.text = text;
			m_bossValuetxt.text = ConfigDataUtils._0024kGb(_1.LevelDescStrKey);
			int num = iLBExpeditionBossBase?._0024xVc() ?? 0;
			m_teamBattle.text = num.ToString();
			m_bossBattleTarget.text = _1.Fight.ToString();
			m_bossSlider.value = (float)num / ((float)_1.Fight * 1f);
			m_underGroup.SetToUIStateExtra((expeditBossState == GuildExpeditBossState.waitFight) ? "Team" : "Battle");
			if (expeditBossState == GuildExpeditBossState.waitFight)
			{
				m_underTeam.UpdateBossCrusadeInfo(_1, iLBExpeditionBossBase, expeditBossState);
			}
			else
			{
				m_underBattle.UpdateBossCrusadeInfo(_1, iLBExpeditionBossBase, expeditBossState);
			}
			m_playerPanel.ShowPlayers(_1);
		}
	}

	public void ShowRewardPanel(List<BagItem> _1)
	{
		m_complete.GetComponent<GuildExpeditCompletePanel>().ShowCompleteInfo(m_bossInfo, _1);
	}

	public void Close()
	{
		GuildUIUtil.SetCanvasGroupState(m_canvasGroup, false, true);
		CancelInvoke();
	}

	private void UpdateTime()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (m_bossInfo != null && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null && projectUPlayerContext.GamePlayer._0024HSd() != null && projectUPlayerContext.GamePlayer._0024HSd()._0024vwc() != null)
		{
			ILBExpeditionBossBase iLBExpeditionBossBase = projectUPlayerContext.GamePlayer._0024HSd()._0024vwc()._0024Ewc(m_bossInfo.ID);
			if (iLBExpeditionBossBase != null)
			{
				string text = UIUtility.TimeSpanToString3(iLBExpeditionBossBase._0024ZVc() - projectUPlayerContext.GetCurrServerTime(), "00:00:00");
				string text2 = UIUtility.TimeSpanToString3(iLBExpeditionBossBase._0024awc() - projectUPlayerContext.GetCurrServerTime(), "00:00:00");
				m_combatTimeTxt.text = text;
				m_underBattle.UpdateTime(text2);
			}
		}
	}

	private void OnBackBtnClick()
	{
		if (EventOnCloseBtnClick != null)
		{
			EventOnCloseBtnClick();
		}
	}

	private void OnRewardBtnClick()
	{
		if (EventOnGetBossRewardClick != null)
		{
			EventOnGetBossRewardClick(m_bossInfo.ID);
		}
	}

	private void OnTeamBtnClick()
	{
		if (EventOnTeamBtnClick != null)
		{
			EventOnTeamBtnClick(m_bossInfo);
		}
	}

	private void OnExplainBtnClick()
	{
		if (EventOnExplainBtnClick != null)
		{
			EventOnExplainBtnClick();
		}
	}

	private void OnBossItemPreviewBtnClick()
	{
		m_bossItemPreview.gameObject.SetActiveSafely(_1: true);
		m_bossItemPreview.ShowRewardPreview(m_bossInfo);
	}

	private void OnFightInfoBtnClick()
	{
		m_fightInfoPanel.SetActiveSafely(_1: true);
		m_fightInfoPanel.UpdateDynamicInfo(m_bossInfo);
	}

	private void OnPlayerItemClick(GuildMemberInfo _1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(_1);
		}
	}
}
