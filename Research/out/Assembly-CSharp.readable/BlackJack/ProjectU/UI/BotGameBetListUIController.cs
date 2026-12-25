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

	[AutoBind("./TianXiaKuiShouButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_popularityWinnersButton;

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
		m_jettonItem.SetActiveSafely(p2: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void InitPanel(List<string> p1, Dictionary<string, int> p2, Dictionary<string, BotGameDisplayInfo> p3, Dictionary<string, UserSummary> p4)
	{
		m_botTopUsers = p1;
		m_myBotUsers = p2;
		m_botUserInfos = p3;
		m_usersSummarys = p4;
	}

	public void UpdatePanel(int p1, int p2)
	{
		m_pageText.SetTextSafely(UIUtility.GetChineseNumbers(p1 + 1));
		int num = p1 * m_itemList.Count;
		foreach (BotGameBetListItemUIController item in m_itemList)
		{
			if (num < m_botTopUsers.Count)
			{
				string text = m_botTopUsers.get_Item(num);
				if (!m_usersSummarys.TryGetValue(text, out var value))
				{
					item.SetActiveSafely(p2: false);
					continue;
				}
				if (!m_botUserInfos.TryGetValue(text, out var value2))
				{
					item.SetActiveSafely(p2: false);
					continue;
				}
				item.SetActiveSafely(p2: true);
				item.UpdateItem(num, text, value, value2, m_myBotUsers.ContainsKey(text) ? m_myBotUsers.get_Item(text) : 0);
			}
			else
			{
				item.SetActiveSafely(p2: false);
			}
			num++;
		}
		m_preButton.SetActiveSafely(p1 > 0);
		m_nextButton.SetActiveSafely((p1 + 1) * 5 < m_botTopUsers.Count);
		m_jettonPool.Deactive();
		for (int i = 0; i < BotGameUtility.GetTotalBotPointCount() - p2; i++)
		{
			bool p3 = false;
			m_jettonPool.Allocate(out p3);
		}
		CommonUIStateController emptyState = m_emptyState;
		List<string> botTopUsers = m_botTopUsers;
		emptyState.SetToUIStateExtra((botTopUsers != null && botTopUsers.Count == 0) ? "Empty" : "Normal");
	}

	public void UpdateTime()
	{
		DateTime dateTime = GameStaticVar.gamePlayer._0024WlD()._0024ZFb();
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (dateTime > currServerTime)
		{
			m_timeText.SetTextSafely(UIUtility.TimeSpanToString(dateTime - currServerTime));
		}
		else
		{
			m_timeText.SetTextSafely(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleStageEndTip));
		}
	}

	public void SwitchPage(bool p1)
	{
		m_pageStateCtrl.SetToUIStateExtra(p1 ? "Next" : "Pre");
	}

	private void OnBetItemDetailButtonClick(string p1)
	{
		if (EventOnBetItemDetailButtonClick != null)
		{
			EventOnBetItemDetailButtonClick(p1);
		}
	}
}
