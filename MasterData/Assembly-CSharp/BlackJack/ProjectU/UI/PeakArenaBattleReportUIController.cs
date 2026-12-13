using System;
using System.Collections.Generic;
using SystemClipboard;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaBattleReportUIController : UIControllerBase
{
	private ulong m_shareReportID;

	private List<PeakArenaBattleReportItemData> m_reportList = new List<PeakArenaBattleReportItemData>();

	private PeakArenaBattleSearchReportUIController m_searchCtrl;

	private PeakArenaReportTeamUICtrl m_teamUICtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBGBtn;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_searchParent;

	[AutoBind("./Detail/InactivateToggleGroup/MyReportButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_myReportBtn;

	[AutoBind("./Detail/InactivateToggleGroup/SearchReportButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_searchBtn;

	[AutoBind("./Detail/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_switchStateCtrl;

	[AutoBind("./Detail/InfoScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollView;

	[AutoBind("./Detail/InfoScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_reportPool;

	[AutoBind("./Detail/Prefab/TopAreaReportItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_reportPrefabObj;

	[AutoBind("./Tips", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_shareTipStateCtrl;

	[AutoBind("./Tips/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_shareTipCloseBtn;

	[AutoBind("./Tips/TipsGroup/IconButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_share2GuildBtn;

	[AutoBind("./Tips/TipsGroup/WorldIconButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_share2WorldChatBtn;

	[AutoBind("./DetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_teamInfoPanel;

	private ProjectUPlayerContext playerCtx => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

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
		m_searchCtrl = GameObjectUtility.AddControllerToGameObject<PeakArenaBattleSearchReportUIController>(m_searchParent.gameObject);
		m_teamUICtrl = m_teamInfoPanel.AddPrefabController<PeakArenaReportTeamUICtrl>();
	}

	public UIProcess GetUIProcess(bool _1)
	{
		string empty = string.Empty;
		if (_1)
		{
			empty = "Show";
		}
		else
		{
			empty = "Close";
			m_searchCtrl.Reset();
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, empty, false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateListView(List<PeakArenaBattleReportInfo> _1, bool _1 = true)
	{
		UpdateData(_1);
		m_scrollView.totalCount = m_reportList.Count;
		m_scrollView.RefillCells((!_1) ? m_scrollView.StartItemIndex : 0, _1);
		UpdateTabView(0);
	}

	public void UpdateSearchView(ulong _1)
	{
		UpdateTabView(1);
		m_searchCtrl.UpdateView(PeakArenaBattleReportPlaybackSource.ReportPanelSearch, _1);
	}

	private void OnReportItemCreate(string _1, GameObject _1)
	{
		PeakArenaBattleReportItemUIController peakArenaBattleReportItemUIController = GameObjectUtility.AddControllerToGameObject<PeakArenaBattleReportItemUIController>(_1);
		peakArenaBattleReportItemUIController.EventOnUIItemUpdate = OnReportItemUpdate;
		peakArenaBattleReportItemUIController.EventOnShareBtnClick = OnEventReportShare;
		peakArenaBattleReportItemUIController.EventOnReplayBtnClick = OnEventReportReplay;
		peakArenaBattleReportItemUIController.EventOnCopyBtnClick = OnEventReportCopy;
		peakArenaBattleReportItemUIController.EventOnTeamInfoBtnClick = OnEventTeamInfoClilck;
	}

	private void OnReportItemUpdate(PeakArenaBattleReportItemUIController _1)
	{
		if ((bool)_1)
		{
			_1.RefreshUI(m_reportList.GetValueSafely(_1.ItemIndex));
		}
	}

	private void OnEventReportShare(PeakArenaBattleReportItemUIController _1)
	{
		if (_1.Data != null && _1.Data.reportInfo != null)
		{
			ConfigDataVersionInfo configDataVersionInfo = ConfigDataLoader.Instance.GetConfigDataVersionInfo(3);
			if (configDataVersionInfo != null && configDataVersionInfo.Value != _1.Data.reportInfo.BattleReportVersion)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaBattleReportVersionNotMatching);
				return;
			}
			m_shareReportID = _1.Data.reportInfo.InstanceId;
			m_shareTipStateCtrl.SetToUIStateExtra("Show");
		}
	}

	private void OnEventReportReplay(PeakArenaBattleReportItemUIController _1)
	{
		if (_1.Data != null && _1.Data.reportInfo != null)
		{
			PeakArenaUtils.PlayBackReport(_1.Data.reportInfo.InstanceId, PeakArenaBattleReportPlaybackSource.ReportPanel, false);
		}
	}

	private void OnEventReportCopy(PeakArenaBattleReportItemUIController _1)
	{
		if (_1.Data != null && _1.Data.reportInfo != null)
		{
			Clipboard.Text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_PeakArenaSearchCopyPattern), _1.Data.reportInfo.InstanceId);
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaSearchCopyTip);
		}
	}

	private void OnEventTeamInfoClilck(PeakArenaBattleReportItemUIController _1)
	{
		new PeakArenaBattleReportBattleDataReqNetTask(_1.Data.reportInfo.InstanceId).Send((PeakArenaBattleReportBattleDataReqNetTask peakArenaBattleReportBattleDataReqNetTask) =>
		{
			if (peakArenaBattleReportBattleDataReqNetTask.Result == 0)
			{
				PeakArenaBattleReport battleReport = peakArenaBattleReportBattleDataReqNetTask.BattleReport;
				m_teamUICtrl.UpdateView(battleReport);
				m_teamUICtrl.ShowOrHide(_1: true);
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
		Debug.Log("分享" + m_shareReportID + "到天地阁");
		ShareReport(m_shareReportID, SharePeakArenaRecordDestination.Guild);
	}

	private void OnShare2WorldChatBtnClick(UIControllerBase _1)
	{
		OnShareTipCloseBtnClick(null);
		ShareReport(m_shareReportID, SharePeakArenaRecordDestination.WorldChat);
	}

	private void OnMyReportBtnClick(UIControllerBase _1)
	{
		UpdateTabView(0);
	}

	private void OnSearchBtnClick(UIControllerBase _1)
	{
		UpdateSearchView(0uL);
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

	private void UpdateData(List<PeakArenaBattleReportInfo> _1)
	{
		m_reportList.Clear();
		if (_1 == null)
		{
			return;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			PeakArenaBattleReportInfo peakArenaBattleReportInfo = _1.get_Item(i);
			if (peakArenaBattleReportInfo.BattleType != 0)
			{
				PeakArenaBattleReportItemData peakArenaBattleReportItemData = new PeakArenaBattleReportItemData();
				peakArenaBattleReportItemData.reportInfo = peakArenaBattleReportInfo;
				m_reportList.Add(peakArenaBattleReportItemData);
			}
		}
		m_reportList.Sort(ReportSortor);
	}

	private int ReportSortor(PeakArenaBattleReportItemData _1, PeakArenaBattleReportItemData _1)
	{
		if (_1.reportInfo.CreateTime > _1.reportInfo.CreateTime)
		{
			return -1;
		}
		if (_1.reportInfo.CreateTime < _1.reportInfo.CreateTime)
		{
			return 1;
		}
		return 0;
	}

	private void ShareReport(ulong _1, SharePeakArenaRecordDestination _1)
	{
		if (_1 == 0 || !PeakArenaUtils.IsFuncOpen() || !IsCanShareTo(_1))
		{
			return;
		}
		int num = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_ArenaShareBattleRecordTimesDaily);
		int num2 = playerCtx.GamePlayer._0024VTd();
		if (num2 < num)
		{
			MessageBox.Show(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_PeakArenaCommonTips_4), num - num2), () =>
			{
				SendShareMsg(_1, _1);
			}, null);
		}
		else
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaCommonTips_5);
		}
	}

	public static bool IsCanShareTo(SharePeakArenaRecordDestination _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		switch (_1)
		{
		case SharePeakArenaRecordDestination.Guild:
			if (!projectUPlayerContext.GamePlayer._0024YSD())
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_NeedJoinGuild);
				return false;
			}
			break;
		case SharePeakArenaRecordDestination.WorldChat:
		{
			int num = projectUPlayerContext.GamePlayer._0024VdD();
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WorldAllowChatPlayerLevel);
			if (num < configDataConfigableConstInt)
			{
				CommonUtility.ShowErrorCodeStringInfo(3909);
				return false;
			}
			if (!projectUPlayerContext.GamePlayer._0024HID(ChatChannelType.World, out var _2))
			{
				if (_2 == 3900)
				{
					DateTime currServerTime = projectUPlayerContext.GetCurrServerTime();
					DateTime dateTime = projectUPlayerContext.GamePlayer._0024IID();
					string arg = projectUPlayerContext.GamePlayer._0024jID();
					TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_Chat_PlayerMutedTip), arg, UIUtility.TimeSpanToString(dateTime - currServerTime)));
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(_2);
				}
				return false;
			}
			break;
		}
		}
		return true;
	}

	private void SendShareMsg(ulong _1, SharePeakArenaRecordDestination _1)
	{
		new PeakArenaBattleReportShareReqNetTask(_1, (int)_1).Send((PeakArenaBattleReportShareReqNetTask peakArenaBattleReportShareReqNetTask) =>
		{
			if (peakArenaBattleReportShareReqNetTask.Result == 0)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaCommonTips_6);
				Debug.Log($"巅峰战报（{_1}）已成功分享到 {_1}");
			}
		});
	}
}
