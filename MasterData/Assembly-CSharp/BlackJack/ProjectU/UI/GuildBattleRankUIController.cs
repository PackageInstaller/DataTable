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

public class GuildBattleRankUIController : RankingListUIController
{
	private List<UserSummary> m_summaryList;

	private List<int> m_scoreList;

	private GameObjectPool<GuildBattleRankTabUIController> m_togglePool = new GameObjectPool<GuildBattleRankTabUIController>();

	private List<Text> m_titleName;

	[AutoBind("./PanelTitle/TitleText4 (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text TitleName1;

	[AutoBind("./PanelTitle/TitleText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text TitleName2;

	[AutoBind("./PanelTitle/TitleText4", AutoBindAttribute.InitState.NotInit, false)]
	public Text TitleName3;

	[AutoBind("./Margin/ToggleScrollRect/ViewPort/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleGroup ToggleRoot;

	[AutoBind("./Margin/ToggleScrollRect/ViewPort/ToggleGroup/BattleToggle", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject ToggleItem;

	[AutoBind("./SelfRankPanel/BGImgaes/Image", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject SelfRankChangeRoot;

	public event Action<int> EventOnTabToggleClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<CommonRankingToggleUIController>(ToggleItem);
		m_togglePool.Setup(ToggleItem, ToggleRoot.gameObject);
		ToggleItem.SetActiveSafely(p2: false);
		SelfRankChangeRoot.SetActiveSafely(p2: false);
		m_titleName = new List<Text>();
		m_titleName.Add(TitleName1);
		m_titleName.Add(TitleName2);
		m_titleName.Add(TitleName3);
		StringBuilder stringBuilder = new StringBuilder(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleRankName));
		if (stringBuilder.Length <= 0)
		{
			return;
		}
		for (int i = 0; i < stringBuilder.Length; i++)
		{
			if (i < m_titleName.Count)
			{
				m_titleName.get_Item(i).text = stringBuilder.get_Chars(i).ToString();
			}
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(StateCtrl, p1 ? "Open" : "Close"));
	}

	public void UpdateRankingList(List<UserSummary> p1, List<int> p2)
	{
		m_summaryList = p1;
		m_scoreList = p2;
		int num = 0;
		for (int i = 0; i < m_summaryList.Count; i++)
		{
			if (m_summaryList.get_Item(i).UserId == GameStaticVar.gamePlayer._0024qkD())
			{
				num = i + 1;
				break;
			}
		}
		m_selfItemCtrl.ShowSelfInfo(RankingListType.RankingListType_None, num, m_scoreList.get_Item(num - 1));
		ScrollView.totalCount = m_summaryList.Count;
		ScrollView.RefillCells();
		RankStateCtrl.SetToUIStateExtra("Rank");
	}

	public void UpdateTitle(StringTableId p1)
	{
		RankCharImageTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_RankCharImage);
		RankCharNameTxt.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_RankCharName);
		LeadboardName.text = ConfigDataUtils._0024thb(p1);
	}

	public void UpdateTabToggle(List<string> p1)
	{
		m_togglePool.Deactive();
		for (int i = 0; i < p1.Count; i++)
		{
			GuildBattleRankTabUIController guildBattleRankTabUIController = m_togglePool.Allocate(out var p2);
			if (p2)
			{
				guildBattleRankTabUIController.InitToggle();
				guildBattleRankTabUIController.EventOnToggleClick += OnTabToggleClick;
			}
			guildBattleRankTabUIController.UpdateItem(p1.get_Item(i), i);
			guildBattleRankTabUIController.RefreshToggle(i == 0);
		}
	}

	protected override void OnUIItemNeedFill(UIControllerBase p1)
	{
		RankingListItemController rankingListItemController = p1 as RankingListItemController;
		if (!(rankingListItemController == null))
		{
			rankingListItemController.m_curRankCharId = m_curRankCharId;
			rankingListItemController.ShowPlayerInfo(m_summaryList.get_Item(rankingListItemController.ItemIndex), m_scoreList.get_Item(rankingListItemController.ItemIndex), m_summaryList.get_Item(rankingListItemController.ItemIndex).Name);
		}
	}

	private void OnTabToggleClick(int p1)
	{
		if (EventOnTabToggleClick != null)
		{
			EventOnTabToggleClick(p1);
		}
	}
}
