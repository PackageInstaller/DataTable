using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CommonActivityRankUITask(string p1) : UITask(p1)
{
	private CommonActivityRankUIController m_mainCtrl;

	protected RankingListType m_rankingListType;

	protected List<RankingListType> m_rankingListTypeList;

	protected List<int> m_paramList;

	protected int m_rankingParam;

	protected RankingListInfo m_rankingListInfo;

	public static string ParamKey_RankingListType = "RankingListType";

	public static string ParamKey_RankingParam = "RankingParam";

	public static string ParamKey_SelectedRankingListType = "SelectedRankingListType";

	public static string ParamKey_SelectedRankingListParam = "SelectedRankingListParam";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CommonActivityRankUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/RankPrefab_ABS/CommonRankUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CommonActivityRankUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CommonActivityRankUIController"),
			m_ctrlName = "CommonActivityRankUIController"
		}
	};

	public static string TaskName = "CommonActivityRankUITask";

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, RankingListType p2, int p3 = 0, Action<bool> p4 = null, Action<bool> p5 = null)
	{
		StartUITask(p1, new List<RankingListType> { p2 }, new List<int> { p3 }, p4, p5);
	}

	public static void StartUITask(UIIntent p1, List<RankingListType> p2, List<int> p3 = null, Action<bool> p4 = null, Action<bool> p5 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, TaskName);
		uIIntentReturnable.SetParam(ParamKey_RankingListType, p2);
		uIIntentReturnable.SetParam(ParamKey_RankingParam, p3);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, p4, p3: true, p5);
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			List<RankingListType> classParam = uIIntentCustom.GetClassParam<List<RankingListType>>(ParamKey_RankingListType);
			List<int> classParam2 = uIIntentCustom.GetClassParam<List<int>>(ParamKey_RankingParam);
			RankingListType rankingListType = uIIntentCustom.GetStructParam<RankingListType>(ParamKey_SelectedRankingListType);
			if (!classParam.Contains(rankingListType))
			{
				rankingListType = classParam.GetValueSafely(0, RankingListType.RankingListType_None);
			}
			int p3 = ((classParam2 != null && classParam2.Count >= classParam.IndexOf(rankingListType)) ? classParam2.get_Item(classParam.IndexOf(rankingListType)) : 0);
			if (p2 != null)
			{
				SendRankingListReq(rankingListType, p3, p2);
			}
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("CloseBtn", null);
			m_mainCtrl.EventOnPlayerItemClick -= OnRankingListItemClick;
			m_mainCtrl.EventOnTabToggleClick -= OnTabToggleClick;
		}
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as CommonActivityRankUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("CloseBtn", OnBackButtonClick);
			m_mainCtrl.EventOnPlayerItemClick += OnRankingListItemClick;
			m_mainCtrl.EventOnTabToggleClick += OnTabToggleClick;
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		CollectHeadIconRes(PlayerContext.GamePlayer._0024yjD(), list);
		if (m_rankingListInfo != null && m_rankingListInfo.PlayerList != null)
		{
			foreach (RankingListPlayerInfo player in m_rankingListInfo.PlayerList)
			{
				CollectHeadIconRes(player.UserSummary.HeadIcon, list);
			}
		}
		return list;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		_ = GameManager.Instance.PlayerContext;
		string p = RankingListHelper._0024Elb(m_rankingListType, m_rankingParam);
		m_rankingListInfo = PlayerContext.GamePlayer._0024NaD(p);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.UpdateTabToggle(m_rankingListType, m_rankingParam, m_rankingListTypeList, m_paramList);
		}
		m_mainCtrl.UpdateRankingList(m_rankingListType, m_rankingListInfo);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				ReturnPrevUITask();
			}
		});
	}

	private void OnRankingListItemClick(int p1)
	{
		Debug.Log("CommonActivityRanUITask.OnRankingListItemClick");
		UserSummary playerSummaryInfo = RankingListUIUtil.GetPlayerSummaryInfo(m_rankingListType, p1, m_rankingParam);
		if (playerSummaryInfo != null && GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && playerSummaryInfo != null && !(playerSummaryInfo.UserId == projectUPlayerContext.GamePlayer._0024qkD()))
		{
			PlayerSimpleInfoUITask playerSimpleInfoUITask = PlayerSimpleInfoUITask.ShowPlayerSimpleInfoPanel(playerSummaryInfo, Vector3.zero, PostionType.Left, m_currIntent);
			if (playerSimpleInfoUITask != null)
			{
				playerSimpleInfoUITask.EventOnClose += PlayerSimpleInfoUITask_OnClose;
				playerSimpleInfoUITask.EventOnBusinessCard += PlayerSimpleInfoUITask_GetBusinessCard;
			}
		}
	}

	protected virtual void OnTabToggleClick(RankingListType p1, int p2)
	{
		Debug.Log("CommonActivityRanUITask.OnTabToggleClick");
		if (m_rankingListType == p1 && p2 == m_rankingParam)
		{
			return;
		}
		m_rankingListType = p1;
		m_rankingParam = p2;
		SendRankingListReq(p1, p2, (bool flag) =>
		{
			if (flag)
			{
				StartUpdatePipeLine();
			}
			else
			{
				Debug.LogError("CommonActivityRanUITask.OnTabToggleClick SendRankingListReq fail");
			}
		});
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

	private void CollectHeadIconRes(long p1, List<string> p2)
	{
		p2.Add(UIUtility.GetHeadSmallIconNameByHeadIcon(p1));
		p2.Add(UIUtility.GetHeadRarityPathByHeadIcon(p1));
		p2.Add(UIUtility.GetPlayerHeadFrameName(HeadIconTools.GetHeadFrame(p1)));
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_rankingListTypeList = uIIntentCustom.GetClassParam<List<RankingListType>>(ParamKey_RankingListType);
			m_paramList = uIIntentCustom.GetClassParam<List<int>>(ParamKey_RankingParam);
			if (m_paramList == null)
			{
				m_paramList = new List<int>(m_rankingListTypeList.Count);
			}
			RankingListType rankingListType = uIIntentCustom.GetStructParam<RankingListType>(ParamKey_SelectedRankingListType);
			if (!m_rankingListTypeList.Contains(rankingListType))
			{
				rankingListType = m_rankingListTypeList.get_Item(0);
			}
			m_rankingListType = rankingListType;
			m_rankingParam = m_paramList.get_Item(m_rankingListTypeList.IndexOf(rankingListType));
			if (m_rankingListType == RankingListType.RankingListType_CliqueChallengeEnergyAct)
			{
				m_rankingParam = uIIntentCustom.GetStructParam<int>(ParamKey_SelectedRankingListParam);
			}
			uIIntentCustom.SetParam(ParamKey_SelectedRankingListType, 0);
			uIIntentCustom.SetParam(ParamKey_SelectedRankingListParam, 0);
		}
	}

	public static void SendRankingListReq(RankingListType p1, int p2, Action<bool> p3 = null, bool p4 = true, bool p5 = false)
	{
		bool result = true;
		if (!p5)
		{
			string p6 = RankingListHelper._0024Elb(p1, p2);
			if (GameStaticVar.gamePlayer._0024NaD(p6) != null)
			{
				if (p3 != null)
				{
					p3(result);
				}
				return;
			}
		}
		RankingListNetTask rankingListNetTask = new RankingListNetTask(p1, p2);
		rankingListNetTask.EventOnStop += (Task task) =>
		{
			RankingListNetTask rankingListNetTask2 = task as RankingListNetTask;
			if (rankingListNetTask2.Result != 0)
			{
				result = false;
				if (p4)
				{
					TipWindowUITask.ShowTipWindow(rankingListNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
				Debug.LogError("CommonActivityRankUITask.SendRankingListReq fail");
			}
			if (p3 != null && rankingListNetTask2.RankingListType == p1 && rankingListNetTask2.P1 == p2)
			{
				p3(result);
			}
		};
		rankingListNetTask.Start();
	}
}
