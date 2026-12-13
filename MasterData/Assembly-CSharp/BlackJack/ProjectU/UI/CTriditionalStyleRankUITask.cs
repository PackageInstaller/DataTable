using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleRankUITask(string _1) : UITask(typeof(CTriditionalStyleRankUITask).Name)
{
	public static string ParamKey_EntryId = "EntryId";

	public static string ParamKey_RankingType = "RankingType";

	public static string ParamKey_RankingParam = "RankingParam";

	private CTriditionalStyleRankType2UIController m_mainCtrl;

	protected int m_entryId;

	protected int m_index;

	protected RankingListType m_rankingListType = RankingListType.RankingListType_CTriditionalStyleExt;

	protected List<int> m_rankKeyList = new List<int>();

	protected RankingListInfo m_rankingListInfo;

	private static readonly List<int> m_heroCountList = new List<int> { 1, 2, 3, 4 };

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CTriditionalStyleType2RankUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BaiJieWenDaoPrefab_ABS/BaiJieWenDaoRankUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CTriditionalStyleType2RankUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CTriditionalStyleRankType2UIController"),
			m_ctrlName = "CTriditionalStyleRankType2UIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent _1, int _1, int _1 = 1, Action<bool> _1 = null, Action<bool> _1 = null)
	{
		if (!m_heroCountList.Contains(_1))
		{
			_1 = m_heroCountList.get_Item(0);
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CTriditionalStyleRankUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_EntryId, _1);
		uIIntentReturnable.SetParam(ParamKey_RankingType, RankingListType.RankingListType_CTriditionalStyleExt);
		uIIntentReturnable.SetParam(ParamKey_RankingParam, _1);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, _1, _1: true, _1);
	}

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			int structParam = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
			RankingListType structParam2 = uIIntentCustom.GetStructParam<RankingListType>(ParamKey_RankingType);
			int extRankParam = CTriditionalStyleUtil.GetExtRankParam(structParam, uIIntentCustom.GetStructParam<int>(ParamKey_RankingParam));
			if (_1 != null)
			{
				CommonActivityRankUITask.SendRankingListReq(structParam2, extRankParam, _1);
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
			m_mainCtrl.EventOnBackBtnClick -= OnRankLayerReturn;
			m_mainCtrl.EventOnRankLevelChange -= OnRankLevelChange;
			m_mainCtrl.EventOnPlayerStrongCharClick -= OnRankingListItemClick;
			m_mainCtrl.EventOnFormationButtonClick -= OnFormationButtonClick;
			m_mainCtrl.EventOnPassHeroIconClick -= OnPassHeroIconClick;
			m_mainCtrl.SetButtonClickListener("m_rewardButton", null);
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as CTriditionalStyleRankType2UIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnBackBtnClick += OnRankLayerReturn;
			m_mainCtrl.EventOnRankLevelChange += OnRankLevelChange;
			m_mainCtrl.EventOnPlayerStrongCharClick += OnRankingListItemClick;
			m_mainCtrl.EventOnFormationButtonClick += OnFormationButtonClick;
			m_mainCtrl.EventOnPassHeroIconClick += OnPassHeroIconClick;
			m_mainCtrl.SetButtonClickListener("m_rewardButton", OnRewardButtonClick);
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
			m_rankKeyList.Clear();
			foreach (int heroCount in m_heroCountList)
			{
				m_rankKeyList.Add(CTriditionalStyleUtil.GetExtRankParam(m_entryId, heroCount));
			}
			int item = ((m_currIntent is UIIntentCustom) ? (m_currIntent as UIIntentCustom).GetStructParam<int>(ParamKey_RankingParam) : 0);
			m_index = m_heroCountList.IndexOf(item);
			if (m_index < 0)
			{
				m_index = 0;
			}
		}
		string text = RankingListHelper._0024vkb(m_rankingListType, m_rankKeyList.get_Item(m_index));
		m_rankingListInfo = GameStaticVar.gamePlayer._0024BUd(text);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.BuildToggles(m_entryId, m_rankKeyList);
		}
		m_mainCtrl.ShowRankingList(m_rankingListInfo, m_rankingListType, m_index);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.ShowView();
		}
	}

	private void OnRewardButtonClick(UIControllerBase _1)
	{
		ConfigDataCTriditionalStyleEntryExtInfo configDataCTriditionalStyleEntryExtInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleEntryExtInfo(m_entryId);
		if (configDataCTriditionalStyleEntryExtInfo != null)
		{
			CommonRankRewardUITask.StartUITask(configDataCTriditionalStyleEntryExtInfo.RankRewardGroupId);
		}
	}

	private void OnRankLayerReturn()
	{
		m_mainCtrl.Close(() =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnRankLevelChange(int _1)
	{
		if (m_index != _1)
		{
			m_index = _1;
			RefreshPanel();
		}
	}

	private void OnFormationButtonClick(UserSummary _1, GameObject _1)
	{
		CTriditionalStyleExtCompletedInfoQueryNetTask queryNetTask = new CTriditionalStyleExtCompletedInfoQueryNetTask(_1.UserId, m_entryId, CTriditionalStyleUtil.GetExtRankHeroCountFormParam(m_entryId, m_rankKeyList.get_Item(m_index)));
		queryNetTask.Send(delegate
		{
			if (queryNetTask.Result != 0)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_AbyssChallengeCompletedInfoQueryNullTip);
			}
			else if (queryNetTask.CompletedInfo != null && queryNetTask.CompletedInfo.CharInfos != null)
			{
				m_mainCtrl.ShowLevelPass(_1, queryNetTask.CompletedInfo.CharInfos, _1);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_AbyssChallengeCompletedInfoQueryNullTip);
			}
		});
	}

	private void OnPassHeroIconClick(UserSummary _1, CharSimpleInfo _1)
	{
		CharacterSinlgeDetailUITask.StartUITask(_1, _1.CharacterShowSwitchState, false);
	}

	private void OnRankingListItemClick(UserSummary _1, GameObject _1)
	{
		Debug.Log("CTriditionalStyleRankUITask.OnRankingListItemClick");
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

	private void RefreshPanel()
	{
		CommonActivityRankUITask.SendRankingListReq(m_rankingListType, m_rankKeyList.get_Item(m_index), (bool flag) =>
		{
			if (flag)
			{
				StartUpdatePipeLine();
			}
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
			m_rankingListType = uIIntentCustom.GetStructParam<RankingListType>(ParamKey_RankingType);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
