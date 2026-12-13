using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GDTribulationRankUITask(string _1) : UITask(_1)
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

	public static void StartTask(int _1, UIIntent _1, Action<bool> _1 = null, Action<bool> _1 = null)
	{
		if (!GDTribulationMainUtil.IsFuncOpen(_1, _1: true))
		{
			_1?.Invoke(obj: false);
			_1?.Invoke(obj: false);
		}
		else
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(GDTribulationRankUITask).Name);
			uIIntentReturnable.SetParam(ParamKey_EntryId, _1);
			UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, _1, _1: true, _1);
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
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
		string text = RankingListHelper._0024Ykb(m_rankType, m_entryId);
		m_rankingListInfo = GameStaticVar.gamePlayer._0024Lzd(text);
	}

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		int structParam = (_1 as UIIntentCustom).GetStructParam<int>(ParamKey_EntryId);
		SendGetRankingInfoReq(m_rankType, structParam, GameStaticVar.gamePlayer._0024ojD(), _1);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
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

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
		}
	}

	private void SendGetRankingInfoReq(RankingListType _1, int _1, string _1, Action<bool> _1)
	{
		RankingListInfo rankingListInfo = null;
		string text = RankingListHelper._0024Ykb(_1, _1);
		rankingListInfo = GameStaticVar.gamePlayer._0024Lzd(text);
		if (rankingListInfo == null)
		{
			ClearBattleRecord(_1, _1);
		}
		CommonActivityRankUITask.SendRankingListReq(_1, _1, (bool flag) =>
		{
			if (!flag)
			{
				if (_1 != null)
				{
					_1(obj: false);
				}
			}
			else
			{
				GetRankBattleRecord(_1, _1, _1);
			}
		});
	}

	private void GetRankBattleRecord(int _1, string _1, Action<bool> _1 = null)
	{
		if (m_records.TryGetValue(_1, out var _))
		{
			if (_1 != null)
			{
				_1(obj: true);
			}
			return;
		}
		GDTribulationBossBattleRecordInfoNetTask gDTribulationBossBattleRecordInfoNetTask = new GDTribulationBossBattleRecordInfoNetTask(_1, new List<string> { _1 });
		gDTribulationBossBattleRecordInfoNetTask.EventOnStop += (Task task) =>
		{
			foreach (GDTribulationBossBattleCompletedInfo completRecord in (task as GDTribulationBossBattleRecordInfoNetTask).CompletRecords)
			{
				m_records.set_Item(completRecord.UserId, completRecord);
			}
			if (_1 != null)
			{
				_1(obj: true);
			}
		};
		gDTribulationBossBattleRecordInfoNetTask.Start();
	}

	private void ClearBattleRecord(RankingListType _1, int _1)
	{
		m_records.Clear();
	}

	private GDTribulationBossBattleCompletedInfo GetBattleRecord(string _1)
	{
		m_records.TryGetValue(_1, out var value);
		return value;
	}

	private void OnDetailBtnClick(RankingListPlayerInfo _1)
	{
		if (_1 == null)
		{
			m_mainCtrl.ShowDetailTip(null, null);
			return;
		}
		GetRankBattleRecord(m_entryId, _1.UserSummary.UserId, delegate
		{
			m_mainCtrl.ShowDetailTip(GetBattleRecord(_1.UserSummary.UserId), _1);
		});
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				ReturnPrevUITask();
			}
		});
	}

	private void OnRankBtnClick(UIControllerBase _1)
	{
		if (m_viewType == 1)
		{
			return;
		}
		m_viewType = 1;
		SendGetRankingInfoReq(m_rankType, m_entryId, GameStaticVar.gamePlayer._0024ojD(), (bool flag) =>
		{
			if (flag)
			{
				StartUpdatePipeLine();
			}
		});
	}

	private void OnRewardBtnClick(UIControllerBase _1)
	{
		if (m_viewType != 2)
		{
			m_viewType = 2;
			StartUpdatePipeLine();
		}
	}

	private void OnRankingListItemClick(int _1)
	{
		UserSummary playerSummaryInfo = RankingListUIUtil.GetPlayerSummaryInfo(m_rankType, _1, m_entryId);
		if (playerSummaryInfo != null && GameStaticVar.gamePlayer != null && playerSummaryInfo != null && !(playerSummaryInfo.UserId == GameStaticVar.gamePlayer._0024ojD()))
		{
			PlayerSimpleInfoUITask playerSimpleInfoUITask = PlayerSimpleInfoUITask.ShowPlayerSimpleInfoPanel(playerSummaryInfo, Vector3.zero, PostionType.Left, m_currIntent);
			if (playerSimpleInfoUITask != null)
			{
				playerSimpleInfoUITask.EventOnClose += PlayerSimpleInfoUITask_OnClose;
				playerSimpleInfoUITask.EventOnBusinessCard += PlayerSimpleInfoUITask_GetBusinessCard;
			}
		}
	}

	private void PlayerSimpleInfoUITask_OnClose(PlayerSimpleInfoUITask _1)
	{
		if (_1 != null)
		{
			_1.EventOnClose -= PlayerSimpleInfoUITask_OnClose;
			_1.EventOnBusinessCard -= PlayerSimpleInfoUITask_GetBusinessCard;
		}
	}

	private void PlayerSimpleInfoUITask_GetBusinessCard(PlayerSimpleInfoUITask _1, UserSummary _1)
	{
		PlayerCardUITask.GetBussinessCardAndStartUITask(m_currIntent, _1.UserId);
	}
}
