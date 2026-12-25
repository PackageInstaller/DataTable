using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.Guild.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildExpeditUIController : UIControllerBase
{
	private List<GuildExpeditionFightInfo> m_tempFightInfoList = new List<GuildExpeditionFightInfo>();

	private ConfigDataGuildExpeditionBossInfo m_bossInfo;

	private Transform[] m_dropItems = new Transform[3];

	private Color m_weakColor = new Color(158f / 255f, 139f / 255f, 81f / 255f, 1f);

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CanvasGroup m_canvasGroup;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Char", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroWrap;

	[AutoBind("./Char/CharImg", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActor m_staticHeroWrap;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBGButton;

	[AutoBind("./TopRoot/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./TopRoot/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainButton;

	[AutoBind("./Detail/BGImage/TeamGroup/BGImages/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_dropItem1;

	[AutoBind("./Detail/BGImage/TeamGroup/BGImages/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_dropItem2;

	[AutoBind("./Detail/BGImage/TeamGroup/BGImages/Item3", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_dropItem3;

	[AutoBind("./Detail/LeaderWeakness/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_weakGroup;

	[AutoBind("./Detail/BattleGroup/Item1/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bossBattle;

	[AutoBind("./Detail/BattleGroup/Item2/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_teamBattle;

	[AutoBind("./Detail/BattleGroup/Item1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bossName1txt;

	[AutoBind("./Detail/BattleGroup/Item1/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bossName2txt;

	[AutoBind("./Detail/BattleGroup/Item2/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_teamNametxt;

	[AutoBind("./Detail/BattleGroup/Item2/UporDown/Down", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_teamBattleDown;

	[AutoBind("./Detail/BattleGroup/Item2/UporDown/Up", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_teamBattleUp;

	[AutoBind("./Detail/OnTheMove/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_teamDynamicPool;

	[AutoBind("./Detail/OnTheMove/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ChatLoopVerticalScrollRect m_teamDynamicView;

	[AutoBind("./Detail/OnTheMove/ScrollView/Viewport/NoneTip", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_teamDynamicNone;

	[AutoBind("./Detail/CombatStage", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_combatStage;

	[AutoBind("./CrusadeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_crusade;

	[AutoBind("./CompletePanel", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_complete;

	[AutoBind("./TeamButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_teamBtn;

	[AutoBind("./TeamButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_teamState;

	public event Action<int> EventOnGetBossRewardClick;

	public event Action EventOnCloseBtnClick;

	public event Action EventOnExplainBtnClick;

	public event Action<ConfigDataGuildExpeditionBossInfo> EventOnTeamBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backButton.onClick.AddListener(OnBackBtnClick);
		m_explainButton.onClick.AddListener(OnExplainBtnClick);
		m_teamBtn.onClick.AddListener(OnTeamBtnClick);
		m_teamDynamicPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_teamDynamicPool.CreatePools();
		m_dropItems[0] = m_dropItem1;
		m_dropItems[1] = m_dropItem2;
		m_dropItems[2] = m_dropItem3;
		m_crusade.gameObject.AddComponent<GuildExpeditCrusadeGroup>().EventOnRewardBtnClick += OnRewardBtnClick;
		m_complete.gameObject.AddComponent<GuildExpeditCompletePanel>();
		m_heroWrap.Init(m_staticHeroWrap);
	}

	public void UpdateBossInfo(ConfigDataGuildExpeditionBossInfo p1)
	{
		if (m_bossInfo != p1 && p1 != null)
		{
			m_heroWrap.SetActor(p1.Spine, EFlatActorRootType.GuildExpeditUI, EFlatActorResourceType.Picture);
			m_heroWrap.SetNormalColor();
		}
		m_bossInfo = p1;
		GuildUIUtil.SetCanvasGroupState(m_canvasGroup, p2: true);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (p1 == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || projectUPlayerContext.GamePlayer._0024oyd() == null)
		{
			return;
		}
		IGuild guild = projectUPlayerContext.GamePlayer._0024oyd();
		ILBExpeditionBossBase iLBExpeditionBossBase = guild._0024mBC()?._0024VbC(p1.ID);
		GuildExpeditBossState expeditBossState = GuildUIUtilExpedit.GetExpeditBossState(p1.ID);
		bool flag = iLBExpeditionBossBase?._0024SbC(projectUPlayerContext.GamePlayer._0024qkD()) ?? false;
		if (iLBExpeditionBossBase != null)
		{
			_ = !iLBExpeditionBossBase._0024sbC(projectUPlayerContext.GamePlayer._0024qkD());
		}
		else
			_ = 0;
		RepeatedField<ExpeditionCondInfo> condList = p1.CondList;
		for (int i = 0; i < m_weakGroup.childCount; i++)
		{
			Transform child = m_weakGroup.GetChild(i);
			child.SetActiveSafely(i < condList.Count);
			SetWeakInfo(child, (i < condList.Count) ? condList.get_Item(i) : null);
		}
		string text = ConfigDataUtils._0024Shb(p1.NameStrKey);
		m_bossBattle.text = p1.Fight.ToString();
		int num = iLBExpeditionBossBase?._0024obC() ?? 0;
		m_teamBattle.text = num.ToString();
		m_teamBattleDown.SetActiveSafely(p1.Fight > num);
		m_teamBattleUp.SetActiveSafely(p1.Fight <= num);
		m_bossName1txt.text = ((text.Length > 0) ? text.Substring(0, 1) : string.Empty);
		m_bossName2txt.text = ((text.Length > 1) ? text.Substring(1, text.Length - 1) : string.Empty);
		m_teamNametxt.text = guild._0024RBC();
		m_teamDynamicView.content.anchoredPosition = new Vector2(m_teamDynamicView.content.anchoredPosition.x, 0f);
		UpdateDynamicInfo();
		m_teamBtn.interactable = expeditBossState == GuildExpeditBossState.waitFight && !flag;
		string p2;
		if (m_teamBtn.interactable)
		{
			p2 = "chuzhan";
		}
		else
		{
			p2 = (flag ? "yichuzhan" : "chuzhanGray");
		}
		m_teamState.SetToUIStateExtra(p2);
		m_teamState.SetActiveSafely(expeditBossState == GuildExpeditBossState.waitFight);
		m_combatStage.SetActiveSafely(expeditBossState == GuildExpeditBossState.waitFight);
		m_crusade.SetActiveSafely(CanShowCrusade(expeditBossState));
		UpdateTime();
		InvokeRepeating("UpdateTime", 0f, 1f);
		m_crusade.GetComponent<GuildExpeditCrusadeGroup>().UpdateBossCrusadeInfo(p1, iLBExpeditionBossBase, expeditBossState);
		CommonLogicUtil.ConvertDropIdToBagItemBase(p1.DropReward, out var p3);
		for (int j = 0; j < m_dropItems.Length; j++)
		{
			m_dropItems[j].SetActiveSafely(j < p3.Count);
			if (j < p3.Count)
			{
				CommonItemIconUIController commonItemIconUIController = m_dropItems[j].GetComponentInChildren<CommonItemIconUIController>();
				if (null == commonItemIconUIController)
				{
					commonItemIconUIController = UIUtility.AttachCommonItemIconCtrl(m_dropItems[j], p2: true, p3: false);
				}
				commonItemIconUIController.SetItemInfo(p3.get_Item(j), p3.get_Item(j).m_count > 0);
			}
		}
	}

	public void UpdateDynamicInfo(bool p1 = true)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && projectUPlayerContext.GamePlayer._0024oyd() != null)
		{
			ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = projectUPlayerContext.GamePlayer._0024oyd()._0024mBC();
			ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase._0024VbC((m_bossInfo != null) ? m_bossInfo.ID : 0);
			if (iLBGuildExpeditionActivityBase != null && iLBExpeditionBossBase != null)
			{
				int num = GetFightInfoList(iLBExpeditionBossBase)?.Count ?? 0;
				m_teamDynamicView.totalCount = num;
				m_teamDynamicView.RefillCellsFromEnd(p1);
				m_teamDynamicNone.SetActiveSafely(num <= 0);
			}
		}
	}

	public void ShowRewardPanel(List<BagItem> p1)
	{
		m_complete.GetComponent<GuildExpeditCompletePanel>().ShowCompleteInfo(m_bossInfo, p1);
	}

	public void Close()
	{
		GuildUIUtil.SetCanvasGroupState(m_canvasGroup, p2: false);
		CancelInvoke();
	}

	public static bool CanShowCrusade(GuildExpeditBossState p1)
	{
		if (p1 != GuildExpeditBossState.fighting && p1 != GuildExpeditBossState.rewarding && p1 != GuildExpeditBossState.lastRewarding)
		{
			return p1 == GuildExpeditBossState.rewarded;
		}
		return true;
	}

	private void UpdateTime()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (m_bossInfo != null && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null && projectUPlayerContext.GamePlayer._0024oyd() != null && projectUPlayerContext.GamePlayer._0024oyd()._0024mBC() != null)
		{
			ILBExpeditionBossBase iLBExpeditionBossBase = projectUPlayerContext.GamePlayer._0024oyd()._0024mBC()._0024VbC(m_bossInfo.ID);
			if (iLBExpeditionBossBase != null)
			{
				bool flag = iLBExpeditionBossBase?._0024SbC(projectUPlayerContext.GamePlayer._0024qkD()) ?? false;
				string p = UIUtility.TimeSpanToString3(iLBExpeditionBossBase._0024QbC() - projectUPlayerContext.GetCurrServerTime(), "00:00:00");
				string p2 = UIUtility.TimeSpanToString3(iLBExpeditionBossBase._0024rbC() - projectUPlayerContext.GetCurrServerTime(), "00:00:00");
				string arg = UIUtility.AddColorTag(p, new Color32(25, 242, 90, byte.MaxValue));
				m_combatStage.Find("Text").GetComponent<Text>().text = ((!flag) ? string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildExpeditPrepare), arg) : string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildExpeditFight), arg));
				m_crusade.GetComponent<GuildExpeditCrusadeGroup>().UpdateTime(p2);
			}
		}
	}

	private void SetWeakInfo(Transform p1, ExpeditionCondInfo p2)
	{
		if (!(null == p1) && p2 != null)
		{
			Image component = p1.Find("IconImage").GetComponent<Image>();
			Text component2 = p1.Find("Text").GetComponent<Text>();
			switch (p2.CondType)
			{
			case GuildExpeditionConditionType.GuildExpeditionConditionType_BattlePower:
			{
				ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo(126);
				component.sprite = AssetUtility.GetAsset<Sprite>(configDataPropertiesInfo.SmallIconImage);
				component2.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildExpeditTypeBattle);
				break;
			}
			case GuildExpeditionConditionType.GuildExpeditionConditionType_Career:
			{
				ConfigDataCareerShowInfo configDataCareerShowInfo = ConfigDataLoader.Instance.GetConfigDataCareerShowInfo(p2.P1);
				component.sprite = AssetUtility.GetAsset<Sprite>((configDataCareerShowInfo != null) ? configDataCareerShowInfo.CareerImg : "");
				component2.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildExpeditTypeCareer);
				break;
			}
			case GuildExpeditionConditionType.GuildExpeditionConditionType_Sign:
			{
				ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo(p2.P1);
				component.sprite = AssetUtility.GetAsset<Sprite>((configDataActorSignInfo != null) ? configDataActorSignInfo.RectIconPath : "");
				component2.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildExpeditTypeSign);
				break;
			}
			case GuildExpeditionConditionType.GuildExpeditionConditionType_SpecifiedCharacter:
				component.sprite = AssetUtility.GetAsset<Sprite>(GuildUIUtil.GetCircleHeadPath(p2.P1));
				component2.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildExpeditTypeCharacter);
				break;
			}
			component.rectTransform.sizeDelta = ((p2.CondType == GuildExpeditionConditionType.GuildExpeditionConditionType_SpecifiedCharacter) ? new Vector2(120f, 120f) : new Vector2(88f, 88f));
			Color color = ((p2.CondType == GuildExpeditionConditionType.GuildExpeditionConditionType_BattlePower || p2.CondType == GuildExpeditionConditionType.GuildExpeditionConditionType_Career) ? m_weakColor : Color.white);
			component.color = color;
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

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		p2.AddComponent<GuildExpeditDynamicItem>().EventOnScrollCellIndex += OnScrollCellIndex;
	}

	private void OnScrollCellIndex(GuildExpeditDynamicItem p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && projectUPlayerContext.GamePlayer._0024oyd() != null)
		{
			ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = projectUPlayerContext.GamePlayer._0024oyd()._0024mBC();
			ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase._0024VbC((m_bossInfo != null) ? m_bossInfo.ID : 0);
			if (iLBGuildExpeditionActivityBase != null && iLBExpeditionBossBase != null)
			{
				List<GuildExpeditionFightInfo> fightInfoList = GetFightInfoList(iLBExpeditionBossBase);
				p1.ShowDynamicInfo((fightInfoList.Count > p1.ItemIndex) ? fightInfoList.get_Item(p1.ItemIndex) : null);
			}
		}
	}

	private List<GuildExpeditionFightInfo> GetFightInfoList(ILBExpeditionBossBase p1)
	{
		m_tempFightInfoList.Clear();
		if (p1 == null)
		{
			return m_tempFightInfoList;
		}
		foreach (GuildExpeditionFightInfo item in p1._0024tbC())
		{
			if (GuildUIUtil.GetGuildMemeberInfoByUserId(item.UserId) != null)
			{
				m_tempFightInfoList.Add(item);
			}
		}
		return m_tempFightInfoList;
	}
}
