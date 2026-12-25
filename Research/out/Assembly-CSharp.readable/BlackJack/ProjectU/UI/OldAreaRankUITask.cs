using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class OldAreaRankUITask(string p1) : RankingListUITask(typeof(OldAreaRankUITask).Name)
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

	public new static OldAreaRankUITask StartTask(RankingListType p1 = RankingListType.RankingListType_OldRegionSingleTotal, UIIntent p2 = null, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(OldAreaRankUITask).Name);
		uIIntentReturnable.SetParam(RankingListUITask.s_rankingList, p1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3) as OldAreaRankUITask;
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
			ShowOldAreaConent(structParam, m_rankingParam, p3: false);
		}
		if (m_currPipeLineCtx.IsNeedUpdate(3))
		{
			ShowOldAreaConent(structParam, m_rankingParam, p3: true);
		}
	}

	protected void UpdateRankingList(RankingListType p1, int p2)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		RankingListInfo rankingListInfo = null;
		string p3 = RankingListHelper._0024Elb(p1, p2);
		rankingListInfo = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024NaD(p3) : null);
		if (rankingListInfo == null)
		{
			RankingListNetTask rankingListNetTask = new RankingListNetTask((p1 == RankingListType.RankingListType_OldRegionSingleTotal || p1 == RankingListType.RankingListType_OldRegionTeamTotal) ? RankingListType.RankingListType_OldRegionCopy : p1, p2);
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
			ShowOldAreaConent(p1, p2, p3: false);
		}
	}

	protected void ShowOldAreaConent(RankingListType p1, int p2, bool p3)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		RankingListInfo rankingListInfo = null;
		string p4 = RankingListHelper._0024Elb(p1, p2);
		rankingListInfo = ((!p3 && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024NaD(p4) : null);
		m_rankCtrller.ShowRankingList(rankingListInfo, p1);
	}

	private void CreateOldRegionTeamSmallItems(int p1, OldAreaToggleBigItemController p2)
	{
		if (!(null == p2))
		{
			ConfigDataOldRegionCopyInfo oldRegionInfoByType = OldRegionUtils.GetOldRegionInfoByType(OldRegionCopyType.OldRegionCopyType_Team);
			OldAreaToggleChildItemController oldAreaToggleChildItemController = p2.CreateOrGetToggleItem<OldAreaToggleChildItemController>(p1);
			m_rankingParam = oldRegionInfoByType?.ID ?? 0;
			oldAreaToggleChildItemController.InitRankingListType(RankingListType.RankingListType_OldRegionTeamTotal, m_rankingParam, OnSelectRankingList);
		}
	}

	private void CreateOldRegionSingleSmallItems(int p1, OldAreaToggleBigItemController p2)
	{
		ConfigDataOldRegionCopyInfo oldRegionInfoByType = OldRegionUtils.GetOldRegionInfoByType(OldRegionCopyType.OldRegionCopyType_Single);
		int num = oldRegionInfoByType?.LevelList.Count ?? 0;
		OldAreaToggleChildItemController oldAreaToggleChildItemController = p2.CreateOrGetToggleItem<OldAreaToggleChildItemController>(0);
		m_rankingParam = oldRegionInfoByType?.ID ?? 0;
		oldAreaToggleChildItemController.InitRankingListType(RankingListType.RankingListType_OldRegionSingleTotal, m_rankingParam, OnSelectRankingList);
		for (int i = 0; i < num; i++)
		{
			p2.CreateOrGetToggleItem<OldAreaToggleChildItemController>(i + 1).InitRankingListType(RankingListType.RankingListType_OldRegionLevel, oldRegionInfoByType.LevelList.get_Item(i), OnSelectRankingList);
		}
	}

	protected void OnEventOldRegionPlayerItemClickCb(int p1)
	{
		UserSummary playerSummaryInfo = RankingListUIUtil.GetPlayerSummaryInfo(m_rankingListType, p1, m_rankingParam);
		if (playerSummaryInfo == null)
		{
			Debug.LogWarning($"RankingList {m_rankingListType} PlayerClick userSummary Error index={p1}, param={m_rankingParam}");
		}
		else
		{
			OnEventOnShowPlayerSummary(playerSummaryInfo);
		}
	}
}
