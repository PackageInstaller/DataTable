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

	public void UpdateBossInfo(ConfigDataGuildExpeditionBossInfo _1)
	{
		if (m_bossInfo != _1 && _1 != null)
		{
			m_heroWrap.SetActor(_1.Spine, EFlatActorRootType.GuildExpeditUI, EFlatActorResourceType.Picture);
			m_heroWrap.SetNormalColor();
		}
		m_bossInfo = _1;
		GuildUIUtil.SetCanvasGroupState(m_canvasGroup, true, true);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (_1 == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || projectUPlayerContext.GamePlayer._0024HSd() == null)
		{
			return;
		}
		IGuild guild = projectUPlayerContext.GamePlayer._0024HSd();
		ILBExpeditionBossBase iLBExpeditionBossBase = guild._0024vwc()?._0024Ewc(_1.ID);
		GuildExpeditBossState expeditBossState = GuildUIUtilExpedit.GetExpeditBossState(_1.ID);
		bool flag = iLBExpeditionBossBase?._0024Bwc(projectUPlayerContext.GamePlayer._0024PeD()) ?? false;
		if (iLBExpeditionBossBase != null)
		{
			_ = !iLBExpeditionBossBase._0024bwc(projectUPlayerContext.GamePlayer._0024PeD());
		}
		else
			_ = 0;
		RepeatedField<ExpeditionCondInfo> condList = _1.CondList;
		for (int i = 0; i < m_weakGroup.childCount; i++)
		{
			Transform child = m_weakGroup.GetChild(i);
			child.SetActiveSafely(i < condList.Count);
			SetWeakInfo(child, (i < condList.Count) ? condList.get_Item(i) : null);
		}
		string text = ConfigDataUtils._0024kGb(_1.NameStrKey);
		m_bossBattle.text = _1.Fight.ToString();
		int num = iLBExpeditionBossBase?._0024xVc() ?? 0;
		m_teamBattle.text = num.ToString();
		m_teamBattleDown.SetActiveSafely(_1.Fight > num);
		m_teamBattleUp.SetActiveSafely(_1.Fight <= num);
		m_bossName1txt.text = ((text.Length > 0) ? text.Substring(0, 1) : string.Empty);
		m_bossName2txt.text = ((text.Length > 1) ? text.Substring(1, text.Length - 1) : string.Empty);
		m_teamNametxt.text = guild._0024AWc();
		m_teamDynamicView.content.anchoredPosition = new Vector2(m_teamDynamicView.content.anchoredPosition.x, 0f);
		UpdateDynamicInfo();
		m_teamBtn.interactable = expeditBossState == GuildExpeditBossState.waitFight && !flag;
		string text2;
		if (m_teamBtn.interactable)
		{
			text2 = "chuzhan";
		}
		else
		{
			text2 = (flag ? "yichuzhan" : "chuzhanGray");
		}
		m_teamState.SetToUIStateExtra(text2);
		m_teamState.SetActiveSafely(expeditBossState == GuildExpeditBossState.waitFight);
		m_combatStage.SetActiveSafely(expeditBossState == GuildExpeditBossState.waitFight);
		m_crusade.SetActiveSafely(CanShowCrusade(expeditBossState));
		UpdateTime();
		InvokeRepeating("UpdateTime", 0f, 1f);
		m_crusade.GetComponent<GuildExpeditCrusadeGroup>().UpdateBossCrusadeInfo(_1, iLBExpeditionBossBase, expeditBossState);
		CommonLogicUtil.ConvertDropIdToBagItemBase(_1.DropReward, out var _2);
		for (int j = 0; j < m_dropItems.Length; j++)
		{
			m_dropItems[j].SetActiveSafely(j < _2.Count);
			if (j < _2.Count)
			{
				CommonItemIconUIController commonItemIconUIController = m_dropItems[j].GetComponentInChildren<CommonItemIconUIController>();
				if (null == commonItemIconUIController)
				{
					commonItemIconUIController = UIUtility.AttachCommonItemIconCtrl(m_dropItems[j], true, false);
				}
				commonItemIconUIController.SetItemInfo(_2.get_Item(j), _2.get_Item(j).m_count > 0);
			}
		}
	}

	public void UpdateDynamicInfo(bool _1 = true)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && projectUPlayerContext.GamePlayer._0024HSd() != null)
		{
			ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = projectUPlayerContext.GamePlayer._0024HSd()._0024vwc();
			ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase._0024Ewc((m_bossInfo != null) ? m_bossInfo.ID : 0);
			if (iLBGuildExpeditionActivityBase != null && iLBExpeditionBossBase != null)
			{
				int num = GetFightInfoList(iLBExpeditionBossBase)?.Count ?? 0;
				m_teamDynamicView.totalCount = num;
				m_teamDynamicView.RefillCellsFromEnd(_1);
				m_teamDynamicNone.SetActiveSafely(num <= 0);
			}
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

	public static bool CanShowCrusade(GuildExpeditBossState _1)
	{
		if (_1 != GuildExpeditBossState.fighting && _1 != GuildExpeditBossState.rewarding && _1 != GuildExpeditBossState.lastRewarding)
		{
			return _1 == GuildExpeditBossState.rewarded;
		}
		return true;
	}

	private void UpdateTime()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (m_bossInfo != null && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null && projectUPlayerContext.GamePlayer._0024HSd() != null && projectUPlayerContext.GamePlayer._0024HSd()._0024vwc() != null)
		{
			ILBExpeditionBossBase iLBExpeditionBossBase = projectUPlayerContext.GamePlayer._0024HSd()._0024vwc()._0024Ewc(m_bossInfo.ID);
			if (iLBExpeditionBossBase != null)
			{
				bool flag = iLBExpeditionBossBase?._0024Bwc(projectUPlayerContext.GamePlayer._0024PeD()) ?? false;
				string text = UIUtility.TimeSpanToString3(iLBExpeditionBossBase._0024ZVc() - projectUPlayerContext.GetCurrServerTime(), "00:00:00");
				string text2 = UIUtility.TimeSpanToString3(iLBExpeditionBossBase._0024awc() - projectUPlayerContext.GetCurrServerTime(), "00:00:00");
				string arg = UIUtility.AddColorTag(text, new Color32(25, 242, 90, byte.MaxValue));
				m_combatStage.Find("Text").GetComponent<Text>().text = ((!flag) ? string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildExpeditPrepare), arg) : string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildExpeditFight), arg));
				m_crusade.GetComponent<GuildExpeditCrusadeGroup>().UpdateTime(text2);
			}
		}
	}

	private void SetWeakInfo(Transform _1, ExpeditionCondInfo _1)
	{
		if (!(null == _1) && _1 != null)
		{
			Image component = _1.Find("IconImage").GetComponent<Image>();
			Text component2 = _1.Find("Text").GetComponent<Text>();
			switch (_1.CondType)
			{
			case GuildExpeditionConditionType.GuildExpeditionConditionType_BattlePower:
			{
				ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo(126);
				component.sprite = AssetUtility.GetAsset<Sprite>(configDataPropertiesInfo.SmallIconImage);
				component2.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildExpeditTypeBattle);
				break;
			}
			case GuildExpeditionConditionType.GuildExpeditionConditionType_Career:
			{
				ConfigDataCareerShowInfo configDataCareerShowInfo = ConfigDataLoader.Instance.GetConfigDataCareerShowInfo(_1.P1);
				component.sprite = AssetUtility.GetAsset<Sprite>((configDataCareerShowInfo != null) ? configDataCareerShowInfo.CareerImg : "");
				component2.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildExpeditTypeCareer);
				break;
			}
			case GuildExpeditionConditionType.GuildExpeditionConditionType_Sign:
			{
				ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo(_1.P1);
				component.sprite = AssetUtility.GetAsset<Sprite>((configDataActorSignInfo != null) ? configDataActorSignInfo.RectIconPath : "");
				component2.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildExpeditTypeSign);
				break;
			}
			case GuildExpeditionConditionType.GuildExpeditionConditionType_SpecifiedCharacter:
				component.sprite = AssetUtility.GetAsset<Sprite>(GuildUIUtil.GetCircleHeadPath(_1.P1));
				component2.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildExpeditTypeCharacter);
				break;
			}
			component.rectTransform.sizeDelta = ((_1.CondType == GuildExpeditionConditionType.GuildExpeditionConditionType_SpecifiedCharacter) ? new Vector2(120f, 120f) : new Vector2(88f, 88f));
			Color color = ((_1.CondType == GuildExpeditionConditionType.GuildExpeditionConditionType_BattlePower || _1.CondType == GuildExpeditionConditionType.GuildExpeditionConditionType_Career) ? m_weakColor : Color.white);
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

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		_1.AddComponent<GuildExpeditDynamicItem>().EventOnScrollCellIndex += OnScrollCellIndex;
	}

	private void OnScrollCellIndex(GuildExpeditDynamicItem _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && projectUPlayerContext.GamePlayer._0024HSd() != null)
		{
			ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = projectUPlayerContext.GamePlayer._0024HSd()._0024vwc();
			ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase._0024Ewc((m_bossInfo != null) ? m_bossInfo.ID : 0);
			if (iLBGuildExpeditionActivityBase != null && iLBExpeditionBossBase != null)
			{
				List<GuildExpeditionFightInfo> fightInfoList = GetFightInfoList(iLBExpeditionBossBase);
				_1.ShowDynamicInfo((fightInfoList.Count > _1.ItemIndex) ? fightInfoList.get_Item(_1.ItemIndex) : null);
			}
		}
	}

	private List<GuildExpeditionFightInfo> GetFightInfoList(ILBExpeditionBossBase _1)
	{
		m_tempFightInfoList.Clear();
		if (_1 == null)
		{
			return m_tempFightInfoList;
		}
		foreach (GuildExpeditionFightInfo item in _1._0024cwc())
		{
			if (GuildUIUtil.GetGuildMemeberInfoByUserId(item.UserId) != null)
			{
				m_tempFightInfoList.Add(item);
			}
		}
		return m_tempFightInfoList;
	}
}
