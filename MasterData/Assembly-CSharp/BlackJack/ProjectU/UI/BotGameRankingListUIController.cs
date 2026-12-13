using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameRankingListUIController : UIControllerBase
{
	private const string ItemPoolName = "RankingList";

	private List<RankingListPlayerInfo> m_rankInfos;

	private Dictionary<string, int> m_betteInfos;

	private List<BotGameDisplayInfo> m_displayInfos;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_backButton;

	[AutoBind("./Detail/LeftCoverImage/PaiziImage/Button", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_rewardButton;

	[AutoBind("./EntryButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_championsListButton;

	[AutoBind("./Detail/Prefab/ItemGroup1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_playerItemObj;

	[AutoBind("./Detail/AllScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopHorizontalScrollRect m_scrollView;

	[AutoBind("./Detail/AllScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./GameModeTag", AutoBindAttribute.InitState.Inactive, true)]
	public GameObject m_gameModeTagObj;

	public event Action<UserSummary> EventOnPlayerCharBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_playerItemObj.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_playerItemObj);
		GameObjectUtility.AddControllerToGameObject<BotGameRankingPlayerInfoUIController>(m_playerItemObj);
		m_easyObjectPool.GetPoolInfoByName("RankingList").prefab = m_playerItemObj;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (!("RankingList" != _1))
		{
			BotGameRankingPlayerInfoUIController component = _1.GetComponent<BotGameRankingPlayerInfoUIController>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnItemNeedFill);
			component.EventOnPlayerCharBtnClick += OnUIItemPlayerCharBtnClick;
		}
	}

	protected virtual void OnItemNeedFill(UIControllerBase _1)
	{
		BotGameRankingPlayerInfoUIController botGameRankingPlayerInfoUIController = _1 as BotGameRankingPlayerInfoUIController;
		if (!(botGameRankingPlayerInfoUIController == null))
		{
			RankingListPlayerInfo rankingListPlayerInfo = m_rankInfos.get_Item(botGameRankingPlayerInfoUIController.ItemIndex);
			int num = 0;
			string key = rankingListPlayerInfo.UserSummary.UserId.ToString();
			if (m_betteInfos != null && m_betteInfos.ContainsKey(key))
			{
				num = m_betteInfos.get_Item(key);
			}
			botGameRankingPlayerInfoUIController.UpdateItem(rankingListPlayerInfo, num, m_displayInfos.get_Item(botGameRankingPlayerInfoUIController.ItemIndex));
		}
	}

	protected void OnUIItemPlayerCharBtnClick(UserSummary _1)
	{
		if (EventOnPlayerCharBtnClick != null)
		{
			EventOnPlayerCharBtnClick(_1);
		}
	}

	public void UpdateView(List<RankingListPlayerInfo> _1, Dictionary<string, int> _1, List<BotGameDisplayInfo> _1)
	{
		m_rankInfos = _1;
		m_betteInfos = _1;
		m_displayInfos = _1;
		m_scrollView.totalCount = _1.Count;
		m_scrollView.RefillCells();
		RefreshGameModeTag();
	}

	private void RefreshGameModeTag()
	{
		bool flag = BotGameUtility.IsOldWorldMode(GameStaticVar.gamePlayer._0024UkD().EntryId);
		m_gameModeTagObj.SetActiveSafely(flag);
	}
}
