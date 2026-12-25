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
		m_reportPrefabObj.SetActiveSafely(p2: false);
		m_shareTipStateCtrl.SetActiveSafely(p2: false);
		SetButtonClickListener("m_shareTipCloseBtn", OnShareTipCloseBtnClick);
		SetButtonClickListener("m_share2GuildBtn", OnShare2GuildBtnClick);
		SetButtonClickListener("m_share2WorldChatBtn", OnShare2WorldChatBtnClick);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1, bool p2 = false)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_rootStateCtrl, (!p1) ? "Close" : (p2 ? "ShowNone" : "Show"), p3: false, p4: true));
	}

	public void UpdateListView(List<SouShenPVPBattleReportInfo> p1, bool p2 = true)
	{
		m_reportList = p1;
		m_scrollView.totalCount = m_reportList.Count;
		m_scrollView.RefillCells((!p2) ? m_scrollView.StartItemIndex : 0, p2);
	}

	private void OnReportItemCreate(string p1, GameObject p2)
	{
		SouShenPVPBattleReportItemUIController souShenPVPBattleReportItemUIController = GameObjectUtility.AddControllerToGameObject<SouShenPVPBattleReportItemUIController>(p2);
		souShenPVPBattleReportItemUIController.Init(souShenPVPBattleReportItemUIController, p2: false);
		souShenPVPBattleReportItemUIController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(souShenPVPBattleReportItemUIController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnItemNeedFill));
		souShenPVPBattleReportItemUIController.EventOnShareBtnClick = OnEventReportShare;
		souShenPVPBattleReportItemUIController.EventOnReplayBtnClick = OnEventReportReplay;
	}

	private void OnItemNeedFill(UIControllerBase p1)
	{
		SouShenPVPBattleReportItemUIController souShenPVPBattleReportItemUIController = p1 as SouShenPVPBattleReportItemUIController;
		if (souShenPVPBattleReportItemUIController != null)
		{
			souShenPVPBattleReportItemUIController.UpdateItem(m_reportList.GetValueSafely(souShenPVPBattleReportItemUIController.ItemIndex));
		}
	}

	private void OnEventReportShare(UIControllerBase p1)
	{
		SouShenPVPBattleReportItemUIController souShenPVPBattleReportItemUIController = p1 as SouShenPVPBattleReportItemUIController;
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

	private void OnEventReportReplay(UIControllerBase p1)
	{
		SouShenPVPBattleReportItemUIController souShenPVPBattleReportItemUIController = p1 as SouShenPVPBattleReportItemUIController;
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

	private void OnShareTipCloseBtnClick(UIControllerBase p1)
	{
		m_shareTipStateCtrl.SetToUIStateExtra("Close");
	}

	private void OnShare2GuildBtnClick(UIControllerBase p1)
	{
		OnShareTipCloseBtnClick(null);
		Debug.Log("分享" + m_shareReportID + "到天地阁");
		ShareReport(m_shareReportID, SharePeakArenaRecordDestination.Guild);
	}

	private void OnShare2WorldChatBtnClick(UIControllerBase p1)
	{
		OnShareTipCloseBtnClick(null);
		ShareReport(m_shareReportID, SharePeakArenaRecordDestination.WorldChat);
	}

	private void ShareReport(ulong p1, SharePeakArenaRecordDestination p2)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (p1 != 0 && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null && PeakArenaBattleReportUIController.IsCanShareTo(p2))
		{
			SendShareMsg(p1, p2);
		}
	}

	private void SendShareMsg(ulong p1, SharePeakArenaRecordDestination p2)
	{
		new SouShenBattleReportShareReqNetTask(p1, (int)p2).Send((SouShenBattleReportShareReqNetTask souShenBattleReportShareReqNetTask) =>
		{
			if (souShenBattleReportShareReqNetTask.Result == 0)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaCommonTips_6);
				Debug.Log($"搜神战报（{p1}）已成功分享到 {p2}");
			}
		});
	}
}
