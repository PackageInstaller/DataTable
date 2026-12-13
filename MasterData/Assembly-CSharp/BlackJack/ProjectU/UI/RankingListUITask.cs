using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class RankingListUITask(string _1) : UITask(_1)
{
	protected enum ENPipelineMask
	{
		UpdateContent,
		ShowContent,
		UpdateToggle,
		ShowConentNetError
	}

	protected RankingListType m_rankingListType;

	protected int m_rankingParam;

	protected RankingListUIController m_rankCtrller;

	protected RankingListTogglePanelController m_toggleCtrller;

	protected PlayerCurrencyUIController m_playerCurrency;

	protected static readonly string s_rankingList = "leaderboard";

	protected static readonly string s_notUpdate = "notUpdate";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "LeaderboardUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/RankPrefab_ABS/RankUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_ctrlName = "LeaderboardUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RankingListUIController"),
			m_attachLayerName = "LeaderboardUILayer",
			m_attachPath = "./"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "LeaderboardUILayer",
			m_attachPath = "./PlayerCurrency",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerCurrencyUIController"),
			m_ctrlName = "PlayerCurrencyUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static RankingListUITask StartTask(RankingListType _1 = RankingListType.RankingListType_ChampionChar, UIIntent _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(RankingListUITask).Name);
		uIIntentReturnable.SetParam(s_rankingList, _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as RankingListUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		m_currPipeLineCtx = GetPipeLineCtx();
		InitPipleLine(_1);
		HandleUIAudioChange();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipleLine(_1);
		HandleUIAudioChange();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudioChange();
		return base.OnNewIntent(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		InitCtrllers();
	}

	protected virtual void InitCtrllers()
	{
		m_toggleCtrller = MainLayer.LayerPrefabRoot.AddComponent<RankingListTogglePanelController>();
		RankingListUIType[] array = new RankingListUIType[4]
		{
			RankingListUIType.Battle,
			RankingListUIType.Rift,
			RankingListUIType.Campsite,
			RankingListUIType.Guild
		};
		RankingListType[][] array2 = new RankingListType[4][]
		{
			new RankingListType[4]
			{
				RankingListType.RankingListType_TopFive,
				RankingListType.RankingListType_ChampionChar,
				RankingListType.RankingListType_TopFifteen,
				RankingListType.RankingListType_AllChar
			},
			new RankingListType[2]
			{
				RankingListType.RankingListType_RiftStar,
				RankingListType.RankingListType_RiftAchievement
			},
			new RankingListType[1] { RankingListType.RankingListType_CampsitePlayerLevel },
			new RankingListType[1] { RankingListType.RankingListType_GuildBattlePower }
		};
		m_toggleCtrller.InitBigAndSmallToggles<RankingListToggleBigItemController, RankingListToggleChildItemController>(array, array2, OnSelectRankingList);
		m_rankCtrller = m_uiCtrlArray[0] as RankingListUIController;
		m_rankCtrller.EventOnPlayerItemClick += OnEventOnPlayerItemClickCb;
		m_rankCtrller.EventOnPlayerStrongCharClick = OnEventOnPlayerStrongCharClickCb;
		m_rankCtrller.SetButtonClickListener("CloseBtn", OnCloseBtnClick);
		m_playerCurrency = m_uiCtrlArray[1] as PlayerCurrencyUIController;
		if (m_playerCurrency != null)
		{
			m_playerCurrency.InitDefaultCurrencyInfo();
			m_playerCurrency.m_belongTask = this;
		}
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
			m_rankCtrller.ShowView();
			m_toggleCtrller.ResetScrollPos();
			m_rankCtrller.ResetScrollPos();
		}
		if (m_currPipeLineCtx.IsNeedUpdate(2))
		{
			m_toggleCtrller.SelectRankingList(structParam, m_rankingParam);
		}
		if (m_currPipeLineCtx.IsNeedUpdate(0))
		{
			UpdateRankingList(structParam);
		}
		if (m_currPipeLineCtx.IsNeedUpdate(1))
		{
			ShowContent(structParam, _1: false);
		}
		if (m_currPipeLineCtx.IsNeedUpdate(3))
		{
			ShowContent(structParam, _1: true);
		}
		if (null != m_playerCurrency)
		{
			m_playerCurrency.UpdatePlayerResource();
		}
	}

	protected void InitPipleLine(UIIntent _1)
	{
		UIIntentCustom uIIntentCustom = _1 as UIIntentCustom;
		m_rankingListType = uIIntentCustom.GetStructParam<RankingListType>(s_rankingList);
		m_rankingParam = 0;
		m_currPipeLineCtx.SetUpdateMask(new int[1]);
		m_currPipeLineCtx.AddUpdateMask(2);
	}

	private void UpdateRankingList(RankingListType _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		string text = RankingListHelper._0024vkb(_1);
		RankingListInfo rankingListInfo = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024BUd(text) : null);
		if (rankingListInfo == null)
		{
			RankingListNetTask rankingListNetTask = new RankingListNetTask(_1);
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
			ShowContent(_1, _1: false);
		}
	}

	protected void StartShowContentPipeline(RankingListType _1)
	{
		(m_currIntent as UIIntentCustom).SetParam(s_rankingList, _1);
		m_currPipeLineCtx.SetUpdateMask(1);
		StartUpdatePipeLine();
	}

	protected void StartShowContenErrortPipeline(RankingListType _1)
	{
		(m_currIntent as UIIntentCustom).SetParam(s_rankingList, _1);
		m_currPipeLineCtx.SetUpdateMask(3);
		StartUpdatePipeLine();
	}

	private void ShowContent(RankingListType _1, bool _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		string text = RankingListHelper._0024vkb(_1);
		RankingListInfo rankingListInfo = ((!_1 && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024BUd(text) : null);
		m_rankCtrller.ShowRankingList(rankingListInfo, _1);
	}

	protected void OnSelectRankingList(RankingListType _1, int _1)
	{
		(m_currIntent as UIIntentCustom).SetParam(s_rankingList, _1);
		m_currPipeLineCtx.SetUpdateMask(new int[1]);
		if (m_rankingListType != _1)
		{
			m_currPipeLineCtx.AddUpdateMask(2);
		}
		m_rankingListType = _1;
		m_rankingParam = _1;
		Debug.Log($"rank OnSelectRankingList {m_rankingListType} {m_rankingParam}");
		StartUpdatePipeLine();
	}

	protected void OnCloseBtnClick(UIControllerBase _1)
	{
		Stop();
		ReturnPrevUITask();
	}

	protected void OnEventOnPlayerStrongCharClickCb(RankingListPlayerInfo _1)
	{
		if (_1 == null || _1.UserSummary == null)
		{
			Debug.LogWarning($"RankingList {m_rankingListType} PlayerClick userSummary Error score={_1?.Score ?? 0}");
		}
		else
		{
			CharacterSinlgeDetailUITask.ShowCharacterSingleDetailInfo(_1.UserSummary.UserId, _1.UserSummary.ChampionCharId);
		}
	}

	protected void OnEventOnPlayerItemClickCb(int _1)
	{
		UserSummary playerSummaryInfo = RankingListUIUtil.GetPlayerSummaryInfo(m_rankingListType, _1);
		if (playerSummaryInfo == null)
		{
			Debug.LogWarning($"RankingList {m_rankingListType} PlayerClick userSummary Error index={_1}");
		}
		else
		{
			OnEventOnShowPlayerSummary(playerSummaryInfo);
		}
	}

	protected void OnEventOnShowPlayerSummary(UserSummary _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && _1 != null && !(_1.UserId == projectUPlayerContext.GamePlayer._0024PeD()))
		{
			PlayerSimpleInfoUITask playerSimpleInfoUITask = PlayerSimpleInfoUITask.ShowPlayerSimpleInfoPanel(_1, Vector3.zero, PostionType.Left, m_currIntent);
			if (playerSimpleInfoUITask != null)
			{
				playerSimpleInfoUITask.EventOnClose += PlayerSimpleInfoUITask_OnClose;
				playerSimpleInfoUITask.EventOnBusinessCard += PlayerSimpleInfoUITask_GetBusinessCard;
			}
		}
	}

	protected void HandleUIAudioChange()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		RankingListType rankingListType = m_rankingListType;
		if ((uint)(rankingListType - 9) <= 2u || rankingListType == RankingListType.RankingListType_OldRegionCopy)
		{
			AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_JinYu");
			return;
		}
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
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
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam(s_notUpdate, true);
		}
		PlayerCardUITask.GetBussinessCardAndStartUITask(m_currIntent, _1.UserId);
	}
}
