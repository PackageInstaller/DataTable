using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GDTribulationRankUITask(string p1) : UITask(p1)
{
	private static string ParamKey_EntryId = "EntryId";

	private GDTribulationRankUIController m_mainCtrl;

	private Dictionary<string, GDTribulationBossBattleCompletedInfo> m_records = new Dictionary<string, GDTribulationBossBattleCompletedInfo>();

	private int m_entryId;

	private RankingListType m_rankType = RankingListType.RankingListType_GDTribulationLS;

	private RankingListInfo m_rankingListInfo;

	private int m_viewType;

	private readonly LayerDesc[] m_layerDescArr = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "GDTribulationRankUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/RankPrefab_ABS/ShenMoRankUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_layerControllDesaArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GDTribulationRankUILayer",
			m_attachPath = "./",
			m_ctrlName = "GDTribulationRankUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDTribulationRankUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArr;

	protected override UIControllerDesc[] UICtrlDescArray => m_layerControllDesaArray;

	public static void StartTask(int p1, UIIntent p2, Action<bool> p3 = null, Action<bool> p4 = null)
	{
		if (!GDTribulationMainUtil.IsFuncOpen(p1, p2: true))
		{
			p4?.Invoke(obj: false);
			p3?.Invoke(obj: false);
		}
		else
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(GDTribulationRankUITask).Name);
			uIIntentReturnable.SetParam(ParamKey_EntryId, p1);
			UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, p3, p3: true, p4);
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as GDTribulationRankUIController;
		m_mainCtrl.EventOnDetailBtnClick = OnDetailBtnClick;
		m_mainCtrl.EventOnPlayerItemClick += OnRankingListItemClick;
		m_mainCtrl.SetButtonClickListener("m_rankBtn", OnRankBtnClick);
		m_mainCtrl.SetButtonClickListener("m_rewardBtn", OnRewardBtnClick);
		m_mainCtrl.SetButtonClickListener("CloseBtn", OnBackButtonClick);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		string p = RankingListHelper._0024Elb(m_rankType, m_entryId);
		m_rankingListInfo = GameStaticVar.gamePlayer._0024NaD(p);
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		int structParam = (p1 as UIIntentCustom).GetStructParam<int>(ParamKey_EntryId);
		SendGetRankingInfoReq(m_rankType, structParam, GameStaticVar.gamePlayer._0024qkD(), p2);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
			m_viewType = 1;
		}
		if (m_viewType == 1)
		{
			m_mainCtrl.UpdateRank(m_rankType, m_entryId, m_rankingListInfo);
		}
		else
		{
			m_mainCtrl.UpdateRewardInfo(m_entryId, m_rankingListInfo);
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
		}
	}

	private void SendGetRankingInfoReq(RankingListType p1, int p2, string p3, Action<bool> p4)
	{
		RankingListInfo rankingListInfo = null;
		string p5 = RankingListHelper._0024Elb(p1, p2);
		rankingListInfo = GameStaticVar.gamePlayer._0024NaD(p5);
		if (rankingListInfo == null)
		{
			ClearBattleRecord(p1, p2);
		}
		CommonActivityRankUITask.SendRankingListReq(p1, p2, (bool flag) =>
		{
			if (!flag)
			{
				if (p4 != null)
				{
					p4(obj: false);
				}
			}
			else
			{
				GetRankBattleRecord(p2, p3, p4);
			}
		});
	}

	private void GetRankBattleRecord(int p1, string p2, Action<bool> p3 = null)
	{
		if (m_records.TryGetValue(p2, out var _))
		{
			if (p3 != null)
			{
				p3(obj: true);
			}
			return;
		}
		GDTribulationBossBattleRecordInfoNetTask gDTribulationBossBattleRecordInfoNetTask = new GDTribulationBossBattleRecordInfoNetTask(p1, new List<string> { p2 });
		gDTribulationBossBattleRecordInfoNetTask.EventOnStop += (Task task) =>
		{
			foreach (GDTribulationBossBattleCompletedInfo completRecord in (task as GDTribulationBossBattleRecordInfoNetTask).CompletRecords)
			{
				m_records.set_Item(completRecord.UserId, completRecord);
			}
			if (p3 != null)
			{
				p3(obj: true);
			}
		};
		gDTribulationBossBattleRecordInfoNetTask.Start();
	}

	private void ClearBattleRecord(RankingListType p1, int p2)
	{
		m_records.Clear();
	}

	private GDTribulationBossBattleCompletedInfo GetBattleRecord(string p1)
	{
		m_records.TryGetValue(p1, out var value);
		return value;
	}

	private void OnDetailBtnClick(RankingListPlayerInfo p1)
	{
		if (p1 == null)
		{
			m_mainCtrl.ShowDetailTip(null, null);
			return;
		}
		GetRankBattleRecord(m_entryId, p1.UserSummary.UserId, (bool flag) =>
		{
			m_mainCtrl.ShowDetailTip(GetBattleRecord(p1.UserSummary.UserId), p1);
		});
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				ReturnPrevUITask();
			}
		});
	}

	private void OnRankBtnClick(UIControllerBase p1)
	{
		if (m_viewType == 1)
		{
			return;
		}
		m_viewType = 1;
		SendGetRankingInfoReq(m_rankType, m_entryId, GameStaticVar.gamePlayer._0024qkD(), (bool flag) =>
		{
			if (flag)
			{
				StartUpdatePipeLine();
			}
		});
	}

	private void OnRewardBtnClick(UIControllerBase p1)
	{
		if (m_viewType != 2)
		{
			m_viewType = 2;
			StartUpdatePipeLine();
		}
	}

	private void OnRankingListItemClick(int p1)
	{
		UserSummary playerSummaryInfo = RankingListUIUtil.GetPlayerSummaryInfo(m_rankType, p1, m_entryId);
		if (playerSummaryInfo != null && GameStaticVar.gamePlayer != null && playerSummaryInfo != null && !(playerSummaryInfo.UserId == GameStaticVar.gamePlayer._0024qkD()))
		{
			PlayerSimpleInfoUITask playerSimpleInfoUITask = PlayerSimpleInfoUITask.ShowPlayerSimpleInfoPanel(playerSummaryInfo, Vector3.zero, PostionType.Left, m_currIntent);
			if (playerSimpleInfoUITask != null)
			{
				playerSimpleInfoUITask.EventOnClose += PlayerSimpleInfoUITask_OnClose;
				playerSimpleInfoUITask.EventOnBusinessCard += PlayerSimpleInfoUITask_GetBusinessCard;
			}
		}
	}

	private void PlayerSimpleInfoUITask_OnClose(PlayerSimpleInfoUITask p1)
	{
		if (p1 != null)
		{
			p1.EventOnClose -= PlayerSimpleInfoUITask_OnClose;
			p1.EventOnBusinessCard -= PlayerSimpleInfoUITask_GetBusinessCard;
		}
	}

	private void PlayerSimpleInfoUITask_GetBusinessCard(PlayerSimpleInfoUITask p1, UserSummary p2)
	{
		PlayerCardUITask.GetBussinessCardAndStartUITask(m_currIntent, p2.UserId);
	}
}
