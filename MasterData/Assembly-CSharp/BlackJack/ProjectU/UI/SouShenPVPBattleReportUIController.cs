using System;
using System.Collections.Generic;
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

public class SouShenPVPBattleReportUIController : UIControllerBase
{
	private List<SouShenPVPBattleReportInfo> m_reportList;

	private ulong m_shareReportID;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBGBtn;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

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

	[AutoBind("./Detail/ToggleGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_toggleRoot;

	[AutoBind("./Detail/InactivateToggleGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_toggleBgRoot;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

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
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1, bool _1 = false)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_rootStateCtrl, (!_1) ? "Close" : (_1 ? "ShowNone" : "Show"), false, true));
	}

	public void UpdateListView(List<SouShenPVPBattleReportInfo> _1, bool _1 = true)
	{
		m_reportList = _1;
		m_scrollView.totalCount = m_reportList.Count;
		m_scrollView.RefillCells((!_1) ? m_scrollView.StartItemIndex : 0, _1);
	}

	private void OnReportItemCreate(string _1, GameObject _1)
	{
		SouShenPVPBattleReportItemUIController souShenPVPBattleReportItemUIController = GameObjectUtility.AddControllerToGameObject<SouShenPVPBattleReportItemUIController>(_1);
		souShenPVPBattleReportItemUIController.Init(souShenPVPBattleReportItemUIController, _1: false);
		souShenPVPBattleReportItemUIController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(souShenPVPBattleReportItemUIController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnItemNeedFill));
		souShenPVPBattleReportItemUIController.EventOnShareBtnClick = OnEventReportShare;
		souShenPVPBattleReportItemUIController.EventOnReplayBtnClick = OnEventReportReplay;
	}

	private void OnItemNeedFill(UIControllerBase _1)
	{
		SouShenPVPBattleReportItemUIController souShenPVPBattleReportItemUIController = _1 as SouShenPVPBattleReportItemUIController;
		if (souShenPVPBattleReportItemUIController != null)
		{
			souShenPVPBattleReportItemUIController.UpdateItem(m_reportList.GetValueSafely(souShenPVPBattleReportItemUIController.ItemIndex));
		}
	}

	private void OnEventReportShare(UIControllerBase _1)
	{
		SouShenPVPBattleReportItemUIController souShenPVPBattleReportItemUIController = _1 as SouShenPVPBattleReportItemUIController;
		if (!(souShenPVPBattleReportItemUIController == null) && souShenPVPBattleReportItemUIController.Data != null)
		{
			ConfigDataVersionInfo configDataVersionInfo = ConfigDataLoader.Instance.GetConfigDataVersionInfo(3);
			if (configDataVersionInfo != null && configDataVersionInfo.Value != souShenPVPBattleReportItemUIController.Data.BattleReportVersion)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaBattleReportVersionNotMatching);
				return;
			}
			m_shareReportID = souShenPVPBattleReportItemUIController.Data.InstanceId;
			m_shareTipStateCtrl.SetToUIStateExtra("Show");
		}
	}

	private void OnEventReportReplay(UIControllerBase _1)
	{
		SouShenPVPBattleReportItemUIController souShenPVPBattleReportItemUIController = _1 as SouShenPVPBattleReportItemUIController;
		if (souShenPVPBattleReportItemUIController == null || souShenPVPBattleReportItemUIController.Data == null)
		{
			return;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (souShenPVPBattleReportItemUIController.Data != null && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null)
		{
			if (souShenPVPBattleReportItemUIController.Data.InstanceId == 0)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaSearchIdError);
				return;
			}
			PeakArenaUtils.PlayBackReport(new BattleReportSharedCommonInfo
			{
				InstanceId = souShenPVPBattleReportItemUIController.Data.InstanceId,
				AttackerInfo = souShenPVPBattleReportItemUIController.Data.AttackerInfo,
				DefenderInfo = souShenPVPBattleReportItemUIController.Data.DefenderInfo,
				WinnerUserId = souShenPVPBattleReportItemUIController.Data.WinUserId,
				BattleType = BattleType.BattleType_SouShenPVPFast
			}, PeakArenaBattleReportPlaybackSource.None);
		}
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
		new SouShenBattleReportShareReqNetTask(_1, (int)_1).Send((SouShenBattleReportShareReqNetTask souShenBattleReportShareReqNetTask) =>
		{
			if (souShenBattleReportShareReqNetTask.Result == 0)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaCommonTips_6);
				Debug.Log($"搜神战报（{_1}）已成功分享到 {_1}");
			}
		});
	}
}
