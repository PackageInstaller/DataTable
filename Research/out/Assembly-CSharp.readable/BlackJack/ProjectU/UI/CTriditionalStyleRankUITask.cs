using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleRankUITask(string p1) : UITask(typeof(CTriditionalStyleRankUITask).Name)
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

	public static void StartUITask(UIIntent p1, int p2, int p3 = 1, Action<bool> p4 = null, Action<bool> p5 = null)
	{
		if (!m_heroCountList.Contains(p3))
		{
			p3 = m_heroCountList.get_Item(0);
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(CTriditionalStyleRankUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_EntryId, p2);
		uIIntentReturnable.SetParam(ParamKey_RankingType, RankingListType.RankingListType_CTriditionalStyleExt);
		uIIntentReturnable.SetParam(ParamKey_RankingParam, p3);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, p4, p3: true, p5);
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			int structParam = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
			RankingListType structParam2 = uIIntentCustom.GetStructParam<RankingListType>(ParamKey_RankingType);
			int extRankParam = CTriditionalStyleUtil.GetExtRankParam(structParam, uIIntentCustom.GetStructParam<int>(ParamKey_RankingParam));
			if (p2 != null)
			{
				CommonActivityRankUITask.SendRankingListReq(structParam2, extRankParam, p2);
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
		string p = RankingListHelper._0024Elb(m_rankingListType, m_rankKeyList.get_Item(m_index));
		m_rankingListInfo = GameStaticVar.gamePlayer._0024NaD(p);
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

	private void OnRewardButtonClick(UIControllerBase p1)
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

	private void OnRankLevelChange(int p1)
	{
		if (m_index != p1)
		{
			m_index = p1;
			RefreshPanel();
		}
	}

	private void OnFormationButtonClick(UserSummary p1, GameObject p2)
	{
		CTriditionalStyleExtCompletedInfoQueryNetTask queryNetTask = new CTriditionalStyleExtCompletedInfoQueryNetTask(p1.UserId, m_entryId, CTriditionalStyleUtil.GetExtRankHeroCountFormParam(m_entryId, m_rankKeyList.get_Item(m_index)));
		queryNetTask.Send((CTriditionalStyleExtCompletedInfoQueryNetTask cTriditionalStyleExtCompletedInfoQueryNetTask) =>
		{
			if (queryNetTask.Result != 0)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_AbyssChallengeCompletedInfoQueryNullTip);
			}
			else if (queryNetTask.CompletedInfo != null && queryNetTask.CompletedInfo.CharInfos != null)
			{
				m_mainCtrl.ShowLevelPass(p1, queryNetTask.CompletedInfo.CharInfos, p2);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_AbyssChallengeCompletedInfoQueryNullTip);
			}
		});
	}

	private void OnPassHeroIconClick(UserSummary p1, CharSimpleInfo p2)
	{
		CharacterSinlgeDetailUITask.StartUITask(p2, p1.CharacterShowSwitchState, p3: false);
	}

	private void OnRankingListItemClick(UserSummary p1, GameObject p2)
	{
		Debug.Log("CTriditionalStyleRankUITask.OnRankingListItemClick");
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

	private void RefreshPanel()
	{
		CommonActivityRankUITask.SendRankingListReq(m_rankingListType, m_rankKeyList.get_Item(m_index), (bool p1) =>
		{
			if (p1)
			{
				StartUpdatePipeLine();
			}
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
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
