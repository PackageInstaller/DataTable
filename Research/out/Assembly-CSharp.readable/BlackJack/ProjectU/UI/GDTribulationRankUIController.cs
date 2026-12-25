using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationRankUIController : RankingListUIController
{
	private GDTribulationRankUIAllTipController m_allTipCtrl;

	private List<ConfigDataGDTribulationSeasonRankRewardInfo> m_rewardConfs = new List<ConfigDataGDTribulationSeasonRankRewardInfo>();

	public Action<RankingListPlayerInfo> EventOnDetailBtnClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_contentCtrl;

	[AutoBind("./Detail/Rank/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeTxt;

	[AutoBind("./Detail/Reward/ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_rewardScrollView;

	[AutoBind("./Detail/Reward/ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_rewardScrollPool;

	[AutoBind("./Margin/RankButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rankBtn;

	[AutoBind("./Margin/RankButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rankBtnCtrl;

	[AutoBind("./Margin/RankButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankName1;

	[AutoBind("./Margin/RankButton/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rankName2;

	[AutoBind("./Margin/RewardButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardBtn;

	[AutoBind("./Margin/RewardButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rewardBtnCtrl;

	[AutoBind("./SelfRankPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selfStateCtrl;

	private GDTribulationRankUIAllTipController AllTipCtrl
	{
		get
		{
			if (null == m_allTipCtrl)
			{
				GameObject p = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/RankPrefab_ABS/ShenMoPassTeamUIPrefab.prefab"), transform);
				m_allTipCtrl = GameObjectUtility.AddControllerToGameObject<GDTribulationRankUIAllTipController>(p);
			}
			return m_allTipCtrl;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		GameObjectUtility.AddControllerToGameObject<GDTribulationRankListItemController>(ScrollPool.poolInfo[0].prefab);
		ScrollPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		ScrollPool.CreatePools();
		m_selfItemCtrl = GameObjectUtility.AddControllerToGameObject<GDTribulationRankListItemController>(SelfItem);
		m_selfItemCtrl.EventOnPlayerStrongCharClick = OnSelfDetailBtnClick;
		EventOnPlayerStrongCharClick = OnUIItemCharDetailBtnClick;
		GameObjectUtility.AddControllerToGameObject<GDTribulationRankRewardItemController>(m_rewardScrollPool.poolInfo[0].prefab);
		m_rewardScrollPool.EventOnPoolObjectCreated += OnRewardPoolObjectCreated;
		m_rewardScrollPool.CreatePools();
		m_timeTxt.text = string.Empty;
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_stateCtrl, p1 ? "Open" : "Close"));
	}

	public void UpdateRank(RankingListType p1, int p2, RankingListInfo p3)
	{
		ShowRankingList(p3, p1);
		ConfigDataRankingListInfo configDataRankingListInfo = ConfigDataLoader.Instance.GetConfigDataRankingListInfo((int)p1);
		if (configDataRankingListInfo != null)
		{
			Text rankName = m_rankName1;
			string text = (m_rankName2.text = configDataRankingListInfo.Name);
			rankName.text = text;
		}
		if (string.IsNullOrEmpty(m_timeTxt.text))
		{
			ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p2);
			ILBOperationalActivityBase iLBOperationalActivityBase = ((configDataGDTribulationEntryInfo != null) ? GameStaticVar.gamePlayer._0024XZD(configDataGDTribulationEntryInfo.ActivityID) : null);
			if (iLBOperationalActivityBase != null)
			{
				string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_GuilBattleSeasonRankDate) + " {3}";
				DateTime dateTime = iLBOperationalActivityBase._0024hke();
				m_timeTxt.text = string.Format(format, dateTime.ToString("yyyy"), dateTime.ToString("MM"), dateTime.ToString("dd"), dateTime.ToString("HH:mm"));
			}
		}
		UpdateBtnsState(p1: true);
	}

	public void UpdateRewardInfo(int p1, RankingListInfo p2)
	{
		m_contentCtrl.SetToUIStateExtra("Reward");
		m_rewardConfs.Clear();
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		if (configDataGDTribulationEntryInfo != null)
		{
			foreach (KeyValuePair<int, ConfigDataGDTribulationSeasonRankRewardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataGDTribulationSeasonRankRewardInfo())
			{
				if (item.Value.GroupID == configDataGDTribulationEntryInfo.SeaonRankRewardGroupID)
				{
					m_rewardConfs.Add(item.Value);
				}
			}
			m_rewardConfs.Sort((ConfigDataGDTribulationSeasonRankRewardInfo configDataGDTribulationSeasonRankRewardInfo, ConfigDataGDTribulationSeasonRankRewardInfo configDataGDTribulationSeasonRankRewardInfo2) => configDataGDTribulationSeasonRankRewardInfo.ID - configDataGDTribulationSeasonRankRewardInfo2.ID);
		}
		m_rewardScrollView.totalCount = m_rewardConfs.Count;
		m_rewardScrollView.RefillCells();
		ConfigDataGDTribulationSeasonRankRewardInfo p3 = ((p2 == null || p2.CurrRank == int.MaxValue) ? null : ConfigDataGDTribulationSeasonRankRewardInfo.GetRankReward(configDataGDTribulationEntryInfo.SeaonRankRewardGroupID, p2.CurrRank));
		(m_selfItemCtrl as GDTribulationRankListItemController).UpdateItem(p3);
		UpdateBtnsState(p1: false);
	}

	public void ShowDetailTip(GDTribulationBossBattleCompletedInfo p1, RankingListPlayerInfo p2)
	{
		if (p1 == null || p2 == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_RelicBattleRankNoRecordTip);
			return;
		}
		AllTipCtrl.ShowOrHidePanel(p1: true, p2: false);
		AllTipCtrl.UpdatePanel(p1, p2);
	}

	private void OnUIItemCharDetailBtnClick(RankingListPlayerInfo p1)
	{
		if (EventOnDetailBtnClick != null && p1 != null)
		{
			EventOnDetailBtnClick(p1);
		}
	}

	private void OnSelfDetailBtnClick(UIControllerBase p1)
	{
		if (EventOnDetailBtnClick != null)
		{
			RankingListPlayerInfo obj = ((m_rankingListInfo != null && m_rankingListInfo.PlayerList.Count >= m_rankingListInfo.CurrRank) ? m_rankingListInfo.PlayerList.get_Item(m_rankingListInfo.CurrRank - 1) : null);
			EventOnDetailBtnClick(obj);
		}
	}

	private void OnRewardPoolObjectCreated(string p1, GameObject p2)
	{
		GDTribulationRankRewardItemController component = p2.GetComponent<GDTribulationRankRewardItemController>();
		component.Init(component);
		component.EventOnUIItemNeedFill = OnRewardUIItemNeedFill;
	}

	private void OnRewardUIItemNeedFill(UIControllerBase p1)
	{
		GDTribulationRankRewardItemController gDTribulationRankRewardItemController = p1 as GDTribulationRankRewardItemController;
		ConfigDataGDTribulationSeasonRankRewardInfo p2 = m_rewardConfs.get_Item(gDTribulationRankRewardItemController.ItemIndex);
		gDTribulationRankRewardItemController.UpdateItem(p2);
	}

	private void UpdateBtnsState(bool p1)
	{
		m_rankBtnCtrl.SetToUIStateExtra(p1 ? "Select" : "Normal");
		m_rewardBtnCtrl.SetToUIStateExtra((!p1) ? "Select" : "Normal");
		m_selfStateCtrl.SetToUIStateExtra(p1 ? "Normal" : "Reward");
	}
}
