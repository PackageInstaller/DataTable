using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JiuRuProRankUITask(string p1) : UITask(typeof(JiuRuProRankUITask).Name)
{
	public static string ParamKey_RankingListType = "RankingListType";

	public static string ParamKey_RankingParam = "RankingParam";

	private JiuRuProRankUIController m_mainCtrl;

	protected RankingListType m_rankingListType;

	protected int m_rankingParam;

	protected RankingListInfo m_rankingListInfo;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "JiuRuProRankUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/JiuRuTa/JiuRuTaRankUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "JiuRuProRankUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.JiuRuProRankUIController"),
			m_ctrlName = "JiuRuProRankUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, RankingListType p2, int p3, Action<bool> p4 = null, Action<bool> p5 = null, Action p6 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(JiuRuProRankUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_RankingListType, p2);
		uIIntentReturnable.SetParam(ParamKey_RankingParam, p3);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, p4, p3: true, p5, p6);
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			RankingListType structParam = uIIntentCustom.GetStructParam<RankingListType>(ParamKey_RankingListType);
			int structParam2 = uIIntentCustom.GetStructParam<int>(ParamKey_RankingParam);
			if (p2 != null)
			{
				CommonActivityRankUITask.SendRankingListReq(structParam, structParam2, p2);
			}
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
			m_mainCtrl.SetButtonClickListener("CloseBtn", null);
			m_mainCtrl.SetButtonClickListener("m_rewardButton", null);
			m_mainCtrl.EventOnPlayerStrongCharClick -= OnRankingListItemClick;
			m_mainCtrl.EventOnFormationButtonClick -= OnFormationButtonClick;
			m_mainCtrl.EventOnPassHeroIconClick -= OnPassHeroIconClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as JiuRuProRankUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("CloseBtn", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_rewardButton", OnRewardButtonClick);
			m_mainCtrl.EventOnPlayerStrongCharClick += OnRankingListItemClick;
			m_mainCtrl.EventOnFormationButtonClick += OnFormationButtonClick;
			m_mainCtrl.EventOnPassHeroIconClick += OnPassHeroIconClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		_ = GameManager.Instance.PlayerContext;
		string p = RankingListHelper._0024Elb(m_rankingListType, m_rankingParam);
		m_rankingListInfo = GameStaticVar.gamePlayer._0024NaD(p);
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateRankingList(m_rankingListType, m_rankingListInfo);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnPassHeroIconClick(UserSummary p1, CharSimpleInfo p2)
	{
		Debug.Log("JiuRuProRankUITask.OnPassHeroIconClick");
		CharacterSinlgeDetailUITask.StartUITask(p2, p1.CharacterShowSwitchState, p3: false);
	}

	private void OnRewardButtonClick(UIControllerBase p1)
	{
		Debug.Log("JiuRuProRankUITask.OnRewardButtonClick");
		JiuRuProRankRewardUITask.StartUITask();
	}

	private void OnFormationButtonClick(UserSummary p1, GameObject p2)
	{
		Debug.Log("JiuRuProRankUITask.OnFormationButtonClick");
		JiuRuRroGetBattleFormationNetTask jiuRuRroGetBattleFormationNetTask = new JiuRuRroGetBattleFormationNetTask(m_rankingParam, p1.UserId);
		jiuRuRroGetBattleFormationNetTask.EventOnStop += (Task task) =>
		{
			JiuRuRroGetBattleFormationNetTask jiuRuRroGetBattleFormationNetTask2 = task as JiuRuRroGetBattleFormationNetTask;
			m_mainCtrl.ShowLevelPass(p1, jiuRuRroGetBattleFormationNetTask2.Formations, p2);
		};
		jiuRuRroGetBattleFormationNetTask.Start();
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("JiuRuProRankUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				ReturnPrevUITask();
			}
		});
	}

	private void OnRankingListItemClick(UserSummary p1, GameObject p2)
	{
		Debug.Log("JiuRuProRankUITask.OnRankingListItemClick");
		if (p1 != null && GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && p1 != null && !(p1.UserId == projectUPlayerContext.GamePlayer._0024qkD()))
		{
			PlayerSimpleInfoUITask playerSimpleInfoUITask = PlayerSimpleInfoUITask.ShowPlayerSimpleInfoPanel(p1, p2.transform.position, PostionType.Left, m_currIntent);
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

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_rankingListType = uIIntentCustom.GetStructParam<RankingListType>(ParamKey_RankingListType);
			m_rankingParam = uIIntentCustom.GetStructParam<int>(ParamKey_RankingParam);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
