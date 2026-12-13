using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameBetListUIController : UIControllerBase
{
	private List<string> m_botTopUsers;

	private Dictionary<string, int> m_myBotUsers;

	private Dictionary<string, BotGameDisplayInfo> m_botUserInfos;

	private Dictionary<string, UserSummary> m_usersSummarys;

	private List<BotGameBetListItemUIController> m_itemList = new List<BotGameBetListItemUIController>();

	private GameObjectPoolIns m_jettonPool = new GameObjectPoolIns();

	public Action ActionOnStoreBtnClick;

	public Action ActionOnRuleBtnClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./State", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_emptyState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./PageGroup/PageButton1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_preButton;

	[AutoBind("./PageGroup/PageButton2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_nextButton;

	[AutoBind("./ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_betListItemRoot;

	[AutoBind("./PageGroup/Page/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_pageText;

	[AutoBind("./PanelTitle/Bg1/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./ChouMaGroup/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_jettonRoot;

	[AutoBind("./ChouMaGroup/Content/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_jettonItem;

	[AutoBind("./PageGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_pageStateCtrl;

	[AutoBind("./JinLinXuanButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_storeBtn;

	[AutoBind("./GuiZeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_ruleBtn;

	[AutoBind("./KuiXingButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_kuiXingButton;

	[AutoBind("./RankButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rankRewardButton;

	public event Action<string> EventOnBetItemDetailButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemList.Clear();
		foreach (GameObject child in m_betListItemRoot.GetChildren())
		{
			BotGameBetListItemUIController botGameBetListItemUIController = GameObjectUtility.AddControllerToGameObject<BotGameBetListItemUIController>(child);
			botGameBetListItemUIController.EventOnDetailButtonClick += OnBetItemDetailButtonClick;
			m_itemList.Add(botGameBetListItemUIController);
		}
		m_jettonPool.Setup(m_jettonItem, m_jettonRoot);
		m_jettonItem.SetActiveSafely(_1: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void InitPanel(List<string> _1, Dictionary<string, int> _1, Dictionary<string, BotGameDisplayInfo> _1, Dictionary<string, UserSummary> _1)
	{
		m_botTopUsers = _1;
		m_myBotUsers = _1;
		m_botUserInfos = _1;
		m_usersSummarys = _1;
	}

	public void UpdatePanel(int _1, int _1)
	{
		m_pageText.SetTextSafely(UIUtility.GetChineseNumbers(_1 + 1));
		int num = _1 * m_itemList.Count;
		foreach (BotGameBetListItemUIController item in m_itemList)
		{
			if (num < m_botTopUsers.Count)
			{
				string text = m_botTopUsers.get_Item(num);
				if (!m_usersSummarys.TryGetValue(text, out var value))
				{
					item.SetActiveSafely(_1: false);
					continue;
				}
				if (!m_botUserInfos.TryGetValue(text, out var value2))
				{
					item.SetActiveSafely(_1: false);
					continue;
				}
				item.SetActiveSafely(_1: true);
				item.UpdateItem(num, text, value, value2, m_myBotUsers.ContainsKey(text) ? m_myBotUsers.get_Item(text) : 0);
			}
			else
			{
				item.SetActiveSafely(_1: false);
			}
			num++;
		}
		m_preButton.SetActiveSafely(_1 > 0);
		m_nextButton.SetActiveSafely((_1 + 1) * 5 < m_botTopUsers.Count);
		m_jettonPool.Deactive();
		for (int i = 0; i < BotGameUtility.GetTotalBotPointCount() - _1; i++)
		{
			bool _2 = false;
			m_jettonPool.Allocate(out _2);
		}
		CommonUIStateController emptyState = m_emptyState;
		List<string> botTopUsers = m_botTopUsers;
		emptyState.SetToUIStateExtra((botTopUsers != null && botTopUsers.Count == 0) ? "Empty" : "Normal");
	}

	public void UpdateTime()
	{
		DateTime dateTime = GameStaticVar.gamePlayer._0024wfD()._0024sfb();
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (dateTime > currServerTime)
		{
			m_timeText.SetTextSafely(UIUtility.TimeSpanToString(dateTime - currServerTime));
		}
		else
		{
			m_timeText.SetTextSafely(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildBattleStageEndTip));
		}
	}

	public void SwitchPage(bool _1)
	{
		m_pageStateCtrl.SetToUIStateExtra(_1 ? "Next" : "Pre");
	}

	private void OnBetItemDetailButtonClick(string _1)
	{
		if (EventOnBetItemDetailButtonClick != null)
		{
			EventOnBetItemDetailButtonClick(_1);
		}
	}
}
