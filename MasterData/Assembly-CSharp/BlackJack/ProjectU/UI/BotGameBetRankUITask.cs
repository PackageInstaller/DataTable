using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BotGameBetRankUITask(string _1) : UITask(typeof(BotGameBetRankUITask).Name)
{
	private static string ParamKey_EntryId = "EntryId";

	private int m_entryId;

	private Dictionary<string, int> m_userRanksDic;

	private BotGameBetRankUIController m_mainCtrl;

	private const string m_bringWealthModeName = "BringWealth";

	private const string m_spendWealthModeName = "SpendWealth";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BotGameBetRankUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/XiaZhuRankPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BotGameBetRankUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BotGameBetRankUIController"),
			m_ctrlName = "BotGameBetRankUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent _1, int _1, Action<bool> _1 = null, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(BotGameBetRankUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_EntryId, _1);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, _1, _1: true, _1);
	}

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		if (!(_1 is UIIntentCustom uIIntentCustom))
		{
			return;
		}
		int entryId = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
		if (_1 != null)
		{
			CommonActivityRankUITask.SendRankingListReq(RankingListType.RankingListType_BotGameBotPointLS, entryId, (bool flag) =>
			{
				OnBringWealthRankNetAck(flag, entryId, _1);
			});
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetToggleValueChangedListener("m_bringWealthTabButton", null);
			m_mainCtrl.SetButtonClickListener("m_spendWealthTabButton", null);
			m_mainCtrl.EventOnPlayerStrongCharClick -= OnRankingListItemClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as BotGameBetRankUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetToggleValueChangedListener("m_bringWealthTabButton", OnBringWealthTabButtonClick);
			m_mainCtrl.SetToggleValueChangedListener("m_spendWealthTabButton", OnSpendWealthTabButtonClick);
			m_mainCtrl.EventOnPlayerStrongCharClick += OnRankingListItemClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_entryId = GameStaticVar.gamePlayer._0024RkD();
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_entryId);
		switch (m_currMode)
		{
		case "BringWealth":
		{
			string text2 = RankingListHelper._0024Ykb(RankingListType.RankingListType_BotGameBotPointLS, m_entryId);
			RankingListInfo rankingListInfo2 = GameStaticVar.gamePlayer._0024Lzd(text2);
			m_mainCtrl.UpdateBringWealthRank(rankingListInfo2, m_userRanksDic);
			break;
		}
		case "SpendWealth":
		{
			string text = RankingListHelper._0024Ykb(RankingListType.RankingListType_BotGameBotDistributeLS, m_entryId);
			RankingListInfo rankingListInfo = GameStaticVar.gamePlayer._0024Lzd(text);
			m_mainCtrl.UpdateSpendWealthRank(rankingListInfo);
			break;
		}
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("BotGameBetRankUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnBringWealthTabButtonClick(UIControllerBase _1, bool _1)
	{
		Debug.Log("BotGameBetRankUITask.OnBringWealthTabButtonClick");
		if (!_1 || m_currMode == "BringWealth")
		{
			return;
		}
		CommonActivityRankUITask.SendRankingListReq(RankingListType.RankingListType_BotGameBotPointLS, m_entryId, (bool flag) =>
		{
			OnBringWealthRankNetAck(flag, m_entryId, (bool flag2) =>
			{
				if (flag2)
				{
					m_currMode = "BringWealth";
					StartUpdatePipeLine();
				}
			});
		});
	}

	private void OnSpendWealthTabButtonClick(UIControllerBase _1, bool _1)
	{
		Debug.Log("BotGameBetRankUITask.OnSpendWealthTabButtonClick");
		if (!_1 || m_currMode == "SpendWealth")
		{
			return;
		}
		CommonActivityRankUITask.SendRankingListReq(RankingListType.RankingListType_BotGameBotDistributeLS, m_entryId, (bool flag) =>
		{
			if (flag)
			{
				m_currMode = "SpendWealth";
				StartUpdatePipeLine();
			}
		});
	}

	private void OnRankingListItemClick(UserSummary _1)
	{
		Debug.Log("BotGameBetRankUITask.OnRankingListItemClick");
		if (_1 != null && GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && _1 != null && !(_1.UserId == projectUPlayerContext.GamePlayer._0024ojD()))
		{
			PlayerSimpleInfoUITask playerSimpleInfoUITask = PlayerSimpleInfoUITask.ShowPlayerSimpleInfoPanel(_1, Vector3.zero, PostionType.Left, m_currIntent);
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

	private void OnBringWealthRankNetAck(bool _1, int _1, Action<bool> _1)
	{
		if (!_1)
		{
			if (_1 != null)
			{
				_1(obj: false);
			}
			return;
		}
		string text = RankingListHelper._0024Ykb(RankingListType.RankingListType_BotGameBotPointLS, _1);
		RankingListInfo rankingListInfo = GameStaticVar.gamePlayer._0024Lzd(text);
		if (rankingListInfo == null || rankingListInfo.PlayerList == null || rankingListInfo.PlayerList.Count == 0)
		{
			if (_1 != null)
			{
				_1(obj: true);
			}
			return;
		}
		List<string> list = new List<string>();
		foreach (RankingListPlayerInfo player in rankingListInfo.PlayerList)
		{
			list.Add(player.UserSummary.UserId);
		}
		BotGameRankQueryNetTask botGameRankQueryNetTask = new BotGameRankQueryNetTask(_1, list);
		botGameRankQueryNetTask.EventOnStop += (Task task) =>
		{
			if (task is BotGameRankQueryNetTask botGameRankQueryNetTask2)
			{
				if (botGameRankQueryNetTask2.Result == 0)
				{
					m_userRanksDic = botGameRankQueryNetTask2.UserRanks;
					if (_1 != null)
					{
						_1(obj: true);
					}
				}
				else if (_1 != null)
				{
					_1(obj: false);
				}
			}
		};
		botGameRankQueryNetTask.Start();
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
		m_currMode = "BringWealth";
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
