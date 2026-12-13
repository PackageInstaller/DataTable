using System;
using System.Collections.Generic;
using SystemClipboard;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyReportPanelUICtrl : UIControllerBase
{
	public ulong m_shareReportID;

	public List<PVPLobbyBattleReportInfo> m_reportList;

	[AutoBind("./Detail/InfoScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollView;

	[AutoBind("./Detail/InfoScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_reportPool;

	[AutoBind("./Detail/Prefab/TopAreaReportItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_reportPrefabObj;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./Tips", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_shareTipStateCtrl;

	[AutoBind("./Detail/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_switchStateCtrl;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_searchParent;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBGBtn;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./Tips/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_shareTipCloseBtn;

	[AutoBind("./Tips/TipsGroup/IconButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_share2GuildBtn;

	[AutoBind("./Tips/TipsGroup/WorldIconButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_share2WorldChatBtn;

	[AutoBind("./Detail/InactivateToggleGroup/MyReportButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_myReportBtn;

	[AutoBind("./Detail/InactivateToggleGroup/SearchReportButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_searchBtn;

	[AutoBind("./DetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_teamInfoPanel;

	[AutoBind("./Detail/ToggleGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_toggleRoot;

	[AutoBind("./Detail/InactivateToggleGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_toggleBgRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_reportPool.EventOnPoolObjectCreated += OnReportItemCreate;
		m_reportPool.CreatePools();
		m_reportPrefabObj.SetActiveSafely(_1: false);
		m_shareTipStateCtrl.SetActiveSafely(_1: false);
		SetButtonClickListener("m_shareTipCloseBtn", OnShareTipCloseBtnClick);
		SetButtonClickListener("m_share2GuildBtn", OnShare2GuildBtnClick);
		SetButtonClickListener("m_share2WorldChatBtn", OnShare2WorldChatBtnClick);
		SetButtonClickListener("m_myReportBtn", OnMyReportBtnClick);
		SetButtonClickListener("m_searchBtn", OnSearchBtnClick);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1, bool _1 = false)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_rootStateCtrl, (!_1) ? "Close" : (_1 ? "ShowNone" : "Show"), false, true));
	}

	private void OnReportItemCreate(string _1, GameObject _1)
	{
		PVPLobbyReportPanelItemUICtrl pVPLobbyReportPanelItemUICtrl = GameObjectUtility.AddControllerToGameObject<PVPLobbyReportPanelItemUICtrl>(_1);
		pVPLobbyReportPanelItemUICtrl.Init(pVPLobbyReportPanelItemUICtrl, _1: false);
		pVPLobbyReportPanelItemUICtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(pVPLobbyReportPanelItemUICtrl.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnItemNeedFill));
		pVPLobbyReportPanelItemUICtrl.EventOnShareBtnClick = (Action<PVPLobbyReportPanelItemUICtrl>)Delegate.Combine(pVPLobbyReportPanelItemUICtrl.EventOnShareBtnClick, new Action<PVPLobbyReportPanelItemUICtrl>(OnEventReportShare));
		pVPLobbyReportPanelItemUICtrl.EventOnReplayBtnClick = (Action<PVPLobbyReportPanelItemUICtrl>)Delegate.Combine(pVPLobbyReportPanelItemUICtrl.EventOnReplayBtnClick, new Action<PVPLobbyReportPanelItemUICtrl>(OnEventReportReplay));
		pVPLobbyReportPanelItemUICtrl.EventOnCopyBtnClick = (Action<PVPLobbyReportPanelItemUICtrl>)Delegate.Combine(pVPLobbyReportPanelItemUICtrl.EventOnCopyBtnClick, new Action<PVPLobbyReportPanelItemUICtrl>(OnEventReportCopy));
		pVPLobbyReportPanelItemUICtrl.EventOnTeamInfoBtnClick = (Action<PVPLobbyReportPanelItemUICtrl>)Delegate.Combine(pVPLobbyReportPanelItemUICtrl.EventOnTeamInfoBtnClick, new Action<PVPLobbyReportPanelItemUICtrl>(OnEventTeamInfoClilck));
	}

	private void OnItemNeedFill(UIControllerBase _1)
	{
		PVPLobbyReportPanelItemUICtrl pVPLobbyReportPanelItemUICtrl = _1 as PVPLobbyReportPanelItemUICtrl;
		if (pVPLobbyReportPanelItemUICtrl != null)
		{
			pVPLobbyReportPanelItemUICtrl.UpdateItem(m_reportList.GetValueSafely(pVPLobbyReportPanelItemUICtrl.ItemIndex));
		}
	}

	public void UpdateView(List<PVPLobbyBattleReportInfo> _1, bool _1 = true)
	{
		m_reportList = _1;
		m_reportList.Sort(ReportSortor);
		m_scrollView.totalCount = m_reportList.Count;
		m_scrollView.RefillCells((!_1) ? m_scrollView.StartItemIndex : 0, _1);
	}

	private void UpdateTabView(int _1)
	{
		if (null != m_switchStateCtrl)
		{
			string text;
			if (_1 != 0)
			{
				text = "SearchReport";
			}
			else
			{
				text = ((m_reportList.Count > 0) ? "MyReport" : "MyReportNone");
			}
			m_switchStateCtrl.SetToUIStateExtra(text);
		}
	}

	public void UpdateSearchView(ulong _1)
	{
		UpdateTabView(1);
	}

	private void OnEventReportShare(UIControllerBase _1)
	{
		PVPLobbyReportPanelItemUICtrl pVPLobbyReportPanelItemUICtrl = _1 as PVPLobbyReportPanelItemUICtrl;
		if (!(pVPLobbyReportPanelItemUICtrl == null) && pVPLobbyReportPanelItemUICtrl.Data != null)
		{
			ConfigDataVersionInfo configDataVersionInfo = ConfigDataLoader.Instance.GetConfigDataVersionInfo(3);
			if (configDataVersionInfo != null && configDataVersionInfo.Value != pVPLobbyReportPanelItemUICtrl.Data.BattleReportVersion)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaBattleReportVersionNotMatching);
				return;
			}
			m_shareReportID = pVPLobbyReportPanelItemUICtrl.Data.InstanceId;
			m_shareTipStateCtrl.SetToUIStateExtra("Show");
		}
	}

	private void OnEventReportReplay(UIControllerBase _1)
	{
		PVPLobbyReportPanelItemUICtrl pVPLobbyReportPanelItemUICtrl = _1 as PVPLobbyReportPanelItemUICtrl;
		if (pVPLobbyReportPanelItemUICtrl == null || pVPLobbyReportPanelItemUICtrl.Data == null)
		{
			return;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (pVPLobbyReportPanelItemUICtrl.Data == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		if (pVPLobbyReportPanelItemUICtrl.Data.InstanceId == 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaSearchIdError);
			return;
		}
		PVPLobbyGetBattleRecordReqNetTask pVPLobbyGetBattleRecordReqNetTask = new PVPLobbyGetBattleRecordReqNetTask(pVPLobbyReportPanelItemUICtrl.Data.InstanceId);
		pVPLobbyGetBattleRecordReqNetTask.EventOnStop += (Task task) =>
		{
			PVPLobbyGetBattleRecordReqNetTask pVPLobbyGetBattleRecordReqNetTask2 = task as PVPLobbyGetBattleRecordReqNetTask;
			if (pVPLobbyGetBattleRecordReqNetTask2.Result == 0)
			{
				PVPLobbyBattleReport battleReport = pVPLobbyGetBattleRecordReqNetTask2.BattleReport;
				if (battleReport.BattleRecord.m_isGiveUp && battleReport.BattleRecord.m_battleState <= 4)
				{
					string text = GameStaticVar.gamePlayer._0024ojD();
					if (battleReport.ReportInfo.AttackerInfo.UserId == text)
					{
						if (battleReport.ReportInfo.WinUserId == text)
						{
							TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaCommonTips_2);
						}
						else
						{
							TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaCommonTips_1);
						}
					}
					else if (battleReport.ReportInfo.DefenderInfo.UserId == text)
					{
						if (battleReport.ReportInfo.WinUserId == text)
						{
							TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaCommonTips_2);
						}
						else
						{
							TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaCommonTips_1);
						}
					}
					else if (battleReport.ReportInfo.WinUserId == battleReport.ReportInfo.AttackerInfo.UserId)
					{
						TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaCommonTips_3), battleReport.ReportInfo.DefenderInfo.Name));
					}
					else
					{
						TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaCommonTips_3), battleReport.ReportInfo.AttackerInfo.Name));
					}
				}
				else
				{
					BattleReplayContext battleReplayContext = new BattleReplayContext
					{
						battleType = BattleType.BattleType_PeakArenaLobby,
						battleRecord = pVPLobbyGetBattleRecordReqNetTask2.BattleReport.BattleRecord,
						battleSceneId = pVPLobbyGetBattleRecordReqNetTask2.BattleReport.BattleRecord.m_battleSceneId,
						skipDialog = false,
						skipPreCutScene = true,
						skipPostCutScene = true,
						pvpLobbyReport = pVPLobbyGetBattleRecordReqNetTask2.BattleReport,
						isReplayReport = true
					};
					Singleton<BattleManager>.Instance.StartBattle(battleReplayContext, _1: false);
				}
			}
			else
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(pVPLobbyGetBattleRecordReqNetTask2.Result);
			}
		};
		pVPLobbyGetBattleRecordReqNetTask.Start();
	}

	private void OnEventReportCopy(PVPLobbyReportPanelItemUICtrl _1)
	{
		if (_1.Data != null)
		{
			Clipboard.Text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaSearchCopyPattern), _1.Data.InstanceId);
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaSearchCopyTip);
		}
	}

	private void OnEventTeamInfoClilck(PVPLobbyReportPanelItemUICtrl _1)
	{
		new PVPLobbyGetBattleRecordReqNetTask(_1.Data.InstanceId).Send((PVPLobbyGetBattleRecordReqNetTask pVPLobbyGetBattleRecordReqNetTask) =>
		{
			if (pVPLobbyGetBattleRecordReqNetTask.Result == 0)
			{
				_ = pVPLobbyGetBattleRecordReqNetTask.BattleReport;
			}
		});
	}

	private void OnShareTipCloseBtnClick(UIControllerBase _1)
	{
		m_shareTipStateCtrl.SetToUIStateExtra("Close");
	}

	private void OnShare2GuildBtnClick(UIControllerBase _1)
	{
		OnShareTipCloseBtnClick(null);
		ShareReport(m_shareReportID, SharePeakArenaRecordDestination.Guild);
	}

	private void OnShare2WorldChatBtnClick(UIControllerBase _1)
	{
		OnShareTipCloseBtnClick(null);
		ShareReport(m_shareReportID, SharePeakArenaRecordDestination.WorldChat);
	}

	private void ShareReport(ulong _1, SharePeakArenaRecordDestination _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (_1 != 0 && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null && PeakArenaBattleReportUIController.IsCanShareTo(_1))
		{
			SendShareMsg(_1, _1);
		}
	}

	private void SendShareMsg(ulong _1, SharePeakArenaRecordDestination _1)
	{
		new PeakArenaBattleReportShareReqNetTask(_1, (int)_1).Send((PeakArenaBattleReportShareReqNetTask peakArenaBattleReportShareReqNetTask) =>
		{
			if (peakArenaBattleReportShareReqNetTask.Result == 0)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaCommonTips_6);
			}
		});
	}

	private void OnMyReportBtnClick(UIControllerBase _1)
	{
		UpdateTabView(0);
	}

	private void OnSearchBtnClick(UIControllerBase _1)
	{
		UpdateSearchView(0uL);
	}

	private int ReportSortor(PVPLobbyBattleReportInfo _1, PVPLobbyBattleReportInfo _1)
	{
		if (_1.CreateTime > _1.CreateTime)
		{
			return -1;
		}
		if (_1.CreateTime < _1.CreateTime)
		{
			return 1;
		}
		return 0;
	}
}
