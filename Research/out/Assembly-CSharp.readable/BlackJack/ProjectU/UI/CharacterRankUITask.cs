using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CharacterRankUITask(string p1) : UITask(typeof(CharacterRankUITask).Name)
{
	private enum ENPipelineMask
	{
		UpdateContent,
		ShowContent,
		UpdateToggle,
		ShowConentNetError
	}

	private RankingListType m_rankingListType;

	private int m_charId;

	private RankingListUIController m_rankCtrller;

	private CharacterRankUIController m_characterCtrller;

	private static readonly string s_rankingList = "leaderboard";

	private static readonly string s_notUpdate = "notUpdate";

	private static readonly string s_charId = "charId";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CharacterLeaderboardUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/RankPrefab_ABS/CharacterRankUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_ctrlName = "CharacterLeaderboardController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RankingListUIController"),
			m_attachLayerName = "CharacterLeaderboardUILayer",
			m_attachPath = "./"
		},
		new UIControllerDesc
		{
			m_ctrlName = "CharacterRankUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterRankUIController"),
			m_attachLayerName = "CharacterLeaderboardUILayer",
			m_attachPath = "./"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CharacterRankUITask StartTask(CharacterShowInfo p1, UIIntent p2 = null, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(CharacterRankUITask).Name);
		uIIntentReturnable.SetParam(s_rankingList, RankingListType.RankingListType_SingleChar);
		uIIntentReturnable.SetParam(s_charId, (p1 != null && p1.m_confInfo != null) ? p1.m_confInfo.ID : 0);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3) as CharacterRankUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		m_currPipeLineCtx = GetPipeLineCtx();
		InitPipleLine(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipleLine(p1);
		return base.OnResume(p1, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_rankCtrller = m_uiCtrlArray[0] as RankingListUIController;
		m_characterCtrller = m_uiCtrlArray[1] as CharacterRankUIController;
		m_rankCtrller.EventOnPlayerItemClick += OnEventOnPlayerItemClickCb;
		m_rankCtrller.EventOnPlayerStrongCharClick = OnEventOnPlayerStrongCharClickCb;
		m_rankCtrller.SetButtonClickListener("CloseBtn", OnCloseBtnClick);
	}

	protected override void UpdateView()
	{
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		RankingListType structParam = uIIntentCustom.GetStructParam<RankingListType>(s_rankingList);
		if (uIIntentCustom.GetStructParam<bool>(s_notUpdate))
		{
			uIIntentCustom.SetParam(s_notUpdate, false);
			return;
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_rankCtrller.ResetScrollPos();
			m_rankCtrller.ShowView();
			m_characterCtrller.ShowSpine(m_charId);
		}
		m_currPipeLineCtx.IsNeedUpdate(2);
		if (m_currPipeLineCtx.IsNeedUpdate(0))
		{
			UpdateRankingList(structParam);
		}
		if (m_currPipeLineCtx.IsNeedUpdate(1))
		{
			ShowContent(structParam, p2: false);
		}
		if (m_currPipeLineCtx.IsNeedUpdate(3))
		{
			ShowContent(structParam, p2: true);
		}
	}

	protected void InitPipleLine(UIIntent p1)
	{
		UIIntentCustom uIIntentCustom = p1 as UIIntentCustom;
		m_rankingListType = uIIntentCustom.GetStructParam<RankingListType>(s_rankingList);
		m_charId = uIIntentCustom.GetStructParam<int>(s_charId);
		m_currPipeLineCtx.SetUpdateMask(new int[1]);
		m_currPipeLineCtx.AddUpdateMask(2);
	}

	protected void UpdateRankingList(RankingListType p1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		string p2 = RankingListHelper._0024Elb(p1, m_charId);
		RankingListInfo rankingListInfo = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024NaD(p2) : null);
		if (rankingListInfo == null)
		{
			RankingListNetTask rankingListNetTask = new RankingListNetTask(p1, m_charId);
			rankingListNetTask.EventOnStop += (Task task) =>
			{
				RankingListNetTask rankingListNetTask2 = task as RankingListNetTask;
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
			ShowContent(p1, p2: false);
		}
	}

	private void StartShowContentPipeline(RankingListType p1)
	{
		(m_currIntent as UIIntentCustom).SetParam(s_rankingList, p1);
		m_currPipeLineCtx.SetUpdateMask(1);
		StartUpdatePipeLine();
	}

	private void StartShowContenErrortPipeline(RankingListType p1)
	{
		(m_currIntent as UIIntentCustom).SetParam(s_rankingList, p1);
		m_currPipeLineCtx.SetUpdateMask(3);
		StartUpdatePipeLine();
	}

	private void ShowContent(RankingListType p1, bool p2)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		string p3 = RankingListHelper._0024Elb(p1, m_charId);
		RankingListInfo p4 = ((!p2 && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024NaD(p3) : null);
		m_rankCtrller.m_curRankCharId = m_charId;
		m_rankCtrller.ShowRankingList(p4, p1);
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_rankCtrller.CreateUIProcess(), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	private void OnEventOnPlayerStrongCharClickCb(RankingListPlayerInfo p1)
	{
		if (p1 == null || p1.UserSummary == null)
		{
			Debug.LogWarning($"RankingList {m_rankingListType} PlayerClick userSummary Error score={p1?.Score ?? 0}");
		}
		else
		{
			CharacterSinlgeDetailUITask.ShowCharacterSingleDetailInfo(p1.UserSummary.UserId, m_charId);
		}
	}

	private void OnEventOnPlayerItemClickCb(int p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		RankingListPlayerInfo playerInfo = RankingListUIUtil.GetPlayerInfo(m_rankingListType, p1, m_charId);
		if (playerInfo == null || playerInfo.UserSummary == null)
		{
			Debug.LogWarning($"RankingList {m_rankingListType} PlayerClick userSummary Error score={playerInfo?.Score ?? 0}");
		}
		else if (!(playerInfo.UserSummary.UserId == projectUPlayerContext.GamePlayer._0024qkD()))
		{
			PlayerSimpleInfoUITask playerSimpleInfoUITask = PlayerSimpleInfoUITask.ShowPlayerSimpleInfoPanel(playerInfo.UserSummary, Vector3.zero, PostionType.Left, m_currIntent);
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
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam(s_notUpdate, true);
		}
		PlayerCardUITask.GetBussinessCardAndStartUITask(m_currIntent, p2.UserId);
	}
}
