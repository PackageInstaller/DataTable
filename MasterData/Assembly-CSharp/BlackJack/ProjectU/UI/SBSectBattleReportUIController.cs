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

public class SBSectBattleReportUIController : UIControllerBase
{
	private ulong m_shareInstanceID;

	private ulong m_cityReportID;

	public Action<ulong> ActionOnRevengeClick;

	public Action<ulong, ulong, int> ActionOnShareClick;

	public Action<SBSectChallengeReportInfo, SBSectChallengeReportCityInfo> ActionOnReplayClick;

	private List<SBSectChallengeReportInfo> m_reportLst = new List<SBSectChallengeReportInfo>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Tips", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_shareTipStateCtrl;

	[AutoBind("./Tips/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_shareTipCloseBtn;

	[AutoBind("./Tips/TipsGroup/IconButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_share2GuildBtn;

	[AutoBind("./Tips/TipsGroup/WorldIconButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_share2WorldChatBtn;

	[AutoBind("./Detail/BGImages/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./Detail/Down/Item", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_prefab;

	[AutoBind("./Detail/Down/Scroll2", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scroll;

	[AutoBind("./Detail/Down/Scroll2", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_scrollPool;

	[AutoBind("./Detail/Down/None", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_none;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_scrollPool.CreatePools();
		m_scrollPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_shareTipCloseBtn.OnClick.AddListener(OnShareTipCloseBtnClick);
		m_share2GuildBtn.OnClick.AddListener(OnShare2GuildBtnClick);
		m_share2WorldChatBtn.OnClick.AddListener(OnShare2WorldChatBtnClick);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanelInfo(bool p1)
	{
		if (p1)
		{
			if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
			{
				return;
			}
			m_reportLst.Clear();
			m_reportLst.AddRange(projectUPlayerContext.GamePlayer._0024tbD());
			m_scroll.totalCount = m_reportLst.Count;
			m_scroll.RefillCells();
		}
		else
		{
			float verticalNormalizedPosition = m_scroll.verticalNormalizedPosition;
			m_scroll.RefillCells((!p1) ? m_scroll.StartItemIndex : 0, p2: false);
			m_scroll.verticalNormalizedPosition = verticalNormalizedPosition;
		}
		m_none.SetActiveSafely(m_reportLst.Count < 1);
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		SBSectReportItemUIController sBSectReportItemUIController = GameObjectUtility.AddControllerToGameObject<SBSectReportItemUIController>(p2);
		sBSectReportItemUIController.Init(sBSectReportItemUIController);
		sBSectReportItemUIController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(sBSectReportItemUIController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnUIItemNeedFill));
		sBSectReportItemUIController.ActionOnRevengeClick = OnRevengeClick;
		sBSectReportItemUIController.ActionOnPlayClick = OnReplayClick;
		sBSectReportItemUIController.ActionOnShareClick = OnShareClick;
	}

	private void OnUIItemNeedFill(UIControllerBase p1)
	{
		SBSectReportItemUIController sBSectReportItemUIController = p1 as SBSectReportItemUIController;
		sBSectReportItemUIController.UpdateView(m_reportLst.get_Item(m_reportLst.Count - 1 - sBSectReportItemUIController.ItemIndex));
		Debug.Log("OnUIItemNeedFill " + sBSectReportItemUIController.ItemIndex);
	}

	private void OnRevengeClick(ulong p1)
	{
		if (ActionOnRevengeClick != null)
		{
			ActionOnRevengeClick(p1);
		}
	}

	private void OnReplayClick(SBSectChallengeReportInfo p1, SBSectChallengeReportCityInfo p2)
	{
		if (ActionOnReplayClick != null)
		{
			ActionOnReplayClick(p1, p2);
		}
	}

	private void OnShareClick(SBSectChallengeReportInfo p1, SBSectChallengeReportCityInfo p2)
	{
		if (p1 != null && p2 != null)
		{
			m_shareInstanceID = p1.Id;
			m_cityReportID = p2.BattleReportId;
			m_shareTipStateCtrl.SetToUIStateExtra("Show");
		}
	}

	private void OnShareTipCloseBtnClick()
	{
		m_shareTipStateCtrl.SetToUIStateExtra("Close");
	}

	private void OnShare2GuildBtnClick()
	{
		OnShareTipCloseBtnClick();
		Debug.Log("分享" + m_shareInstanceID + "到天地阁");
		ShareReport(m_shareInstanceID, m_cityReportID, SharePeakArenaRecordDestination.Guild);
	}

	private void OnShare2WorldChatBtnClick()
	{
		OnShareTipCloseBtnClick();
		ShareReport(m_shareInstanceID, m_cityReportID, SharePeakArenaRecordDestination.WorldChat);
	}

	private void ShareReport(ulong p1, ulong p2, SharePeakArenaRecordDestination p3)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || !PeakArenaBattleReportUIController.IsCanShareTo(p3))
		{
			return;
		}
		int num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_SBSectCityReportDailySharedLimit);
		int num2 = projectUPlayerContext.GamePlayer._0024Xee();
		if (num2 < num)
		{
			MessageBox.Show(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaCommonTips_4), num - num2), () =>
			{
				if (ActionOnShareClick != null)
				{
					ActionOnShareClick(m_shareInstanceID, m_cityReportID, (int)p3);
				}
			}, null);
		}
		else
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaCommonTips_5);
		}
	}
}
