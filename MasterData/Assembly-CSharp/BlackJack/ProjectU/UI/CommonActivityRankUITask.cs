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

public class CommonActivityRankUITask(string _1) : UITask(_1)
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

	public static void StartUITask(UIIntent _1, RankingListType _1, int _1 = 0, Action<bool> _1 = null, Action<bool> _1 = null)
	{
		StartUITask(_1, new List<RankingListType> { _1 }, new List<int> { _1 }, _1, _1);
	}

	public static void StartUITask(UIIntent _1, List<RankingListType> _1, List<int> _1 = null, Action<bool> _1 = null, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, TaskName);
		uIIntentReturnable.SetParam(ParamKey_RankingListType, _1);
		uIIntentReturnable.SetParam(ParamKey_RankingParam, _1);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, _1, _1: true, _1);
	}

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			List<RankingListType> classParam = uIIntentCustom.GetClassParam<List<RankingListType>>(ParamKey_RankingListType);
			List<int> classParam2 = uIIntentCustom.GetClassParam<List<int>>(ParamKey_RankingParam);
			RankingListType rankingListType = uIIntentCustom.GetStructParam<RankingListType>(ParamKey_SelectedRankingListType);
			if (!classParam.Contains(rankingListType))
			{
				rankingListType = classParam.GetValueSafely(0, RankingListType.RankingListType_None);
			}
			int num = ((classParam2 != null && classParam2.Count >= classParam.IndexOf(rankingListType)) ? classParam2.get_Item(classParam.IndexOf(rankingListType)) : 0);
			if (_1 != null)
			{
				SendRankingListReq(rankingListType, num, _1);
			}
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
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

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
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
		CollectHeadIconRes(PlayerContext.GamePlayer._0024XdD(), list);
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
		string text = RankingListHelper._0024vkb(m_rankingListType, m_rankingParam);
		m_rankingListInfo = PlayerContext.GamePlayer._0024BUd(text);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				ReturnPrevUITask();
			}
		});
	}

	private void OnRankingListItemClick(int _1)
	{
		Debug.Log("CommonActivityRanUITask.OnRankingListItemClick");
		UserSummary playerSummaryInfo = RankingListUIUtil.GetPlayerSummaryInfo(m_rankingListType, _1, m_rankingParam);
		if (playerSummaryInfo != null && GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && playerSummaryInfo != null && !(playerSummaryInfo.UserId == projectUPlayerContext.GamePlayer._0024PeD()))
		{
			PlayerSimpleInfoUITask playerSimpleInfoUITask = PlayerSimpleInfoUITask.ShowPlayerSimpleInfoPanel(playerSummaryInfo, Vector3.zero, PostionType.Left, m_currIntent);
			if (playerSimpleInfoUITask != null)
			{
				playerSimpleInfoUITask.EventOnClose += PlayerSimpleInfoUITask_OnClose;
				playerSimpleInfoUITask.EventOnBusinessCard += PlayerSimpleInfoUITask_GetBusinessCard;
			}
		}
	}

	protected virtual void OnTabToggleClick(RankingListType _1, int _1)
	{
		Debug.Log("CommonActivityRanUITask.OnTabToggleClick");
		if (m_rankingListType == _1 && _1 == m_rankingParam)
		{
			return;
		}
		m_rankingListType = _1;
		m_rankingParam = _1;
		SendRankingListReq(_1, _1, (bool flag) =>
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

	private void CollectHeadIconRes(long _1, List<string> _1)
	{
		_1.Add(UIUtility.GetHeadSmallIconNameByHeadIcon(_1));
		_1.Add(UIUtility.GetHeadRarityPathByHeadIcon(_1));
		_1.Add(UIUtility.GetPlayerHeadFrameName(HeadIconTools.GetHeadFrame(_1)));
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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

	public static void SendRankingListReq(RankingListType _1, int _1, Action<bool> _1 = null, bool _1 = true, bool _1 = false)
	{
		bool result = true;
		if (!_1)
		{
			string text = RankingListHelper._0024vkb(_1, _1);
			if (GameStaticVar.gamePlayer._0024BUd(text) != null)
			{
				if (_1 != null)
				{
					_1(result);
				}
				return;
			}
		}
		RankingListNetTask rankingListNetTask = new RankingListNetTask(_1, _1);
		rankingListNetTask.EventOnStop += (Task task) =>
		{
			RankingListNetTask rankingListNetTask2 = task as RankingListNetTask;
			if (rankingListNetTask2.Result != 0)
			{
				result = false;
				if (_1)
				{
					TipWindowUITask.ShowTipWindow(rankingListNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
				Debug.LogError("CommonActivityRankUITask.SendRankingListReq fail");
			}
			if (_1 != null && rankingListNetTask2.RankingListType == _1 && rankingListNetTask2.P1 == _1)
			{
				_1(result);
			}
		};
		rankingListNetTask.Start();
	}
}
