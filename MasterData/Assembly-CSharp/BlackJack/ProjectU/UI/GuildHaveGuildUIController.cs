using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildHaveGuildUIController : UIControllerBase
{
	private IGuild m_curGuild;

	public List<GuildMemberInfo> m_memberListInfo;

	private GuildMemberInfo m_selectInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CanvasGroup m_canvasGroup;

	[AutoBind("./Detail/DetailLeft/Detail/ChangeNameButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_changeAnnounceBtn;

	[AutoBind("./Detail/DetailLeft/Detail/InputField", AutoBindAttribute.InitState.NotInit, false)]
	public InputField m_changeAnnouceInput;

	[AutoBind("./Detail/DetailLeft/Detail/TempButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_tempBlockBtn;

	[AutoBind("./Detail/DetailLeft/Detail/Member/Numbers/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_memberNum;

	[AutoBind("./Detail/DetailLeft/Detail/Member/Combat/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_combatNum;

	[AutoBind("./Detail/DetailLeft/Detail/Image/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt;

	[AutoBind("./Detail/DetailLeft/Detail/Image/ChangeNameButton (1)", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_changeBtn;

	[AutoBind("./Detail/DetailLeft/Detail/ButtonGroup/StoreButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_storeBtn;

	[AutoBind("./Detail/DetailLeft/Detail/ButtonGroup/TaskButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_taskBtn;

	[AutoBind("./Detail/DetailLeft/Detail/ButtonGroup/ActiveButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_activeBtn;

	[AutoBind("./Detail/DetailLeft/Detail/ButtonGroup/MemorabiliaButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_memoryBtn;

	[AutoBind("./Detail/DetailLeft/Detail/ButtonGroup/AcievementButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_achieveBtn;

	[AutoBind("./Detail/DetailLeft/Detail/ButtonGroup/RankButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rankBtn;

	[AutoBind("./Detail/DetailLeft/Detail/ButtonGroup/UnionBattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_unionBattleBtn;

	[AutoBind("./Detail/DetailLeft/Detail/ButtonGroup/ResearchRankButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_researchBtn;

	[AutoBind("./Detail/DetailLeft/Detail/Member/UnionBattleSymbolGroup/StarParent", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_guildBattleStarParent;

	[AutoBind("./Detail/DetailLeft/Detail/Member/UnionBattleSymbolGroup/SymbolImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_guildBattleGradeIcon;

	[AutoBind("./Detail/DetailLeft/Detail/Member/UnionBattleSymbolGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_guildBattleGradeTipBtn;

	[AutoBind("./Detail/DetailLeft/Detail/ButtonGroup/UnionBattleButton/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unionBattlStage;

	[AutoBind("./Detail/DetailRight/BGImages/ToggleGrayGroup/Numbers", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_memberBtn;

	[AutoBind("./Detail/DetailRight/Panels", AutoBindAttribute.InitState.NotInit, false)]
	public CanvasGroup m_memberPanel;

	[AutoBind("./Detail/DetailRight/BGImages/ToggleGrayGroup/Dynamic", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_dynamicBtn;

	[AutoBind("./Detail/DetailRight/ActiveChatListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public CanvasGroup m_dynamicPanel;

	[AutoBind("./Detail/DetailRight/Panels/ApplyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_applyBtn;

	[AutoBind("./Detail/DetailRight/Panels/Recruit Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_recruitBtn;

	[AutoBind("./Detail/DetailRight/SpeedUpButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_speedUpBtn;

	[AutoBind("./Detail/DetailRight/Panels/ApplyButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_applyRedmark;

	[AutoBind("./Detail/DetailRight/Panels/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_scrollPool;

	[AutoBind("./Detail/DetailRight/Panels/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollView;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainButton;

	[AutoBind("./MainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_mainButton;

	public event Action<GuildMemberInfo> EventOnItemClick;

	public event Action<string> EventOnChangeAnnounceClick;

	public event Action EventOnMissionBtnClick;

	public event Action EventOnExpeditBtnClick;

	public event Action EventOnStoreBtnClick;

	public event Action EventOnRankBtnClick;

	public event Action EventOnApplyBtnClick;

	public event Action EventOnRecruitBtnClick;

	public event Action EventOnGuildMemoryBtnClick;

	public event Action EventOnGuildAchievementClick;

	public event Action EventOnGuildDynamicClick;

	public event Action EventOnGuildListClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_changeAnnouceInput.characterLimit = GuildUIUtil.AnnounceCharacterLimit();
		m_taskBtn.onClick.AddListener(OnMissionBtnClick);
		m_activeBtn.onClick.AddListener(OnActiveBtnClick);
		m_storeBtn.onClick.AddListener(OnStoreBtnClick);
		m_rankBtn.OnClick.AddListener(OnRankBtnClick);
		m_applyBtn.onClick.AddListener(OnApplyBtnClick);
		m_recruitBtn.OnClick.AddListener(OnRecruitBtnClick);
		m_achieveBtn.onClick.AddListener(OnAchievementBtnClick);
		m_memoryBtn.onClick.AddListener(OnMemoryBtnClick);
		m_changeAnnounceBtn.onClick.AddListener(OnSubmitAnnounce);
		m_tempBlockBtn.SetActiveSafely(_1: false);
		m_memberBtn.onClick.AddListener(OnShowMemeberListClick);
		m_dynamicBtn.onClick.AddListener(OnShowDynamicListClick);
		GameObjectUtility.AddControllerToGameObject<GuildMemberItemScrollUIController>(m_scrollPool.poolInfo[0].prefab);
		m_scrollPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_scrollPool.CreatePools();
	}

	public void PlayShowState(bool _1 = false)
	{
		if (m_stateCtrl != null && !m_stateCtrl.CheckCurrentUIStatePlaying("Show"))
		{
			m_stateCtrl.SetToUIStateExtra("Show", _1: false, _1);
		}
	}

	public UIProcess CreateUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void Close()
	{
		Debug.Log("Guild GuildHaveGuildUIController Close");
		GuildUIUtil.SetCanvasGroupState(m_canvasGroup, false, true);
	}

	public void ShowGuildInfo(IGuild _1, List<GuildMemberInfo> _1, bool _1 = true)
	{
		Debug.Log("Guild GuildHaveGuildUIController ShowGuildInfo");
		m_memberListInfo = _1;
		m_curGuild = _1;
		GuildUIUtil.SetCanvasGroupState(m_canvasGroup, true, true);
		m_memberBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra("On");
		m_dynamicBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra("Off");
		GuildUIUtil.SetCanvasGroupState(m_dynamicPanel, false, true);
		GuildUIUtil.SetCanvasGroupState(m_memberPanel, true, true);
		m_speedUpBtn.SetActiveSafely(_1: false);
		ShowInfo(_1);
		ShowList(_1, _1);
	}

	public void ShowGuildDynamic()
	{
		GuildUIUtil.SetCanvasGroupState(m_canvasGroup, true, true);
		m_memberBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra("Off");
		m_dynamicBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra("On");
		GuildUIUtil.SetCanvasGroupState(m_dynamicPanel, true, true);
		GuildUIUtil.SetCanvasGroupState(m_memberPanel, false, true);
		m_speedUpBtn.SetActiveSafely(_1: true);
	}

	public void ShowInfo(IGuild _1)
	{
		if (_1 != null && GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			bool flag = _1._0024DBC().Summary != null && projectUPlayerContext.GamePlayer._0024ojD() == _1._0024DBC().Summary.UserId;
			bool flag2 = GuildUIUtil.GetTitleByUserId(projectUPlayerContext.GamePlayer._0024ojD()) == GuildTitle.ViceChairman;
			bool flag3 = projectUPlayerContext.GetCurrServerTime() < _1._0024jbC();
			m_changeBtn.SetActiveSafely(flag & flag3);
			m_changeAnnounceBtn.SetActiveSafely(flag);
			m_changeAnnouceInput.interactable = flag;
			m_applyBtn.SetActiveSafely(flag | flag2);
			m_recruitBtn.SetActiveSafely(flag | flag2);
			m_applyRedmark.SetActiveSafely(GuildUIRedPoint.HaveApplyListRedMark());
			GuildBattleMainUIUtil.ShowGuildBattleGrade(m_guildBattleStarParent, m_guildBattleGradeIcon, null);
			UpdateUnionBattleStage();
			m_memberNum.text = GuildUIUtil.GetGuildMemberStr(_1._0024EcC().MemberCount);
			m_combatNum.text = _1._0024EcC().Fight.ToString();
			m_changeAnnouceInput.text = _1._0024EcC().Announcement;
			m_nameTxt.text = _1._0024EcC().GuildName;
		}
	}

	public void ShowList(List<GuildMemberInfo> _1, bool _1)
	{
		m_selectInfo = null;
		int num = _1?.Count ?? 0;
		m_scrollView.totalCount = num;
		if (!_1 && num > 0)
		{
			Vector2 normalizedPosition = m_scrollView.normalizedPosition;
			int num2 = ((m_scrollView.StartItemIndex < num - 1) ? m_scrollView.StartItemIndex : 0);
			m_scrollView.RefillCells(num2, _1: false);
			m_scrollView.normalizedPosition = normalizedPosition;
		}
		else
		{
			m_scrollView.RefillCells();
		}
	}

	private void UpdateSelectInfo(GuildMemberInfo _1)
	{
		m_selectInfo = _1;
		RectTransform content = m_scrollView.content;
		for (int i = 0; i < content.childCount; i++)
		{
			content.GetChild(i).GetComponent<GuildMemberItemScrollUIController>().UpdateSelect(m_selectInfo);
		}
	}

	private void UpdateUnionBattleStage()
	{
		string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildBattleMainStageNotApply);
		GuildBattleStage stage = GuildBattleMainUIUtil.GetStage();
		if (GuildBattleMainUIUtil.isMatch())
		{
			text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildBattleMainStageMatch);
		}
		else if (GuildBattleMainUIUtil.isDeploy())
		{
			text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildBattleMainStageDeploy);
		}
		else if (GuildBattleMainUIUtil.isDeployFinish())
		{
			text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildBattleBalance);
		}
		else if (GuildBattleMainUIUtil.isBattle())
		{
			switch (stage)
			{
			case GuildBattleStage.Battle_1:
				text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildBattleMainStageBattle), UIUtility.GetSingleChineseNumber(1));
				break;
			case GuildBattleStage.Battle_2:
				text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildBattleMainStageBattle), UIUtility.GetSingleChineseNumber(2));
				break;
			case GuildBattleStage.Battle_3:
				text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildBattleMainStageBattle), UIUtility.GetSingleChineseNumber(3));
				break;
			case GuildBattleStage.Battle_4:
				text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildBattleMainStageBattle), UIUtility.GetSingleChineseNumber(4));
				break;
			}
		}
		else if (GuildBattleMainUIUtil.isBattleFinish())
		{
			text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildBattleBalance);
		}
		else if (GuildBattleMainUIUtil.IsApply())
		{
			text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildBattleMainStageApply);
		}
		m_unionBattlStage.text = text;
	}

	private void OnSubmitAnnounce()
	{
		string text = m_changeAnnouceInput.text;
		int num = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_GuildAnnounceMaxLength);
		int length = ((text.Length > num) ? num : text.Length);
		text = text.Substring(0, length);
		m_changeAnnouceInput.text = text;
		if (EventOnChangeAnnounceClick != null)
		{
			EventOnChangeAnnounceClick(m_changeAnnouceInput.text);
		}
	}

	private void OnMissionBtnClick()
	{
		if (EventOnMissionBtnClick != null)
		{
			EventOnMissionBtnClick();
		}
	}

	private void OnActiveBtnClick()
	{
		if (EventOnExpeditBtnClick != null)
		{
			EventOnExpeditBtnClick();
		}
	}

	private void OnStoreBtnClick()
	{
		if (EventOnStoreBtnClick != null)
		{
			EventOnStoreBtnClick();
		}
	}

	private void OnRankBtnClick()
	{
		if (EventOnRankBtnClick != null)
		{
			EventOnRankBtnClick();
		}
	}

	private void OnApplyBtnClick()
	{
		if (EventOnApplyBtnClick != null)
		{
			EventOnApplyBtnClick();
		}
	}

	private void OnRecruitBtnClick()
	{
		if (EventOnRecruitBtnClick != null)
		{
			EventOnRecruitBtnClick();
		}
	}

	private void OnMemoryBtnClick()
	{
		if (EventOnGuildMemoryBtnClick != null)
		{
			EventOnGuildMemoryBtnClick();
		}
	}

	private void OnAchievementBtnClick()
	{
		if (EventOnGuildAchievementClick != null)
		{
			EventOnGuildAchievementClick();
		}
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		GuildMemberItemScrollUIController component = _1.GetComponent<GuildMemberItemScrollUIController>();
		component.Init(component);
		component.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnUIItemNeedFill));
		component.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemClick, new Action<UIControllerBase>(OnUIItemClick));
	}

	private void OnUIItemNeedFill(UIControllerBase _1)
	{
		GuildMemberItemScrollUIController guildMemberItemScrollUIController = _1 as GuildMemberItemScrollUIController;
		GuildMemberInfo guildMemberInfo = ((m_memberListInfo != null && m_memberListInfo.Count > guildMemberItemScrollUIController.ItemIndex) ? m_memberListInfo.get_Item(guildMemberItemScrollUIController.ItemIndex) : null);
		guildMemberItemScrollUIController.UpdateInfo(guildMemberInfo);
		guildMemberItemScrollUIController.UpdateSelect(m_selectInfo);
	}

	private void OnUIItemClick(UIControllerBase _1)
	{
		GuildMemberItemScrollUIController guildMemberItemScrollUIController = _1 as GuildMemberItemScrollUIController;
		GuildMemberInfo guildMemberInfo = ((m_memberListInfo != null && m_memberListInfo.Count > guildMemberItemScrollUIController.ItemIndex) ? m_memberListInfo.get_Item(guildMemberItemScrollUIController.ItemIndex) : null);
		UpdateSelectInfo(guildMemberInfo);
		if (EventOnItemClick != null)
		{
			EventOnItemClick(guildMemberInfo);
		}
	}

	private void OnShowMemeberListClick()
	{
		if (m_memberPanel.alpha != 1f && EventOnGuildListClick != null)
		{
			EventOnGuildListClick();
		}
	}

	private void OnShowDynamicListClick()
	{
		if (m_dynamicPanel.alpha != 1f && EventOnGuildDynamicClick != null)
		{
			EventOnGuildDynamicClick();
		}
	}
}
