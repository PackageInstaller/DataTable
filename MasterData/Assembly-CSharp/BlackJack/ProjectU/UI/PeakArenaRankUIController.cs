using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PeakArenaRankUIController : UIControllerBase
{
	private PeakArenaRankListUserSummary SelfInfo = new PeakArenaRankListUserSummary();

	public PeakArenaRankingListItemUIController SelfItem;

	public Action EventOnReturn;

	private UIItemList<PeakArenaRankingListItemUIController> mScoreRankItemList = new UIItemList<PeakArenaRankingListItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail/Rank/ScrollRect/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject mScoreRankRoot;

	[AutoBind("./Detail/Empty", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject mEmptyObj;

	[AutoBind("./SelfRankPanel/Item/Prefab/TopAreaSelfItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject mSelfItem;

	[AutoBind("./Prefab/TopAreaItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject mRankItemPrefab;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx mbtnBack;

	[AutoBind("./Margin/YunDianLuButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx mbtnYunDianLu;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		mScoreRankItemList.Create(mScoreRankRoot.gameObject, mScoreRankRoot.transform, mRankItemPrefab, 100);
		SelfItem = GameObjectUtility.AddControllerToGameObject<PeakArenaRankingListItemUIController>(mSelfItem);
		mbtnBack.AddClickListener(OnBack);
	}

	public void StartShow()
	{
		mScoreRankItemList.ClearItem();
		mEmptyObj.SetActiveSafely(_1: true);
		RealTimePVPGetTopPlayersNetTask realTimePVPGetTopPlayersNetTask = new RealTimePVPGetTopPlayersNetTask(22);
		realTimePVPGetTopPlayersNetTask.EventOnStop += (Task task) =>
		{
			RealTimePVPGetTopPlayersNetTask realTimePVPGetTopPlayersNetTask2 = task as RealTimePVPGetTopPlayersNetTask;
			if (realTimePVPGetTopPlayersNetTask2 == null || realTimePVPGetTopPlayersNetTask2.Result != 0)
			{
				TipWindowUITask.ShowTipWindow(realTimePVPGetTopPlayersNetTask2.Result, TipWindowUITask.TipType.Normal);
			}
			else
			{
				UpdateContent(realTimePVPGetTopPlayersNetTask2.mPlayerInfos, realTimePVPGetTopPlayersNetTask2.mCurrentRank);
			}
		};
		realTimePVPGetTopPlayersNetTask.Start();
	}

	public void UpdateContent(List<PeakArenaRankListUserSummary> _1, int _1)
	{
		if (_1 == null)
		{
			return;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		for (int i = 0; i < _1.Count; i++)
		{
			mScoreRankItemList.CreateItem().SetPlayer(_1.get_Item(i), i);
		}
		mEmptyObj.SetActiveSafely(_1.Count <= 0);
		if (SelfItem != null)
		{
			PeakArenaPlayerInfo peakArenaPlayerInfo = projectUPlayerContext.GamePlayer._0024AFD();
			SelfInfo.UserSummary = projectUPlayerContext.GamePlayer._0024gyD();
			if (peakArenaPlayerInfo != null)
			{
				SelfInfo.Grade = peakArenaPlayerInfo.Grade;
				SelfInfo.Score = peakArenaPlayerInfo.Score;
				SelfInfo.Star = peakArenaPlayerInfo.Star;
			}
			SelfItem.SetPlayer(SelfInfo, _1, _1: true);
		}
	}

	public UIProcess CreateShowUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Open", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateCloseUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void OnBack()
	{
		if (EventOnReturn != null)
		{
			EventOnReturn();
		}
	}
}
