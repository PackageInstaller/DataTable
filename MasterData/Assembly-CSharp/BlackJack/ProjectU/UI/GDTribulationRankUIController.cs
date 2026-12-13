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
				GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/RankPrefab_ABS/ShenMoPassTeamUIPrefab.prefab"), transform);
				m_allTipCtrl = GameObjectUtility.AddControllerToGameObject<GDTribulationRankUIAllTipController>(gameObject);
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

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_stateCtrl, _1 ? "Open" : "Close"));
	}

	public void UpdateRank(RankingListType _1, int _1, RankingListInfo _1)
	{
		ShowRankingList(_1, _1);
		ConfigDataRankingListInfo configDataRankingListInfo = ConfigDataLoader.Instance.GetConfigDataRankingListInfo((int)_1);
		if (configDataRankingListInfo != null)
		{
			Text rankName = m_rankName1;
			string text = (m_rankName2.text = configDataRankingListInfo.Name);
			rankName.text = text;
		}
		if (string.IsNullOrEmpty(m_timeTxt.text))
		{
			ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
			ILBOperationalActivityBase iLBOperationalActivityBase = ((configDataGDTribulationEntryInfo != null) ? GameStaticVar.gamePlayer._0024VYD(configDataGDTribulationEntryInfo.ActivityID) : null);
			if (iLBOperationalActivityBase != null)
			{
				string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuilBattleSeasonRankDate) + " {3}";
				DateTime dateTime = iLBOperationalActivityBase._0024sIe();
				m_timeTxt.text = string.Format(format, dateTime.ToString("yyyy"), dateTime.ToString("MM"), dateTime.ToString("dd"), dateTime.ToString("HH:mm"));
			}
		}
		UpdateBtnsState(_1: true);
	}

	public void UpdateRewardInfo(int _1, RankingListInfo _1)
	{
		m_contentCtrl.SetToUIStateExtra("Reward");
		m_rewardConfs.Clear();
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		if (configDataGDTribulationEntryInfo != null)
		{
			foreach (KeyValuePair<int, ConfigDataGDTribulationSeasonRankRewardInfo> item in ConfigDataLoader.Instance.GetAllConfigDataGDTribulationSeasonRankRewardInfo())
			{
				if (item.Value.GroupID == configDataGDTribulationEntryInfo.SeaonRankRewardGroupID)
				{
					m_rewardConfs.Add(item.Value);
				}
			}
			m_rewardConfs.Sort((ConfigDataGDTribulationSeasonRankRewardInfo configDataGDTribulationSeasonRankRewardInfo2, ConfigDataGDTribulationSeasonRankRewardInfo configDataGDTribulationSeasonRankRewardInfo3) => configDataGDTribulationSeasonRankRewardInfo2.ID - configDataGDTribulationSeasonRankRewardInfo3.ID);
		}
		m_rewardScrollView.totalCount = m_rewardConfs.Count;
		m_rewardScrollView.RefillCells();
		ConfigDataGDTribulationSeasonRankRewardInfo configDataGDTribulationSeasonRankRewardInfo = ((_1 == null || _1.CurrRank == int.MaxValue) ? null : ConfigDataGDTribulationSeasonRankRewardInfo.GetRankReward(configDataGDTribulationEntryInfo.SeaonRankRewardGroupID, _1.CurrRank));
		(m_selfItemCtrl as GDTribulationRankListItemController).UpdateItem(configDataGDTribulationSeasonRankRewardInfo);
		UpdateBtnsState(_1: false);
	}

	public void ShowDetailTip(GDTribulationBossBattleCompletedInfo _1, RankingListPlayerInfo _1)
	{
		if (_1 == null || _1 == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_RelicBattleRankNoRecordTip);
			return;
		}
		AllTipCtrl.ShowOrHidePanel(true, false);
		AllTipCtrl.UpdatePanel(_1, _1);
	}

	private void OnUIItemCharDetailBtnClick(RankingListPlayerInfo _1)
	{
		if (EventOnDetailBtnClick != null && _1 != null)
		{
			EventOnDetailBtnClick(_1);
		}
	}

	private void OnSelfDetailBtnClick(UIControllerBase _1)
	{
		if (EventOnDetailBtnClick != null)
		{
			RankingListPlayerInfo obj = ((m_rankingListInfo != null && m_rankingListInfo.PlayerList.Count >= m_rankingListInfo.CurrRank) ? m_rankingListInfo.PlayerList.get_Item(m_rankingListInfo.CurrRank - 1) : null);
			EventOnDetailBtnClick(obj);
		}
	}

	private void OnRewardPoolObjectCreated(string _1, GameObject _1)
	{
		GDTribulationRankRewardItemController component = _1.GetComponent<GDTribulationRankRewardItemController>();
		component.Init(component);
		component.EventOnUIItemNeedFill = OnRewardUIItemNeedFill;
	}

	private void OnRewardUIItemNeedFill(UIControllerBase _1)
	{
		GDTribulationRankRewardItemController gDTribulationRankRewardItemController = _1 as GDTribulationRankRewardItemController;
		ConfigDataGDTribulationSeasonRankRewardInfo configDataGDTribulationSeasonRankRewardInfo = m_rewardConfs.get_Item(gDTribulationRankRewardItemController.ItemIndex);
		gDTribulationRankRewardItemController.UpdateItem(configDataGDTribulationSeasonRankRewardInfo);
	}

	private void UpdateBtnsState(bool _1)
	{
		m_rankBtnCtrl.SetToUIStateExtra(_1 ? "Select" : "Normal");
		m_rewardBtnCtrl.SetToUIStateExtra((!_1) ? "Select" : "Normal");
		m_selfStateCtrl.SetToUIStateExtra(_1 ? "Normal" : "Reward");
	}
}
