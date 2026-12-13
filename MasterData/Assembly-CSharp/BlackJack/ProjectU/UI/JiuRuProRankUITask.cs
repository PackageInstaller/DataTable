using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JiuRuProRankUITask(string _1) : UITask(typeof(JiuRuProRankUITask).Name)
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

	public static void StartUITask(UIIntent _1, RankingListType _1, int _1, Action<bool> _1 = null, Action<bool> _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(JiuRuProRankUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_RankingListType, _1);
		uIIntentReturnable.SetParam(ParamKey_RankingParam, _1);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, _1, _1: true, _1, _1);
	}

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			RankingListType structParam = uIIntentCustom.GetStructParam<RankingListType>(ParamKey_RankingListType);
			int structParam2 = uIIntentCustom.GetStructParam<int>(ParamKey_RankingParam);
			if (_1 != null)
			{
				CommonActivityRankUITask.SendRankingListReq(structParam, structParam2, _1);
			}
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
		string text = RankingListHelper._0024vkb(m_rankingListType, m_rankingParam);
		m_rankingListInfo = GameStaticVar.gamePlayer._0024BUd(text);
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateRankingList(m_rankingListType, m_rankingListInfo);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnPassHeroIconClick(UserSummary _1, CharSimpleInfo _1)
	{
		Debug.Log("JiuRuProRankUITask.OnPassHeroIconClick");
		CharacterSinlgeDetailUITask.StartUITask(_1, _1.CharacterShowSwitchState, false);
	}

	private void OnRewardButtonClick(UIControllerBase _1)
	{
		Debug.Log("JiuRuProRankUITask.OnRewardButtonClick");
		JiuRuProRankRewardUITask.StartUITask();
	}

	private void OnFormationButtonClick(UserSummary _1, GameObject _1)
	{
		Debug.Log("JiuRuProRankUITask.OnFormationButtonClick");
		JiuRuRroGetBattleFormationNetTask jiuRuRroGetBattleFormationNetTask = new JiuRuRroGetBattleFormationNetTask(m_rankingParam, _1.UserId);
		jiuRuRroGetBattleFormationNetTask.EventOnStop += (Task task) =>
		{
			JiuRuRroGetBattleFormationNetTask jiuRuRroGetBattleFormationNetTask2 = task as JiuRuRroGetBattleFormationNetTask;
			m_mainCtrl.ShowLevelPass(_1, jiuRuRroGetBattleFormationNetTask2.Formations, _1);
		};
		jiuRuRroGetBattleFormationNetTask.Start();
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("JiuRuProRankUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				ReturnPrevUITask();
			}
		});
	}

	private void OnRankingListItemClick(UserSummary _1, GameObject _1)
	{
		Debug.Log("JiuRuProRankUITask.OnRankingListItemClick");
		if (_1 != null && GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && _1 != null && !(_1.UserId == projectUPlayerContext.GamePlayer._0024PeD()))
		{
			PlayerSimpleInfoUITask playerSimpleInfoUITask = PlayerSimpleInfoUITask.ShowPlayerSimpleInfoPanel(_1, _1.transform.position, PostionType.Left, m_currIntent);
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

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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
