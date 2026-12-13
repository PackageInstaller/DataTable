using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class OldAreaRankUITask(string _1) : RankingListUITask(typeof(OldAreaRankUITask).Name)
{
	private RankingListUIType[] m_teamToggles = new RankingListUIType[1] { RankingListUIType.OldRegionTeam };

	private RankingListUIType[] m_singleToggles = new RankingListUIType[1] { RankingListUIType.OldRegionSingle };

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "OldAreaRankUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/RankPrefab_ABS/OldAreaRankUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_ctrlName = "RankingListUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RankingListUIController"),
			m_attachLayerName = "OldAreaRankUILayer",
			m_attachPath = "./"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public new static OldAreaRankUITask StartTask(RankingListType _1 = RankingListType.RankingListType_OldRegionSingleTotal, UIIntent _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(OldAreaRankUITask).Name);
		uIIntentReturnable.SetParam(RankingListUITask.s_rankingList, _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as OldAreaRankUITask;
	}

	protected override void InitCtrllers()
	{
		m_toggleCtrller = MainLayer.LayerPrefabRoot.AddComponent<RankingListTogglePanelController>();
		m_rankCtrller = m_uiCtrlArray[0] as RankingListUIController;
		m_rankCtrller.EventOnPlayerItemClick += OnEventOldRegionPlayerItemClickCb;
		m_rankCtrller.SetButtonClickListener("CloseBtn", OnCloseBtnClick);
	}

	protected override void UpdateView()
	{
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		RankingListType structParam = uIIntentCustom.GetStructParam<RankingListType>(RankingListUITask.s_rankingList);
		if (uIIntentCustom.GetStructParam<bool>(RankingListUITask.s_notUpdate))
		{
			uIIntentCustom.SetParam(RankingListUITask.s_notUpdate, false);
			return;
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_rankCtrller.ShowView();
			switch (structParam)
			{
			case RankingListType.RankingListType_OldRegionTeamTotal:
				m_toggleCtrller.InitBigAndSmallToggles<OldAreaToggleBigItemController, OldAreaToggleChildItemController>(m_teamToggles, CreateOldRegionTeamSmallItems, OnSelectRankingList);
				break;
			case RankingListType.RankingListType_OldRegionSingleTotal:
			case RankingListType.RankingListType_OldRegionLevel:
				m_toggleCtrller.InitBigAndSmallToggles<OldAreaToggleBigItemController, OldAreaToggleChildItemController>(m_singleToggles, CreateOldRegionSingleSmallItems, OnSelectRankingList);
				break;
			}
			m_toggleCtrller.ResetScrollPos();
			m_rankCtrller.ResetScrollPos();
		}
		if (m_currPipeLineCtx.IsNeedUpdate(2))
		{
			m_toggleCtrller.SelectRankingList(structParam, m_rankingParam);
		}
		if (m_currPipeLineCtx.IsNeedUpdate(0))
		{
			UpdateRankingList(structParam, m_rankingParam);
		}
		if (m_currPipeLineCtx.IsNeedUpdate(1))
		{
			ShowOldAreaConent(structParam, m_rankingParam, _1: false);
		}
		if (m_currPipeLineCtx.IsNeedUpdate(3))
		{
			ShowOldAreaConent(structParam, m_rankingParam, _1: true);
		}
	}

	protected void UpdateRankingList(RankingListType _1, int _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		RankingListInfo rankingListInfo = null;
		string text = RankingListHelper._0024vkb(_1, _1);
		rankingListInfo = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024BUd(text) : null);
		if (rankingListInfo == null)
		{
			RankingListNetTask rankingListNetTask = new RankingListNetTask((_1 == RankingListType.RankingListType_OldRegionSingleTotal || _1 == RankingListType.RankingListType_OldRegionTeamTotal) ? RankingListType.RankingListType_OldRegionCopy : _1, _1);
			rankingListNetTask.EventOnStop += (Task task) =>
			{
				RankingListNetTask rankingListNetTask2 = task as RankingListNetTask;
				m_rankingParam = rankingListNetTask2.P1;
				if (rankingListNetTask2.Result == 0)
				{
					StartShowContentPipeline(rankingListNetTask2.RankingListType);
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(rankingListNetTask2.Result);
					StartShowContenErrortPipeline(rankingListNetTask2.RankingListType);
				}
			};
			rankingListNetTask.Start();
		}
		else
		{
			ShowOldAreaConent(_1, _1, _1: false);
		}
	}

	protected void ShowOldAreaConent(RankingListType _1, int _1, bool _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		RankingListInfo rankingListInfo = null;
		string text = RankingListHelper._0024vkb(_1, _1);
		rankingListInfo = ((!_1 && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024BUd(text) : null);
		m_rankCtrller.ShowRankingList(rankingListInfo, _1);
	}

	private void CreateOldRegionTeamSmallItems(int _1, OldAreaToggleBigItemController _1)
	{
		if (!(null == _1))
		{
			ConfigDataOldRegionCopyInfo oldRegionInfoByType = OldRegionUtils.GetOldRegionInfoByType(OldRegionCopyType.OldRegionCopyType_Team);
			OldAreaToggleChildItemController oldAreaToggleChildItemController = _1.CreateOrGetToggleItem<OldAreaToggleChildItemController>(_1);
			m_rankingParam = oldRegionInfoByType?.ID ?? 0;
			oldAreaToggleChildItemController.InitRankingListType(RankingListType.RankingListType_OldRegionTeamTotal, m_rankingParam, OnSelectRankingList);
		}
	}

	private void CreateOldRegionSingleSmallItems(int _1, OldAreaToggleBigItemController _1)
	{
		ConfigDataOldRegionCopyInfo oldRegionInfoByType = OldRegionUtils.GetOldRegionInfoByType(OldRegionCopyType.OldRegionCopyType_Single);
		int num = oldRegionInfoByType?.LevelList.Count ?? 0;
		OldAreaToggleChildItemController oldAreaToggleChildItemController = _1.CreateOrGetToggleItem<OldAreaToggleChildItemController>(0);
		m_rankingParam = oldRegionInfoByType?.ID ?? 0;
		oldAreaToggleChildItemController.InitRankingListType(RankingListType.RankingListType_OldRegionSingleTotal, m_rankingParam, OnSelectRankingList);
		for (int i = 0; i < num; i++)
		{
			_1.CreateOrGetToggleItem<OldAreaToggleChildItemController>(i + 1).InitRankingListType(RankingListType.RankingListType_OldRegionLevel, oldRegionInfoByType.LevelList.get_Item(i), OnSelectRankingList);
		}
	}

	protected void OnEventOldRegionPlayerItemClickCb(int _1)
	{
		UserSummary playerSummaryInfo = RankingListUIUtil.GetPlayerSummaryInfo(m_rankingListType, _1, m_rankingParam);
		if (playerSummaryInfo == null)
		{
			Debug.LogWarning($"RankingList {m_rankingListType} PlayerClick userSummary Error index={_1}, param={m_rankingParam}");
		}
		else
		{
			OnEventOnShowPlayerSummary(playerSummaryInfo);
		}
	}
}
