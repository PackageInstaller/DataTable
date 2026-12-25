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

public class BotGameBetRankUITask(string p1) : UITask(typeof(BotGameBetRankUITask).Name)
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

	public static void StartUITask(UIIntent p1, int p2, Action<bool> p3 = null, Action<bool> p4 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(BotGameBetRankUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_EntryId, p2);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, p3, p3: true, p4);
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		if (!(p1 is UIIntentCustom uIIntentCustom))
		{
			return;
		}
		int entryId = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
		if (p2 != null)
		{
			CommonActivityRankUITask.SendRankingListReq(RankingListType.RankingListType_BotGameBotPointLS, entryId, (bool p3) =>
			{
				OnBringWealthRankNetAck(p3, entryId, p2);
			});
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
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
			m_entryId = GameStaticVar.gamePlayer._0024TlD();
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_entryId);
		switch (m_currMode)
		{
		case "BringWealth":
		{
			string p3 = RankingListHelper._0024Elb(RankingListType.RankingListType_BotGameBotPointLS, m_entryId);
			RankingListInfo p4 = GameStaticVar.gamePlayer._0024NaD(p3);
			m_mainCtrl.UpdateBringWealthRank(p4, m_userRanksDic);
			break;
		}
		case "SpendWealth":
		{
			string p = RankingListHelper._0024Elb(RankingListType.RankingListType_BotGameBotDistributeLS, m_entryId);
			RankingListInfo p2 = GameStaticVar.gamePlayer._0024NaD(p);
			m_mainCtrl.UpdateSpendWealthRank(p2);
			break;
		}
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("BotGameBetRankUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnBringWealthTabButtonClick(UIControllerBase p1, bool p2)
	{
		Debug.Log("BotGameBetRankUITask.OnBringWealthTabButtonClick");
		if (!p2 || m_currMode == "BringWealth")
		{
			return;
		}
		CommonActivityRankUITask.SendRankingListReq(RankingListType.RankingListType_BotGameBotPointLS, m_entryId, (bool p3) =>
		{
			OnBringWealthRankNetAck(p3, m_entryId, (bool flag) =>
			{
				if (flag)
				{
					m_currMode = "BringWealth";
					StartUpdatePipeLine();
				}
			});
		});
	}

	private void OnSpendWealthTabButtonClick(UIControllerBase p1, bool p2)
	{
		Debug.Log("BotGameBetRankUITask.OnSpendWealthTabButtonClick");
		if (!p2 || m_currMode == "SpendWealth")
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

	private void OnRankingListItemClick(UserSummary p1)
	{
		Debug.Log("BotGameBetRankUITask.OnRankingListItemClick");
		if (p1 != null && GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && p1 != null && !(p1.UserId == projectUPlayerContext.GamePlayer._0024qkD()))
		{
			PlayerSimpleInfoUITask playerSimpleInfoUITask = PlayerSimpleInfoUITask.ShowPlayerSimpleInfoPanel(p1, Vector3.zero, PostionType.Left, m_currIntent);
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
		PlayerCardUITask.GetBussinessCardAndStartUITask(m_currIntent, p2.UserId);
	}

	private void OnBringWealthRankNetAck(bool p1, int p2, Action<bool> p3)
	{
		if (!p1)
		{
			if (p3 != null)
			{
				p3(obj: false);
			}
			return;
		}
		string p4 = RankingListHelper._0024Elb(RankingListType.RankingListType_BotGameBotPointLS, p2);
		RankingListInfo rankingListInfo = GameStaticVar.gamePlayer._0024NaD(p4);
		if (rankingListInfo == null || rankingListInfo.PlayerList == null || rankingListInfo.PlayerList.Count == 0)
		{
			if (p3 != null)
			{
				p3(obj: true);
			}
			return;
		}
		List<string> list = new List<string>();
		foreach (RankingListPlayerInfo player in rankingListInfo.PlayerList)
		{
			list.Add(player.UserSummary.UserId);
		}
		BotGameRankQueryNetTask botGameRankQueryNetTask = new BotGameRankQueryNetTask(p2, list);
		botGameRankQueryNetTask.EventOnStop += (Task task) =>
		{
			if (task is BotGameRankQueryNetTask botGameRankQueryNetTask2)
			{
				if (botGameRankQueryNetTask2.Result == 0)
				{
					m_userRanksDic = botGameRankQueryNetTask2.UserRanks;
					if (p3 != null)
					{
						p3(obj: true);
					}
				}
				else if (p3 != null)
				{
					p3(obj: false);
				}
			}
		};
		botGameRankQueryNetTask.Start();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
		m_currMode = "BringWealth";
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
